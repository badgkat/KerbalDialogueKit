using System;
using System.Collections.Generic;
using UnityEngine;
using ChatterBox;
using KerbalDialogueKit.Core;

namespace KerbalDialogueKit.Rendering
{
    /// <summary>
    /// Translates our DialogueScene into a ChatterBox ScenePopupDefinition and
    /// enqueues it for display. This is the sole integration surface with
    /// ChatterBox's rendering pipeline.
    /// </summary>
    internal static class ChatterBoxBridge
    {
        public static ScenePopupDefinition BuildScenePopupDefinition(
            string title,
            DialogueCharacter charA,
            DialogueCharacter charB,
            IEnumerable<DialogueLine> lines)
        {
            var def = new ScenePopupDefinition
            {
                Title = title ?? "",
                Scale = 0.50f,
                DimInactiveSpeaker = true,
                DimGameAudio = true,
                PauseGame = true,
                NextButtonText = "Next",
                CloseButtonText = "Close",
                TitleColor = Color.white,
                DefaultTextColor = new Color(0.9f, 0.9f, 0.9f, 1f),
                Presentation = ScenePresentationMode.Dialogue,
                CharacterA = charA != null ? BuildCharacterConfig(charA) : null,
                CharacterB = charB != null ? BuildCharacterConfig(charB) : null,
                Lines = new List<LineConfig>()
            };

            foreach (var line in lines)
            {
                def.Lines.Add(BuildLineConfig(line));
            }
            return def;
        }

        public static void Enqueue(ScenePopupDefinition def)
        {
            if (def == null) return;
            ScenePopupController.Enqueue(def);
        }

        private static CharacterConfig BuildCharacterConfig(DialogueCharacter c)
        {
            return new CharacterConfig
            {
                Name = c.Name ?? "",
                Model = c.PortraitModel ?? "",
                Animation = c.Animation ?? "idle",
                SourceMode = PortraitSourceMode.Instructor,
                Color = ParseColor(c.Color)
            };
        }

        private static LineConfig BuildLineConfig(DialogueLine line)
        {
            return new LineConfig
            {
                Speaker = (line.Speaker == "B") ? SceneSpeaker.B : SceneSpeaker.A,
                Text = line.Text ?? "",
                Audio = string.IsNullOrEmpty(line.LineAudio) ? null : line.LineAudio
            };
        }

        private static Color ParseColor(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return Color.white;
            hex = hex.TrimStart('#');
            if (hex.Length == 8)
            {
                byte a = Convert.ToByte(hex.Substring(0, 2), 16);
                byte r = Convert.ToByte(hex.Substring(2, 2), 16);
                byte g = Convert.ToByte(hex.Substring(4, 2), 16);
                byte b = Convert.ToByte(hex.Substring(6, 2), 16);
                return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
            }
            if (hex.Length == 6)
            {
                byte r = Convert.ToByte(hex.Substring(0, 2), 16);
                byte g = Convert.ToByte(hex.Substring(2, 2), 16);
                byte b = Convert.ToByte(hex.Substring(4, 2), 16);
                return new Color(r / 255f, g / 255f, b / 255f);
            }
            return Color.white;
        }
    }
}
