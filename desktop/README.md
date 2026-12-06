# NetSec Atlas Tools (desktop)

**Source version 2.5.0:** 101 tools (35 existing, 66 new offline utilities), plus sidebar search in Arabic and English and via tool ID. See the [2.5 tool catalog and test plan](docs/TOOL-CATALOG-2.5.md). The historical 2.4.0 download and release pin are described below; this source change does not update public binaries.

One Windows program with **35 network and security tools**, in Arabic and English. Version **2.0** merged the earlier NetSecAtlasTools 1.x calculators (WinForms) and the 11 NetSec Atlas apps (WPF, previously in [netsecatlas-apps](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps)) into a single WPF app on .NET 10 LTS. Version **2.1** added nine tools. Version **2.2** added an SPF record analyzer and a DMARC record analyzer. Version **2.3** adds **DNS Lookup**, **IP Conflict Checker** and **DKIM Record Checker**, and fixes the sidebar jumping back to the top every time a tool was clicked (tool pages also keep their scroll position after you press a button). Version **2.4** adds **TLS Checker**, **Syslog Server** and **Windows Event ID Lookup**, doubles the common-ports reference (34 → 65 ports), and finishes the sidebar fix: a mouse click on a tool now leaves the list exactly where it was.

**Download:** [netsecatlas.com/en/tools](https://netsecatlas.com/en/tools) (direct `.exe` download) or [Releases](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/latest). One file, no install, no .NET needed. x64 and ARM64. Check the SHA-256 against `SHA256SUMS.txt`:

```powershell
Get-FileHash .\NetSecAtlasTools.exe -Algorithm SHA256
```

> Not code-signed yet, so SmartScreen may say "Windows protected your PC": check the hash, then *More info → Run anyway*.

## Tools

| Category | Tool | From | Network use |
|---|---|---|---|
| Everyday security | Security Health Check | WPF app | none |
| | Hash Checker (files **and text**, SHA256SUMS, Explorer menu) | WPF app + 1.x Hash | none |
| | Passwords (**generator**, strength, breach check) | WPF app + 1.x Password generator | api.pwnedpasswords.com, 5-char prefix, only when you press it |
| | Wi-Fi Checker | WPF app | none (local scan) |
| | File / URL Reputation | 2.1 | browser links only (VirusTotal, urlscan); hash is local |
| | Startup & Persistence | 2.1 | none (read-only) |
| | Wi-Fi QR Code | 2.1 | none |
| Networking | Network Troubleshooter | WPF app | the target you enter |
| | Ping Monitor | WPF app | ICMP to your hosts |
| | DNS Benchmark | WPF app | DNS queries |
| | Ports & Services (listening ports, remote test, **common ports reference**) | WPF app + 1.x Common Ports | remote test only |
| | Subnet Calculator | 1.x | none |
| | VLSM Planner | 1.x | none |
| | Range → CIDR | 1.x | none |
| | IP Converter | 1.x | none |
| | MAC Vendor Lookup | 1.x | none |
| | RDAP Lookup | 2.1 | rdap.org (no API key) |
| | Public IP & Location | 2.1 | ipify and ipwho.is (no API key) |
| | Traceroute | 2.1 | ICMP to the host you enter |
| | DNS Lookup (A, AAAA, CNAME, MX, NS, TXT, SOA, CAA, SRV, PTR; your DNS or a public resolver) | 2.3 | DNS queries (UDP/TCP 53) to the server you pick |
| | IP Conflict Checker (Windows duplicate-address state, Tcpip 4198/4199 events, ARP + ping "is this IP free?") | 2.3 | ARP and ICMP on the local subnet, only when you press Check address |
| | TLS Checker (why a TLS/SSL error happens: name, expiry, chain, missing intermediate, TLS 1.0–1.3 support, cipher, ALPN) | 2.4 | TLS handshakes to the host you enter, no data sent |
| | Syslog Server (receive UDP/TCP syslog, RFC 3164/5424, filter by severity, CSV export, test sender) | 2.4 | listens on the port you choose; sends only test messages you send |
| Admin & email | AD Lockout Tracer | WPF app | your domain controllers |
| | TLS Certificate Checker | WPF app | the hosts you list |
| | Email Header Analyzer | WPF app | none |
| | Certificate / CSR Decoder | 2.1 | none |
| | SPF Record Analyzer | 2.2 | DNS TXT for the domain you type |
| | DMARC Record Analyzer | 2.2 | DNS TXT at _dmarc.<domain> |
| | DKIM Record Checker (key type and length, t=y, h=sha1, revoked keys; tries 30 common selectors) | 2.3 | DNS TXT at <selector>._domainkey.<domain> |
| | Windows Event ID Lookup (57 security-relevant event IDs; decodes pasted events: logon type, NTSTATUS, Kerberos codes, ticket encryption) | 2.4 | none |
| Utilities | Encode / Decode (Base64, Hex, **URL**) | 1.x | none |
| | Timestamp Converter (seconds **and milliseconds**) | 1.x | none |
| | JWT Decoder | 2.1 | none |
| | Regex Tester | 2.1 | none |

Duplicates removed: the 1.x hash, password generator and port list now live inside Hash Checker, Passwords and Ports & Services.

Fixes found while porting 1.x: `/0` returned a wrong block size (32-bit shift wrap), a range ending at `255.255.255.255` never finished, and the password generator could leave out a selected character type.

Command line: `NetSecAtlasTools.exe [file] [--lang ar|en] [--tool <id>] [--demo]`. A file path opens it in Hash Checker (used by the Explorer menu). Tool ids: `healthcheck hashchecker passwordcheck wificheck reputation startup wifiqr netdoctor pingmonitor dnsbench portcheck subnet vlsm range ipconvert mac rdap publicip traceroute dnslookup ipconflict tlscheck syslogserver lockouttracer certexpiry headeranalyzer certdecode spf-record-analyzer dmarc-record-analyzer dkim-record-checker eventid encoding timestamp jwt regex`.

Privacy: no telemetry, no ads, no accounts. Only the language choice is saved (`%APPDATA%\NetSecAtlas\settings.txt`).

## Layout

```
desktop/
  NetSecAtlasTools.slnx
  src/NetSecAtlas.Core/         logic, no UI (net10.0), unit tested; Classic/ = ported 1.x calculators
  src/NetSecAtlasTools/         the WPF exe: Shell/ (window, navigation, toolkit), Pages/ (one file per tool)
  tests/NetSecAtlas.Core.Tests/ xUnit unit tests
  tests/NetSecAtlasTools.UiTests/ FlaUI tests that drive the real exe
  build/                        manifest, icon, smoke.ps1 (launch test)
```

To add a tool: add a `ToolPage` subclass in `Pages/`, register it in `Shell/ToolRegistry.cs`, put the logic in Core with unit tests, override `OnDemoAsync` (powers "Try a sample", the UI tests and screenshots), and add its id to `UiTests.Tools`.

## Build and test

```powershell
dotnet test desktop/tests/NetSecAtlas.Core.Tests
dotnet publish desktop/src/NetSecAtlasTools -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o dist
./desktop/build/smoke.ps1 -Exe dist/NetSecAtlasTools.exe
$env:NSA_EXE = "$PWD/dist/NetSecAtlasTools.exe"; dotnet test desktop/tests/NetSecAtlasTools.UiTests
```

## CI and releases

`.github/workflows/desktop-ci.yml` runs on every change under `desktop/`, on both `windows-latest` (x64) and `windows-11-arm` (ARM64): unit tests → single-file publish → launch smoke test → UI tests that open every tool and run it → screenshots (English and Arabic) as artifacts.

Release: push a tag `desktop-vX.Y` (e.g. `git tag desktop-v2.1 && git push origin desktop-v2.1`). The release job runs only if every test job passed, and uploads `NetSecAtlasTools.exe`, `NetSecAtlasTools-arm64.exe`, `SHA256SUMS.txt` and `screenshots.zip`. The site then re-deploys and copies the files to `netsecatlas.com/downloads/`.

---

## Handoff: current state, architecture, known issues, next steps

**State (4 December 2026, Cairo time):** version **2.4.0** in `Directory.Build.props`. 35 tools. The site pins the release it serves in `artifacts/techpulse-ar/src/content/desktop-program.json` (`releaseTag`), so a new tag is not live on netsecatlas.com until that file is updated in a site PR. Released builds are tagged `desktop-vX.Y`; the site serves the latest release from `https://netsecatlas.com/downloads/`.

**Architecture**

- `NetSecAtlas.Core` (net10.0, no UI, runs on Linux too): all parsing and network logic, unit tested. DNS is spoken directly on the wire (`Dns.cs` query builder, `DnsLookup.cs` full record parser with name compression and TCP fallback, `DnsTxt.cs` TXT helper used by SPF/DMARC/DKIM). No third-party DNS library.
- `NetSecAtlasTools` (net10.0-windows, WPF, code-only UI, no XAML): `Shell/MainWindow.cs` builds the sidebar, header and content host **once**; choosing a tool calls `ShowCurrent()` which only swaps the header and content (this is the 2.3 scroll fix). 2.4 finishes it: a selection made in the sidebar itself navigates with `revealInSidebar: false` (no `ScrollIntoView`), and the tool header now sits in the content column, so a taller or shorter tool header can no longer resize the sidebar viewport and shift the rows under the mouse (2.3 still moved the clicked row by ~14 px on some tools). A full `Rebuild()` happens only on first show and on language switch, and it restores the sidebar offset. `ToolPage.Rebuild()` keeps the page's own `ScrollViewer` offset when an action rebuilds the body.
- Windows-only pieces live in the WPF project, not Core: Event Log (`System.Diagnostics.Eventing.Reader`), WMI, `iphlpapi!SendARP` (IP Conflict Checker), Wi-Fi native API.
- Every page sets automation ids (`input`, `run`, `result`, `nav-<id>`, `page-<id>`) used by the FlaUI tests. Keep them when you edit a page.

**Testing on Windows.** There is no Windows machine on the build box; real Windows testing is the `desktop-ci` workflow on GitHub-hosted `windows-latest` (x64) and `windows-11-arm` (ARM64). It runs on every PR that touches `desktop/`. A release is only cut from a tag whose test jobs passed. Core and the WPF project also *build* on Linux (`EnableWindowsTargeting`), and `dotnet test tests/NetSecAtlas.Core.Tests` runs on Linux, which is useful for a quick check before pushing. Note: the build box's DNS goes through a proxy that answers every A query with 198.18.x.x, so live DNS results there are meaningless; the live DNS checks are in the UI tests on the Windows runners (T27).

**Release and deploy.** 1) PR → green `desktop-ci` on both architectures → merge. 2) `git tag desktop-vX.Y <merge-sha> && git push origin desktop-vX.Y`. 3) The tag run tests again and the `release` job uploads `NetSecAtlasTools.exe`, `NetSecAtlasTools-arm64.exe`, `SHA256SUMS.txt`, `screenshots.zip`. 4) `deploy-pages.yml` is triggered by the finished tag run and copies those files into `/downloads/` on netsecatlas.com, then checks `sha256sum -c`. 5) Update `artifacts/techpulse-ar/src/content/desktop-program.json` (version, sizes, sha256, tools) and `desktop-tool-pages.json` in a site PR. Never commit the exe.

