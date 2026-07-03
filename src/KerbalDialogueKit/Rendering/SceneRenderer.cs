using System;
using System.Collections.Generic;
using UnityEngine;
using KerbalDialogueKit.Core;
using KerbalDialogueKit.Flags;

namespace KerbalDialogueKit.Rendering
{
    /// <summary>
    /// Orchestrates playback of a DialogueScene: splits into segments at choices,
    /// filters lines via LineEvaluator, hands segments to ChatterBoxBridge, and
    /// opens ChoiceOverlay between segments when a choice is present.
    /// </summary>
    internal sealed class SceneRenderer
    {
        private readonly SceneQueue queue = new SceneQueue();
        private readonly FlagStore flags;
        private readonly Func<ChoiceOverlay> overlayFactory;

        private DialogueScene currentScene;
        private List<IDialogueItem> segments;
        private int segmentIndex;
        private bool playingChatterBox;

        public SceneRenderer(FlagStore flags, Func<ChoiceOverlay> overlayFactory)
        {
            this.flags = flags;
            this.overlayFactory = overlayFactory;
        }

        public int QueueLength => queue.Count;
        public bool IsPlaying => currentScene != null;

        public void Enqueue(DialogueScene scene) => queue.Enqueue(scene);
        public void EnqueuePriority(DialogueScene scene) => queue.EnqueuePriority(scene);

        public void ClearQueue() => queue.Clear();

        /// <summary>
        /// Called each frame by the addon. Starts the next scene when idle.
        /// While playing, we wait for ChatterBox to finish (signaled via
        /// OnChatterBoxFinished) or for the overlay callback.
        /// </summary>
        public void Tick()
        {
            if (currentScene == null && !queue.IsEmpty)
            {
                StartNextScene();
            }
        }

        private void StartNextScene()
        {
            currentScene = queue.Dequeue();
            segments = BuildSegments(currentScene);
            segmentIndex = 0;
            currentScene.Callbacks.OnSceneStart?.Invoke(currentScene);
            PlayNextSegment();
        }

        /// <summary>
        /// Splits scene.Items at every DialogueChoice into a sequence:
        /// [LineRun(lines...), choice, LineRun(lines...), ...].
        /// </summary>
        private static List<IDialogueItem> BuildSegments(DialogueScene scene)
        {
            var segs = new List<IDialogueItem>();
            var currentRun = new LineRun();
            foreach (var item in scene.Items)
            {
                if (item is DialogueChoice)
                {
                    if (currentRun.Lines.Count > 0) { segs.Add(currentRun); currentRun = new LineRun(); }
                    segs.Add(item);
                }
                else if (item is DialogueLine l)
                {
                    currentRun.Lines.Add(l);
                }
            }
            if (currentRun.Lines.Count > 0) segs.Add(currentRun);
            return segs;
        }

        private void PlayNextSegment()
        {
            if (currentScene == null) { FinishScene(); return; }

            while (segmentIndex < segments.Count)
            {
                var seg = segments[segmentIndex];
                if (seg is LineRun run)
                {
                    var filtered = new List<DialogueLine>();
                    foreach (var line in run.Lines)
                    {
                        if (LineEvaluator.IsVisible(line, flags))
                            filtered.Add(line);
                    }
                    if (filtered.Count > 0)
                    {
                        var def = ChatterBoxBridge.BuildScenePopupDefinition(
                            currentScene.Title,
                            currentScene.CharacterA,
                            currentScene.CharacterB,
                            filtered);
                        if (def != null)
                        {
                            ChatterBoxBridge.Enqueue(def);
                            playingChatterBox = true;
                            segmentIndex++;
                            return;  // wait for ChatterBox playback to finish
                        }
                    }
                    segmentIndex++;
                    continue;
                }
                if (seg is DialogueChoice choice)
                {
                    var sceneId = currentScene.Id;
                    var overlay = overlayFactory();
                    overlay.Show(choice, selected =>
                    {
                        if (selected != null)
                        {
                            flags.Set(choice.Id, selected.Value);
                            currentScene.Callbacks.OnChoiceMade?.Invoke(choice.Id, selected.Value);
                            DialogueKit.RaiseChoiceMade(sceneId, choice.Id, selected.Value);
                        }
                        segmentIndex++;
                        PlayNextSegment();
                    });
                    return;
                }
                segmentIndex++;
            }
            FinishScene();
        }

        /// <summary>
        /// Called by the addon when ChatterBox's ScenePopupController reports no
        /// active scene. Resumes playback of the next segment.
        /// </summary>
        public void OnChatterBoxFinished()
        {
            if (!playingChatterBox) return;
            playingChatterBox = false;
            PlayNextSegment();
        }

        private void FinishScene()
        {
            var scene = currentScene;
            currentScene = null;
            segments = null;
            segmentIndex = 0;
            scene?.Callbacks.OnSceneEnd?.Invoke(scene);
            if (scene != null) DialogueKit.RaiseSceneEnded(scene.Id);
        }

        public void CancelCurrent()
        {
            if (currentScene == null) return;
            var scene = currentScene;
            currentScene = null;
            segments = null;
            segmentIndex = 0;
            playingChatterBox = false;
            scene.Callbacks.OnSceneCancelled?.Invoke(scene);
        }

        private sealed class LineRun : IDialogueItem
        {
            public List<DialogueLine> Lines { get; } = new List<DialogueLine>();
        }
    }
}
