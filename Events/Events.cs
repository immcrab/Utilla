// utilla fixed new version (imcrab)
using System;

namespace Utilla
{
    public class Events
    {
        public static Events Instance = new();

        /// <summary>Raised after joining any room.</summary>
        public static event EventHandler<RoomJoinedArgs> RoomJoined;

        /// <summary>Raised after leaving a room.</summary>
        public static event EventHandler<RoomJoinedArgs> RoomLeft;

        /// <summary>Raised once the game has finished initializing.</summary>
        public static event EventHandler GameInitialized;

        public virtual void TriggerRoomJoin(RoomJoinedArgs e) => RoomJoined.SafeInvoke(this, e);

        public virtual void TriggerRoomLeft(RoomJoinedArgs e) => RoomLeft.SafeInvoke(this, e);

        public virtual void TriggerGameInitialized() => GameInitialized.SafeInvoke(this, EventArgs.Empty);

        public class RoomJoinedArgs : EventArgs
        {
            public bool isPrivate { get; set; }
            public string Gamemode { get; set; }
        }
    }
}
