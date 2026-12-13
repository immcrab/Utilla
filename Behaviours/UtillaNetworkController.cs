// utilla fixed new version (imcrab)
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Utilla.Utils;

namespace Utilla.Behaviours
{
    internal class UtillaNetworkController : MonoBehaviourPunCallbacks
    {
        public static UtillaNetworkController Instance { get; private set; }

        private Events.RoomJoinedArgs lastRoom;

        public override void OnEnable()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            base.OnEnable();
            MoveCallbacksAfterNetworkSystem();
        }

        public override void OnDisable()
        {
            base.OnDisable();

            if (Instance == this) Instance = null;
        }

        // NetworkSystem has to handle a join first, otherwise its room state is still stale in our callbacks.
        private void MoveCallbacksAfterNetworkSystem()
        {
            LoadBalancingClient client = PhotonNetwork.NetworkingClient;
            if (client == null || NetworkSystem.Instance is not NetworkSystemPUN networkSystem) return;

            client.UpdateCallbackTargets();

            MatchMakingCallbacksContainer callbacks = client.MatchMakingCallbackTargets;
            IMatchmakingCallbacks target = callbacks.Find(callback =>
                callback is MonoBehaviour behaviour && behaviour.gameObject == networkSystem.gameObject);
            if (target == null) return;

            callbacks.Remove(this);
            callbacks.Insert(callbacks.IndexOf(target) + 1, this);
        }

        public override void OnJoinedRoom()
        {
            if (ApplicationQuittingState.IsQuitting) return;

            JoinRoom(NetworkSystem.Instance.GameModeString, NetworkSystem.Instance.SessionIsPrivate);
        }

        public override void OnLeftRoom()
        {
            if (ApplicationQuittingState.IsQuitting) return;

            GameModeUtils.CurrentGamemode = null;
            if (lastRoom == null) return;

            Events.Instance.TriggerRoomLeft(lastRoom);
            lastRoom = null;
        }

        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            if (ApplicationQuittingState.IsQuitting) return;

            NetworkSystem networkSystem = NetworkSystem.Instance;
            if (networkSystem == null || !networkSystem.InRoom) return;

            string gamemode = networkSystem.GameModeString;
            if (gamemode == null) return;

            bool isPrivate = networkSystem.SessionIsPrivate;

            if (lastRoom == null)
            {
                JoinRoom(gamemode, isPrivate);
                return;
            }

            if (lastRoom.Gamemode == gamemode && lastRoom.isPrivate == isPrivate) return;

            GameModeUtils.CurrentGamemode = GameModeUtils.FindGamemodeInString(gamemode);

            if (GamemodeManager.HasInstance) GamemodeManager.Instance.OnRoomLeft(null, lastRoom);

            lastRoom.Gamemode = gamemode;
            lastRoom.isPrivate = isPrivate;

            if (GamemodeManager.HasInstance) GamemodeManager.Instance.OnRoomJoin(null, lastRoom);
        }

        private void JoinRoom(string gamemode, bool isPrivate)
        {
            GameModeUtils.CurrentGamemode = GameModeUtils.FindGamemodeInString(gamemode);
            lastRoom = new Events.RoomJoinedArgs { isPrivate = isPrivate, Gamemode = gamemode };
            Events.Instance.TriggerRoomJoin(lastRoom);
        }
    }
}
