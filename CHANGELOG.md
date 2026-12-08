# Changelog

All notable changes to RockBlack are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow the
upstream client each platform is built from (see [RELEASING.md](RELEASING.md)).

## [7.25.9] - 2026-12-08

Full-audit pass over the desktop client (branch `improvement/full-audit`).
Android and iOS were audited too, but their finding list is reported separately:
the changes below are desktop-only and were built and tested.

### Fixed

- **System proxy could outlive the VPN core (P0).** The proxy was applied even when
  the core failed to start (missing `bin/xray/xray.exe`, rejected config, busy local
  port), and the power button could not switch it off because it toggled on the
  rendered state instead of the stored intent. The proxy is now applied only after
  the core process is confirmed running; a failed start stops the core, restores the
  proxy and returns the button to "off". Disconnecting force-clears the proxy.
- **The user's own proxy settings were destroyed and never restored.** RockBlack now
  snapshots `ProxyEnable` / `ProxyServer` / `ProxyOverride` / `AutoConfigURL` before
  the first change, restores them on disconnect/exit, and repairs leftovers at the
  next start when the previous run was killed while connected. A stale proxy that
  points at RockBlack's own port without a snapshot (older version) is cleared too.
- **The system proxy was enabled at startup before the core existed** (a second
  code path in the tray view model), and its failures were silently swallowed while
  the UI still claimed "proxy on". Startup no longer touches the proxy, failures are
  surfaced, and the tray state reflects what actually happened.
- **A crashed core left Windows without internet.** The core process is now watched:
  an unexpected exit restores/clears the proxy, marks the session as disconnected and
  shows a message instead of leaving a dead `127.0.0.1:10808` in the registry.
- **Core restarts raced with the dying process.** `StopAsync` waits for the process to
  exit (bounded) before the next core can bind the same port.
- **TUN mode was silently downgraded to proxy mode after the UAC restart.** The
  intent is now kept across elevation; cancelling the UAC prompt reverts it and says
  so.
- **A subscription refresh restarted the tunnel for nothing.** The core is reloaded
  only when the active server's connection parameters really changed (index ids are
  regenerated on every refresh, so the old check always reloaded).
- **A malformed `expire` in the subscription header hid every subscription card.**
  Out-of-range provider timestamps (milliseconds instead of seconds, `long.MaxValue`)
  no longer throw inside the refresh loop.
- **Routing rules with a `#` comment in the domain list silently disappeared** from
  the generated Xray config (index bug after `RemoveAt`); such rules are now kept and
  comment-only rules are not emitted as empty rules.
- **PAC listener** is bound to loopback only and answers only `GET /pac`.

### Security

- Failed subscription imports no longer write the whole subscription body (UUIDs,
  passwords, WireGuard keys) to `guiLogs`; download errors log the host, not the
  tokenised URL. Exception messages passed to the update log are redacted the same way.
- Profile queries are parameterised instead of interpolating the subscription id and
  the search filter into SQL.

### Changed

- The main screen is one centred composition (power rail + cards, max 1170 px) instead
  of a full-width two-pane grid with a large empty gap between the panes and to the
  right of the server list. Connected state now shows the active server name and the
  external IP under the timer (the name property existed but was never displayed).

### Added

- Regression tests for: expiry timestamp sanitising, profile fingerprint, routing
  comment handling, proxy snapshot restore decision, log redaction (281 tests total,
  was 261).

## Notes

- The desktop version is **7.25.9**; the mobile clients are **Android 2.3.18** and
  **iOS 1.0.1** (rebuilt from the audited source, no functional changes since
  2.3.17 / 1.0.0). See the pull request for the full audit report and the
  remaining findings.
