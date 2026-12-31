# Changelog

*LTR — Long-Term Release · one-click self-update built in.*

## [2.6.3] — 2026-12-31

### Fixed
- **Buy Me a Coffee link was bad 🙃** Updated, and added a link to the About page. Fuel for Claude is appreciated <3 ~

## [2.6.2] — 2026-12-24

### Fixed
- **Windows keep their spacing at 125%, 150% and higher display scaling.** In the About, hotkey and
  Update windows, the text grew but the gaps and button padding stayed at their 100% size, so
  everything looked cramped.
- **The "updated to" notice has space around its text.** The text used to sit against the top-left
  corner at every display scale.

## [2.6.1] — 2026-12-24

### Fixed
- **The File Transfer tick in the PowerToys menu is right from startup.** It used to show a tick when
  file sharing was already off as the app started.

## [2.6.0] — 2026-12-24

### Fixed
- **A hotkey another app is using no longer fails quietly.** MWBToggle used to switch to a
  different combo, or drop the hotkey, while the menu still showed the old one. It now keeps your
  hotkey, tells you it is in use, and picks it up once the other app lets go.
- **A cleared hotkey stays cleared.** After you unbound the main hotkey, the default
  Win+Ctrl+Shift+F came back the next time the app started.
- **The tray icon follows settings changes from the moment the app starts.** Changes made in
  PowerToys were ignored until you had opened the tray menu once, and saves that replace the
  settings file were always missed. Either could leave the icon showing the wrong state.
- **A timed pause that ends while the PC is asleep resumes sharing right after waking**, even if
  the tray menu hasn't been opened yet.

### Changed
- The app now double-checks the settings file every 5 seconds in case Windows misses a change. It
  only opens the file when it has changed.
- Updated to .NET 10, which receives security fixes until November 2028. The standard download
  still includes everything it needs.

### Testing note
- Checked in the running app with a test settings file. Not yet tested with live sharing between two
  PCs.

## [2.5.24] — 2026-06-04

### Fixed — hotkey picker now opens *owned* by the About window (re-entrancy + z-order hardening)

Fast-follow to v2.5.23's About-window hotkey editors. The picker was shown with `form.ShowDialog()` (no owner) while the About window temporarily dropped its always-on-top — a probabilistic z-order guarantee, and it left the About window interactive during the modal, so a second hotkey-field click could stack a second picker (two low-level keyboard hooks then fighting over the same capture).

Now the picker is shown *owned* by the About window when invoked from its fields (`ShowDialog(owner)`), so Windows disables the owner for the modal's lifetime and renders the picker above it — structural, not probabilistic. The manual top-most juggling is gone. A one-picker-at-a-time latch in `PromptForHotkey` additionally closes the same re-entrancy on the tray-menu path (where there is no owner window to disable). No behavior change at 100% or 150%. Build 0/0, tests 50/50.

## [2.5.23] — 2026-06-04

### Added — set both hotkeys directly from the About window

The two hotkey rows in the About window (the **Clipboard + File Transfer** combo and the **File Transfer** combo) are no longer read-only labels — each is now a click-to-edit field that opens the same hotkey picker the tray **Hotkeys** submenu uses. Click the box, press a new combo, done. The window's title-bar tooltip in the tray menu now reads "Click for MWBToggle Settings" to match.

Deliberately built on the existing change pipeline rather than a new one: clicking a field routes through the same `ChangeHotkey` / `ChangeFileTransferHotkey` methods the tray menu already calls, so every guard comes along for free — the primary↔file collision unbind, the `RegisterHotKey` race-failure rollback, the Windows-reserved-combo rejection (Win+L, Win+D, …), and the empty-string-means-unbind handling that sidesteps `GlobalHotkey`'s Win+Ctrl+Shift+F fallback. A rebind made while the window is open refreshes its fields live (the existing single-source-of-truth `RefreshHotkeyLabels` now also updates the open About form). The picker — itself `TopMost` and app-modal — reliably layers above the `TopMost` About window because the window drops its own always-on-top for the picker's duration and restores it after.

The new fields are `AutoSize` flat buttons styled like the Theme dropdown's editable field, so they scale by construction at high DPI — verified live at real 150% on the Hyper-V test bed. Build 0/0, tests 50/50.

## [2.5.22] — 2026-06-04

### Fixed — DPI dialogs stay centered as they resize between states

Fast-follow to v2.5.21 (post-ship review polish). The rebuilt About / Update / hotkey-picker dialogs are `AutoSize` (they grow to fit font-scaled content), and AutoSize forms resize from their top-left — so a dialog could drift slightly off-center when its content changed between states (the Update dialog's "Checking…" → result transition, or the picker's status line growing on the first keypress). A new `DpiFit.KeepCentered` re-centers each dialog on its screen whenever its size changes after it's shown (setting `Location` doesn't raise `SizeChanged`, so it can't recurse).

