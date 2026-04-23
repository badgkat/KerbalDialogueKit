using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using KerbalDialogueKit.Core;
using KerbalDialogueKit.Flags;
using KerbalDialogueKit.Rendering;

namespace KerbalDialogueKit.Runtime
{
    /// <summary>
    /// Single persistent object that initializes KerbalDialogueKit, owns the
    /// SceneRenderer, and drives playback each frame. Polls ChatterBox state
    /// via reflection on its private instance/current fields — the only
    /// reflection in the library, kept narrow to a state query.
    /// </summary>
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public sealed class KerbalDialogueKitAddon : MonoBehaviour
    {
        private SceneRenderer renderer;
        private FlagStore flags;

        // Reflection handles for polling ChatterBox "is playing" state.
        // ChatterBox.ScenePopupController is public (via our upstream PR), but
        // the `instance` and `current` fields are still private. Reading them
        // via reflection avoids another upstream PR and is narrow in scope.
        private Type scenePopupControllerType;
        private FieldInfo instanceField;
        private FieldInfo currentField;
        private bool reflectionReady;

        // Track last-seen state so we fire OnChatterBoxFinished on transitions.
        private bool chatterBoxWasActive;

        public void Awake()
        {
            DontDestroyOnLoad(this);

            // Scratch store used before any save is loaded. Swapped for the
            // persistent FlagScenario store once a game state loads.
            flags = new FlagStore();
            renderer = new SceneRenderer(flags, CreateChoiceOverlay);
            DialogueKit.Initialize(renderer, flags);

            GameEvents.onGameStateLoad.Add(OnGameStateLoaded);
            LoadConfigScenes();
            Debug.Log("[KerbalDialogueKit] Initialized v0.1.0");
        }

        public void OnDestroy()
        {
            GameEvents.onGameStateLoad.Remove(OnGameStateLoaded);
        }

        private void OnGameStateLoaded(ConfigNode _)
        {
            if (FlagScenario.Instance == null) return;

            // Copy any scratch flags set before load into the persistent store
            foreach (var k in flags.Keys)
                FlagScenario.Instance.Flags.Set(k, flags.Get(k));

            flags = FlagScenario.Instance.Flags;
            renderer = new SceneRenderer(flags, CreateChoiceOverlay);
            DialogueKit.Initialize(renderer, flags);
            Debug.Log("[KerbalDialogueKit] Swapped to per-save flag store.");
        }

        private ChoiceOverlay CreateChoiceOverlay()
        {
            var go = new GameObject("KDK-ChoiceOverlay");
            var overlay = go.AddComponent<ChoiceOverlay>();
            return overlay;
        }

        public void Update()
        {
            EnsureReflectionHandles();
            renderer?.Tick();

            bool active = IsChatterBoxActive();
            if (chatterBoxWasActive && !active)
            {
                renderer?.OnChatterBoxFinished();
            }
            chatterBoxWasActive = active;
        }

        private void EnsureReflectionHandles()
        {
            if (reflectionReady) return;
            try
            {
                // ChatterBox assembly is loaded in the AppDomain because our
                // csproj references it. Resolve it by name.
                var asm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "ChatterBox");
                if (asm == null) return;

                scenePopupControllerType = asm.GetType("ChatterBox.ScenePopupController", false);
                if (scenePopupControllerType == null) return;

                instanceField = scenePopupControllerType.GetField(
                    "instance", BindingFlags.NonPublic | BindingFlags.Static);
                currentField = scenePopupControllerType.GetField(
                    "current", BindingFlags.NonPublic | BindingFlags.Instance);

                reflectionReady = instanceField != null && currentField != null;
            }
            catch (Exception e)
            {
                Debug.LogError($"[KerbalDialogueKit] Addon reflection init failed: {e}");
            }
        }

        private bool IsChatterBoxActive()
        {
            if (!reflectionReady) return false;
            try
            {
                var inst = instanceField.GetValue(null);
                if (inst == null) return false;
                var cur = currentField.GetValue(inst);
                return cur != null;
            }
            catch
            {
                return false;
            }
        }

        private void LoadConfigScenes()
        {
            int count = 0;
            foreach (var urlConfig in GameDatabase.Instance.GetConfigs("DIALOGUE_SCENE"))
            {
                try
                {
                    var adapter = new KerbalDialogueKit.Config.ConfigNodeAdapter(urlConfig.config);
                    var scene = KerbalDialogueKit.Config.DialogueSceneLoader.Load(adapter);
                    KerbalDialogueKit.Core.DialogueKit.Register(scene);
                    count++;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[KerbalDialogueKit] Failed to load DIALOGUE_SCENE '{urlConfig.url}': {ex}");
                }
            }
            Debug.Log($"[KerbalDialogueKit] Loaded {count} scene(s) from cfg.");
        }
    }
}
