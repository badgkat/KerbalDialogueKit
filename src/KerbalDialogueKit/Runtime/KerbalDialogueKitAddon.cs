using UnityEngine;

namespace KerbalDialogueKit.Runtime
{
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public sealed class KerbalDialogueKitAddon : MonoBehaviour
    {
        public void Awake()
        {
            Debug.Log("[KerbalDialogueKit] Initialized v0.1.0");
            DontDestroyOnLoad(this);
        }
    }
}
