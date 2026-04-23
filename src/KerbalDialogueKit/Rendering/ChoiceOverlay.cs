using System;
using UnityEngine;
using KerbalDialogueKit.Core;

namespace KerbalDialogueKit.Rendering
{
    /// <summary>
    /// MonoBehaviour overlay drawn via Unity IMGUI. Displays the choice prompt
    /// and option cards; invokes onSelect with the chosen option then destroys
    /// its own GameObject.
    /// </summary>
    internal sealed class ChoiceOverlay : MonoBehaviour
    {
        private DialogueChoice choice;
        private Action<DialogueChoiceOption> onSelect;
        private bool chosen;

        private const float CardWidth = 520f;
        private const float CardHeightEstimate = 96f;
        private const float Padding = 12f;

        private GUIStyle windowStyle;
        private GUIStyle cardButtonStyle;
        private GUIStyle descStyle;
        private bool stylesReady;

        public void Show(DialogueChoice choice, Action<DialogueChoiceOption> onSelect)
        {
            this.choice = choice;
            this.onSelect = onSelect;
            this.chosen = false;
        }

        public void OnGUI()
        {
            if (choice == null) return;
            if (!stylesReady) InitStyles();

            int count = choice.Options.Count;
            float totalHeight = 60f + (count * (CardHeightEstimate + Padding)) + Padding;
            Rect window = new Rect(
                (Screen.width - CardWidth) / 2f,
                Mathf.Max(80f, (Screen.height - totalHeight) / 2f),
                CardWidth,
                totalHeight);

            GUI.ModalWindow(typeof(ChoiceOverlay).GetHashCode(), window, DrawContents,
                choice.Prompt ?? "Make your choice", windowStyle);
        }

        private void DrawContents(int windowId)
        {
            GUILayout.Space(4);
            foreach (var opt in choice.Options)
            {
                if (DrawCard(opt))
                {
                    if (chosen) return;
                    chosen = true;
                    var callback = onSelect;
                    var selected = opt;
                    onSelect = null;
                    choice = null;
                    try { callback?.Invoke(selected); }
                    finally { Destroy(gameObject); }
                    return;
                }
                GUILayout.Space(Padding);
            }
        }

        private bool DrawCard(DialogueChoiceOption opt)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            bool click = GUILayout.Button(opt.Text ?? "", cardButtonStyle, GUILayout.Height(28f));
            if (!string.IsNullOrEmpty(opt.Description))
            {
                GUILayout.Label(opt.Description, descStyle);
            }
            GUILayout.EndVertical();
            return click;
        }

        private void InitStyles()
        {
            windowStyle = new GUIStyle(GUI.skin.window) { padding = new RectOffset(12, 12, 28, 12) };
            cardButtonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            descStyle = new GUIStyle(GUI.skin.label) { wordWrap = true, fontStyle = FontStyle.Italic };
            stylesReady = true;
        }
    }
}