**Known issues / limits**

- Not code-signed: SmartScreen warns on first run.
- IP Conflict Checker: ARP only sees the local subnet; a device that is switched off is invisible, so "looks free" is not a guarantee (the tool says so). Windows only logs 4198/4199 when it notices the conflict itself.
- DKIM Record Checker: "Try common selectors" only finds selectors in its list of 30; a domain may use any name. It checks the published key, not a message signature.
- DNS Lookup: no DNSSEC validation and no DoH/DoT; it shows what the chosen resolver answers.
- UI test `T28` checks the sidebar scroll position through UI Automation; if the default window size ever fits all items, it will fail on `VerticallyScrollable` by design. It clicks rows with the real mouse; the `windows-11-arm` runner sometimes drops synthetic mouse input, so the test falls back to UI Automation selection there (logged) and still asserts the scroll offset and the row's screen position.
- TLS Checker: version probes use Windows' own TLS stack (SChannel), so "not accepted" can also mean this PC has that version turned off (TLS 1.0/1.1 on recent Windows 11, no TLS 1.3 client on Windows 10). Revocation (OCSP/CRL) is not checked. Windows downloads missing intermediates by itself, so the tool also counts the certificates the server actually sent and warns when only the leaf is sent.
- Syslog Server: keeps the last 5,000 messages in memory (export to CSV to keep more); no TLS syslog (6514) listener; listening on all interfaces makes Windows Firewall ask once.
- Event ID Lookup: reference list is built in (57 events); it does not read this PC's logs (Lockout Tracer and IP Conflict Checker do that for their events).

