# Charli Spotify Boost 1.2.0 — Spicetify Edition (Preview)

Unofficial independent extension. No audio, authentication, advertising, DRM or account changes. No external network requests in the extension, no persistent service. MIT licensed original source. The extension starts in Original mode until explicitly configured.

## Compatibility
Latest checked Spicetify v2.46.7 supports Windows Spotify 1.2.14–1.3.9 according to its release notes. This PC runs 1.3.10.2586. The JavaScript file is staged only; do not force apply, downgrade Spotify, or block its updates. Review Spotify's terms (https://www.spotify.com/de/legal/user-guidelines/) and current compatibility before use. Install.ps1 deliberately refuses registration outside the reviewed range. It does not apply client modifications. Windows currently blocks unsigned scripts by policy; no policy was changed. On a verified supported combination use the documented Spicetify installation process, or a legitimately permitted PowerShell session for the provided scripts.

## Profiles
- Original: no own CSS modifications.
- Smart Balanced: pause scoped decorative cover animations only while document.hidden.
- Gaming: pause cover animations and shorten scoped cover transitions even while visible.
- Ultra Eco: background-only cover animation pause plus skeleton-placeholder effects.
- Settings: enable, background, decorative effects, reset.
- UI diagnosis: three-second on-demand renderer callback intervals, not system CPU/GPU/RAM.
- Effects are reversible and cleaned up on errors/disposal. No proven additional resource savings until real client A/B tests.

## Optional Windows helpers
CharliSpotifyBoost.exe: native one-shot minimize, restore, ten-second benchmark.
CharliGameWatch.exe: optional tray program, run only when desired; polls for RocketLeague and VALORANT-Win64-Shipping every five seconds, minimizes Spotify on a new game session, restores own window change after two negative polls or exit. Does not force minimize again when user restores manually during a session. Exit via tray menu. No autostart installed. No game hooks, drivers or anti-cheat interaction. --check tests process detection once.
CharliBoostUpdate.exe: checks the fixed GitHub repository for a stable newer release. --download explicitly downloads a versioned ZIP only if metadata, size and GitHub-provided SHA256 digest match. Never extracts or executes an update. No release currently exists; automatic installation is intentionally disabled. Check-Update.ps1 is an alternative for permitted PowerShell sessions. Neither helper is needed for the extension.

## Marketplace
manifest.json, preview.png (concept artwork, not a real screenshot), README.md and main JS are prepared per official wiki. Create public repository Charli-Spotify-Boost in the intended account, push reviewed source, add topic spicetify-extensions after successful compatibility and runtime verification. Marketplace indexing is external. Do not publish as a stable working release until tests pass. The packaged release is a local preview. GitHub remote did not exist at last check.

## Removal
Select Original before removing if the extension was applied. Uninstall.ps1/Restore.ps1 only unregister own extension and remove matching staged JS; they do not apply or reset all Spicetify customizations. Exit GameWatch from the tray; restore window via native helper original. No music, cache or account data is deleted. See official Spicetify docs for per-extension removal on a verified supported version.

## Tests
Node syntax and mock runtime suite passed. All native helpers compiled. Game detection --check returned 2 (no matching game running). Update checker safely returned 2 (no accessible release). Script syntax passed; execution blocked by existing Windows policy. Real Spotify UI and audio, end-to-end game start/stop, long-term stability, system-level A/B, GPU and Charli Vision media functions are not verified. No claimed net performance improvement from this extension. Previous native minimization A/B was 4.416% vs 0.016% CPU, not a measurement of this extension.
