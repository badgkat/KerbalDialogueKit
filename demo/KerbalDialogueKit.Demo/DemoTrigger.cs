using UnityEngine;
using KerbalDialogueKit.Core;

namespace KerbalDialogueKit.Demo
{
    [KSPAddon(KSPAddon.Startup.SpaceCentre, false)]
    public sealed class DemoTrigger : MonoBehaviour
    {
        public void OnGUI()
        {
            if (GUI.Button(new Rect(20, 20, 200, 28), "KDK Demo Scene (code)"))
            {
                RunDemo();
            }
            if (GUI.Button(new Rect(20, 56, 200, 28), "KDK Demo Scene (cfg)"))
            {
                if (!DialogueKit.EnqueueById("kdk_example_duna",
                    new SceneCallbacks
                    {
                        OnChoiceMade = (id, v) => Debug.Log($"[KDK.Demo.cfg] {id}={v}"),
                        OnSceneEnd = s => Debug.Log("[KDK.Demo.cfg] Scene ended")
                    }))
                {
                    Debug.LogWarning("[KDK.Demo] Scene id not registered.");
                }
            }
        }

        private static void RunDemo()
        {
            var wernher = new DialogueCharacter
            {
                Name = "Wernher",
                PortraitModel = "Instructor_Wernher",
                Color = "#FF82B4E8"
            };
            var gus = new DialogueCharacter
            {
                Name = "Gus",
                PortraitModel = "Strategy_MechanicGuy",
                Color = "#FFFFC078"
            };

            var scene = new DialogueScene("kdk_demo")
                .WithTitle("Demo Scene")
                .WithCharacter("A", wernher)
                .WithCharacter("B", gus)
                .AddLine("A", "This is the dialogue kit working end-to-end.")
                .AddLine("B", "Let's see if the choice cards actually render.")
                .AddChoice("demo_choice",
                    new DialogueChoiceOption { Value = "science", Text = "Back science", Description = "The scientific path." },
                    new DialogueChoiceOption { Value = "engineering", Text = "Back engineering", Description = "The practical path." })
                .AddLine("A", "Ah, an excellent scientific decision.",
                    visibleIf: "demo_choice == science")
                .AddLine("B", "A sensible engineering call.",
                    visibleIf: "demo_choice == engineering")
                .OnChoiceMade((id, val) => Debug.Log($"[KDK.Demo] {id} = {val}"))
                .OnSceneEnd(s => Debug.Log("[KDK.Demo] Scene ended"));

            DialogueKit.Enqueue(scene);
        }
    }
}
