<div align="center">

<img src="branding/logo.png" width="160" alt="Логотип RockBlack">

# RockBlack

**Кроссплатформенный прокси-клиент на [Xray-core](https://github.com/XTLS/Xray-core)**

[![Сайт](https://img.shields.io/badge/my.rockblack.tech-26D6B0?style=flat-square&logo=safari&logoColor=white)](https://my.rockblack.tech)
[![Сообщить об ошибке](https://img.shields.io/badge/Report_a_bug-GitHub_Issues-2ea44f?style=flat-square&logo=github&logoColor=white)](https://github.com/RockBlack-VPN/rockblack/issues)
[![Android](https://img.shields.io/badge/Android-APK-414141?style=flat-square&logo=android&logoColor=white)](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/RockBlack.apk)
[![Telegram](https://img.shields.io/badge/Telegram-rockblack__vpn-26A5E4?style=flat-square&logo=telegram&logoColor=white)](https://t.me/rockblack_vpn)
[![Лицензия](https://img.shields.io/badge/License-GPL--3.0-5F6062?style=flat-square)](LICENSE)

**[English](README.md) · Русский**

</div>

## Скачать

### Android

| Платформа | Ссылка |
|:--|:--|
| Android / Android TV (универсальный APK) | [Скачать APK](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/RockBlack.apk) |
| APK под каждую архитектуру | [Релизы Android](https://github.com/RockBlack-VPN/rockblack/releases?q=Android&expanded=true) |

### Desktop

| Платформа | Установщик | Portable |
|:--|:--|:--|
| Windows (x64) | [Установщик](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-windows-x64-setup.exe) | [ZIP](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-windows-x64-portable.zip) |
| Windows (ARM64) | — | [ZIP](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-windows-arm64-portable.zip) |
| macOS (Apple Silicon) | [DMG](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-macos-arm64.dmg) | — |
| macOS (Intel) | [DMG](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-macos-intel.dmg) | — |
| Linux (x64) | [DEB](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-x64.deb) · [RPM](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-x64.rpm) | [ZIP](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-x64-portable.zip) |
| Linux (ARM64) | [DEB](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-arm64.deb) · [RPM](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-arm64.rpm) | [ZIP](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/rockblack-linux-arm64-portable.zip) |

> [!NOTE]
> Сборки macOS не нотаризованы. При первом запуске щёлкните по приложению правой
> кнопкой и выберите **Открыть** либо выполните `xattr -cr /Applications/RockBlack.app`.

### iOS

| Платформа | Ссылка |
|:--|:--|
| iPhone / iPad (iOS 16+) | [Скачать IPA](https://github.com/RockBlack-VPN/rockblack/releases/download/rockblack-7.25.9-2.3.18-1.0.1/RockBlack-unsigned.ipa) · [Релизы iOS](https://github.com/RockBlack-VPN/rockblack/releases?q=iOS&expanded=true) |

> [!NOTE]
> Сборка iOS публикуется неподписанной, пока не настроен сертификат Apple Developer.
> Установить её можно через TrollStore либо переподписать своим платным аккаунтом
> разработчика (AltStore / SideStore / Sideloadly). VPN-расширение не работает с
> бесплатным Apple ID. Подробнее — в [ios/README.md](ios/README.md).

## Интерфейс

Один экран, как в Happ: большая кнопка питания с таймером сессии и текущей
скоростью, переключатели профиля маршрутизации и режима работы, подписки в виде
сворачиваемых карточек — трафик и срок действия, ссылка на поддержку, серверы с
флагами, протоколом и задержкой. Нажатие на сервер переключает на него (туннель
переподключается автоматически), нажатие на спидометр проверяет задержку у всей
подписки. Описание дизайна — в [branding/DESIGN.md](branding/DESIGN.md).

Языки интерфейса: **английский, русский, немецкий**.

## Обновления Android через Obtainium

Релизы Android имеют теги **`android-vX.Y.Z`** (заголовок **`Android vX.Y.Z`**),
desktop — **`desktop-vX.Y.Z`**, iOS — **`ios-vX.Y.Z`**. Версии платформ независимы.

[Добавить RockBlack в Obtainium](https://apps.obtainium.imranr.dev/redirect?r=obtainium://app/%7B%22id%22%3A%22tech.rockblack.app%22%2C%22url%22%3A%22https%3A%2F%2Fgithub.com%2FRockBlack-VPN%2Frockblack%22%2C%22author%22%3A%22RockBlack-VPN%22%2C%22name%22%3A%22RockBlack%22%2C%22additionalSettings%22%3A%22%7B%5C%22filterReleaseTitlesByRegEx%5C%22%3A%5C%22%5EAndroid%20v%5B0-9%5D%2B%5C%5C%5C%5C.%5B0-9%5D%2B%5C%5C%5C%5C.%5B0-9%5D%2B%24%5C%22%2C%5C%22apkFilterRegEx%5C%22%3A%5C%22%5ERockBlack%5C%5C%5C%5C.apk%24%5C%22%2C%5C%22versionExtractionRegEx%5C%22%3A%5C%22%5B0-9%5D%2B%5C%5C%5C%5C.%5B0-9%5D%2B%5C%5C%5C%5C.%5B0-9%5D%2B%5C%22%2C%5C%22verifyLatestTag%5C%22%3Afalse%2C%5C%22fallbackToOlderReleases%5C%22%3Atrue%2C%5C%22includePrereleases%5C%22%3Afalse%7D%22%7D) · [Импорт настроек](obtainium.json)

Если запись в Obtainium уже создана, используйте настройки:

| Параметр | Значение |
|:--|:--|
| Источник | `https://github.com/RockBlack-VPN/rockblack` |
| Фильтр заголовков релизов | `^Android v[0-9]+\.[0-9]+\.[0-9]+$` |
| Фильтр APK | `^RockBlack\.apk$` |
| Извлечение версии | `[0-9]+\.[0-9]+\.[0-9]+` |
| Verify Latest Tag | **Выключено** — релизы Android версионируются независимо от desktop/iOS |
| Fallback to older releases | **Включено** |

Кнопки загрузки ведут на сводный релиз текущих версий (тег
`rockblack-<desktop>-<android>-<ios>`). [RELEASE.json](RELEASE.json) хранит ссылки
по платформам (используются автообновлением приложения). Как публиковать релизы —
см. [RELEASING.md](RELEASING.md).

## Поддерживаемые протоколы

`VLESS (Reality / XHTTP)` `VMess` `Trojan` `Shadowsocks` `Hysteria2` `TUIC` `WireGuard` `SOCKS5` `HTTP`

## Возможности

| | Android | Desktop | iOS |
|:--|:-:|:-:|:-:|
| **Подписки** — добавление по ссылке, QR-коду или share-ссылке, автообновление | ✅ | ✅ | ✅ |
| **Информация о подписке** — трафик, срок действия, ссылка на поддержку, объявления (`subscription-userinfo` и др.) | ✅ | ✅ | ✅ |
| **Профили маршрутизации** — Global, Russia (по умолчанию), Block ads, Direct, свои; импорт Happ `happ://routing` | ✅ | ✅ | ✅ |
| **Ping** — реальная задержка через прокси или TCP, ping при запуске, сортировка / выбор быстрейшего | ✅ | ✅ | ✅ |
| **Импорт полных конфигов** — сырой JSON Xray (на desktop также sing-box / mihomo) | ✅ | ✅ | ✅ |
| **Фрагментация TLS и mux** — настройки Xray fragment для обхода DPI | ✅ | ✅ | — |
| **Режим TUN** — VPN на уровне системы | ✅ | ✅ | ✅ |
| **Системный прокси** — в один клик, с PAC и списком исключений | — | ✅ | — |
| **Прокси для отдельных приложений** — включать или исключать приложения | ✅ | — | — |
| **Быстрые действия** — плитка, виджет, трей | Плитка · Виджет | Трей | — |

**Конфиденциальность** — серверы, ключи и подписки не покидают устройство.
RockBlack не собирает телеметрию.

## Структура репозитория

| Путь | Содержимое |
|:--|:--|
| [`desktop/`](desktop) | RockBlack Desktop — форк [v2rayN](https://github.com/2dust/v2rayN) (.NET, Avalonia/WPF) |
| [`android/`](android) | RockBlack Android — форк [v2rayNG](https://github.com/2dust/v2rayNG) (Kotlin) |
| [`ios/`](ios) | RockBlack iOS — SwiftUI-приложение и packet tunnel на [libXray](https://github.com/XTLS/libXray) |
| [`branding/`](branding) | Логотип, иконки, соглашения об именовании и релизах |
| [`scripts/`](scripts), [`tests/`](tests) | Манифест релизов и обслуживание зеркала `latest` |
| [`.github/workflows/`](.github/workflows) | Сборка и публикация для каждой платформы (GitHub Actions) |

Сборка из исходников: push в `main` запускает сборку всех платформ в GitHub
Actions, артефакты прикладываются к каждому запуску workflow. Подробности —
[RELEASING.md](RELEASING.md). История изменений desktop-клиента —
[CHANGELOG.md](CHANGELOG.md).

## Ошибки и предложения

Открывайте issue на
**[github.com/RockBlack-VPN/rockblack/issues](https://github.com/RockBlack-VPN/rockblack/issues)**.
Укажите версию приложения, платформу и что вы ожидали получить. Для проблем с
туннелем приложите логи.

Сайт и поддержка — **[my.rockblack.tech](https://my.rockblack.tech)**.

## Благодарности и лицензия

RockBlack — это ребрендинг отличных open-source клиентов
**[v2rayN](https://github.com/2dust/v2rayN)** и
**[v2rayNG](https://github.com/2dust/v2rayNG)** от 2dust и участников проекта,
работающий на **[Xray-core](https://github.com/XTLS/Xray-core)**,
**[sing-box](https://github.com/SagerNet/sing-box)**,
**[mihomo](https://github.com/MetaCubeX/mihomo)** и
**[hev-socks5-tunnel](https://github.com/heiher/hev-socks5-tunnel)**.
Список отличий от upstream — в [NOTICE.md](NOTICE.md).

Распространяется по лицензии [GNU General Public License v3.0](LICENSE), как и
исходные проекты.

## Правовая информация

RockBlack — клиентское приложение. Пользователь сам отвечает за серверы, к
которым подключается, и обязан соблюдать законодательство своей страны.
