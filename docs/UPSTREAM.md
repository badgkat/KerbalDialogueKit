# Upstream Dependencies

## ChatterBox

- Repo: https://github.com/DymndLab/ChatterBox
- Depend on: v1.0.0 or later, with the scene rendering API public

### PR: Expose scene rendering API

- **Branch:** `public-api` on https://github.com/badgkat/ChatterBox
- **Open PR at:** https://github.com/badgkat/ChatterBox/pull/new/public-api
- **Status:** pending (ready for DymndLab to review)
- **Scope:** Changes 10 types (4 classes + 6 enums) from `internal` to `public`.
  Non-breaking — no behavioural changes. Enables external mods to build
  `ScenePopupDefinition` instances and call `ScenePopupController.Enqueue`.

### Current integration strategy

`src/KerbalDialogueKit/Rendering/ChatterBoxBridge.cs` uses **direct type
references** to ChatterBox's now-public classes. This requires the user's
locally-built ChatterBox.dll from the `public-api` branch to be installed
at `GameData/ChatterBox/Plugins/ChatterBox.dll`.

The addon in `src/KerbalDialogueKit/Runtime/KerbalDialogueKitAddon.cs` uses
reflection for one narrow purpose — polling the private `instance` and
`current` state fields on `ChatterBox.ScenePopupController` to detect when
ChatterBox's current scene ends. These fields were not part of the upstream
PR (scope kept minimal). Reflection here is isolated and easy to replace
with a public `IsActive` property if ChatterBox adds one.

### If PR is merged upstream

Once DymndLab merges the PR and releases a new ChatterBox version:
1. Update this mod's stated ChatterBox minimum version
2. No code changes required — `ChatterBoxBridge` already uses direct references
3. The narrow reflection in the addon stays unless a second PR exposes state

### If PR is rejected

Options:
1. Ship our modified ChatterBox.dll alongside KerbalDialogueKit as a bundled
   dependency (ugly but functional — installs over the CKAN original)
2. Fork ChatterBox's rendering code (MIT licensed) into a new assembly we own
   and cut the ChatterBox dependency entirely