Also tightened a code comment (the layout is independent of `AutoScaleMode.Dpi` *growing the ClientSize* — the part that's broken on a direct high-DPI launch — but `LogicalToDeviceUnits` still reads the device DPI) and documented `DpiFit.SizeFitFields`'s contract (call after a ComboBox is populated). No user-facing change beyond the centering. Build 0/0, tests 50/50, render dimensions unchanged.

## [2.5.21] — 2026-06-04

### Fixed — dialogs and the OSD now scale correctly on 125% / 150% displays

On a high-DPI display the About, Update, and hotkey-picker dialogs rendered at their 100% pixel size with 150%-scaled fonts, so text overflowed its controls — the About window's "Update" button clipped to "Upda", the Theme dropdown and the update buttons truncated. The OSD pill's state dot crowded its text.

Root cause: `AutoScaleMode.Dpi` does not apply the initial on-monitor scale on a direct high-DPI launch — the fonts scale via DPI rendering, but the fixed-`ClientSize` absolute-pixel layouts don't grow. This is a real WinForms behavior, independent of PerMonitorV2 vs SystemAware (both were tested). It's invisible at 100% (where development happens) and Windows Sandbox can't change display scale, so it was only caught by rendering on a real 150% display.

**Rebuilt all three dialogs on layout containers.** Each form is now a `TableLayoutPanel` of `AutoSize` controls inside a form with `AutoSize = GrowAndShrink`, so it sizes to its font-scaled content — correct by construction at 100% and 150%, with no reliance on the dead AutoScale. Fixed-width fields (the About Theme combo) are sized to their content at the device DPI via a new `DpiFit.SizeFitFields` helper. The Update dialog's per-state button-recentering math is gone — a centered `FlowLayoutPanel` auto-centers whichever buttons are visible, so the rewrite is a net simplification.

The OSD pill (owner-drawn) had hardcoded device-pixel dot/text offsets and pill paddings that crowded at 150%; every paint constant now routes through `LogicalToDeviceUnits` — a no-op at 100%, ×1.5 at 150%.

Verified at real 150% on a Hyper-V test bed (About and Update captured live in the running app; OSD at an exact ×1.5). PerMonitorV2 retained. No behavior or appearance change at 100%. Tests unchanged (50/50).

## [2.5.20] — 2026-05-22

### Fixed — stranded `.new` artifact when `_hashFileUrl` origin check rejects

`OnActionClick`'s SHA256SUMS branch validates `_hashFileUrl` against `IsAllowedHost` before fetching. When that gate rejected, the function returned without deleting `newPath` — but the download had already completed at that point and `newPath` was on disk. Result: a stranded `MWBToggle.exe.new` next to the running exe with no UI surface to clean it up.

Pre-existing in the prefix-`StartsWith` era; the v2.5.19 refactor preserved the behavior verbatim (the goal was the host-equality upgrade, not cleanup-flow changes). v2.5.20 adds the missing `TryDelete(newPath)` before the `ShowError` + `return`. Convergent verifier finding (T2 Sonnet C1 + T2 Opus G3, gap-audit round).

No other behavior changed. No new tests.

## [2.5.19] — 2026-05-22

### Changed — self-update URL allowlist now host-equality (was prefix StartsWith)

`UpdateDialog.IsAllowlisted` and the two inline download/hash-file origin checks (`OnActionClick`) replace `string.StartsWith` prefix matching with `Uri.TryCreate` + host-equality, lifted from MicMute / CapsNumTray's canonical pattern (and matching SyncthingPause's `IsAllowedReleaseAssetUrl` shape). New helper `IsAllowedHost(Uri, bool allowApi)` does the work; the existing `IsAllowlisted(string?)` wraps it for `SendAllowlistedAsync` (`allowApi: true`), the inline release-asset checks call with `allowApi: false` to keep api.github.com out of the download path.

The pre-existing prefix check was not subdomain-spoof-vulnerable in practice — each prefix included a trailing slash so `github.com.evil.com/...` couldn't slide through — but the upgrade is still net-better:

- **Malformed-URL rejection.** `Uri.TryCreate(.., Absolute, out _)` rejects URLs with embedded whitespace, mixed-case scheme prefixes, or oddball userinfo segments that a raw `StartsWith` would have accepted. A future bug or hostile redirect serving e.g. `"  https://github.com/itsnateai/MWBToggle/..."` (leading whitespace) can't reach the GET.
- **Path-scoped repo check.** Repo scope is now checked against `Uri.AbsolutePath` instead of a raw URL substring, so the test is robust against URL representations the prefix check never anticipated.
- **Tighter repo scope.** github.com / api.github.com now scope to `/{GitHubRepo}/` and `/repos/{GitHubRepo}/` specifically (i.e. `/itsnateai/MousewithoutBordersToggle/`) rather than just `/itsnateai/`. A compromised redirect to another itsnateai-owned repo's release asset no longer satisfies the allowlist.

CDN coverage unchanged: both `objects.githubusercontent.com` (legacy edge) and `release-assets.githubusercontent.com` (new edge) remain accepted with host-equality — GitHub continues to route release-asset downloads through both in the wild.

Update flow (download → SHA256 verify → swap-in) and every other surface untouched. Bench-tested via `dotnet build -c Release` (0 warnings, 0 errors). Tests untouched.

## [2.5.18] — 2026-05-17

### Added — user-selectable Dark / Light / System theme

A new **Theme** dropdown in the About window (`System` / `Dark` / `Light`) themes the right-click context menu, all dialogs (About, Update, hotkey picker, post-update toast), and the OSD pill in two palettes selected at startup:

- **Dark** — Catppuccin Mocha, unchanged from the implicit dark-only chrome that shipped through v2.5.17.
- **Light** — pure white BG, near-black text (`#1E1E1E`), brand-blue accent (`#2255AA`), cornsilk focus tint (`#FFF8DC`). Replaces an interim Catppuccin Latte port that first-user feedback rejected as "hurts eyes" at dialog scale.

Picking a different theme writes `[Settings].ThemeMode` to the INI, then spawns a replacement process with `--after-theme-restart` and exits. The new instance retries the single-instance mutex for 1500 ms (same handoff Program.cs already uses for `--after-update`), then surfaces a `Theme applied · X` OSD ~800 ms after the message loop comes up.

