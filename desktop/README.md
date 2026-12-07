# RockBlack Desktop

RockBlack VPN client for Windows, macOS and Linux, built on
[Xray-core](https://github.com/XTLS/Xray-core) (sing-box and mihomo are bundled as well).

It is a rebranded build of **[v2rayN](https://github.com/2dust/v2rayN)** by 2dust,
imported from upstream commit
[`281f5ee`](https://github.com/2dust/v2rayN/commit/281f5ee) (v2rayN 7.25.6), and is
distributed under the same license, **GPL-3.0** (see [LICENSE](LICENSE)).
The desktop version always equals the upstream v2rayN version it is built from
(`<Version>` in [`v2rayN/Directory.Build.props`](v2rayN/Directory.Build.props)); releases are
tagged `desktop-vX.Y.Z` in [RockBlack-VPN/rockblack](https://github.com/RockBlack-VPN/rockblack/releases).

| Asset | Platform |
|:--|:--|
| `rockblack-windows-x64-setup.exe` | Windows x64 installer (per-user, no admin rights) |
| `rockblack-windows-x64-portable.zip`, `rockblack-windows-arm64-portable.zip` | Windows portable |
| `rockblack-macos-arm64.dmg`, `rockblack-macos-intel.dmg` | macOS (unsigned: right click > Open on first start) |
| `rockblack-linux-{x64,arm64}.deb`, `rockblack-linux-{x64,arm64}.rpm` | Linux packages (`/opt/rockblack`, command `rockblack`) |
| `rockblack-linux-{x64,arm64}-portable.zip` | Linux portable |
| `SHA256SUMS` | checksums |

Built by [`.github/workflows/desktop-build.yml`](../.github/workflows/desktop-build.yml)
(run it manually with `release = true` to publish `desktop-v<version>`).

## Modifications to v2rayN

- **Identity**: product name RockBlack in window titles, tray tooltip, message boxes,
  assembly metadata (Product/Company/Title) and all localized strings that showed "v2rayN"
  (AmazTool updater too).
- **Languages**: English (default), Russian and German only (`ResUI.resx`, `ResUI.ru.resx`,
  `ResUI.de.resx`; AmazTool `Resource{,.ru,.de}.resx`). The upstream az, fa, fr, hu, id,
  zh-Hans and zh-Hant translations were removed; a saved language that is no longer available
  falls back to the system language (ru/de) or English.
- **Executable**: `RockBlack.exe` (WPF, Windows) / `RockBlack` (Avalonia, Linux/macOS) via
  `AssemblyName`; C# namespaces, project names and root namespaces are unchanged (`v2rayN.*`).
  Avalonia asset URIs moved to `avares://RockBlack/`; the updater (AmazTool) restarts `RockBlack`.
- **Icons**: application, window and tray icons (`.ico`, `.png`, `.icns`, upstream file names kept)
  regenerated from `branding/icon.png` by [`scripts/generate-icons.py`](scripts/generate-icons.py);
  the four tray states keep upstream semantics with ring colors teal / red / purple / yellow.
- **Self-update** of the app checks `RockBlack-VPN/rockblack` releases, newest `desktop-v*` tag
  (the repository also hosts Android releases), and downloads
  `rockblack-{windows,linux}-{x64,arm64}-portable.zip`. macOS DMG and Linux deb/rpm installs are
  not self-updated (the update dialog points to the releases page). Core and geo-file updates
  (Xray-core, sing-box, mihomo, rule sets) still come from their upstream projects.
- **Links**: Help menu shows the RockBlack website (https://my.rockblack.tech), GitHub, issues and
  Telegram, plus "Based on v2rayN by 2dust (GPL-3.0)" linking to upstream; the upstream
  "Promotion" button opens the RockBlack website instead of the upstream ad link.
- **Subscriptions**: the default subscription User-Agent stays `v2rayN/<version>` so panels keep
  returning the v2rayN subscription format.
- **Separation from an installed v2rayN**: own autostart entry name, Linux single-instance mutex,
  user data folder (`RockBlack`) and Linux install prefix `/opt/rockblack`.
- **Packaging**: upstream CI and `package-*.sh` were replaced by
  [`packaging/`](packaging) (`fetch-cores.sh` bundles the upstream
  [v2rayN-core-bin](https://github.com/2dust/v2rayN-core-bin) cores like upstream packages do,
  `package-linux.sh` for deb/rpm/zip, `package-macos.sh` for `RockBlack.app`
  (`tech.rockblack.desktop`) + DMG, `rockblack.iss` Inno Setup installer).
  Upstream workflows are kept for reference in `upstream-ci/desktop/`.

The `v2rayN.WebAPI` project is not built or shipped and was left as in upstream, except that
its launcher messages are English/Russian/German like the rest of the client.
`v2rayN/GlobalHotKeys` is the upstream git submodule, unmodified.

## Connection safety

The system proxy is treated as a resource owned by the core and is never enabled while the
core is not running:

- The proxy is applied only after the core process has started; a failed start stops the
  core, clears/restores the proxy and returns the power button to "off".
- Before the first change RockBlack snapshots the existing Windows proxy
  (`ProxyEnable`, `ProxyServer`, `ProxyOverride`, `AutoConfigURL`) to
  `guiConfigs/sysproxy.snapshot.json` and restores it on disconnect. If the app is killed
  while connected, the next start restores the snapshot; a stale proxy that points at
  RockBlack's own port without a snapshot is cleared. The snapshot contains the user's
  proxy settings only, nothing else.
- The core process is watched. An unexpected exit clears/restores the proxy, marks the
  session disconnected and shows a message, instead of leaving Windows without internet.
- TUN re-elevation (UAC) keeps the TUN intent; if elevation is cancelled the toggle is
  reverted and the user is told why.
- Subscription refreshes no longer restart a working tunnel unless the active server's
  connection parameters changed.

The PAC listener (PAC mode) binds `127.0.0.1` only.

See [CHANGELOG.md](../CHANGELOG.md) for the full list of fixes.