**Next steps (not started):** code signing; DNS-over-HTTPS option in DNS Lookup; MTA-STS / BIMI checks next to SPF/DMARC/DKIM; a search box in the sidebar; OCSP/CRL revocation in TLS Checker; TLS (6514) listener and file logging in Syslog Server. Search Console queries that could justify further tools are listed in the 4 December CHANGELOG entry.

## بالعربي

**NetSec Atlas Tools** برنامج واحد لويندوز فيه 35 أداة شبكات وأمان بالعربي والإنجليزي. الإصدار 2.0 دمج برنامج NetSecAtlasTools 1.x (الحاسبات) مع برامج NetSec Atlas الأحد عشر. الإصدار 2.1 أضاف تسع أدوات. الإصدار 2.2 أضاف محلل سجل SPF ومحلل سجل DMARC. الإصدار 2.3 أضاف «استعلام DNS» و«فاحص تعارض عناوين IP» و«فاحص سجل DKIM»، وأصلح رجوع القائمة الجانبية لأعلى عند الضغط على أي أداة. الإصدار 2.4 أضاف «فاحص TLS» و«خادم Syslog» و«دليل أرقام أحداث ويندوز»، ووسّع مرجع المنافذ الشائعة إلى 65 منفذًا، وأكمل إصلاح القائمة الجانبية بحيث تبقى ثابتة تمامًا عند الضغط بالماوس.

التحميل من [netsecatlas.com/ar/tools](https://netsecatlas.com/ar/tools) مباشرة. ملف واحد من غير تثبيت. كل إصدار بيعدي اختبارات وحدات واختبار تشغيل واختبار واجهة لكل أداة على x64 وARM64 قبل ما يتنشر.

الترخيص: MIT.