**Restart-to-apply is load-bearing**, not a UX cop-out: the static GDI brush/pen caches in `ThemedMenuRenderer` (the right-click menu's `ToolStripProfessionalRenderer`) and `OsdForm` capture `Theme.*` at first class load. Theme.cs's `Initialize` runs at the top of `MWBToggleApp`'s constructor body — **before** `new OsdForm()` and `new ThemedMenuRenderer()` (both demoted from field-init to body-assignment for this reason). A live swap would leave a permanently-mixed palette.

**About window layout shift to make room for the dropdown:** `Open log folder` moved from centred to right-aligned, with the new `Theme: [System|Dark|Light]` dropdown on the left of the same row. Pure layout shuffle — no semantic change.

**WinForms specifics worth knowing** (caught by the two-round, twelve-agent verifier pair-set):

- `_currentThemeMode` is a live field updated by both the dropdown's `SelectionChangeCommitted` lambda and `SetThemeMode`. A previous draft closed over the constructor parameter, which silently dropped re-picks after a failed auto-restart (`Process.Start` returned null and the form's cached state mismatched the persisted value).
- `AboutForm` is `Hide()`-on-close (cached for the process lifetime), so every `new Font(...)` in the constructor is funneled through a `TrackFont` helper and released in `Dispose(bool)`. Without this, control-owned fonts leak GDI handles indefinitely (WinForms doesn't auto-dispose `Control.Font`).
- The `--after-theme-restart` deferred-OSD timer guards with `if (_disposed) return;` before touching the OSD, so an Exit click within the 800 ms window doesn't fire into a disposed form.
- The pathological "both `--after-update` and `--after-theme-restart` present" case is gated to favour the theme OSD: `if (afterUpdate && !afterThemeRestart) ShowUpdateToast();`. Theme is the more recent intent.

Adopts the `winforms-user-selectable-theme.md` workspace template (origin: CapsNumTray v2.4.6, 2026-05-16) — MWBToggle is the second app to take it. The "v2.1.x classic" Light palette variant introduced here has been folded back into the template for future siblings that already had a pre-existing v2.x white-BG light theme.

## [2.5.17] — 2026-05-14

### Fixed — display scaling on 125%+ monitors

About, Update, hotkey-picker, post-update-toast, and OSD dialogs now render correctly at 125%, 150%, and 175% Windows display scale. Previously, no form in the project declared DPI awareness at any layer — every dialog inherited the WinForms default `AutoScaleMode.Font` with no `AutoScaleDimensions` pin, so on a 125%/150% laptop dialogs silently double-scaled or top-pinned their text on first show: button bottom borders disappeared, the OSD pill's text shifted toward its top edge as font height grew, and the hotkey-picker dialog clipped both labels and buttons.

The fix aligns five layers:

- **`app.manifest`** (new) declares `PerMonitorV2` DPI awareness + Win10/11 supportedOS — read by the OS loader before any managed code runs.
- **`MWBToggle.csproj`** gains `<ApplicationManifest>app.manifest</ApplicationManifest>`, `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>`, and `<ApplicationDefaultFont>Segoe UI, 9pt</ApplicationDefaultFont>` so the source-generated `ApplicationConfiguration.Initialize()` emits `SetHighDpiMode(PerMonitorV2)` instead of the default `SystemAware`.
- **Every Form subclass** (`AboutForm`, `UpdateDialog`, `OsdForm`) sets `AutoScaleDimensions = new SizeF(96F, 96F)` *before* `AutoScaleMode = AutoScaleMode.Dpi`. The order matters: WinForms snapshots `AutoScaleDimensions` at the moment `AutoScaleMode` is set, so flipping the order leaves the baseline at whatever the first-realized monitor reported.
- **Anonymous inline Forms** also got the pin pair: the hotkey-picker dialog in `MWBToggleApp.PromptForHotkey` and the post-update toast in `UpdateDialog.ShowUpdateToast`. (SyncthingPause v3.0.1 caught the same anonymous-toast pattern.)
- **OSD pill height + text Y position are now DPI-aware.** The pill was hardcoded `h = 28` and `OnPaint` drew text at `y = 5` — fine at 100% scale where 9pt Segoe UI renders ~15px, but at 175% scale the rendered text is ~26px and the hardcoded 28px pill clipped descenders while the y=5 anchor left both glyphs top-pinned. Height now derives from the measured label as `Math.Max(28, _labelSize.Height + 10)`, and OnPaint vertically centres the dot + text via the cached label size.

Two post-Show button reassignments in `UpdateDialog` (winget-managed and "you're on the latest version" branches) were using literal `Size(64, 26)` and `Point(_, 112)` — these bypass the AutoScale walk and stay at design-pixel dimensions even when the rest of the dialog has scaled larger. Both call sites now wrap the literals in `LogicalToDeviceUnits()` so the OK button stays proportional at any scale.

Honest framing: v2.5.16 was the prior LTR — fully audited, but for content correctness and error handling, not visual rendering on non-100% displays. If you've been running MWBToggle on a Windows 11 laptop at 125% or higher scale (the default for most 2024+ laptops) and any dialog or OSD looked clipped or top-aligned, this release is for you.

## [2.5.16] — 2026-05-07

### Audit follow-up
v2.5.15 shipped post-audit fixes; the verifier-pair caught residual gaps an hour later. v2.5.16 closes them.

- **`PauseSharing` now shows OSD on locked-file IOException**, matching the v2.5.15 fix in the sibling per-field toggles. The previous catch logged a warn line but returned silently — clicking Pause-5min into a locked `settings.json` looked like a broken menu item. Same OSD string as `DoToggle` so the user gets consistent feedback regardless of entry point.
- **`UpdateDialog.ParseHashFor` now validates that the parsed value is a 64-character hex SHA-256.** Previously, a malformed `SHA256SUMS` body (`xyz  MWBToggle.exe`) would have returned the literal `xyz` to the comparison step. The downstream equality check would have failed and produced a generic "hash failed" UX, but the parser is the trust boundary — it shouldn't pass non-hash values to the comparator. 6 new tests cover non-hex chars, too-short, too-long, BSD-tag-empty-after-equals, null filename, empty filename. Test count: 44 → 50.
- **Bare `catch { }` blocks narrowed.** Four sites swallowed all exception types, contradicting the v2.5.15 anti-silent-failure theme: FSW Changed `BeginInvoke` (now narrowed to expected `InvalidOperationException` / `ObjectDisposedException` shutdown races, with a fall-through warn for anything else); `SyncTray` read (typed catch with warn fallback); `UpdateDialog` rollback `File.Move` (logs Error on torn state — `.old` may be stranded); `TryDelete` (warn for ACL/lock failures so support has telemetry on stuck `.new`/`.old` artifacts).

### Build
- **XML comment in `MWBToggle.csproj` documents the release.yml version-rewrite contract** so future audits don't re-flag the local `<Version>2.5.13>` as a parity bust. Per `reference_audit_dimension_splitting.md`, the same false-positive HIGH was raised three times across the v2.5.15 audit cycle — the comment makes the contract auditable from the file itself.

## [2.5.15] — 2026-05-07

### Toggle reliability
- **Independent clipboard / file-transfer hotkeys now surface errors instead of silently no-op'ing.** If the secondary hotkey fired while `settings.json` was briefly locked (PowerToys writing it, AV scanning, OneDrive sync), the previous behavior was a silent return — no log entry, no OSD, no beep — leaving you to pound the hotkey wondering if it broke. Now both per-field toggles match the combined-toggle path: a locked file shows a *"Could not read settings.json — file locked. Try again."* OSD and writes a warn line to the log.
- **Every successful toggle now writes a log breadcrumb** — including the per-field clipboard-only and file-transfer-only toggles, which previously skipped it. Support triage stays one `tail` away regardless of which hotkey was pressed.
- **Pause now tells you when it can't take effect.** Clicking *Pause 5 min* (or 30 min, or *Until resumed*) when `settings.json` is missing or oversized now shows an OSD explaining why, instead of silently doing nothing — the menu click would otherwise look broken.

### Tray icon correctness
- **Tray icon no longer flashes wrong-state when settings.json is mid-write.** `SyncTray` paints the icon from a regex match against `ShareClipboard` and `TransferFile` in `settings.json`. If the read landed during PowerToys' own truncate-and-rewrite window, both keys could go missing for a tick — the previous code defaulted to `false/false` and flipped the icon to red regardless of true state. Now the painter requires both keys to parse before updating; on a partial match it logs and waits for the watcher to re-fire on the settled write.

### Self-update integrity
- **The SHA256SUMS parser is now factored out and unit-tested.** The hash parser is the actual trust-decision input for self-updates (the binary is not Authenticode-signed, so SHA256SUMS is the integrity control). Tests now cover GNU-coreutils format, BSD-tag format, CRLF line endings, `*filename` binary-mode prefix, multi-entry files, prefix/suffix filename-collision, and empty/null bodies. Behavior unchanged — this closes a test-coverage gap, not a runtime bug.
- **HTTPS scheme is now independently enforced** at the start of every update HTTP request, in addition to the existing per-hop allowlist check. Belt-and-suspenders against a future allowlist edit accidentally seeding an `http://` prefix.

### Build
- **`<EnableCompressionInSingleFile>false</EnableCompressionInSingleFile>` is now explicit** in `MWBToggle.csproj`. The .NET 8 default is already `false`; this just pins the documented choice so a future "shrink the build" PR can't silently flip compression on (compressed single-file extractors trigger AV heuristics).

### Internal
- Stale XML doc-comment on `WriteSettingsAtomic` rewritten to reflect the actual in-place truncate-and-write design (the previous comment described the broken `.tmp + File.Replace` dance the v2.5.8 fix removed). Doc-only — no behavior change.

## [2.5.14] — 2026-04-25

### Security
- **Self-update download is now capped at 200 MB.** A compromised CDN edge or hostile redirect target inside the allowlist could previously stream multi-GB of garbage to disk inside the 30-second timeout window — filling your free space well before the SHA256 verification step would have caught the mismatch. The cap fires both on the advertised `Content-Length` and inline as bytes are written, so chunked-transfer responses (which omit `Content-Length` entirely) are also caught. Real releases are ~150 MB; the 200 MB cap leaves comfortable headroom.
- **Update integrity-check responses are now capped at 1 MB in memory.** Same threat class for RAM rather than disk: the SHA256SUMS body and releases JSON load entirely into memory via the shared `HttpClient`. The previous default ceiling was ~2 GB; the 1 MB cap is plenty for these small text bodies and prevents a hostile server from blowing up the tray with a giant text response.

## [2.5.13] — 2026-04-23

### Self-update fix
- **The in-app updater now works again.** GitHub recently started serving release-asset downloads from a new CDN host (`release-assets.githubusercontent.com`) alongside the legacy one (`objects.githubusercontent.com`). MWBToggle's update check follows redirects manually and validates each hop against an explicit allowlist — and the new host wasn't on it, so clicking *Upgrade Now* failed with `URL not in allowlist`. Both hosts are now allowlisted. **Affected versions:** v2.5.0–v2.5.12 — those builds shipped with the old allowlist, so they can't self-update to this fix. To get past it, run `winget upgrade itsnateai.MWBToggle` or download `MWBToggle.exe` from the GitHub release page once and replace your copy. After v2.5.13 the self-updater works again as normal.

## [2.5.12] — 2026-04-23

### Self-update integrity
- **Updates now abort if the release is missing its SHA256SUMS file.** Previously, when a release didn't publish a SHA256SUMS asset, the updater logged a warning and applied the download anyway — a pragmatic fallback meant for releases older than v2.5.0 that predate the workflow publishing checksums. That fallback is now version-gated: a release at v2.5.0 or newer without SHA256SUMS is treated as a supply-chain error and the update is aborted with a clear prompt to use `winget upgrade` or download manually. Pre-v2.5.0 releases stay grandfathered so very old installs can still reach a hash-emitting version. No visible change for normal updates from GitHub Releases — this only tightens a path that was never meant to be hit post-v2.5.0. Because MWBToggle isn't Authenticode-signed, SHA256SUMS is the primary integrity control for self-updates.

## [2.5.11] — 2026-04-23

### Menu toggles now persist across restarts
- **"Single-click toggles sharing" and "Middle-click opens MWB Settings" now survive app restart.** Previously, flipping either checkbox from the PowerToys submenu only applied to the current session — on next launch the setting reverted to the default (or whatever was in `MWBToggle.ini`). Now each click persists the new value to the INI immediately, matching the behavior of every other setting in the menu (hotkeys, Run at Startup, etc.). If you'd changed either of these via the menu and been confused why it kept coming back — this was why.

## [2.5.10] — 2026-04-18

### Explorer-restart recovery
- **Tray icon stays visible even if Explorer crashes and restarts while MWBToggle is running.** Previously the `TaskbarCreated` handler re-added the icon but didn't re-run the Win11 auto-promote logic — so if your per-icon registry entry had been cleared in the meantime (rare, but possible via Settings UI), the icon would silently fall back to overflow. Now the promoter re-runs on every Explorer restart, idempotently, and the icon stays pinned.

## [2.5.9] — 2026-04-18

### Tray icon on Windows 11
- **Tray icon now auto-shows in the taskbar on first run.** Previously, Windows 11 hid every new tray icon in the overflow flyout until you went to Settings → Personalization → Taskbar → *Other system tray icons* and flipped the toggle on. For a tray-only app like MWBToggle that's a lousy first-run experience. First launch on Win11 22H2+ now sets the visibility flag for our icon automatically. If you've already toggled the icon off yourself, that choice is respected — we never flip a deliberate OFF back to ON.
- **Tray hover text now shows immediately at startup** (reads `MWB Toggle` before the state-driven text kicks in a second later). Minor on its own, but also what lets Windows populate our registry entry cleanly so the Settings UI lists us correctly.

## [2.5.8] — 2026-04-17

### The headline fix
- **Toggling now actually takes effect in Mouse Without Borders.** Previous versions wrote the new values to `settings.json` using an atomic tmp-file + rename, which is clean on paper but made PowerToys' own file watcher skip the change — so the tray icon flipped but MWB kept sharing the clipboard and files in memory as if nothing had happened. This version writes the file in place the same way the original AHK tool did, which PT's watcher sees and MWB reloads from immediately. The tray toggle now actually toggles sharing.

### Tray tooltip
- **Hover text shows each channel separately.** Previously read `Clipboard/Files: ON` as one combined state, which was misleading when the two channels were in different states. Now reads e.g. `MWBToggle v2.5.8 — Clipboard ON · Files OFF`.

### About dialog
- **Hotkey rows redesigned.** Each hotkey now stacks a bold muted title (`Clipboard + File Transfer`, `File Transfer`) above the key combo in regular weight — much more scannable than the previous single-line `Label: combo` layout.
- **Bottom padding restored.** v2.5.7's redesign put the button row too close to the window chrome; buttons are now nudged up for a cleaner margin.
- **Dropped the `© 2026 itsnateai · MIT License` line** from the dialog. Copyright is already embedded in the exe metadata (Windows Properties → Details), and the GitHub button opens the repo with its LICENSE for anyone who wants it.

### Update dialog
- **"You're on the latest version!" popup has a smaller OK button.** The Cancel-sized button on a simple acknowledgment popup looked out of proportion. Shrunk and re-centered.

### Diagnostics
- **Every successful toggle is now logged** to `%LOCALAPPDATA%\MWBToggle\mwbtoggle.log` as an INFO line with the new state and the settings.json path written. Makes support triage one `tail` away instead of requiring file-system forensics.

## [2.5.7] — 2026-04-17

### About dialog
- **Copyright line** now shown under the "Open log folder" link: `© 2026 itsnateai · MIT License`.

### Documentation
- **README adds an FAQ section** covering uninstall, disabling run-at-startup without uninstalling, what the `.ok` sentinel is for, and why a stale tray icon after Exit means Explorer hasn't refreshed.
- **`SingleClickToggles` INI key is documented** in the customization table (feature has been live since v2.4.0 but wasn't in the README).

### Housekeeping
- **Release workflow has a per-ref `concurrency:` guard.** A re-push of the same tag now queues behind the first run instead of racing two GitHub Release creations. Different tags still publish in parallel.
- **No user-visible behavior change** beyond the About line — the remaining changes are documentation and CI.

## [2.5.6] — 2026-04-17

### Tray
- **Tray tooltip shows pause state.** Hovering the tray icon during a pause now reads `MWBToggle v2.5.6 — Paused (resumes 14:32)` for timed pauses, or `Paused` for an open-ended pause — instead of the old ON/OFF text which made it look as though sharing had simply been turned off.
- **The Exit item has a visible separator** above it, so it no longer crowds the PowerToys submenu.

### Reliability
- **Fewer handle leaks on Exit.** Exiting from the tray menu now disposes the context menu, About dialog, and both state icons — they previously leaked until process teardown.
- **FileSystemWatcher error-recovery no longer leaks a timer per cycle.** When the watcher has to be re-initialized (e.g. network drive reconnect, PowerToys reinstall), the old debounce timer is disposed before the new one replaces it.
- **Logging is lighter on the disk.** The log is kept open with a single handle instead of opening and closing the file on every line, and the truncation check runs periodically instead of on every write. Steady-state logging cost drops significantly.
- **Update dialog: cancelling after close is quiet.** Rapid double-clicks on Cancel could throw `ObjectDisposedException` into the unhandled-exception handler; this path is now silent as intended.
- **Update dialog: the integrity-check URL is held to the same tight origin as the download URL** (previously the general allowlist). A stray redirect target from the GitHub API can no longer reach the hash-verify step.

### UI polish
- **OSD stays on-screen even on narrow displays.** The bubble's width is capped at half the working area, and its left edge is clamped inside the working area — pathological long messages no longer extend past the screen edge.
- **The "update complete" toast drops the decorative check-mark** to match the rest of the app's no-emoji tone.

### Housekeeping
- **`mwbtoggle.ico` is now a proper multi-resolution app icon** with 16/32/48/128/256 frames, distinct from the green-dot tray icon. Win11 Explorer's large-thumbnail view is no longer a blurry upscaled 48×48.
- **GitHub Actions (`actions/checkout`, `actions/setup-dotnet`) are pinned to commit SHAs**, matching the `softprops/action-gh-release` pin already in place. Supply-chain tightening, no behavior change.
- **Dead `Logger.Error` method removed** (zero callers). Warnings and errors both route through `Logger.Warn` as they have since v2.4.x.

## [2.5.5] — 2026-04-17

### Pause
- **Resume now restores what was on before you paused.** If you were running with Clipboard on and File Transfer off, resuming leaves you in that exact state — not both-on as a surprise. Applies to the 5-minute, 30-minute, and "Until resumed" modes, and survives app exit and reboot.
- **The PowerToys submenu's Clipboard Sharing and File Transfer toggles cleanly cancel an active pause.** Previously, toggling either one mid-pause left the pause timer running in the background with stale menu state. Now the pause ends the moment you take manual control — and the on-screen confirmation says so explicitly (e.g. `Clipboard · ON · pause cancelled`), so a misclick doesn't silently discard your pre-pause config.
- **"Until resumed" pauses survive restart.** An unlimited pause no longer silently forgets itself when you exit the app.
- **The primary hotkey asks the right question during a pause.** If you hit the toggle hotkey or tray-click while paused (with "Prompt before toggle" enabled), the confirmation now says "Resume sharing now?" and restores your pre-pause state — instead of the old generic prompt that turned both back on.
- **External changes during a pause are honored.** If you open PowerToys and change a sharing toggle yourself while MWBToggle is paused, the pause silently steps aside and keeps your change instead of overwriting it on auto-resume. You'll see `Pause ended · kept your change`.

### Reliability
- **Pause survives a crash or task-kill between writes.** The sidecar that remembers your pre-pause state is now written before the settings file, and written atomically, so a power-cut mid-pause never leaves you stuck with sharing off and no way to auto-resume.
- **Failed pause attempts no longer leave the UI claiming to be paused.** If Windows has the settings file locked when you hit Pause, the menu state rolls back and an OSD tells you to try again — no more ghost pause timers.
- **Resume shows an error when the settings file is locked** instead of failing silently.
- **Corrupt or truncated pause sidecars are now logged** before being discarded, making the (rare) recovery path easier to diagnose.

### Migration
- Upgrading mid-pause from v2.5.4 is safe. An in-flight pause from the previous version is detected on startup and continues to tick down; because it predates this release's snapshot, resume falls back to turning both back on — matching v2.5.4's behavior exactly. Any pause started after upgrading uses the new snapshot-and-restore behavior.

## [2.5.4] — 2026-04-17

### Tray menu polish
- **Hotkeys submenu is narrower.** Each binding now stacks as a clickable title with the key combo on a greyed line beneath it, instead of one wide `Title: combo` line. The submenu's width follows the longest label, not the longest combo.
- **"Clipboard + File Transfer"** is the full label everywhere it appears (tray menu and About dialog), replacing the tighter `Clipboard + Transfer`.

### Hotkey picker
- **Preview and Current no longer duplicate each other on open.** Preview starts as `—` until you press a combo; the currently-bound hotkey appears on its own greyed line below.
- **Enter now commits Set, not Unbind.** Focus jumps to the Set button the moment a valid combo is captured, so hitting Enter binds it instead of clearing.
- **Unbind / Set / Cancel are evenly spread** across the dialog instead of crammed to the left.
- **The primary toggle hotkey can be unbound.** If you clear it, the app is still usable via the tray icon and menu — and the empty hotkey survives restart instead of silently falling back to the default.

### About dialog
- **Both hotkeys are now listed.** Clipboard + File Transfer and File Transfer each show on their own line.
- **Values refresh when you reopen About.** Previously the labels were cached from first open and showed stale hotkeys after a rebind.

### OSD polish
- **Shorter, more glanceable messages.** `Paused · 5 min`, `Resumed`, `Clipboard · ON`, `Hotkey · Win + Ctrl + Shift + F`. The `MWBToggle: ` prefix is gone from every message — the bubble sits next to your tray icon, you already know which app did it.
- **Softer pill.** Regular-weight font, 84% opacity, muted greens and reds, slightly shorter height. Reads as ambient confirmation, not a system alert.

## [2.5.3] — 2026-04-17

### Pause
- **A timed pause now survives app exit and reboot.** If you paused sharing for 30 minutes and then exited MWBToggle, restarted Windows, or lost power, the app no longer forgets — on next launch it either resumes immediately (if the window has already passed) or keeps counting down the remainder.

### Tray menu
- **Clipboard Sharing has its own toggle.** The tray menu now lets you flip clipboard sharing independently of file transfer, instead of both moving together.
- **A second hotkey can be bound for File Transfer alone.** Leaves the primary hotkey free to toggle Clipboard + File together, so you can disable just the file side without losing copy/paste across screens.
- **Clicking a pause option that's already active now resumes instead of restarting the timer.** Previously clicking "30 minutes" while it was already checked just re-armed another 30 minutes, with no way to cancel an "Until resumed" pause except the manual toggle.
- **Picker no longer triggers other apps' hotkeys.** While capturing a new hotkey, the key combo is suppressed from the rest of Windows — pressing a shortcut to rebind it won't also fire whatever else is listening for it.

### Polish
- **OSD bubble matches MicMute and SyncTray exactly.**
- **"Clipboard + File Transfer"** reads more clearly than the old `Clipboard/Transfer` label in the Hotkeys submenu.
- **Fresh installs now default to `Win+Ctrl+Shift+F`** (was `Ctrl+Alt+C`). Existing `MWBToggle.ini` files keep whatever hotkey they already had.

## [2.5.2] — 2026-04-17 — new LTR

### Security
- **Update downloads can no longer be hijacked by a redirect.** The update check now validates every hop of the download chain against an explicit allowlist — a compromised or crafted redirect from GitHub can't silently hand off to an attacker-controlled server.

### Accessibility & keyboard
- **Enter and Esc now work in every dialog.** About / Update / Set-Hotkey all respond to Enter for the primary action and Esc to close — previously you had to click with a mouse.
- **Screen-reader descriptions** added to all dialog buttons, so Narrator announces what each button does instead of just the label.

### Reliability
- **"Run at Startup" heals itself after a winget upgrade.** When winget moves the executable into a new versioned folder, the Startup-folder shortcut is refreshed on the next app launch — even a duplicate launch that exits immediately still updates the shortcut.
- **Corrupted or oversized `MWBToggle.ini` no longer crashes startup.** If the INI is larger than 64 KB (malformed, not what MWBToggle writes), the app falls back to defaults instead of out-of-memory.

### Polish
- **App file properties** now show Product, Company, Copyright, and File Version in Explorer's Properties → Details tab. Helps Windows SmartScreen reputation and makes the exe look like a real signed-ish app.
- **README feature list** updated — the "floating tooltip at cursor" line was stale after v2.5.1's OSD rewrite.

## [2.5.1] — 2026-04-16

### OSD polish
- **Tooltip no longer shows up off the bottom of the screen** when you click the tray icon. It's now pinned just above the system tray, same as MicMute and SyncTray.
- **Discreet dark bubble** with a colored state dot — green when sharing turns ON, red when it turns OFF or pauses. Easier to read the result from the corner of your eye without parsing the text.

## [2.5.0] — 2026-04-16

### Reliability
- **Holding the hotkey is safe.** The toggle fires once per press, even if you lean on the key — no more rapid-fire flipping.
- **Your MWB config can't get corrupted mid-toggle.** A crash, power loss, or antivirus lock in the middle of a toggle can no longer leave the settings file half-written, and the backup reliably holds the previous good state.
- **Catches a silent MWB schema change.** If a future PowerToys update changes how it stores file-transfer state, MWBToggle now tells you the toggle didn't land instead of pretending it did.
- **Double-tapping the hotkey during a toggle is harmless.** The second press is ignored until the first one finishes.

### Pause
- **Pause survives sleep.** If you pause sharing for 30 minutes and your laptop goes to sleep for two hours, sharing resumes the moment you wake up — not 30 minutes after.
- **Manually toggling no longer fights an active pause.** Hitting the hotkey or menu item during a pause cancels the auto-resume so it can't flip sharing off unexpectedly later. If the toggle is cancelled from the confirm dialog, the pause is preserved.

### Tray & watcher
- **Works even if PowerToys isn't installed yet.** Install MWBToggle first, set up PowerToys later — the tray icon catches up the moment MWB's settings file appears, no restart required.

### Hotkey picker
- **Win-key combos can be captured.** Hotkeys like `Win+C` or `Win+Alt+X` now work in the picker dialog, not just in the INI file.
- **Clear feedback on unsupported keys.** Punctuation and unusual keys no longer quietly rebind to Ctrl+Alt+C — the dialog tells you to use a letter, digit, or F-key.

### Self-update
- **Every download is now integrity-checked.** Updates verify a published SHA256 checksum before swapping the exe; if the check fails or can't run, the update aborts cleanly and tells you to try again (or use `winget upgrade`).
- **Safer rollback on a bad update.** If a fresh version crashes on first launch, the previous version is still sitting on disk next to it as `MWBToggle.exe.old` — rename it back to recover manually.

### Troubleshooting
- **There's finally a log.** If something doesn't work, open the About dialog and click *Open log folder* — a small rolling log at `%LOCALAPPDATA%\MWBToggle\` captures what went wrong. Previously silent failures (pause reads, settings writes, startup shortcut, update paths) now leave a trail.

### Multi-user / shared PCs
- **Each Windows session runs its own instance cleanly.** Another user on the same PC can't block your tray icon from starting.

## [2.4.3] — 2026-04-15

### Fixed
- **Updates can be integrity-checked.** MWBToggle now validates a published checksum on downloaded updates before swapping the exe. (Checksums weren't actually published until 2.5.0; this release shipped the client-side plumbing for it.)

## [2.4.2] — 2026-04-15

### Fixed
- **Post-update relaunch is more reliable.** The fresh instance after an upgrade no longer sometimes exits immediately because the old one hasn't finished shutting down yet.

## [2.4.1] — 2026-04-13

### Fixed
- **WinGet installs remember their config.** When installed via winget, the settings file now lives in `%APPDATA%\MWBToggle\` so it survives upgrades and reinstalls. Portable installs still keep it next to the exe.
- **Small distribution hardening** — extra checks on where updates are downloaded from and where they're applied.

## [2.4.0] — 2026-04-13

### New Features
- **One-click self-update built in.** Open *About* → *Update* and MWBToggle checks GitHub, shows you what's new, downloads it with a progress bar, and relaunches into the new version. No more manual download-and-replace.
- **Post-update confirmation toast** — brief floating message near the tray after a successful upgrade so you know it worked.

### Changed
- **Legacy AutoHotkey script removed from the repo.** Only referenced during the 2.x rewrite; no longer needed.
- **Single version source of truth** — the version displayed in the About dialog, the tray tooltip, and `winget list` all match automatically.

## [2.3.0] — 2026-03-18

### New Features
- **Hotkey picker** — click the hotkey label in the menu to capture a new key combo on the fly
- **Single-click toggle option** — disable left-click toggling if you only want hotkey control
- **"Until resumed" pause** — pause sharing indefinitely (no auto-resume timer)
- **Restructured menu** — version title bar, About moved into PowerToys submenu, Run at Startup moved into PowerToys submenu

### Changed
- Pause options simplified to 5 minutes, 30 minutes, and Until resumed (removed 15 min)
- Repo restructured for public release — C# source at root, AHK archived in `legacy/`

## [2.2.0] — 2026-03-18

### New Features
- **Independent File Transfer toggle** — new "File Transfer" checkmark in PowerToys submenu controls TransferFile without touching ShareClipboard
- **Guard rail** — prevents enabling file transfer when clipboard sharing is OFF (ShareClipboard must be ON)
- **Real-time sync** — FileSystemWatcher updates the File Transfer checkmark when settings change externally

## [2.1.0] — 2026-03-18

### New Features
- **Middle-click opens MWB Settings** — middle-click the tray icon to jump straight to PowerToys Mouse Without Borders settings (uses `--open-settings=MouseWithoutBorders` deep link)
- **PowerToys submenu** — "Open PowerToys" and "MWB Settings" grouped under a PowerToys submenu with a toggleable "Middle-click opens MWB Settings" option
- **INI config** — new `MiddleClickMwbSettings=true` setting in `[Settings]` section

## [2.0.0] — 2026-03-18

### New Features
- **C# port** — complete rewrite from AutoHotkey v2 to C# (.NET 8 Windows Forms) with full feature parity.
- **Instant state updates** — the tray now reflects changes the moment you flip ShareClipboard in PowerToys, instead of on a 5-second delay. Zero CPU when idle.
- **Embedded icons** — tray icons are built into the .exe, no external `.ico` files needed (custom icons on disk still override).

### Performance
- **Zero idle overhead** — the tray sits quietly in the background and only does work when something actually changes.
- **No mouse interference** — scroll wheels and clicks in other apps are no longer affected while MWBToggle is running.

### Bug Fixes
- **No memory creep over long sessions.**
- **Clean build and clean background updates** — the tray no longer gets into a weird state when PowerToys writes its settings file while the menu is open.
- **No more pop-up error dialogs** — errors now appear as a brief floating tooltip instead of a modal you have to dismiss.

### Code Quality
- **Icon fallback chain** — your custom icons on disk > built-in icons > a system fallback, so the tray is never blank.
- **Tray icon recovers after Explorer restarts.**
- **No resource leak during startup shortcut handling.**
- **Only one copy runs at a time** — launching MWBToggle twice cleanly replaces the old instance instead of leaving two tray icons fighting.

## [1.5.0] — 2026-03-14

### New Features
- **About dialog with GitHub button** — replaced plain MsgBox with a proper GUI window showing version, description, hotkey, and a GitHub button that opens the repo
- **Pause timer checkmark** — the active pause duration (5/15/30 min) now shows a checkmark in the Pause Sharing submenu; clears when the timer expires and sharing resumes

### Settings/GUI
- **Screenshots** — added tray icon and menu screenshots to README

## [1.4.2] — 2026-03-13

### Fixed
- **FileRead error handling** — `DoToggle()` and `SyncTray()` now catch exceptions when `settings.json` is locked by MWB, preventing unhandled crashes
- **Hotkey validation** — invalid hotkey string from `MWBToggle.ini` no longer crashes on startup; shows warning and falls back to `Ctrl+Alt+C`
- **Explorer restart recovery** — tray icon re-registers on `TaskbarCreated` message so the icon reappears after Explorer crashes/restarts

### Changed
- **README** — removed screenshot placeholder text, added full INI config documentation
- **.gitignore** — added `MWBToggle.ini` (user config should not be committed)

## [1.4.1] — 2026-03-12

### Fixed
- **OFF state icon** — tray icon for the OFF state now uses `mwb.ico` instead of the previously hardcoded `off.ico` filename, matching the documented file layout.

## [1.4.0] — 2026-03-10

### Changed
- **Multi-monitor OSD notifications** — replaced all `TrayTip` calls with `ShowOSD()` helper using `ToolTip()` at cursor position. Notifications now appear on whichever monitor the user is working on, eliminating the primary-monitor-only limitation.

## [1.3.0] — 2026-03-09

### Added
- **INI config file support** — read hotkey, ConfirmToggle, and SoundFeedback from `MWBToggle.ini` (falls back to defaults if file missing)
- **Sound feedback option** — optional audible beep on toggle (high tone for ON, low tone for OFF), enabled via config

## [1.2.0] — 2026-03-09

### Added
- **Run at Startup** toggle in tray menu — creates/removes shortcut in Windows Startup folder
- **About** dialog showing version and hotkey info
- **Toggle confirmation** option (`g_confirmToggle`) — prompts before each toggle when enabled
- **Pause Sharing** submenu — temporarily disable sharing for 5, 15, or 30 minutes with auto-resume
- Troubleshooting section in README
- Compilation instructions in README

## [1.1.0] — 2026-03-06

### Added
- Version string (`g_version`) shown in tray tooltip
- Periodic tray icon sync every 5 seconds (detects external settings changes)
- JSON structure validation after regex replacement before writing
- Retry logic (3 attempts, 200ms delay) for locked settings file
- Backup (`settings.json.bak`) created before each write
- Comment explaining the `Sleep(300)` delay purpose

### Fixed
- Indentation in `OpenPowerToys()` function

## [1.0.0] — 2026-03-06

### Initial release
- Toggle ShareClipboard and TransferFile via hotkey (Ctrl+Alt+C)
- Tray icon reflects current state (green ON / red OFF)
- Left-click tray icon to toggle, right-click for menu
- Custom icon support (on.ico / off.ico)
- MWB process detection — warns if not running
- Machine-wide PowerToys install fallback
