using System;
using UnityEngine;
using KerbalDialogueKit.Core;

namespace KerbalDialogueKit.Rendering
{
    internal sealed class ChoiceOverlay : MonoBehaviour
    {
        // Stub — real implementation in Task 16.
        // Show() immediately invokes the callback with the first option and destroys itself.
        public void Show(DialogueChoice choice, Action<DialogueChoiceOption> onSelect)
        {
            onSelect?.Invoke(choice.Options.Count > 0 ? choice.Options[0] : null);
            Destroy(gameObject);
        }
    }
}
