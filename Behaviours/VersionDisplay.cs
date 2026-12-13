// utilla fixed new version (imcrab)
using System;
using GorillaTag;
using TMPro;
using UnityEngine;
using Utilla.Tools;

namespace Utilla.Behaviours
{
    internal class VersionDisplay : MonoBehaviour
    {
        public void Start()
        {
            GameObject stump = Array.Find(ZoneManagement.instance.allObjects, obj => obj != null && obj.name == "TreeRoom");
            Transform header = stump != null ? stump.transform.FindChildRecursive("CodeOfConductHeadingText") : null;

            if (header == null || !header.TryGetComponent(out TextMeshPro headerText))
            {
                Logging.Warning("Code of Conduct header text is missing");
                return;
            }

            CreateFooter(headerText);
        }

        private static void CreateFooter(TextMeshPro headerText)
        {
            Transform header = headerText.transform;

            TextMeshPro footerText = Instantiate(headerText, header.position, header.rotation);
            footerText.transform.localScale = header.localScale;

            foreach (Component component in footerText.GetComponents<Component>())
            {
                if (component is PlayFabTitleDataTextDisplay or LocalizedText or StaticLodGroup) Destroy(component);
            }

            footerText.text = $"{PluginInfo.Name} {PluginInfo.Version}".ToUpperInvariant();
            footerText.enableAutoSizing = false;
            footerText.fontSize = 45f;
            footerText.margin = new Vector4(0f, 80f, 0f, 0f);
            footerText.characterSpacing = -11.5f;
            footerText.enabled = true;
            footerText.renderer.enabled = true;
        }
    }
}
