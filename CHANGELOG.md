# Changelog

## Unreleased: top 100 Windows programs plan

- Planning only. [docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md) is the catalog of 100 general Windows tools in eight C# suites, plus the existing flagships Waraq PDF and NetSec Atlas Tools. Batch 1 is Atlas Media Studio (`abdelaziz-maysara-hm/atlas-media-studio`, ten video, audio, and image tools in v1.0). No routes, downloads, or binaries changed. README and both roadmap files point at it.

## Unreleased: keyboard skip link

- The first keyboard link now uses the page's language. It lands on the existing main content below the sticky header without changing the route or indexing policy.

## 10 December 2026: video metadata and vendor references

- [#95](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/95): original publisher dates verified for 86 videos (172 localized entries), and six existing Broadcom, Trellix, and Splunk pages improved. No routes or embeds changed. See [website maintenance handoff](docs/WEBSITE-MAINTENANCE-2026-12-10.md).

## 10 December 2026: catalogue and setup anchor navigation

- The existing links from the Windows download page and Guides open the intended tool catalogue or setup section in Arabic and English, even when the destination loads after the click. Keyboard focus follows those two links. No routes, sitemap membership or downloads changed.
- The tools page now explains how to check download sources and SHA-256 hashes instead of advising visitors to bypass SmartScreen warnings.

## 6 December 2026 (Cairo): Waraq PDF 0.7.1 published

Owner feedback (4 December): PDF conversion was not as good as iLovePDF, and the edit-text box opened too small.

- `/tools/waraq-pdf` (AR and EN), `WARAQ_SHA256SUMS.txt`, and the Pages deploy step now point at the **v0.7.1** release of `abdelaziz-maysara-hm/waraq-pdf` (tag run [47648069422](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/47648069422), Windows tests green on the frozen exe: pytest 124 passed / 6 skipped, CLI 19/19, editor drive 101/101, viewer 40/40, toolbox 37/37).
- SHA-256 of `WaraqPDF.exe`: `a7acb45e65b4ecbfd323aebe57050920584c4a08384bbd69135a27ada24ff7b5` (190,831,395 bytes, built by the tag run; not committed to this repo).
- Copy: PDF to Word now keeps the page layout (real Word tables, pictures in place, columns, fonts) with right-to-left Arabic paragraphs; a limitation line states what the layout mode cannot do (vector-drawn charts can become tables, sideways margin text is left out, scanned pages stay pictures). Nothing is claimed about iLovePDF.
- Waraq repo: [PR #7](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/7) (0.7.0, `d68082e`) and [PR #8](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/8) (0.7.1, `bcab770`, fixes the Extract button being cut off that the 0.7.0 Windows screenshots showed). The 0.7.0 release exists on GitHub but the site skips it and goes straight to 0.7.1.
- The exe is still unsigned; the owner signs it himself later.

## 6 December 2026 (Cairo): December articles, batch 4 (site)

Phase 10 batch 4, dated 2026-12-06: `nis2-directive-practical-guide`, `ipv6-security-risks-enterprise`, `wpa3-enterprise-vs-wpa2-enterprise`, `prompt-injection-llm-security-soc`. That completes 19 articles from the owner's 6 December approval (15 from Search Console demand, plus current topics: post-quantum, passkeys, NIS2, NTLM retirement, IPv6, WPA3, prompt injection). LinkedIn drafts for all 19 are in `docs/LINKEDIN-POSTS-2026-12.md` (not posted). `test:i18n` count now 157. Batch 3 went live via PR #79 (69814c0) and the sitemap was resubmitted.

## 6 December 2026 (Cairo): December articles, batch 3 (site)

Phase 10 batch 3, dated 2026-12-06: `disable-ntlm-windows-migration-guide` (based on Microsoft's "Retiring NTLM" FAQ, September/October 2026), `passkeys-fido2-enterprise-rollout`, `nordvpn-meshnet-vs-tailscale` (Meshnet shutdown was reversed on 29 September 2025), `forcepoint-trusted-thin-client-everfox` (Forcepoint Federal is Everfox since January 2024), `seven-second-subnetting-method` (credits Professor Messer). LinkedIn drafts added (not posted). `test:i18n` count now 153. Batch 2 went live via PR #78 (1be225e) and the sitemap was resubmitted.

## 6 December 2026 (Cairo): December articles, batch 2 (site)

Five more phase 10 articles (Arabic and English written independently, FAQ, primary sources, internal links), dated 2026-12-06: `kiwi-cattools-alternatives`, `netscaler-adc-alternatives`, `postman-vs-selenium-api-vs-ui-testing`, `microsoft-sentinel-vs-sentinelone`, `tailscale-vs-zerotier-vs-netbird`. The NetScaler article is the first to use the `load-balancing` topic, so that topic hub is now indexable. LinkedIn drafts added (not posted). `test:i18n` count now 148. Batch 1 went live via PR #77 (b455476) and the sitemap was resubmitted.

## 6 December 2026 (Cairo): December articles, batch 1 (site)

Owner approval (6 December): write the most-searched topics from the proposal list plus current ones such as post-quantum cryptography. Arabic and English written independently; every article has an FAQ (FAQPage JSON-LD), primary-source references and internal links. Dated 2026-12-06.

- New `scripts/phase10/` pipeline: per-module stable id (`art-p10-NNN`) and real date; `apply-content.mjs` runs on its own (re-running phase 7/8 would revert later SEO title edits). New `test:phase10`, added to the Pages workflow.
- Articles: `post-quantum-cryptography-migration-guide`, `pki-vulnerabilities-common-weaknesses`, `pki-health-check-checklist`, `curl-wget-vs-insomnia-api-testing`, `infoblox-netmri-alternatives`.
- `docs/LINKEDIN-POSTS-2026-12.md`: one ready post per article, English and Arabic, not posted.
- Test counts: `test:i18n` now 143 articles / 70 comparisons (it was already off at 138/70 vs 135/69 before this batch). `test:sitemap` still expects 2 fewer URLs per language than generated (pre-existing, not in CI).

## 6 December 2026 (Cairo): article proposals from Search Console (docs)

Proposal only; no new article was written or published. [docs/ARTICLE-PROPOSALS-2026-12.md](docs/ARTICLE-PROPOSALS-2026-12.md), linked from [docs/ROADMAP.md](docs/ROADMAP.md#phase-indexing-dec6) and the README.

- Read-only Search Console on `sc-domain:netsecatlas.com`, full available history (29 August–5 December 2026; 5,978 impressions, 20 clicks) and the last 3 months (6 September–5 December; 5,907 impressions). Revealed queries cover 2,504 impressions; the rest are anonymized.
- 15 proposed topics for queries with real impressions where the site ranks around 20–100, or the ranking page is only loosely related, and no dedicated page exists (checked against the content catalog and the 804-URL sitemap). Ranked by expected gain. English and Arabic titles written independently.
- 5 further topics from public demand only (Google autocomplete on 6 December 2026), labelled as having no Search Console data.
- Existing high-impression pages that already target the query, and thin “X vs Insomnia” pairings that are not real comparisons, are listed as not-proposed.

## 6 December 2026 (Cairo): indexing audit, topic and vendor hub meta (site)

Owner request (6 December): look at the indexing problems and bring in more traffic, white-hat only. [PR #75](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/75).

- **Audit.** Sitemap crawl of all 804 URLs: HTTP 200, self canonical, no `noindex`. URL Inspection API on 34 URLs (`sc-domain:netsecatlas.com`): 29 indexed, 3 "Page with redirect" (`/en/articles`, `/en/troubleshooting`, `/ar/article/wifi-vs-mobile-data-when-to-use`, last crawled 19 Oct to 15 Nov, before the trailing-slash stubs; all return 200 now, so this clears on the next crawl), 2 "Discovered - currently not indexed" (`/ar/articles`, `/ar/vendors/cisco`). Indexing is healthy; low CTR comes from positions 50-90, not from snippets.
- **Topic hubs had the home page's title and description.** The prerender could not read `topics.ts` (its entries carry `domainId`, which the vendor parser does not expect), so all 50 `/ar|en/topic/:id` pages fell back to the site defaults (`fallback=50`). New `parseTopicDefs()` and a `/topic/:id` branch; now `fallback=0`.
- **Topic and vendor titles and descriptions.** New `src/content/taxonomy-seo.json`, one template per kind and language (Arabic and English written separately), used by the prerender (`taxonomySeoText`) and by `Topic.tsx` / `VendorDetail.tsx` (`src/lib/taxonomySeo.ts`). A vendor's own description still wins. Example: "Active Directory Guides, Troubleshooting and Comparisons | NetSec Atlas", "DNS: شروحات وحلول أعطال ومقارنات".
- **Two pages with impressions and weak titles:** `postman-vs-insomnia` (EN title "Postman vs Insomnia: Which API Client Fits Your Team?", new EN and AR excerpts) and `microsoft-365-security-settings` (EN title "Microsoft 365 Security Configuration: 15 Settings to Check").
- Known, not in CI: `test:sitemap` expects 400 URLs per language and the generated sitemap has 402 (the desktop tool pages added in #73). Left as is.

## 4 December 2026 (Cairo): Apps page (`/tools`) for 2.4.0 (site)

- `desktop-program.json`: version 2.4.0, `releaseTag` `desktop-v2.4`, 35 tools, SHA-256 and exact byte sizes of both exes from the release (x64 61,941,379 bytes, ARM64 58,093,784), changelog 2.0–2.4, FAQ (8, Arabic and English), highlights and a real home screenshot.
- `/tools` redesign: version, date and file size on the download buttons (`bdi`-isolated so Arabic does not merge "ARM64" with the size), system requirements, search with Arabic spelling normalization and a visible result count, "New in 2.4.0" badges, release notes, FAQ, section shortcuts. Standalone programs show their real sizes (Waraq PDF 141,344,527 bytes, Atlas BG Remover 53,334,581).
- Tool pages for `tlscheck`, `syslogserver`, `eventid`, and the 2.3 tools (`dnslookup`, `ipconflict`, `dkim-record-checker`) that only had fallback copy: independent Arabic and English about text, how-to, and topics.
- SEO: `/tools` title and description rewritten per language; every tool has its own meta title (≤55 characters) and description (≤170 EN / ≤175 AR), written for the queries people search, not translated.
- Screenshots: all 35 tools plus home re-captured from the 2.4 Windows UI tests (`desktop-v2.4` run), 960×699 WebP.

## 4 December 2026 (Cairo): NetSec Atlas Tools 2.4.0 (desktop)

Continues the owner's 2 December request (sidebar jump, more searched-for tools, SEO, `/tools` page). Includes the open sidebar fix from PR #71.

- **Sidebar fix, finished.** 2.3 stopped the full-window rebuild, but a mouse click could still shift the clicked row: the tool header was docked across the whole window, so a tool with a longer tagline changed the sidebar's height (the stricter T28 measured a 14 px move), and every navigation called `ScrollIntoView`. Now a selection made in the sidebar navigates without a reveal (only home-page cards and drag-and-drop reveal the row), and the header lives in the content column. UI test `T28` clicks three rows near the bottom with the real mouse and asserts the scroll offset (±0.1%) and the row's screen position (±2 px). The ARM64 runner sometimes drops synthetic mouse clicks; there the test logs it and selects through UI Automation, then makes the same assertions.
- **New tools (32 → 35).** Picked from netsecatlas.com Search Console queries (1 June–2 December 2026, `sc-domain:netsecatlas.com`). Impressions are those of the site's pages for the query, not search volume.
  - **TLS Checker** (`tlscheck`): one full handshake plus one per version (TLS 1.3, 1.2, 1.1, 1.0); certificate name, expiry, chain status explained in plain words (expired, untrusted root/self-signed, incomplete chain, revoked, wrong usage), warns when the server sends only its own certificate (Windows hides that by downloading intermediates; curl/Java/Android fail), weak keys, SHA-1, deprecated TLS versions (RFC 8996), negotiated cipher and ALPN. Queries: "tls errors" (42 impressions), "tls error" (8), "openssl unable to load certificates" (4), "tls handshake" (3), "what is an ssl handshake" (2), "ssl handshake", "tls_error", "no client certificate ca names sent". Existing TLS Certificate Expiry Checker stays for bulk expiry checks.
  - **Syslog Server** (`syslogserver`): UDP and/or TCP listener on any port (default 514), this PC only or all interfaces; parses RFC 3164 and RFC 5424 (with structured data), TCP octet-counting and LF framing (RFC 6587); severity filter, text filter, newest-first table, CSV export; built-in test sender (UDP/TCP) for checking any syslog server. Queries: "syslog log server" (3, position 21), "syslog example" (3), "what is syslog server", "syslog port number", "syslog port udp".
  - **Windows Event ID Lookup** (`eventid`): 57 security-relevant Security/System/PowerShell event IDs with meaning and why each matters; decodes a pasted event (Event Viewer text or XML): logon type, NTSTATUS Status/Sub Status (4625, 4776), Kerberos result/failure codes (4768/4769/4771), ticket encryption type (RC4 flagged). Queries: "event id 4624" (4), "event id 4740" (3), "event viewer 4740", "event log 4740", "4740 event code", "event 4740 account locked out", "4624 id", "event code 4769", "event id 4662", "logon event id".
  - **Common ports reference** in Ports & Services: 34 → 65 ports (syslog 514/601/6514, DHCP failover 647, IPsec NAT-T 4500, OpenVPN, WireGuard, L2TP, PPTP, RADIUS, Global Catalog, WinRM, LLMNR, mDNS, SIP, NFS, Redis, MongoDB…). Queries: "network ports list", "common network ports cheat sheet", "network ports cheat sheet", "ipsec vpn port", "dhcp failover port", "syslog port udp".
- Version 2.4.0 in `desktop/Directory.Build.props`; release notes in `desktop-ci.yml` updated.
- Tests: 118 unit tests (21 new, including a loopback UDP+TCP syslog round trip and a non-TLS port handshake failure); UI tests run every tool's sample (35), plus `T29` (TLS check of example.com from the runner, syslog receive over TCP on loopback through the page's own sender, Event XML decode) and the Arabic pass now includes the three new tools.


## 2 December 2026 (Cairo): NetSec Atlas Tools 2.3.0 (desktop)

Owner request (2 December): fix the sidebar jumping to the top on every click, add tools people search for, improve SEO copy and the `/tools` page. This lifts the 2.2.0 freeze for this scope only.

- **Scroll fix.** 2.2 rebuilt the whole window on every navigation, so the sidebar list was recreated and scrolled back to the top. `MainWindow` now builds the sidebar, header and content host once and only swaps the header and the tool when you choose one; a full rebuild (language switch) restores the sidebar offset. `ToolPage.Rebuild()` also keeps a tool page's own scroll position after a button rebuilds it. Covered by UI test `T28`.
- **New tools (29 → 32), each picked from netsecatlas.com Search Console queries (16 months to 1 Dec 2026):**
  - **DNS Lookup** (`dnslookup`): A, AAAA, CNAME, MX, NS, TXT, SOA, CAA, SRV, PTR via this PC's DNS or Cloudflare / Google / Quad9 / OpenDNS / a custom server, straight over port 53 with TCP fallback; explains NXDOMAIN, SERVFAIL, REFUSED, NODATA, CNAME chains and TTL. Queries: "resolve dns", "resolve-dnsname", "resolve dnsname", "dnsresolve", "nslookup vs dig", "nslookup query refused".
  - **IP Conflict Checker** (`ipconflict`): Windows' duplicate-address state for this PC's IPv4 addresses, Tcpip 4198/4199 conflict events from the System log with the other device's MAC and vendor, and an ARP + ping "is this IP free?" check on the local subnet. Queries (largest cluster of tool-type queries): "ip address conflict", "duplicate ip address", "ip conflict with another", "duplicate ip address detected", "how to detect ip conflict on network", "ip conflict command", "windows ip conflict", "ipv4 conflict", "ip conflict", "shared ip address problem", "ip address conflict windows 7", "ip adressenkonflikt".
  - **DKIM Record Checker** (`dkim-record-checker`): looks up `<selector>._domainkey.<domain>`, or tries 30 common selectors, decodes the key on the PC (RSA size or Ed25519), and flags revoked keys, keys under 1024/2048 bits, `t=y` and `h=sha1` (RFC 6376, 8301, 8463). Completes the SPF and DMARC analyzers. Queries: "spf dkim dmarc test", "check spf dkim and dmarc".
- `Directory.Build.props` version is now 2.3.0 (it still said 2.1.0 during 2.2).
- Tests: 97 unit tests (8 new), UI tests cover the three new tools (sample + live DNS lookup of example.com A and 8.8.8.8 PTR on the runner) and the scroll fix.


## 1 December 2026 (Cairo, ≈ 20:24): Trailing-slash stubs, breadcrumb JSON-LD, two new guides

Approved follow-up after the Search Console pass (existing-article work stayed in the earlier 1 December entry).

- Canonical URLs stay without a trailing slash except the language roots `/ar/` and `/en/`. GitHub Pages cannot send a server 301, so the trailing-slash variant `/path/` is now a lightweight stub (`canonical` to the no-slash URL, `noindex, follow`, meta refresh, and `location.replace`) instead of a second full HTML copy. The full prerendered page lives at `path.html`. Language roots are unchanged.
- BreadcrumbList JSON-LD now emits `item` as `{ "@id": url, name }` and skips blank names, so list items are not unnamed.
- New independent AR/EN article `free-windows-pdf-editor`: a practical Windows PDF-editing guide (text, merge/split, forms, image signatures). Waraq PDF is described from the real v0.6.0 feature set and limits only (reflow stays in the original box, no cryptographic signatures, unsigned exe / SmartScreen, whiteout vs redaction, CropBox). Links to `/tools/waraq-pdf` and `https://netsecatlas.com/downloads/WaraqPDF.exe`. Other free Windows options (Microsoft Print to PDF, Edge as a viewer) are mentioned factually, without invented claims.
- New independent AR/EN comparison `postman-vs-cypress`: API client vs end-to-end browser testing; `overallWinner` is 0 because they are not substitutes. Cross-linked with `postman-vs-insomnia` (and the Insomnia verdict now points here).
- `https://netsecatlas.com/video-sitemap.xml` was submitted in Search Console on 1 December 2026, 18:16:21 UTC (8:16pm Cairo). Google downloaded it at 18:16:24 UTC: 164 web + 164 video URLs, 0 errors, 0 warnings. `sitemap.xml` will be resubmitted after the Pages deploy is live.

Local build: 792 sitemap URLs (396+396), qualityFails=0, internal-link CI 0 orphans / depth ≤3, all required post-build tests passed (build-output including slash-stub and breadcrumb assertions, phase7, phase8, seo-prerender, hydration).


## 1 December 2026 (Cairo, ≈ 09:40): Search Console-backed article CTR and restored Wi-Fi URLs

Google Search Console is connected (`sc-domain:netsecatlas.com`). Last 3 months (2026-09-01 to 2026-11-30, dataState=all): 18 clicks, 3,122 impressions, 0.58% CTR, average position 29.5. Last 28 days: 5 clicks, 2,234 impressions, 0.22% CTR, average position 37.7. Arabic pages earned 16 of the 18 clicks (1.39% CTR); English pages had more impressions (2,000) and a 0.10% CTR. Egypt led clicks (3 from 303 impressions at position 6.6). No Waraq PDF, Atlas BG Remover or `/downloads/` URL had Search Console impressions yet; Google does not know `/ar/tools/waraq-pdf`. The submitted sitemap was last sent on 30 August 2026 with 622 URLs (the live map is larger) and had 0 errors.

Highest-impact content changes (existing slugs only; English written independently):

- Restored `/article/wifi-vs-mobile-data-when-to-use` (124 impressions, 2 clicks, position 6.8) and `/article/wifi-connection-problems-fixes` (58 impressions, position ~8) as professional network-admin articles. They had been redirected to VPN basics and Wi-Fi 6 vs 5, which did not answer the queries still earning impressions.
- Retitled and expanded the office printer article (221 Arabic impressions at position 7.8, 0 clicks) toward "printer not printing", with a printer-pooling section and FAQ for the queries "مش بتطبع" and "enable printer pooling".
- Retitled the Windows patch-management and security-awareness articles to match striking-distance queries ("what is server patching", "how to patch a Windows Server", "how to measure effectiveness of security awareness programs"), and added those questions to the FAQs. Added "What is CVSS?" to the CVSS article FAQ (`ما هو cvss` had been hitting a video at position 90).
- Clarified the Postman vs Insomnia comparison (369 impressions, 0 clicks, position 5.9) as a REST API client comparison, because most of that traffic was mismatched "Insomnia vs Java/Docker/…" queries. Tightened Ansible vs PowerShell DSC for the "ansible vs powershell" queries at positions 8–10.

Local build: 788 sitemap URLs (394+394), qualityFails=0, internal-link CI 0 orphans, hydration sample pages ok. The sitemap will be resubmitted in Search Console after the Pages deploy is live.

## 30 November 2026 (Cairo, ≈ 19:06): Waraq PDF 0.6.0 on the site ([PR #64](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/64))

- **[#64](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/64), Waraq PDF 0.6.0:** paragraph reflow. Clicking Edit text opens the whole paragraph in one box; on save, original glyphs are removed with text-only redaction and the new logical text is wrapped into the original paragraph rectangle, keeping alignment (justified when two or more body lines fill the column), leading, size, and color. Arabic RTL uses shaping and bidi per line; mixed Arabic/English is supported. Overflow is auto (grow if there is room, otherwise shrink), shrink, or grow; the UI warns if growth would overlap content below, and leftover words are never silently clipped. Prior 0.5.0 marks and structure features remain. Cryptographic digital signatures are still **not** in this release (the visual stamp and the empty signature field are placeholders only). Upstream: waraq-pdf [PR #6](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/6) squash-merged as `d9a4194`. PR CI [46460984219](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46460984219) success. Tag CI [46464359205](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46464359205) success (pytest 110 passed, 5 skipped; frozen-exe CLI 16/16; frozen-exe editor GUI drive 90/90 covering paragraph edit in Arabic and English, overflow handling, undo, and all prior editor checks; PyMuPDF verification OK; source viewer 40/40; toolbox 31/31; informational Windows Arabic OCR succeeded); main push CI [46464240415](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46464240415) also success; release [v0.6.0](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.6.0). Honest remaining limits: reflow stays inside the original paragraph column and does not continue onto the next page or wrap around a mid-paragraph image; tables, irregular columns, text on a path, and very loosely spaced lines may still be edited line by line; a two-line paragraph whose last line is almost as wide as the first may open as two lines; justified spacing may not match the original exactly; subset or unusual fonts fall back to bundled Amiri/Noto and the UI says so; CropBox crop; image clip/z-order may not be preserved; whiteout is visual only; redact rasterizes the whole page at 200 DPI; no cryptographic digital signatures; OCR is not turned into a reflowing article. The official Windows exe still bundles PyMuPDF (AGPL-3.0); Waraq's own code remains MIT. Ghostscript is still not used. Save still does not overwrite the opened file silently.
- Site download: `https://netsecatlas.com/downloads/WaraqPDF.exe` — HTTP/2 200, `application/octet-stream`, PE32+ x86-64 GUI, no `Location` redirect (`Server: GitHub.com` is Pages, not a redirect), SHA-256 `2ec390a87fc94c91a420fb8ef7a60385c6237cfe8754c67c7556c82a46248672`, 141,344,527 bytes; `sha256sum -c WARAQ_SHA256SUMS.txt` OK; the live file is identical to the official v0.6.0 release asset. Landing pages `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` are 200 HTML with `SoftwareApplication` JSON-LD (`softwareVersion` 0.6.0), a site download href, and an FAQPage (including a true-answer “free Acrobat alternative” item that still holds). Independent AR/EN copy describes reflow inside the original box and states the remaining limits; the old “no paragraph reflow” / “line-based, not a reflowing paragraph” wording is gone. Screenshots are from the v0.6.0 Windows tag run. Waraq stays under “Other Windows programs”; Atlas PDF stays listed.
- Pages deploy [46468952009](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46468952009) succeeded (build, Waraq v0.6.0 download step, all four sums checks, test:build-output, internal-links, content/SEO, hydration first try, deploy, IndexNow). Live Last-Modified: Mon, 30 Nov 2026 17:06:28 GMT (7:06pm Cairo).
- Live sitemap after #64: **784** canonical URLs (392 AR + 392 EN). Waraq locs have lastmod **2026-11-30**. Video-sitemap still **164** entries.
- Live crawl (`python3 /workspace/audit/crawl.py`) after #64: sitemap 200 / 784 locs, **871 checked**, **bad 0**.
- NetSec Atlas Tools hashes are unchanged and still match desktop-v2.2: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes). Atlas recorder zips still 5/5 vs `ATLAS_SHA256SUMS.txt`. Atlas BG Remover zip still `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837` (53,334,581 bytes).

## 30 November 2026 (Cairo, ≈ 16:06): Waraq PDF 0.5.0 on the site ([PR #62](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/62))

- **[#62](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/62), Waraq PDF 0.5.0:** watermarks (Arabic/English text or image, with opacity, rotation, page range, and placement over or behind the page), headers/footers with page numbers and Bates numbering, URL and go-to-page links, create/edit/delete of form fields (text, checkbox, radio, dropdown, empty signature placeholder), and bookmark outline editing including Arabic titles. Cryptographic digital signatures are **not** in this release (the visual stamp and the empty signature field are placeholders only). Upstream: waraq-pdf [PR #5](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/5) squash-merged as `ff70c66`. PR CI [46426751084](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46426751084) success (pytest 101 passed, 5 skipped; frozen-exe CLI 16/16; frozen-exe editor GUI drive 75/75 covering each new feature and all prior editor checks; PyMuPDF verification OK; source viewer 40/40; toolbox 31/31). Tag CI [46430839007](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46430839007) success with the same counts, plus informational Windows Arabic OCR; main push CI [46430831169](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46430831169) also success; release [v0.5.0](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.5.0). Marks and structure edits are applied with PyMuPDF on save after in-place text/image work, then re-saved with pikepdf. Honest limits already documented remain (no Word-like reflow, CropBox crop, possible font fallback, possible image clipping/z-order loss, visual-only whiteout, whole-page 200 dpi redaction, no crypto signatures). The official Windows exe still bundles PyMuPDF (AGPL-3.0); Waraq's own code remains MIT. Ghostscript is still not used. Save still does not overwrite the opened file silently.
- Site download: `https://netsecatlas.com/downloads/WaraqPDF.exe` — HTTP/2 200, `application/octet-stream`, PE32+ x86-64 GUI, no `Location` redirect (`Server: GitHub.com` is Pages, not a redirect), SHA-256 `7d1509edaa7df65619bc1fe94e81f85f03c8e829352ceb38eca76a27f872cb2f`, 141,316,392 bytes; `sha256sum -c WARAQ_SHA256SUMS.txt` OK; the live file is identical to the official v0.5.0 release asset. Landing pages `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` are 200 HTML with `SoftwareApplication` JSON-LD (`softwareVersion` 0.5.0), a site download href, and an FAQPage (including a true-answer Arabic “free Acrobat alternative” item). Independent AR/EN copy positions Waraq as a free Windows program that covers everyday tasks people often use paid editors such as Adobe Acrobat and Foxit PDF Editor for, without claiming affiliation, full feature parity, or using scare wording. Screenshots are from the v0.5.0 Windows tag run. Waraq stays under “Other Windows programs”; Atlas PDF stays listed.
- Pages deploy [46434619718](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46434619718) succeeded (build, Waraq v0.5.0 download step, all four sums checks, test:build-output, internal-links, content/SEO, hydration first try, deploy, IndexNow). Live Last-Modified: Mon, 30 Nov 2026 14:06:25 GMT (4:06pm Cairo).
- Live sitemap after #62: **784** canonical URLs (392 AR + 392 EN). Waraq locs have lastmod **2026-11-30**. Video-sitemap still **164** entries.
- Live crawl (`python3 /workspace/audit/crawl.py`) after #62: sitemap 200 / 784 locs, **871 checked**, **bad 0**.
- NetSec Atlas Tools hashes are unchanged and still match desktop-v2.2: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes). Atlas recorder zips still 5/5 vs `ATLAS_SHA256SUMS.txt`. Atlas BG Remover zip still `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837` (53,334,581 bytes).

## 30 November 2026 (Cairo, ≈ 14:57): Waraq PDF 0.4.0 on the site ([PR #60](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/60))

- **[#60](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/60), Waraq PDF 0.4.0:** true in-place text editing, content-image editing, a stronger page organizer, and find-and-replace. Upstream: waraq-pdf [PR #4](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/4) squash-merged as `5979498`; first PR CI [46416383431](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46416383431) failed on two unit tests that hardcoded a Linux box font path, then [46416744700](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46416744700) succeeded after the path fix. Tag CI [46420026978](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46420026978) success (pytest 92 passed, 5 skipped; frozen-exe CLI 16/16; frozen-exe editor GUI drive 54/54 including in-place text and content-image delete; PyMuPDF verification OK with annots Circle, FreeText, Highlight, Ink, Square, Stamp, Text; source viewer 40/40; toolbox 31/31; informational Windows Arabic OCR also succeeded); main push CI [46420005761](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46420005761) also success; release [v0.4.0](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.4.0). On save, edit-text removes the original glyphs (PyMuPDF text-only redaction) and writes the new run with `insert_textbox` and Arabic shaping — not a white cover. Existing content images can be moved, replaced or deleted. The organizer supports drag-reorder, insert blank or from another PDF, extract, and CropBox crop. Find can replace or replace-all. Honest limits: no Word-like paragraph reflow; subset or unusual fonts often cannot be reused (bundled Amiri/Noto, and the UI says so); crop is CropBox only; image clipping or z-order may not be preserved; this release does not add form-field creation, links, headers/footers/watermarks/Bates, bookmark editing, cryptographic signatures, or OCR-to-reflowing-text. The official Windows exe bundles PyMuPDF (AGPL-3.0) for these edits; Waraq's own code remains MIT. Ghostscript is still not used. Save still does not overwrite the opened file silently.
- Site download: `https://netsecatlas.com/downloads/WaraqPDF.exe` — HTTP/2 200, `application/octet-stream`, PE32+ x86-64 GUI, no `Location` redirect (`Server: GitHub.com` is Pages, not a redirect), SHA-256 `42c8a580959f969b914521236ee8c27847ff447792996086d8f87ec9f4654be6`, 141,279,545 bytes; `sha256sum -c WARAQ_SHA256SUMS.txt` OK. Landing pages `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` are 200 HTML with `SoftwareApplication` JSON-LD (`softwareVersion` 0.4.0) and the site download href, not a GitHub release URL. Independent AR/EN copy; no leftover cover-and-replace claim. Screenshots are from the v0.4.0 Windows tag run. Waraq stays under “Other Windows programs”; Atlas PDF stays listed.
- Pages deploy [46423131236](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46423131236) succeeded (build, all four sums checks including the new Waraq v0.4.0 step, test:build-output, internal-links, content/SEO, hydration, deploy, IndexNow). Live Last-Modified: Mon, 30 Nov 2026 12:57:36 GMT (2:57pm Cairo).
- Live sitemap after #60: **784** canonical URLs (392 AR + 392 EN). Waraq locs still have lastmod **2026-11-30**. Video-sitemap still **164** entries.
- Live crawl (`python3 /workspace/audit/crawl.py`) after #60: sitemap 200 / 784 locs, **871 checked**, **bad 0**.
- NetSec Atlas Tools hashes are unchanged and still match desktop-v2.2: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes); `sha256sum -c SHA256SUMS.txt` OK. Atlas recorder zips still 5/5 vs `ATLAS_SHA256SUMS.txt`. Atlas BG Remover zip still `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837` (53,334,581 bytes); `sha256sum -c ATLAS_BG_SHA256SUMS.txt` OK.

## 30 November 2026 (Cairo, ≈ 14:17): Article titles, meta, FAQ schema and dateModified live ([PRs #57](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/57)–[#58](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/58))

- **Why:** the site owner reviewed Google Search Console and reported high impressions on articles. Article work had been paused; this unpauses improvement of existing articles. No Search Console export was available, so no impressions, queries or rankings are invented.
- **[#57](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/57):** audit of all 135 bilingual articles, then safe high-value fixes. Shortened 43 English and 13 Arabic titles that were ≥70 characters (example: `Endpoint Security and Vulnerability Management: The Complete Guide to Hardening, EDR and Patching` → `Endpoint Security: The Complete Guide to Hardening, EDR and Patching`; Arabic TLS title shortened to `تشخيص أخطاء شهادات TLS باستخدام openssl s_client`). Tightened 95 English excerpts to 110–160 characters and 7 Arabic excerpts. Added independent Arabic `## الأسئلة الشائعة` sections to the 93 articles that lacked them. FAQPage JSON-LD is emitted only where real Q&A already exists. `dateModified` and `article:modified_time` come from the git commit that last changed that slug, not the build clock. 21 articles now link to matching `/tools/…` pages. Three older articles received missing `contentType` / status fields. Tool landing pages were not edited.
- **[#58](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/58):** retry Chrome profile `rmSync` after hydration so a 20/20 pass is not failed by `ENOTEMPTY`. The first Pages run for #57 ([46415961221](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46415961221)) had already logged `ok` on every sample page, including the updated 2FA titles, then failed in cleanup.
- Pages deploy [46416674534](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46416674534) succeeded (build, sums, test:build-output, internal-links, phase7/8, seo-prerender, hydration, deploy, IndexNow). Live Last-Modified: Mon, 30 Nov 2026 12:17:23 GMT (2:17pm Cairo).
- Live sitemap still **784** canonical URLs (392 AR + 392 EN). Changed articles have lastmod **2026-11-30** (258 article URLs / 129 slugs). Six untouched articles kept earlier lastmods (2026-11-19, 11-28 or 11-29). Video-sitemap still **164** entries.
- Live crawl of all 784 sitemap locs: 782 HTTP 200 on the first pass; two transient 503s (`/ar/article/2fa-practical-guide`, `/ar/comparison/qualys-vs-nessus`) were HTTP 200 on immediate retry. Zero 404s.
- Next: a Search Console Pages and Queries export for the last 3 months would show which URLs have high impressions and weak CTR, so further title or body work can follow evidence. Expanding thin articles stays a later pass.

## 30 November 2026 (Cairo, ≈ 07:46): Waraq PDF 0.3.0 on the site ([PR #55](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/55))

- **[#55](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/55), Waraq PDF 0.3.0:** safer editor save and a frozen-exe editor drive. Upstream: waraq-pdf [PR #3](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/3) squash-merged as `07a8e22`; tag CI [46357849100](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46357849100) success (pytest 82 passed, 5 skipped; frozen-exe CLI 16/16; frozen-exe editor GUI drive 47/47; PyMuPDF verification OK with annots Circle, FreeText, Highlight, Ink, Square, Stamp, Text; source viewer 39/39; toolbox 31/31; informational Windows Arabic OCR also succeeded); release [v0.3.0](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.3.0). The editor already existed in 0.2; 0.3.0 documents it honestly and stops Save/Ctrl+S from silently overwriting the opened file (Save As to `name-edited.pdf` until a new path exists; choosing the original path requires confirmation). In-place reflowing text edit is not claimed: edit-text is cover-and-replace only (old text stays under a white box; use redaction to remove it).
- Site download: `https://netsecatlas.com/downloads/WaraqPDF.exe` — HTTP 200, `application/octet-stream`, PE32+ x86-64 GUI, no GitHub redirect, SHA-256 `74018c1cc140368e450a24e3e2f37d160cb84057fa6df775a63c893cae5a17a0`, 60,898,501 bytes; `sha256sum -c WARAQ_SHA256SUMS.txt` OK. Landing pages `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` are 200 HTML with `SoftwareApplication` JSON-LD (`softwareVersion` 0.3.0) and the site download href, not a GitHub release URL. Editor screenshots are from the v0.3.0 Windows tag run, including a real English editor capture. Waraq stays under “Other Windows programs”; Atlas PDF stays listed.
- Pages deploy [46361144336](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46361144336) succeeded on rerun (build, all four sums checks, test:build-output, internal-links, phase7/8, seo-prerender, hydration, deploy, IndexNow). The first attempt of the same run failed only in hydration cleanup (`ENOTEMPTY` removing the Chrome profile) after every sample page, including both Waraq landings, had already logged `ok`. Live Last-Modified: Mon, 30 Nov 2026 05:46:22 GMT (07:46am Cairo).
- Live sitemap after #55: **784** canonical URLs (392 AR + 392 EN). Waraq and BG Remover locs have lastmod **2026-11-30**. Video-sitemap still **164** entries.
- Live crawl (`python3 /workspace/audit/crawl.py`) after #55: sitemap 200 / 784 locs, **871 checked**, redirect_stubs **0**. One transient HTTP 503 on the existing page `/ar/video/wireshark-arabic-explained` (not introduced by this change); immediate retries were HTTP 200.
- NetSec Atlas Tools hashes are unchanged and still match desktop-v2.2: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes); `sha256sum -c SHA256SUMS.txt` OK. Atlas recorder zips still 5/5 vs `ATLAS_SHA256SUMS.txt`. Atlas BG Remover zip still `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837` (53,334,581 bytes); `sha256sum -c ATLAS_BG_SHA256SUMS.txt` OK.

## 30 November 2026 (Cairo, ≈ 06:15): Separate Windows programs on the site — Atlas zips, Waraq PDF, Atlas BG Remover ([PRs #51](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/51)–[#53](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/53))

- **Goal:** keep NetSec Atlas Tools frozen at 2.2.0 / 29 tools (no new `desktop-v*` tag, `NetSecAtlasTools.exe` unchanged) and publish remaining ordinary tools as separate Windows programs, with direct site downloads. No new articles. Browser tools were not rebuilt. netsecatlas-apps was left as-is. Search Console stays skipped. Atlas Subtitles, Image Enhancer, Audio Cleaner, and Voice Typing stay deferred.
- **[#51](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/51):** host the five already-published Atlas recorder zips from `atlas-recorders` v2.3 at `https://netsecatlas.com/downloads/` and point `/tools` at those URLs, not GitHub. Sums are in `ATLAS_SHA256SUMS.txt`, checked separately from NetSec `SHA256SUMS.txt`. Live `sha256sum -c` of all five zips is still OK after #53.
- **[#52](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/52), Waraq PDF 0.2.1:** Windows-tested frozen exe (waraq-pdf run [46346520631](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46346520631); release [v0.2.1](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.2.1)). Site download: `https://netsecatlas.com/downloads/WaraqPDF.exe` — HTTP 200, `application/octet-stream`, PE32+ x86-64 GUI, no GitHub redirect, SHA-256 `2486a9bc22f4f241aafe1c64623a86ea717f60c9a3c1a7e966a51930954b0239`, 49,976,723 bytes; `sha256sum -c WARAQ_SHA256SUMS.txt` OK. Landing pages `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` are 200 HTML with `SoftwareApplication` JSON-LD and the site download href, not a GitHub release URL. Pages deploy [46348593209](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46348593209) succeeded; re-checked live after #53.
- **[#53](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/53), Atlas BG Remover 0.1.1:** `--selftest` is a headless engine check only and was not treated as enough. Windows CI on the frozen onedir exe (tag run [46350314690](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover/actions/runs/46350314690); release [v0.1.1](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover/releases/tag/v0.1.1)): pytest 43 passed, 1 skipped; `--selftest` OK; GUI start OK; in-process `--gui-drive` **42/42** (add files/folders, drag-and-drop, Arabic names, preview, settings, batch, bad file must not stop the batch, never-overwrite, cancel, AR/EN UI, screenshots). Site download: `https://netsecatlas.com/downloads/Atlas_BG_Remover_Win.zip` — HTTP 200, `application/x-zip-compressed`, Zip archive, no GitHub redirect, SHA-256 `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837`, 53,334,581 bytes; `sha256sum -c ATLAS_BG_SHA256SUMS.txt` OK. Landing pages `/ar/tools/atlas-bg-remover` and `/en/tools/atlas-bg-remover` are 200 HTML with `SoftwareApplication` JSON-LD and the site zip href. Both programs sit under “Other Windows programs” on `/tools`, outside NetSec Atlas Tools; Atlas PDF stays listed. Pages deploy [46351324985](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46351324985) succeeded (build, all four sums checks, test:build-output, internal-links, phase7/8, seo-prerender, hydration, deploy, IndexNow). Live Last-Modified: Mon, 30 Nov 2026 04:11:14 GMT (06:11am Cairo).
- Live sitemap after #53: **784** canonical URLs (392 AR + 392 EN). Waraq and BG Remover locs have lastmod **2026-11-30**. Video-sitemap still **164** entries, no program pages in it.
- Live crawl (`python3 /workspace/audit/crawl.py`) after #53: sitemap 200 / 784 locs, **871 checked, bad 0, redirect_stubs 0**.
- NetSec Atlas Tools hashes are unchanged and still match desktop-v2.2: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes, PE32+ x86-64), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes, PE32+ ARM64); `sha256sum -c SHA256SUMS.txt` OK. `ATLAS_SHA256SUMS.txt` still 5/5 OK.


## 29 November 2026 (Cairo, ≈ 23:10): Tool landing pages and NetSec Atlas Tools 2.2 ([PRs #44](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/44)–[#48](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/48))

- **Goal:** every current NetSec Atlas Tools desktop tool gets an indexable `/ar/tools/<id>` and `/en/tools/<id>` page, and the four old `/tools/...` URLs become useful again. No new articles. Browser tools were not rebuilt. netsecatlas-apps was not archived. Search Console stays skipped.
- **58** tool landing pages (29 tools × AR/EN). `/tools` stays the program hub; historical `/tools#anchor` bookmarks still work on the hub and resolve to `/tools/<id>` from videos and playlists.
- [desktop-v2.2](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.2) shipped 29 November 22:47 Cairo after green Windows CI on `windows-latest` and `windows-11-arm`: **89** unit tests, **45** FlaUI UI tests, and a launch smoke test. Tag is on `3873871` (#46). The program on the site is **2.2.0** / 29 tools, with `SoftwareApplication` JSON-LD and direct downloads from `https://netsecatlas.com/downloads/` (SHA-256 on the page; users are not sent to GitHub). Live files match `SHA256SUMS.txt`: x64 `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f` (61,860,576 bytes), arm64 `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733` (58,012,980 bytes). The `desktop-ci` run on the #48 push to main (46309319675) stayed green and the release job **did not** publish a second release (tag-only).
- New tools: SPF Record Analyzer and DMARC Record Analyzer (Admin & email). DNS TXT lookup of the domain the user types, plus offline parse-and-explain in Arabic and English; no API key.
- Sitemap is now **780** URLs (390 AR + 390 EN); video-sitemap stays **164**. Redirect-only URLs stay out of the sitemap. IndexNow ran on the #48 Pages deploy (run 46309319862, 22:59 Cairo).
- Live crawl after #48: **846/846 HTTP 200**, 0 broken. After #45 a first crawl found 24 404s from historical tool anchors treated as paths; #47 fixed them (recrawl 842/842), and the #48 recrawl is 846/846.
- After graph (390 indexable URLs per language): 0 orphans, 0 near-orphans, 0 pages below 3 contextual inbound, max click depth **3**, 0 unreachable.
- Hydration CI is **20/20** (was 18; `/ar/tools/subnet` and `/en/tools/subnet` were added to the sample set). Passed locally and on the Pages deploy.
- **Four old URLs:** GitHub Pages cannot emit HTTP 301/302. Redirects are prerendered **200** stubs with `rel=canonical`, instant meta refresh, and `location.replace` — not a soft 200 of the wrong page. `/tools/vlsm-subnet-calculator` → `/ar|en/tools/vlsm`; `/tools/ip-range-to-cidr-wildcard` → `/ar|en/tools/range`. `/ar/tools/spf-record-analyzer` and `/en/...` (and the DMARC equivalents) are the real product pages. Unprefixed `/tools/spf-record-analyzer` and `/tools/dmarc-record-analyzer` are locale-default stubs to the Arabic page, the same pattern as other unprefixed routes. In-content article links no longer point at `vlsm-subnet-calculator` or `ip-range-to-cidr-wildcard` (they use `/tools/vlsm` and `/tools/range`); SPF/DMARC articles keep the useful slugs.
- Lighthouse mobile, median of 3, 29 November ≈ 23:10 Cairo, vs after #42 (≈ 04:15 on 28 November). Accessibility 100, SEO 100 and best-practices 100 on every one of the ten pages and on both sample tool pages. **All ten pages are 85+.** Best-practices is 100 in the lab because AdSense waits for input or 30s; real users who interact still get ads. Honest regressions that stay above 85: Article EN **95→90** (LCP 2.7s → 3.2s) and `/tools` EN **97→92** (LCP improved to ≈1.0s). Tool-page accessibility was 96 in a 22:42 Cairo run before #48 (`link-in-text-block` on the program name); the persistent underline in #48 brought it to 100. That earlier run is not the after score.

| Page | After #42 (runs) | After #48 (runs) | LCP #42 → #48 |
|---|---|---|---|
| Home AR | **91** (86 / 91 / 91) | **95** (95 / 93 / 95) | 3.2s → 2.9s |
| Home EN | **88** (95 / 88 / 88) | **93** (97 / 93 / 93) | 3.1s → 2.9s |
| Article AR | **88** (88 / 88 / 87) | **91** (87 / 91 / 96) | 3.5s → 3.2s |
| Article EN | **95** (95 / 96 / 89) | **90** (91 / 90 / 89) | 2.7s → 3.2s |
| Video AR | 89 (87 / 93 / 89) | 92 (89 / 92 / 92) | 3.1s → 3.2s |
| Video EN | 91 (91 / 91 / 95) | 94 (92 / 94 / 95) | 3.1s → 3.0s |
| `/tools` AR | 97 (98 / 96 / 97) | **100** (97 / 100 / 100) | 2.1s → 1.1s |
| `/tools` EN | 97 (97 / 97 / 97) | **92** (92 / 92 / 96) | 2.1s → 1.0s |
| Alternatives AR | 97 (97 / 97 / 98) | **100** (100 / 100 / 99) | 2.1s → 1.0s |
| Alternatives EN | 97 (97 / 98 / 97) | **99** (99 / 100 / 99) | 2.1s → 0.9s |
| `/tools/subnet` AR | — (did not exist) | **100** (98 / 100 / 100), a11y 100 | LCP 1.1s |
| `/tools/subnet` EN | — (did not exist) | **97** (96 / 100 / 97), a11y 100 | LCP 0.9s |



## 28 November 2026 (Cairo, ≈ 04:15): Internal linking, topic hubs, and orphan CI ([PR #42](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/42))

- **Goal:** every indexable page has ≥3 contextual inbound links (links inside `<main>`, excluding nav/footer/sitemap) and click depth ≤3 from home. No new articles.
- Topic hubs at `/topic/:id` for the 25 taxonomy topics that have content. Sitemap is now **722** URLs (361 AR + 361 EN); video-sitemap stays **164**.
- Visible breadcrumbs and JSON-LD `BreadcrumbList` on every page type. Tag/topic-driven related blocks link articles, videos/playlists, desktop tools (`/tools#anchor`), alternatives, comparisons and vendors so new content links itself.
- Home, categories and domain pages now link `/categories` and `/domain/*` (those four URLs were previously unreachable even via nav/footer). Legal pages cross-link in the body. Comparisons and vendors use an adjacent wrap plus related links.
- Short bilingual linking sentences connect older articles with the batch-10 set where the topics are actually related (VLAN ↔ CIDR/STP, Windows events ↔ lockout 4740, PowerShell guide ↔ network commands, and similar pairs).
- CI: `test:internal-links` builds a graph from `dist` and fails on new orphans (0–1 contextual inbound, home exempt) or all-links depth >3. Hooked into `deploy-pages.yml`. Hydration stayed 18/18.
- Live crawl after deploy: **740/740 HTTP 200**, 0 broken (722 sitemap + 18 extra same-origin links).
- After graph (361 indexable URLs per language): 0 orphans, 0 near-orphans, 0 pages below 3 inbound (were 7 / 91 / 102). Max click depth **3**, 0 unreachable (were 4).
- Lighthouse mobile, median of 3, 28 November ≈ 04:15 Cairo, vs after #39 (≈ 03:20). Accessibility 100 and SEO 100 on every page. **All ten pages are 85+.** Best-practices is 100 in this run because AdSense waits for input or 30s; real users who interact still get ads. Home EN fell to **88** (was 92) and Article AR to **88** (was 93); both stay above 85. Article EN rose to **95**.

| Page | After #39 (runs) | After #42 (runs) | LCP #39 → #42 |
|---|---|---|---|
| Home AR | **91** (92 / 90 / 91) | **91** (86 / 91 / 91) | 3.1s → 3.2s |
| Home EN | **92** (91 / 92 / 94) | **88** (95 / 88 / 88) | 2.9s → 3.1s |
| Article AR | **93** (93 / 93 / 92) | **88** (88 / 88 / 87) | 3.1s → 3.5s |
| Article EN | **92** (92 / 92 / 95) | **95** (95 / 96 / 89) | 3.0s → 2.7s |
| Video AR | 92 (89 / 92 / 94) | 89 (87 / 93 / 89) | 3.0s → 3.1s |
| Video EN | 94 (94 / 94 / 93) | 91 (91 / 91 / 95) | 2.9s → 3.1s |
| `/tools` AR | 97 (97 / 97 / 98) | 97 (98 / 96 / 97) | 2.0s → 2.1s |
| `/tools` EN | 98 (98 / 99 / 98) | 97 (97 / 97 / 97) | 2.0s → 2.1s |
| Alternatives AR | 98 (98 / 98 / 98) | 97 (97 / 97 / 98) | 2.0s → 2.1s |
| Alternatives EN | 97 (97 / 97 / 98) | 97 (97 / 98 / 97) | 2.1s → 2.1s |


## 28 November 2026 (Cairo, ≈ 03:20): Recover Home LCP after App hydration ([PR #39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39))

- **Goal:** get Home AR back to 85+ (ideally 90+) and recover Home EN toward 94, keeping `hydrateRoot` of the real `<App />` tree. No first-input swap.
- Stopped preloading `HomeComparisons` before hydration so the home LCP image no longer contends with the 214KB comparisons catalog. The island stays `React.lazy`; the prerendered HTML remains until the chunk loads.
- The home island now ships only the three visible cards (`src/content/home-comparisons.json`, ~15KB gzip 5.5KB) instead of the full catalog. A generator + test keep the slice in sync. `/comparisons` still uses the full data.
- AdSense loads on first user input, or after 30s as a last resort. Removed `requestIdleCallback`, which was firing immediately in lab tools after hydration and inflating TBT.
- Hydration CI: 18/18 passed locally and on the Pages deploy, zero mismatches or console errors.
- Live crawl: **690/690 HTTP 200**, 0 broken. Sitemap still 672 URLs; video-sitemap still 164 entries.
- Lighthouse mobile, median of 3, 28 November ≈ 03:20 Cairo, vs after #37 (≈ 03:00) and after #34 (≈ 02:06). Accessibility 100 and SEO 100 on every page. **All ten pages are 85+.** Home AR **91** (92 / 90 / 91), Home EN **92** (91 / 92 / 94). Best-practices is 100 in this run because AdSense no longer loads during the lab audit (it waits for input or 30s); real users who interact still get ads.

| Page | After #34 (runs) | After #37 (runs) | After #39 (runs) | LCP #37 → #39 |
|---|---|---|---|---|
| Home AR | **93** (92 / 93 / 94) | **84** (84 / 89 / 82) | **91** (92 / 90 / 91) | 3.5s → 3.1s |
| Home EN | 94 (81 / 96 / 94) | **86** (86 / 87 / 85) | **92** (91 / 92 / 94) | 3.7s → 2.9s |
| Article AR | **92** (92 / 92 / 94) | **93** (93 / 89 / 93) | **93** (93 / 93 / 92) | 3.0s → 3.1s |
| Article EN | **96** (96 / 95 / 96) | **95** (96 / 95 / 92) | **92** (92 / 92 / 95) | 2.7s → 3.0s |
| Video AR | 94 (94 / 97 / 94) | 94 (97 / 90 / 94) | 92 (89 / 92 / 94) | 2.9s → 3.0s |
| Video EN | 94 (93 / 96 / 94) | 92 (91 / 94 / 92) | 94 (94 / 94 / 93) | 2.7s → 2.9s |
| `/tools` AR | 95 (95 / 95 / 98) | 94 (94 / 97 / 94) | 97 (97 / 97 / 98) | 2.2s → 2.0s |
| `/tools` EN | 98 (99 / 96 / 98) | 96 (98 / 96 / 94) | 98 (98 / 99 / 98) | 2.1s → 2.0s |
| Alternatives AR | 98 (98 / 93 / 98) | 98 (98 / 98 / 98) | 98 (98 / 98 / 98) | 2.0s → 2.0s |
| Alternatives EN | 97 (98 / 96 / 97) | 97 (97 / 98 / 95) | 97 (97 / 97 / 98) | 2.2s → 2.1s |

## 28 November 2026 (Cairo, ≈ 02:47): Prerender the real `<App />` tree and hydrateRoot

- **Goal:** prerender the real `<App />` tree per route and `hydrateRoot` so markup matches, with no simplified-tree swap and no wait for first input. Articles remain paused; netsecatlas-apps is unchanged.
- Production prerender now calls `renderToPipeableStream(<App />)` (`ssrPath` / `ssrSearch`, `onAllReady`) via a Vite SSR bundle (`dist/ssr/entry-server.js`). Article bodies are inlined as `window.__NSS_DATA__`. The client preloads the matching lazy route chunk, then `hydrateRoot`s `#root[data-hydrate="app"]`.
- Removed the first-input swap from `main.tsx`. Theme, language, and link hrefs are SSR-safe: the first paint uses the default theme and the URL language; `localStorage` applies after hydration.
- SEO injection (title, meta, canonical, hreflang, JSON-LD) is unchanged. `sitemap.xml` is still 672 URLs and `video-sitemap.xml` is still 164 entries; RSS generation is unchanged. Search stays noindex. GitHub Pages `404.html` is a complete NotFound tree without `hydrateRoot` (one file is served for every missing path, AR or EN). Hydrated noindex samples live at `/ar/__404__` and `/en/__404__`.
- New `pnpm test:hydration` check: after a production build, serves `dist/public`, loads AR and EN samples of home, article, comparison, video, playlist, `/tools`, alternatives, search, and 404 in headless Chrome, and fails on hydration mismatches or console errors. Local run: 18/18 passed, zero mismatches.
- Live verify after deploy (28 November ≈ 03:00 Cairo): crawl **690/690 HTTP 200**, 0 broken (672 sitemap URLs plus 18 extra same-origin links from the fuller App tree; previously 682/682 after #34). `sitemap.xml` is still 672 URLs and `video-sitemap.xml` is still 164 entries. The hydration check also passed on GitHub Actions during the Pages deploy.
- Screenshots of the complete App tree before any input: `/workspace/screenshots/app-ssr/home-ar-before-input.png` and `/workspace/screenshots/app-ssr/article-ar-before-input.png`.
- Lighthouse mobile, median of 3, 28 November ≈ 03:00 Cairo, vs post-#34 (≈ 02:06). Accessibility 100, SEO 100, best-practices 79 on every page.

| Page | After #34 (runs) | After #37 (runs) | LCP #34 → #37 |
|---|---|---|---|
| Home AR | **93** (92 / 93 / 94) | **84** (84 / 89 / 82) | 2.9s → 3.5s |
| Home EN | 94 (81 / 96 / 94) | **86** (86 / 87 / 85) | 2.7s → 3.7s |
| Article AR | **92** (92 / 92 / 94) | **93** (93 / 89 / 93) | 2.9s → 3.0s |
| Article EN | **96** (96 / 95 / 96) | **95** (96 / 95 / 92) | 2.7s → 2.7s |
| Video AR | 94 (94 / 97 / 94) | 94 (97 / 90 / 94) | 2.5s → 2.9s |
| Video EN | 94 (93 / 96 / 94) | 92 (91 / 94 / 92) | 2.8s → 2.7s |
| `/tools` AR | 95 (95 / 95 / 98) | 94 (94 / 97 / 94) | 2.0s → 2.2s |
| `/tools` EN | 98 (99 / 96 / 98) | 96 (98 / 96 / 94) | 2.0s → 2.1s |
| Alternatives AR | 98 (98 / 93 / 98) | 98 (98 / 98 / 98) | 2.0s → 2.0s |
| Alternatives EN | 97 (98 / 96 / 97) | 97 (97 / 98 / 95) | 2.2s → 2.2s |

- Honest miss: **Home AR is below the 85+ bar** (median **84**). Home EN stayed 85+ but dropped 8 points (86 vs 94). Lighthouse now measures the hydrated App (JS + hydration) instead of the frozen simplified prerender that #34 kept on screen until first input. Recovering Home AR (without bringing the first-input swap back) is leftover in the current phase.

## 28 November 2026 (Cairo, ≈ 02:06): Home AR and article pages to Lighthouse 85+ ([PRs #32](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/32)–[#34](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/34))

- **Goal:** get Home AR, Article AR (`2fa-practical-guide`) and Article EN to 85+ on Lighthouse mobile (median of 3) without regressing the other seven pages from the post-#29 run.
- **Diagnosis (post-#29 traces):** LCP on those three pages was the React Unsplash hero, with 3.5–5.0s of render delay. The prerender-to-React swap (6s fallback + lazy `Home`/`ArticleDetail`) retargeted LCP to a new `<img>`. Home also had no featured-image preload; the article preload did not match the sized `srcset`. One ~23KB (gzip) stylesheet was render-blocking. Document TTFB was only 10–70ms. Full `renderToString(<App />)` + `hydrateRoot` was not done: the prerender is still a simplified crawlable tree, so hydration would mismatch.
- **#32:** faster swap (2.5s last resort, reveal on `h1`/`img`), matching `imagesrcset`/`imagesizes` preloads including the home featured hero, Unsplash preconnect, inlined CSS when the file exists, route-only `modulepreload` of Home/ArticleDetail (they stay `lazy` so other pages do not get a larger entry), AdSense idle timeout 10s, language-specific font preloads only.
- **#33 (after #32 still showed ~6.5s LCP):** Home no longer waits on the 210KB comparisons chunk; ArticleDetail paints the hero from the article index immediately and lazy-loads body/markdown/videoLibrary. Observed filmstrips already showed the React home by ~750ms, but **simulated** LCP stayed at ~6.5s because the swap still created a new LCP image.
- **#34:** keep the prerendered tree on screen as the LCP element (home `<h1>`, or the article hero image). Swap to the live React tree on first user input once the route has committed, with a 30s last-resort timeout. Until that input, visitors see the crawlable prerender (a simpler home listing; the article hero is already in that HTML).
- **Live checks after #34** (deploy [46085375552](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46085375552), 28 Nov ≈ 02:00–02:06 Africa/Cairo): sitemap still **672** URLs, video-sitemap still **164** entries. Re-crawl: **682/682 HTTP 200, 0 broken**. a11y 100, SEO 100, best-practices 79 (AdSense cookies) on every page.

  | Page | After #29 (runs) | After #34 (runs) | LCP before → after |
  |---|---|---|---|
  | Home AR | 75 (76 / 75 / 75) | **93** (92 / 93 / 94) | 6.9s → 2.9s |
  | Home EN | 97 (95 / 97 / 98) | 94 (81 / 96 / 94) | 2.2s → 2.7s |
  | Article AR | 75 (76 / 75 / 75) | **92** (92 / 92 / 94) | 6.5s → 2.9s |
  | Article EN | 72 (72 / 75 / 72) | **96** (96 / 95 / 96) | 6.5s → 2.7s |
  | Video AR | 96 (97 / 95 / 96) | 94 (94 / 97 / 94) | 2.5s → 2.5s |
  | Video EN | 95 (95 / 96 / 90) | 94 (93 / 96 / 94) | 2.6s → 2.8s |
  | /tools AR | 98 (97 / 98 / 98) | 95 (95 / 95 / 98) | 2.0s → 2.0s |
  | /tools EN | 98 (99 / 98 / 97) | **98** (99 / 96 / 98) | 2.2s → 2.0s |
  | Alternatives AR | 98 (98 / 98 / 98) | **98** (98 / 93 / 98) | 2.0s → 2.0s |
  | Alternatives EN | 98 (98 / 98 / 97) | 97 (98 / 96 / 97) | 2.2s → 2.2s |

- The 85+ goal is met on the three target pages. Four of the other seven pages dropped 1–3 points versus post-#29 (Home EN includes a noisy 81 run with TBT 420ms; /tools AR had CLS 0.085 on two of three runs). `/tools` EN and Alternatives AR held at 98. Full App `hydrateRoot` remains a follow-up.


## 27 November 2026 (Cairo, evening): mobile performance work and video library expansion ([PR #29](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/29))

- **Lighthouse mobile before (live 2.1 site, median of 3, 27 Nov evening, Africa/Cairo).** Performance is noisy because of CLS; medians: Home AR 71 (runs 72/56/71), Home EN 72 (91/72/71), Article AR 62 (71/62/61), Article EN 54 (75/54/53), Video AR 80 (80/77/80), Video EN 68 (86/68/68), /tools AR 59 (91/59/56), /tools EN 72 (94/72/51), Alternatives AR 84 (84/85/84), Alternatives EN 72 (73/72/64). Accessibility 100, SEO 100, best-practices 79 on every page. Compared with the 2.0 single-run baseline, several pages are still below it (especially /tools AR and Alternatives EN). After scores will be measured on the live site once this ships; success is not claimed until no page is below its 2.0 performance baseline.
- **Performance changes in this build:** self-hosted Cairo and Inter woff2 subsets (SIL OFL) with language-specific preloads, `font-display: optional`, and metric fallbacks; Google Fonts removed from the critical path; AdSense (`ca-pub-9572691438076734`) loads on first interaction or `requestIdleCallback` (4s timeout); prerender swap no longer uses `display:none`; `hydrateRoot` is used when `#root[data-hydrate="app"]` is present (full App markup hydration is still a follow-up because today's prerender is a simplified crawlable tree); LCP image preload on article and video prerender pages. Routes were already code-split with `React.lazy`.
- **Videos: 60 → 82 in 7 → 10 playlists.** Every new and existing YouTube ID was checked with `https://www.youtube.com/oembed` (HTTP 200). New playlists: `wifi-wireless` (5; Cisco + Professor Messer), `tls-certificates` (5; Computerphile + Professor Messer), `subnetting` (7-part Practical Networking Subnetting Mastery, plus the official YouTube playlist). Additions to existing playlists: official SharkFest Wireshark 4.0 with Gerald Combs and Grow with Google DNS (`network-fundamentals` 11→13); Microsoft Windows At Work LAPS sessions and Computerphile passkeys (`identity-active-directory` 7→10). FortiGate, Palo Alto and VPN stay in `firewalls-vpn`. No thin Windows-only or pfSense playlist (too few verified official videos to meet the five-video playlist minimum).
- **Video pages:** unique AR/EN descriptions, VideoObject JSON-LD, a related article and/or a `/tools#…` link (desktop tool anchors added). Hub filters: topic, vendor/channel, language, and search. Playlist pages and a “Watch next” card plus a playlist sidebar. Stale SPF/DMARC web-tool IDs removed from the email playlist (those tools were removed earlier); the Email Header Analyzer in NetSec Atlas Tools is linked instead.
- **Sitemaps and live crawl** (after deploy, 27 Nov ≈ 22:54 Cairo): live `sitemap.xml` has **672** URLs; live `video-sitemap.xml` has **164** `<video:video>` entries (82×2). Re-crawl of 672 sitemap URLs plus 10 extra internal links: **682/682 HTTP 200, 0 broken**. Deploy run: [46066625878](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46066625878).
- **Tests:** typecheck, production build, and the full `runtests.sh` suite (including phase7, sitemap, prerender, arabic integrity) passed locally. The GitHub Pages build job (content and SEO checks included) was green.
- **Lighthouse mobile after (live site after #29, median of 3, 27 Nov ≈ 23:00 Cairo), vs 2.0 baseline → 2.1-before median → after:** all ten pages are above their 2.0 performance baseline; median CLS is 0 everywhere; a11y 100, SEO 100, best-practices 79 (AdSense cookies). The soft 85+ target is missed on Home AR (75), Article AR (75) and Article EN (72), where LCP is still about 6.5s.

  | Page | 2.0 | Before (2.1 median) | After |
  |---|---|---|---|
  | Home AR | 68 | 71 | **75** |
  | Home EN | 73 | 72 | **97** |
  | Article AR | 65 | 62 | **75** |
  | Article EN | 53 | 54 | **72** |
  | Video AR | 79 | 80 | **96** |
  | Video EN | 69 | 68 | **95** |
  | /tools AR | 77 | 59 | **98** |
  | /tools EN | 77 | 72 | **98** |
  | Alternatives AR | 90 | 84 | **98** |
  | Alternatives EN | 93 | 72 | **98** |


## 27 November 2026 (Cairo): NetSec Atlas Tools 2.1 released and site polish ([PR #26](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/26), release [desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1))

- **Desktop 2.1** (nine new tools, 18 → 27). Chosen tools and reasons are in `docs/ROADMAP.md#phase-2-1`. Public endpoints only (rdap.org, ipify, ipwho.is); reputation uses local hashes and public VirusTotal/urlscan links (nothing uploaded, no API key). JWT decode only (signatures are not verified). Startup viewer is read-only.
- **Windows CI (both architectures, required before the tag):** unit tests **79/79**, FlaUI UI tests **42/42** (every tool, including the nine new ones), plus the launch smoke test. PR runs [46039605585](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46039605585) and [46039573813](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46039573813) were green; the tag run [46040551674](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46040551674) was green and created the release. Screenshots: `/workspace/screenshots` and a stable copy in `/workspace/screenshots-v21` (78 PNGs per architecture).
- **Live downloads verified** (27 Nov, Africa/Cairo): `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` (61,842,968 bytes, SHA-256 `959ad379806d0cb8c40ae76b726cab82cf11eb35bd4fea85000dbef7eda02c1b`) and `NetSecAtlasTools-arm64.exe` (57,995,376 bytes, SHA-256 `82d2e84a281a1b2e80fb86db3767d3406307e9cac3c05277c80e5369db11d617`) return HTTP 200 with `application/octet-stream` and match `SHA256SUMS.txt`. `/ar/tools` and `/en/tools` JSON-LD `softwareVersion` is 2.1.0. Both `/tools` URLs are in the live sitemap with lastmod 2026-11-27 (622 URLs). Re-crawl of 622 sitemap URLs plus 10 extra internal links: **632/632 HTTP 200, 0 broken**.
- **Lighthouse mobile, before (live 2.0) → after (live 2.1 site), 27 Nov:**

  | Page | Perf | a11y | BP | SEO |
  |---|---|---|---|---|
  | Home AR | 68 → 57 | 92 → 100 | 79 → 79 | 100 → 100 |
  | Home EN | 73 → 75 | 92 → 100 | 79 → 79 | 92 → 100 |
  | Article AR | 65 → 61 | 94 → 100 | 79 → 79 | 100 → 100 |
  | Article EN | 53 → 72 | 94 → 100 | 79 → 79 | 100 → 100 |
  | Video AR | 79 → 80 | 94 → 100 | 79 → 79 | 100 → 100 |
  | Video EN | 69 → 68 | 94 → 100 | 79 → 79 | 100 → 100 |
  | /tools AR | 77 → 57 | 89 → 100 | 79 → 79 | 100 → 100 |
  | /tools EN | 77 → 74 | 89 → 100 | 79 → 79 | 100 → 100 |
  | Alternatives AR | 90 → 79 | 93 → 100 | 79 → 79 | 100 → 100 |
  | Alternatives EN | 93 → 79 | 93 → 100 | 79 → 79 | 100 → 100 |

  Accessibility and SEO issues that were fixed: footer “back to top” name, language button name matches the visible EN/عربي label, comparison device names are not skipped-level headings, home links say “More articles/comparisons/videos”, in-paragraph tools link is underlined. Image thumbs request a fitting size; unused Tajawal was dropped. Best-practices stays 79 because of AdSense third-party cookies. Performance and CLS remain mixed (font swap and replacing prerendered HTML when React starts); that is not fully resolved.

## 23 November 2026 (Cairo): sitemap updates on every publish ([PR #24](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/24))

- **Rule:** every publish regenerates `sitemap.xml`, `video-sitemap.xml` and the RSS feeds from the actual content and app routes (articles, comparisons, pages, videos/playlists, alternatives, `/tools`, vendor and domain hubs, and any new static route declared in `App.tsx`). Do not edit the sitemap by hand.
- **lastmod:** each URL uses the item's `updatedAt`/`updated`/`date`, or the git commit that last changed that item (or the relevant source file for section pages). The build clock is never applied to every URL. Hub pages such as `/tools` pick up the date of the latest program/page change. Video entries also carry `lastmod` and `video:publication_date` when a real date exists.
- **Exclusions:** noindex pages (`/search`) and redirect-only identities (`/programs`, `/downloads`, retired article slugs) stay out of the sitemap. `/ar/search` had been listed and prerendered as `index, follow`; both language search pages are now noindex and omitted from the sitemap (623 → 622 URLs). `/tools` and the alternatives pages were already present.
- **CI:** `test:build-output` fails if any prerendered indexable page is missing from the sitemap, or if the sitemap lists a redirect, a noindex page, or a URL with no built 200 file. `test:sitemap` asserts lastmod, the exclusions, and that `/tools` and `/alternatives` are listed in both languages. Deploy checkout uses `fetch-depth: 0` so git dates work in CI.
- **IndexNow:** after a successful production deploy the workflow waits for GitHub Pages and submits the live sitemap URLs to the IndexNow API (non-blocking if the endpoint is down).
- netsecatlas-apps is left as it is (not archived), per the owner.

## 22 November 2026 (Cairo): one desktop program, direct downloads, 404 audit

- **NetSec Atlas Tools 2.0** ([PR #22](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/22), release [desktop-v2.0](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.0)): the WinForms NetSecAtlasTools 1.3 (10 tools) and the 11 WPF apps from netsecatlas-apps merged into one WPF program in `desktop/` (.NET 10 LTS): 18 tools, 4 categories, Arabic/English, single-file x64 and ARM64. Duplicates folded in (text hash into Hash Checker, password generator into Passwords, common ports into Ports & Services). Bugs fixed while porting: `/0` subnet size, a range ending at 255.255.255.255 looped forever, the generator could omit a selected character type.
- **Tests before release:** new `desktop-ci.yml` on `windows-latest` and `windows-11-arm`: 67 unit tests, a launch smoke test, 32 FlaUI UI tests that open every tool and run it, English and Arabic screenshots. The release job runs only after all of them pass. Replaces the manual `build-desktop.yml`.
- **Site:** `/tools` leads with the program (tool list, x64/ARM64/SHA256SUMS buttons with the `download` attribute, SmartScreen note), prerendered static list and SoftwareApplication JSON-LD. `deploy-pages.yml` copies the latest release files into `/downloads/` (same-domain direct download) and re-deploys after each `desktop-v*` release. `/programs` and `/downloads` redirect to `/tools`.
- **404 audit** (all 623 sitemap URLs plus every internal link on those pages, Arabic and English, plus links in the React source and content JSON): `/ar|en/comparison/fortigate-vs-palo-alto` (linked from both alternatives pages) now points to the real comparison `palo-alto-ngfw-vs-fortinet-fortigate`; `/en/search` had no page (a noindex page is now written for both languages); `/ar|en/programs` (linked from the netsecatlas-apps README) redirect to `/tools`. Program links inside the app that pointed to four articles that do not exist were changed to existing articles.
- netsecatlas-apps README marked as superseded ([PR #2](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps/pull/2)); repository kept.

## 21–22 November 2026 (Cairo): owner desktop tools, alternatives, deploy fix

- **Owner work (21 Nov):** WinForms desktop app in `desktop/NetSecAtlasTools` shipped as [v1.0–v1.3](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v1.3) (ten tools). Web tools added in PR #18 were then removed the same day (tools live on adawaty.tools and in the desktop app). Alternatives section started (FortiGate and Palo Alto pages, nav, home card).
- **Alternatives pages prerendered (22 Nov, follow-up):** list and detail URLs are in the sitemap and prerendered so GitHub Pages serves them with the correct titles (the first docs PR only added the list route, so detail pages 404ed).
- **Deploy was broken** after the web-tools removal (`Search.tsx` and some tests still imported the deleted files), so `/alternatives` never went live. Fixed on 22 Nov without reverting owner work: stale imports removed, old `/tools/<slug>` URLs redirect to `/tools`, `/alternatives` added to the sitemap and hreflang policy.
- **Docs:** README now has a project-status / changelog section; forward plan lives in `docs/ROADMAP.md`.
- A separate WPF suite remains in [netsecatlas-apps](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps) (11 apps, CI green, no GitHub Release tag yet). Details in the roadmap.

Significant NetSec Atlas milestones are recorded here. Historical Technical Insights generator notes remain below for operational context.

## Phase 9 (2026-11-19): independent English editions, honest review flags, workflow upgrade

- **Phase 9 batch 10:** 12 new bilingual articles (Arabic + independent English, FAQ + official references each): subnetting cheat sheet, common ports, AD lockout source (4740), RDP brute-force protection, SSH hardening, email header analysis, TLS certificate errors, FortiGate debug flow, DNS troubleshooting, STP loops/broadcast storms, IP address conflicts, PowerShell network commands. Totals: 135 articles; humanReviewed=0.
- **Phase 9 batches 7–9:** independent English for the last 9 articles (including the five pillar guides, 1,550–1,800 words each) and all 68 remaining comparisons (title, excerpt, verdict, spec text; scores and winners unchanged). New `scripts/phase8/arabic/` override; Arabic OWASP article updated to the 2025 Top 10. Dead CISA network-guide link replaced with the NSA source. Totals: 123/123 articles, 69/69 comparisons independent; humanReviewed=0.

- **New flag `englishEdition: 'independent'`** marks records whose English was written as a separate native piece on the same topic (AI-assisted, not a translation of the Arabic). It is **not** a human review: `translationStatus: 'reviewed'` is reserved for a human reviewer, and the 21 Phase 8 records that had been set to `reviewed` are now `unreviewed` + `englishEdition: 'independent'`. The translation audit reports independent editions separately and never counts them as `VALID_PAIR` (0 valid pairs until a human signs off).
- **Source format:** English rewrites live in `scripts/phase8/english/<slug>.md` (front matter `title`/`excerpt`, then the body); comparison rewrites in `scripts/phase8/comparisons-en/<slug>.json` (`title`, `excerpt`, `verdict`, `specs`). `scripts/phase8/apply-content.mjs` applies them after the Phase 7 modules.
- **Batched English rewrites** (see PR list in the handoff), each with FAQ and official references; external links checked.
- **Off-topic consumer how-tos redirected** to the closest IT-security page: cloud storage basics → cloud storage misconfiguration risks, home Wi-Fi fixes → Wi-Fi 6 vs Wi-Fi 5 for business, forgotten-password recovery → password managers. The three AI articles had already been reworked for enterprise IT in Phase 5B and stay.
- **Deploy workflow** moved off the deprecated Node 20 action runtime: checkout v7, setup-node v7, configure-pages v6, upload-pages-artifact v5, deploy-pages v5.

## Phase 8 (2026-11-19): content plan batch 2, independent English, generator removed, performance

- **13 new articles** from the content plan (FortiGate production setup, Wazuh + Sysmon lab, Palo Alto NAT, email-in-spam diagnosis, ATT&CK to detections, Nessus Essentials, FortiGate↔Palo Alto IPsec, Entra Conditional Access baseline, custom Wazuh brute-force rule, Fortinet ZTNA, 2027 career roadmap, firewall misconfiguration audit, 15 Microsoft 365 settings). Arabic and English are written separately on the same topic, each with FAQ and official references.
- **Independent English rewrites** of 7 existing articles (SIEM, SPF/DKIM/DMARC, Kerberos, VLANs, Event Viewer, Palo Alto policy, security roundup). (Superseded in Phase 9: these are flagged `englishEdition: 'independent'`, not `reviewed`.)
- **Repositioned off-audience items:** printer troubleshooting rewritten for IT teams (spooler, Point and Print, PrintNightmare); ThinkPad vs EliteBook rewritten as a fleet security comparison; ChatGPT vs Claude redirected to the professional AI-use guide.
- **Accuracy:** security roundup re-verified against each SecurityWeek report and retitled (two items were not exploited). DMARC content moved to RFC 9989 (`pct` removed, `t=y` testing flag).
- **Generator removed:** `scripts/generator/`, the `generate:*` scripts, `collections.json`, `GENERATION_REPORT.json` and two unused `src/data` files. Nothing in build, deploy or tests used them, and they could overwrite hand edits.
- **Performance:** article bodies are written per slug to `public/content/articles/<slug>.json` at build time and fetched on demand, replacing a 1.07 MB chunk with every article.
- **SEO/accessibility:** default 1200×630 OG image for pages without one; category filters and lists hide empty categories; skip-to-content link; labelled mobile menu button.
- **Deploy:** the workflow keeps `CNAME` in the artifact and fails the build if it is missing or wrong, and runs the phase 7/8 content checks.

## SEO indexing fixes: static content, English URLs, RSS, internal links, site pages

- **Crawlable static HTML for every route.** The prerender now writes the full page content (article body, comparison table, tool guide, listings, breadcrumbs, related links, site navigation) into `<div id="root">`, not only `<head>` metadata. `main.tsx` keeps it on screen until React has rendered the route, then swaps it, so there is no blank flash.
- **No more trailing-slash redirects.** Each route is also written as `<route>.html`, which GitHub Pages serves with HTTP 200 at the exact canonical URL (previously every canonical URL 301-redirected to a `/` variant).
- **English content URLs published.** `publishUnreviewedTranslations: true` in `hreflang-policy.json` publishes `/en/article|comparison|page/*` (213 URLs) with reciprocal hreflang; the sitemap grows from 275 to 488 URLs. Set it to `false` to revert to Arabic-only content URLs.
- **RSS fixed.** Feed item links pointed to `/article/<slug>` (404). They now use `/ar/article/<slug>`; new `/ar/rss.xml` and `/en/rss.xml` feeds; pages advertise the feed for their language.
- **Legacy URLs forward.** Meta-refresh + canonical stubs at every un-prefixed legacy path (`/article/<slug>`, `/comparisons`, …) send visitors and crawlers to the `/ar/` canonical.
- **Structured data.** Article JSON-LD gains `dateModified`, `mainEntityOfPage`, `wordCount`, `keywords`, `articleSection`; new BreadcrumbList on all routes and FAQPage on tool pages; `og:locale:alternate` and `article:published_time`.
- **Internal linking.** Related articles are ranked by shared tags, subcategory and category (6 per article, at least 3 for every article) and articles get previous/next links, in both the React UI and the static HTML.
- **Safe Markdown rendering.** New shared `src/lib/markdown.ts` (escapes all source text; supports lists, code blocks, tables, links). Replaces the ad-hoc regex renderer that injected raw body HTML (the XSS article quotes `<script>` tags) and fixes static pages that showed literal `##`.
- **Real site pages.** About, Contact, Editorial policy, Privacy (incl. the AdSense cookie disclosure), Cookies, Terms, Disclaimer, Contribute and Advertising rewritten in Arabic and English with meta descriptions. The contact email is a clearly marked TODO.
- **Brand cleanup.** Article author `فريق رؤى تقنية / Technical Insights Team` → `فريق NetSec Atlas / NetSec Atlas Team`; footer social icons that linked to `#` are hidden until configured in `src/config/site.ts`; the non-functional newsletter form is replaced with an RSS subscribe link.
- **Analytics / verification hooks.** Optional `GA_MEASUREMENT_ID`, `GOOGLE_SITE_VERIFICATION`, `BING_SITE_VERIFICATION` repository variables (see README); GA4 page views on SPA navigation.
- Tests: new `test:static-content` and `test:build-output`; sitemap/hreflang/phase4e tests now derive expected counts from content and policy.

## Phase 7 — Batch 1: Client-Side Network & Email-Security Web Tools

- Added the first four browser-only web tools at `/{ar,en}/tools/:slug`, all bilingual and running fully client-side (no backend, no network calls, nothing the user types leaves the browser):
  - `vlsm-subnet-calculator` — largest-first VLSM allocation inside a parent IPv4 block, with masks, wildcards, usable ranges, unused space per subnet, and remaining free ranges.
  - `ip-range-to-cidr-wildcard` — minimal CIDR cover for any start–end range (or CIDR/single address), with netmask and ACL wildcard per block, plus a prefix/netmask/wildcard converter that rejects non-contiguous masks.
  - `spf-record-analyzer` — RFC 7208 syntax analysis of a pasted record (quoted multi-string input joined as receivers do): per-term qualifier/result, DNS-lookup count at the top level against the 10-lookup limit, `+all`/`?all`, terms after `all`, ignored `redirect`, duplicate modifiers, `ptr`, 255-char strings and the 450-octet guidance. Nested include lookups are explicitly not counted (no DNS access) and the UI says so.
  - `dmarc-record-analyzer` — analyzer and generator based on RFC 9989 (May 2026, obsoletes RFC 7489): `v=DMARC1` first and exact, effective `p`/`sp`/`np` with fallback, `t=y` test mode, `psd`, historic `pct`/`rf`/`ri`, duplicate tags, invalid values falling back to defaults, `fo` syntax, non-mailto URIs.
- Content (intro, how-to, notes, FAQ, RFC references) lives in `src/content/web-tools.json`, written independently per language; pure logic lives in `src/lib/tools/` and UI in `src/components/tools/` + `src/pages/ToolDetail.tsx` (each tool widget is a lazy chunk).
- Wiring: App route `/tools/:slug`, legacy-redirect pattern, hreflang discovery routes (bilingual UI, per ADR-016), sitemap generator (+8 URLs: 275 total, 245 ar / 30 en, 60 alternate blocks), SEO prerender `tool` branch with WebApplication JSON-LD, a "Free web tools" section on `/tools` (existing Atlas Apps content unchanged), and tool matches on `/search`.
- Tests: new `test:web-tools` (21 tests: subnet math, VLSM, range→CIDR, SPF, DMARC, builder, content completeness), a tool-route case in `test:seo-prerender`, and updated sitemap/route counts in `test:sitemap` and `test:phase4e`.

## Phase 5B — i18n Audit Follow-Up Fix: Context-Length-Gated Arabic "Soon" Detection

- Closed the deeper gap Batch 9 documented but didn't fix: the placeholder-language detector still false-flagged standalone "قريبًا" (soon) used as ordinary temporal language in normal-length sentences (e.g. `windows-disk-cleanup-safe`'s "you might need to revert to a previous version soon"), since Arabic's everyday usage of the word isn't as narrow/specific as English "coming soon."
- **Fix**: restricted the Arabic "soon" pattern to only count as a placeholder signal when the combined title+body word count is short (≤20 words) -- genuine placeholder text is brief by nature, while ordinary usage is embedded in complete, substantial writing.
- **Verified both directions with direct tests**, not assumed: synthetic short placeholders ("قريبًا!"/"Coming soon!", Arabic-only "المحتوى قريبًا") still correctly flagged; the exact long-sentence false-positive pattern from Batch 9 no longer flagged.
- **Verified against real site content**: `INVALID_PAIR` count dropped from 8 to 7. `windows-disk-cleanup-safe` moved to `REVIEW_PAIR`. The remaining 7 are unrelated, genuine issues (3 PowerShell-heavy items correctly flagged for English-majority content, 4 static pages with genuinely trivial titles) -- none are placeholder-language false positives.
- This closes the last known gap in the placeholder-language detector found during this session's explicit bilingual-quality review.

## Phase 5B — Batch 9: 1Password vs Bitwarden + i18n Audit False-Positive Fix

- **Bilingual quality check, done explicitly per owner request** ("make sure English isn't just a translation, but genuinely real, understandable content"): manually re-read Batch 8's content first. Confirmed the English was natural, idiomatic writing (not literal translation), but sentence structure/order was near-identical to the Arabic, since both were written from the same facts in the same sequence. For this batch, deliberately wrote Arabic and English with **different emphasis and sentence order** rather than a sentence-by-sentence mirror.
- Reworked `1password-vs-bitwarden` with cited detail from multiple independent sources: both products' zero-knowledge/AES-256/SOC 2 Type 2 parity, 1Password's Secret Key (independently ETH Zurich-audited February 2026), Bitwarden's fully open-source, publicly-audited codebase, real 2026 market-share and user-count figures, specific pricing, and a business-buyer-specific SSO architecture distinction.
- **Found and fixed a real false-positive bug** in `translation-audit-phase4c.mjs`: the Arabic word "تقريبًا" (approximately) contains "قريبًا" (soon) as a substring, and JS regex `\b` doesn't recognize Arabic letters as word characters -- so the placeholder-language detector had no real boundary protection on its Arabic pattern and flagged normal text as an unfinished placeholder. Fixed with a negative lookbehind requiring the match not be immediately preceded by another Arabic letter.
- **Verified impact precisely**: re-running the full i18n audit dropped INVALID_PAIR count from 19 to 8 -- 11 items beyond this one were the same false positive.
- **Documented, not fixed, a deeper pre-existing gap**: spot-checked one remaining INVALID_PAIR (`windows-disk-cleanup-safe`, unrelated pre-existing content) and found standalone "قريبًا" used as ordinary "soon" in a normal sentence still false-flags -- Arabic's everyday temporal usage of the word isn't as rare/specific as English "coming soon," so this needs a smarter fix in a future session, not attempted here.
- This comparison's disposition moved to KEEP (not REWORK) after the update. 66 comparisons remain in REWORK; 23 of the 25 newly-recovered comparisons still need their first content review.

## Phase 5B — Batch 8: CrowdStrike vs SentinelOne, First Recovered-Comparison Content Review

- Reworked `crowdstrike-falcon-vs-sentinelone`, the first content review from the 25 comparisons recovered by the REMOVE-list audit-tool fix (previously misclassified, never actually content-reviewed).
- Handled the biased-source problem directly: both vendors' own comparison pages (`crowdstrike.com/.../compare/...`, `sentinelone.com/vs/crowdstrike/`) are self-promotional and each claims superiority. Used independent sources instead for anything stated as fact.
- Added the July 19, 2024 CrowdStrike Falcon outage (a faulty sensor update causing a global crash of ~8.5 million Windows devices, disrupting airlines, hospitals, and point-of-sale systems) as a genuine, independently-documented trust/risk factor relevant to any kernel-level EDR agent evaluation.
- Added an explicit caution that MITRE ATT&CK Evaluation percentages cited by either vendor are that vendor's own interpretation of MITRE's raw data, not an official MITRE ranking -- stated directly rather than repeating either vendor's headline figure as settled fact.
- Noted SentinelOne's native ransomware rollback (Storyline Active Response) against CrowdStrike's independently-documented managed-response results as a genuine two-sided capability tradeoff.
- 66 comparisons remain in REWORK; 24 of 25 newly-recovered comparisons still need this same review.

## Phase 5B — Major Audit-Tool Fix: 30 of 47 REMOVE Items Were Misclassified (64%)

- **Acted directly on Batch 7's own recommendation** to spot-check the REMOVE list for other missing-vocabulary domains before trusting it for cleanup. Reviewed all 47 items by title and found the problem was far larger than the single IAM gap already fixed: **30 of 47 (64%) were unambiguously professional/security tooling or content by title alone** -- SIEM tools (Splunk, Wazuh, Elastic/ELK), IDS/IPS (Snort, Suricata), pentest tools (Metasploit, Burp Suite, Nikto, OWASP ZAP), EDR/XDR (CrowdStrike, SentinelOne, Microsoft Defender), password managers (1Password, Bitwarden, Keeper), disk encryption (BitLocker, VeraCrypt), CI/CD (Jenkins, GitHub Actions, GitLab), observability (Grafana, Prometheus, Datadog), firewalls, enterprise Windows management, and core security-concept articles (threat modeling/STRIDE, honeypots, TLS handshake, data classification, dual control).
- **Root cause**: confirmed directly (`snort-vs-suricata`) that short comparison excerpts often name a well-known security product without ever using a generic keyword ("security", "network") the regex was scanning for -- naming a product is not the same as using a matching keyword, and no free-text regex alone can bridge that for every short-excerpt comparison.
- **Fix**: expanded the `professional` regex with previously-absent domain vocabulary (IDS/IPS, pentest, threat modeling, encryption, CI/CD, observability, and more), and added a `KNOWN_PROFESSIONAL_PRODUCTS` name list checked directly against product/title/slug fields -- not an exhaustive vendor database, just enough to close this specific gap.
- **Verified with precision, not assumed**: diffed the full audit JSON against the pre-fix version via `git show`. Exactly 30 items reclassified (5 to KEEP, 25 to REWORK). Spot-checked the remaining 17-item REMOVE list -- every one is genuine consumer content (phone/laptop battery guides, iPhone vs. Galaxy, PS5 vs. Xbox) with zero false positives.
- Disposition counts: **114 KEEP / 73 REWORK (67 comparisons) / 17 REMOVE** (was 109/48/47 after Batch 7, 104/47/53 before it). Nothing was ever actually deleted at any point in this process -- this project requires explicit owner review before any REMOVE action -- but this closes a large accuracy gap before any future cleanup pass would have trusted a list that was wrong for nearly two-thirds of its entries.
- See `docs/content-audit/phase5b-audit-tool-fix-remove-list.md` for the full list of reclassified items and verification detail. The 25 newly-recovered comparisons are the next content-review priority -- their classification is now correct, but their actual excerpt/verdict content hasn't been reviewed or expanded yet.

## Phase 5B — Batch 7: Okta vs Entra ID + Critical Audit-Tool Classification Fix

- Expanded `okta-vs-microsoft-entra-id`'s excerpt and verdict with cited detail: both products' Gartner Magic Quadrant "Leader" status (Okta's ninth consecutive year per Okta's own 2025 announcement), Okta's 18,000+ integrations, Entra ID's 700,000+ paid customers, real E3-bundled licensing economics, and a balanced, carefully-worded mention of Okta's October 2023 support-system breach (confirmed by Okta itself and affected customers) as a legitimate identity-vendor risk factor -- explicitly scoped as affecting the support system, not the core platform.
- **Found and fixed a significant classification bug**: the content update caused this article to flip from REWORK to REMOVE in the automated audit. Root cause: `content-audit-phase3.mjs`'s `professional` relevance regex had zero identity/access-management vocabulary -- not even the word "identity". Fixed by adding identity/SSO/MFA/authentication terms.
- **This fix's impact reached far beyond one article**: re-running the audit reclassified 6 items total. Five genuinely valuable, professionally-written security articles (2FA guide, password manager guide, least-privilege guide, NIST password guidelines, authentication-vs-authorization) had been sitting in the REMOVE list purely because of this missing vocabulary, not because of any actual content problem. One comparison (`auth0-vs-firebase-authentication`) moved from REMOVE to REWORK. Nothing was ever deleted -- this project's rules require explicit owner review before any REMOVE action -- but this closes a real gap in the audit tool's accuracy before any future cleanup pass.
- Disposition counts updated: 109 KEEP / 48 REWORK / 47 REMOVE (previously 104/47/53). 38 comparisons remain in REWORK.
- **Recommended follow-up**: spot-check the REMOVE list for other missing-vocabulary domains (e.g. cloud-native/Kubernetes, OT/ICS security) before trusting it for a large cleanup pass -- this exact bug class may recur elsewhere.

## Phase 5B — Batch 6: WireGuard vs OpenVPN, Cited Technical Depth

- Expanded `wireguard-vs-openvpn`'s excerpt and verdict with real, cited technical detail: codebase size comparison (~4,000 vs. ~100,000 lines, per both projects' own docs), the official Linux kernel 5.6 merge date (March 2020, per The Register and Linux Kernel Newbies -- third-party validation, not just the project's own claim), specific cryptographic primitives (Curve25519, ChaCha20-Poly1305, BLAKE2s) and the deliberate no-cipher-negotiation tradeoff, and real-world commercial VPN provider adoption context.
- Unlike Batch 5, this comparison's existing spec table was already directionally accurate -- the fix here was purely expanding the excerpt/verdict with sourced depth, not correcting wrong claims.
- Preserved the stable slug; kept independently written Arabic and English content at conservative technical/translation review states.
- wordCount for this article: 239 → 282; `potentiallyThin`: true → false. 39 comparisons remain in REWORK.

## Phase 5B — Batch 5: Source-Grounded Firewall Comparison + Word-Count Metric Fix

- Reworked `palo-alto-ngfw-vs-forcepoint-ngfw`'s excerpt and verdict with content grounded in cited sources (G2.com verified user ratings: Palo Alto NGFW 4.5/5 across 155 reviews vs. Forcepoint NGFW 4.4/5 across 35 reviews; PeerSpot's 2026 enterprise pricing/licensing comparison) rather than unsourced generic claims.
- Updated the market-share/support spec row to state the actual cited review counts and ratings directly.
- Found and fixed a structural bug in `content-audit-phase3.mjs`'s word-count calculation: it used `body ?? excerpt` for every content type, but comparisons have no `body` field by design, making every comparison on the site structurally register as thin (confirmed: even the one comparison already classified KEEP had wordCount 23). Fixed comparison-type word counts to sum excerpt + verdict + all spec rows instead -- a metric fix that benefits all 75 comparisons' diagnostic accuracy, not just this one.
- Preserved the stable slug and kept independently written Arabic and English content at conservative technical/translation review states.
- Improved the deterministic audit's diagnostic accuracy; disposition counts remain 104 KEEP / 47 REWORK / 53 REMOVE (`proposedDisposition` is driven by strategic fit, not the word-count metric alone). Confirmed all 40 remaining REWORK comparisons are still genuinely thin under the corrected metric, not just artifacts of the old bug.

## Phase 5B — Batch 4: Enterprise AI Image Controls

- Reworked generic image-generation content into an enterprise security and publishing workflow.
- Added data classification, managed access, rights review, synthetic impersonation response, provenance limitations, and auditable approval.
- Preserved the stable slug and synchronized independently written Arabic and English content with the lightweight index.
- Improved the deterministic audit to 104 KEEP / 47 REWORK / 53 REMOVE.

## Phase 5B — Batch 3: LLM Trust Boundaries for Enterprise IT

- Reworked a generic LLM explainer into practical guidance for IT and security teams.
- Added operational coverage of tokens, context windows, RAG validation, data boundaries, evidence, rollback, and measurable verification.
- Preserved the stable article slug and synchronized independently written Arabic and English content with the lightweight index.
- Improved the deterministic audit to 103 KEEP / 48 REWORK / 53 REMOVE.

## Phase 5B — Batch 2: Evidence-Led AI Troubleshooting Prompts

- Reworked generic AI prompting advice into a structured engineering troubleshooting workflow.
- Required observed facts, declared assumptions, read-only checks, state-change labeling, risks, rollback, and measurable verification.
- Preserved the stable slug and synchronized independently written Arabic and English content with the lightweight index.
- Improved the deterministic audit to 102 KEEP / 49 REWORK / 53 REMOVE.

## Phase 5B — Batch 1: Safe AI-Assisted Technical Training

- Reworked the first priority REWORK article from generic study advice into a professional workflow for safe AI-assisted technical training.
- Added data-sanitization, official-source verification, read-only diagnosis, lab testing, rollback, and outcome-verification guidance in independently written Arabic and English.
- Preserved the stable article slug and synchronized the full article and lightweight index.
- Improved the deterministic audit to 101 KEEP / 50 REWORK / 53 REMOVE without claiming human technical or translation approval.

## Phase 5A — Explicit Metadata for KEEP Content

- Applied explicit Phase 3 audit taxonomy metadata to 100 KEEP records: 99 articles and one comparison.
- Synchronized article metadata between the full content source and lightweight listing index.
- Kept technical and translation states conservative (`needs-review` and `unreviewed`) and did not invent difficulty or review dates.
- Added a reproducible migration script and tests that verify exact audit parity and index/source consistency.

## Phase 4E — Routing and Indexing Validation

- Repaired the corrupted Arabic 404 copy and made its home link language- and base-path-aware.
- Marked not-found responses `noindex, nofollow` and removed stale canonical, hreflang, and JSON-LD signals while the not-found view is active.
- Added automated validation for the complete route surface, catch-all ordering, 404 indexing policy, sitemap uniqueness/localization, RSS output, and production-domain consistency.
- Closed Phase 4 with 32 focused routing, redirect, canonical, hreflang, sitemap, and indexing tests passing alongside the full workspace typecheck and production build.

## Phase 4D — Backward-Compatible Legacy Route Migration

- Added a centralized allowlisted migration from maintained unprefixed routes to their Arabic localized equivalents.
- Preserved route slugs, query strings, fragments, and deployment base paths without redirecting unknown, asset, API, or already-localized URLs.
- Used history-replacing browser navigation as the GitHub Pages-compatible migration layer; direct cross-domain HTTP 301 rules remain reserved for the production-domain migration.
- Added focused redirect tests covering discovery, dynamic content, unknown routes, language prefixes, and repository base paths.

## Phase 4C-3 — Localized Sitemap and Alternates

- Replaced transitional unprefixed sitemap locations with localized production canonicals.
- Added reciprocal XHTML Arabic/English/x-default alternates only for the 26 approved discovery routes.
- Kept all 213 unreviewed/invalid editorial records Arabic-only in sitemap discovery without falsely declaring translation equivalence.
- Removed nine noncanonical query-filter URLs and added the 15 existing vendor detail routes.
- Generated 267 unique canonical URLs: 241 Arabic and 26 English; legacy URL count is zero.

## Phase 4C-2 — Central Hreflang Infrastructure and Eligibility

- Added typed, centralized translation status and hreflang URL generation with Arabic, English, and Arabic-canonical `x-default` targets.
- Kept all 213 content records ineligible by default; only an explicit `translationStatus: reviewed` can activate content alternates.
- Approved a conservative set of maintained application/discovery route classes separately from editorial content; query-driven search and videos remain excluded.
- Added SPA-safe alternate-link replacement so eligible/ineligible navigation cannot retain stale or duplicate tags.
- Preserved user language navigation independently from search-engine hreflang eligibility.

## Phase 4C-1 — Translation Pair Audit

- Added a deterministic, build-time-only translation audit for articles, comparisons, static pages, and discovery routes.
- Distinguished field completeness, automated candidacy, and explicit human review instead of treating bilingual fields as proof of a correct technical translation.
- Recorded the owner's finding that current translations are literal and technically unreliable; unreviewed pairs remain excluded from hreflang eligibility.
- Generated machine-readable and readable reports under `docs/i18n/` without adding production-bundle code.

## Phase 4B — Localized Canonicals, Metadata and Structured Data

- Centralized production canonical generation for Arabic and English routes on `netsecatlas.com`.
- Synchronized canonical and Open Graph URLs, localized WebSite/SearchAction URLs, and Article JSON-LD URLs with the active URL prefix.
- Established deterministic `/ar/...` canonicals for legacy unprefixed routes without adding redirects.
- Removed the static SPA-shell canonical and `og:url` so hydration cannot inherit a knowingly wrong language URL.
- Verified the current inventory exposes complete Arabic and English fields for 129 articles, 75 comparisons, and 9 static pages; editorial equivalence remains a Phase 4C review concern.

## Phase 4A — Bilingual Routing Foundation

- Added centralized Arabic/English route-prefix handling without duplicating page components.
- `/ar/...` and `/en/...` now select the URL language ahead of saved browser preference.
- Language switching keeps the equivalent route, query string, and hash; legacy unprefixed routes remain available.
- Added focused routing tests, including deployment base paths and unsupported-language behavior.
- Preserved the Phase 3 sitemap/RSS scope at 235 URLs and 50 items; localized SEO expansion remains Phase 4B/4C work.

## Phase 3 — Content Model and Automated Audit

- Commit: `4524d8f548cc5ed3e20b038ba3aacb76a050ed18`.
- Added backward-compatible explicit metadata and explicit-over-inference discovery rules.
- Audited 213 inventory items and produced machine-readable, readable, and first-100 roadmap reports under `docs/content-audit/`.
- Established a 74% reusable-content assessment without deleting or rewriting legacy content.

## Phase 2 Repair

- Commit: `3c0dae768788135ca0e5cb95c6d5ecbb5b190b7a`.
- Repaired an incomplete Phase 2 merge, restored Phase 1.5 typing behavior, and revalidated 235 sitemap URLs and 50 RSS items.

## Phase 2 — Information Architecture

- Added multidimensional domains, topics, content types, vendor/product registry, discovery helpers, vendor hubs, and new professional routes.
- A partial merge reached `main`; the subsequent repair above is the validated baseline.

## Phase 1.5 — Technical Baseline

- Corrected TypeScript errors and formalized the `Article`/`ArticleListItem` split.
- Established passing typecheck and production-build baselines.

## Phase 1 — Brand Foundation

- Pivoted Technical Insights to NetSec Atlas.
- Centralized site identity and established `netsecatlas.com` in SEO, sitemap, and RSS generation.

---

# Historical Technical Insights Content Generator Audit & Fixes

**التاريخ:** 3 أغسطس 2026
**بواسطة:** Claude (تحليل + إصلاح)، بالتنسيق مع شغل متزامن من جلسة/جلسات تانية على نفس الـ repo

هدف الملف ده: أي حد (إنسان أو AI) يكمل الشغل على المشروع ده يفهم بسرعة إيه اللي كان غلط، إيه اللي اتصلح، وإيه اللي لسه محتاج قرار.

---

## المشكلة الأصلية (قبل أي إصلاح)

نظام التوليد في `artifacts/techpulse-ar/scripts/generator/` كان مصمم يولّد أعداد كبيرة (1000 فيديو، 1000 مقارنة) عن طريق **تكرار مجموعة صغيرة جدًا من المواضيع الحقيقية** (20-30 موضوع بس) بأشكال مختلفة شكليًا:

- **فيديوهات:** 1000 عنصر من 20 موضوع و30 معرّف يوتيوب حقيقي بس → نفس الفيديو الحقيقي كان بيظهر تحت ~33 عنوان مختلف
- **مقارنات:** 1000 عنصر من 30 زوج منتجات بس، بدرجات تقييم **مُلفّقة بالكامل** (مش من بيانات حقيقية) — مثال: البطارية كانت درجتها ثابتة `8 مقابل 8` لكل مقارنة بغض النظر عن المنتجات، ومع ده بيتحدد "فائز"!
- **كل الـ1000 مقارنة كانت بتعرض نفس الصورة بالظبط للمنتجين المتقارَنين** (bug تأكد وجوده حتى في النسخة الحية المصغّرة لاحقًا: 12/12 مقارنة حية كان فيها نفس المشكلة)
- **Collections:** 1000 عنصر من 10 مواضيع بس، وكل عنصر **فاضي تمامًا** (`itemSlugs: []`) — صفحات "أفضل كذا" بدون أي محتوى فعلي جواها

النتيجة: تاريخ الكوميتات بيوثّق دورات متكررة من "توليد كمية كبيرة → اكتشاف المشكلة → حذف/تقليل" (`remove oversized broken comparisons.json`، `replace 100 template articles with 20 unique guides`، `prune live comparisons to 30 quality items`).

---

## الإصلاحات اللي اتعملت

### 1. مشكلة الصور المكررة في المقارنات (الأهم، كانت حية فعليًا)
**السبب الجذري:** `themeImage()` في `images.mjs` بترجع صورة واحدة بس لكل تصنيف (theme)، فأي مقارنة بين منتجين من نفس التصنيف (زي هاتفين، أو لابتوبين) كانت بتاخد نفس الصورة بالظبط.

**الحل:** أضفنا `themeImagePaired(theme, otherTheme)` — بتضمن صورتين مختلفتين فعليًا حتى لو المنتجين من نفس التصنيف، عن طريق mapping احتياطي (`FALLBACK_PARTNER`) لتصنيف تاني قريب. اتطبّقت على `comparisons.mjs` وعلى كل المقارنات الحية.

**الحالة الحالية:** 0 من 15 مقارنة حية فيها صور مكررة (كانت 12 من 12).

### 2. Collections الوهمية (1000 عنصر فاضي)
كانت مش موصولة بالموقع الفعلي (`grep` تأكد إن مفيش أي component بيستوردها) — يعني مش بتضر حاليًا، بس قنبلة موقوتة لو حد وصّلها من غير ما ينتبه للمشكلة.

**الحل:** قلّلناها لـ10 عناصر بس (بعدد المواضيع الحقيقية بالظبط، بدون أي تكرار).

### 3. تنظيف مساحة تخزين ميتة
مجلد `content/generated/` (والنسخة المصغّرة في `src/content/generated/`) كان لسه فيه بقايا التوليد الأصلي (4 ميجا: 1000 فيديو + 1000 مقارنة + تقارير) — اتأكد إنه مش مستخدم في أي مكان، واتحذف بالكامل.

### 4. محتوى IT/أمن الشبكات (شغل متزامن، مش مني)
حصل تحول واضح في اتجاه المحتوى ناحية **الخبرة الحقيقية بتاعت صاحب المشروع** (Forcepoint, FortiGate, Palo Alto, Active Directory PowerShell) — 12 مقال حاليًا، كلهم بعناوين ومحتوى مختلف فعليًا (مش قوالب). ده الاتجاه الصحيح ومفروض يستمر.

---

## الحالة الحالية (بعد كل الإصلاحات)

| المحتوى | العدد | الحالة |
|---|---|---|
| مقالات | 12 | حقيقية ومتنوعة، أغلبها IT/أمن شبكات |
| مقارنات | 15 | صور مصلّحة، بس درجات التقييم لسه جزء منها تقريبي |
| فيديوهات | 12 | معرّفات يوتيوب حقيقية، مفيش تكرار |
| Collections | 10 | مصغّرة، بس فاضية من جوّه (مش مستخدمة في الموقع أصلًا) |

---

## قرارات لسه معلّقة (محتاجة قرار من صاحب المشروع)

1. **درجات التقييم في المقارنات (`device1Score`/`device2Score`):** لسه فيها منطق مُبسّط مش مبني على بحث حقيقي لكل عنصر. لو هتتستخدم المقارنات دي فعليًا للنشر، محتاجة مراجعة بحث حقيقي لكل زوج منتجات (كام ساعة شغل بحث، مش كود).
2. **مستقبل المولّد نفسه:** المولّد بصيغته الأصلية (توليد أعداد ضخمة من مجموعة صغيرة) **غير آمن للاستخدام تاني**. لو هيتستخدم لاحقًا، لازم يتقيّد بقاعدة: العدد المولَّد ميتعديش عدد المصادر الحقيقية المتاحة (بدون تكرار)، وأي بيانات رقمية (درجات، إحصائيات) لازم تيجي من بحث حقيقي مش صيغة حسابية.
3. **اتجاه المحتوى:** الاتجاه ناحية IT/أمن شبكات (بدل الأخبار التقنية العامة) قرار استراتيجي صح في رأيي — موصى بالاستمرار فيه بدل التوسع في مجالات فيها منافسة أقوى بكتير.

---

## للمرجعية: أوامر تحقق سريعة

---

## تحديث: إعادة تصميم كاملة لـ comparisons/videos/collections (نفس اليوم، بعد المراجعة الأولى)

بعد ما راجعنا `articles.mjs` ولقيناه بقى صح (محتوى حقيقي مكتوب يدويًا لكل موضوع + رفض التوليد لو المحتوى مش موجود)، طبّقنا نفس المعيار بالضبط على باقي المولّدات:

### `comparisons.mjs` — أعيد كتابته بالكامل
- **21 مقارنة**، كل واحدة بمواصفات حقيقية **مناسبة لنوع المنتج فعليًا** (مقارنة جدران حماية بقت بمواصفات زي "عمق فحص التطبيقات" و"سهولة الإدارة"، مش "الكاميرا" و"البطارية" اللي كانت مفروضة على الكل بالغلط من قبل)
- الدرجات الرقمية بقت **حكم معلوماتي حقيقي** (مش صيغة حسابية `7 + (abs % 3)`)، وبتوافق فعليًا مع النص المكتوب جنبها
- **التعادل الحقيقي بقى مسموح** (`overallWinner: 0`) بدل إجبار كل مقارنة تعلن فائز وهمي حتى لو كانت متقاربة فعلًا — وده احتاج تعديل بسيط في `validation.mjs` كان بيرفض القيمة 0
- اتأكد إن الواجهة الأمامية (`ComparisonDetail.tsx`) بتقرأ المفاتيح ديناميكيًا (`Object.keys(comp.specs)`)، فمفيش أي تعديل مطلوب في الواجهة رغم تغيير بنية الـ specs بالكامل

### `videos.mjs` — أعيد كتابته، بس فيه فجوة حقيقية لازم تتقفل يدويًا
- **9 فيديوهات حقيقية بس**، كل واحد بعنوان ووصف يطابق فعليًا محتوى الفيديو (مش عنوان مُخترع فوق فيديو حقيقي غير مرتبط)
- **⚠️ فجوة مهمة:** مفيش ولا فيديو واحد مؤكد عن Firewall/VPN/Active Directory/EDR — يعني بالظبط الاتجاه الاستراتيجي بتاع الموقع (IT/أمن شبكات) مالوش تغطية فيديو حاليًا. السبب: التأكد من صحة أي معرّف يوتيوب جديد يحتاج مشاهدة فعلية للفيديو، وده مش ممكن من بيئة العمل دي. **محتاج حد يدخل يوتيوب فعليًا، يختار فيديوهات حقيقية مناسبة، ويضيفها لـ`VIDEO_CONTENT`.**

### `collections.mjs` — أعيد كتابته بالكامل
- **7 قوائم "أفضل كذا" حقيقية**، كل واحدة `itemSlugs` فيها بترجع لمقالات/مقارنات حقيقية موجودة فعلًا في الموقع (اتأكد يدويًا من كل slug مقابل `articles.json` و`comparisons.json`)
- مواضيع مالهاش محتوى حقيقي كفاية دلوقتي (زي "أفضل توزيعات لينكس" أو "أفضل IDEs") **اتشالت من القائمة بدل ما تتسيب فاضية**

### التحقق
كل الملفات الأربعة عدّت `validateAll()` و`uniquenessReport()` من `validation.mjs` نفسها بدون أي خطأ، وده أول مرة يحصل ده من غير ما نحتاج نستثني/نتجاهل حاجة.

---

## تحديث حرج: قفل ثغرة "طلب عدد أكبر من المحتوى الحقيقي" (نفس اليوم)

سؤال من صاحب المشروع كشف ثغرة حقيقية: **رغم كل الإصلاحات فوق، طلب `generateArticles({count: 1000})` كان لسه بيرجّع 1000 عنصر فعليًا** — بيلفّ على نفس المحتوى الحقيقي (12 مقال) ويضيف `(2)`, `(3)`... لحد ما يوصل للعدد المطلوب. يعني **نفس مشكلة التكرار الأصلية بالظبط**، بس بمحتوى حقيقي هالمرة بدل الوهمي — لسه مشكلة حقيقية لأن "دليل 2FA (47)" مفيش له أي معنى ولا قيمة.

**السبب:** قاعدة "رفض التوليد لو المحتوى الحقيقي خلص" كانت مطبّقة صح على `collections.mjs` بس (كان فيها `Math.min(count, pool.length)` من الأول)، ونسيت تتطبّق بنفس الصرامة على الثلاثة التانيين.

**الإصلاح:** أضفنا `Math.min(count, pool.length)` (مع تحذير واضح في الـ console) لكل من `articles.mjs` و`comparisons.mjs` و`videos.mjs`. دلوقتي:

```bash
generateArticles({count: 1000})     # → 12 (مش 1000)
generateComparisons({count: 1000})  # → 21 (مش 1000)
generateVideos({count: 1000})       # → 9 (مش 1000)
generateCollections({count: 1000})  # → 7 (كانت مظبوطة من الأول)
```

**القاعدة النهائية للمولّد كله دلوقتي:** مفيش أي مولّد في المشروع ده قادر ينتج عدد عناصر أكبر من عدد المحتوى الحقيقي الموجود فعليًا في مصفوفة `*_CONTENT` بتاعته — بغض النظر عن العدد المطلوب. لو عايز عدد أكبر، الحل الوحيد الصحيح هو إضافة محتوى حقيقي جديد لمصفوفة `*_CONTENT`، مش رفع رقم `count`.


---

## دفعة محتوى حقيقي جديدة: 8 مقالات + 6 مقارنات (نفس اليوم)

بعد ما اتأكد إن المولّد آمن (بيرفض التوليد الوهمي ومش بيتخطى حجم المحتوى الحقيقي)، أضفنا محتوى حقيقي جديد فعليًا كإثبات على إن العدد بيزيد بالطريقة الصحيحة (كتابة محتوى، مش رفع رقم count):

**8 مقالات جديدة** (كلها IT/أمن شبكات، بمعرفة تقنية حقيقية):
Kaspersky Security Center tagging، RDP/RDS licensing، Windows Server Evaluation→Standard، DNS Reverse Lookup Zones، Group Policy أساسيات، قاعدة النسخ الاحتياطي 3-2-1، Zero Trust عمليًا، بوابات أمان البريد الإلكتروني.

**6 مقارنات جديدة:**
Kaspersky vs Bitdefender (endpoint)، Windows RDS vs Citrix، Group Policy vs Intune، Veeam vs Acronis (نسخ احتياطي)، Splunk vs Wazuh (SIEM)، Forcepoint vs Proofpoint (أمان بريد).

**العدد الحالي:** 20 مقال (كان 12)، 27 مقارنة (كانت 21)، 9 فيديو، 7 مجموعات.

**تحقق:** كل المحتوى الجديد عدّى `validateAll()` و`uniquenessReport()` بدون أخطاء، واتأكد إن حد الأمان (`Math.min(count, pool.length)`) لسه شغال صح مع الحجم الجديد — طلب 1000 مقال لسه بيرجّع 20 بالظبط، مش أكتر.

---

## مراجعة شاملة للتصنيفات (نفس اليوم، بناءً على طلب مباشر)

راجعت **كل عنصر في الموقع** (20 مقال + 27 مقارنة + 9 فيديو + collections) مقابل التصنيفات الرسمية المعتمدة في `src/data/subcategories.ts` (اتأكد إنها متطابقة تمامًا مع `categories.mjs` بدون أي انحراف بينهم).

**النتيجة التقنية:** صفر أخطاء تصنيف (كل العناصر تصنيفها "صالح" رسميًا).

**لكن الفحص اليدوي لقى 3 حالات كانت "صالحة تقنيًا بس غلط منطقيًا"** (الـ validator بيتأكد إن التصنيف موجود في القائمة المسموحة، مش إنه التصنيف الأنسب فعليًا):

| العنصر | كان | بقى |
|---|---|---|
| مقال "RDP/RDS Licensing" | `identity` | `vpn-remote` (ده وصول عن بُعد، مش هوية) |
| مقارنة "Windows RDS vs Citrix" | `network-security` | `software-services` (أدوات تسليم تطبيقات، مش أمن شبكات) |
| مقارنة "Veeam vs Acronis" | `network-security` | `software-services` (أدوات نسخ احتياطي، مش أمن شبكات) |

**كمان حسّنت التنظيم:** ربطت المقالات/المقارنات الجديدة بالـcollections المناسبة، وأضفت **collection جديدين** كان عندهم محتوى حقيقي كفاية دلوقتي ومكانوش موجودين:
- "أفضل ممارسات النسخ الاحتياطي" (Backup & DR)
- "أفضل أدوات مراقبة الأمن SIEM"

**العدد النهائي:** collections من 7 → **9**، كل شيء متحقق منه صفر مرات (schema + تصنيف + عدم تكرار + كل itemSlugs بترجع لمحتوى حقيقي موجود فعلًا).

---

## دفعة فيديوهات 1 من 10: دعم قوائم التشغيل (Playlists) + 7 عناصر حقيقية جديدة

صاحب المشروع بعت أول دفعة من فيديوهات حقيقية (بيجمعها 10 في كل رسالة لحد ما توصل 100). من فحص الروابط:

- **3 روابط فيديو مباشرة** (Jeremy's IT Lab Day 0 + OSI Model، TCM Security Ethical Hacking)
- **4 روابط قوائم تشغيل كاملة** (CCNA من Jeremy's IT Lab وNetworkChuck، Security+ وNetwork+ من Professor Messer)
- **3 روابط بحث** (مش فيديو محدد) — اتشالوا، محتاجين رابط مباشر فعلي في الدفعة الجاية

### مشكلة تقنية حقيقية اكتشفناها: الموقع مكانش بيدعم قوائم التشغيل خالص

الـ schema والواجهة الأمامية كانوا مبنيين على افتراض إن كل فيديو له معرّف واحد (11 حرف). أي رابط قائمة تشغيل (زي `?list=PLxxx...`) كان هيتحذف بصمت من غير أي خطأ ظاهر — الكود كان بيرجع `null` ويفلترها.

**الإصلاح (تغيير حقيقي في الكود، مش بس بيانات):**
- `mediaUrls.ts`: أضفنا `extractYouTubePlaylistId()` و`youtubePlaylistEmbedUrl()`
- `cmsTypes.ts`: أضفنا حقل `youtubePlaylistId` اختياري لنوع `CmsVideo`
- `Videos.tsx`: الصفحة دلوقتي بتفرّق بين فيديو مفرد وقائمة تشغيل — تضمين مختلف (`videoseries?list=`)، وشارة "قائمة تشغيل كاملة" على الصورة المصغّرة، وصورة غلاف بديلة (مش thumbnail يوتيوب لأن القوائم مالهاش thumbnail واحد)
- `validation.mjs`: عدّلنا الشرط ليقبل إما `youtubeId` أو `youtubePlaylistId` (مش يشترط الأول بس)

**العدد:** 9 → **16** فيديو (7 حقيقيين جداد: 3 فيديو + 4 قائمة تشغيل).

**⚠️ ملاحظة أمانة:** مقدرش أشغّل `pnpm install`/`typecheck` كامل من بيئتي (pnpm مش متاح، وnpm بيرفض بروتوكول `catalog:` بتاع pnpm workspaces). اتأكدت يدويًا من توازن الأقواس وتطابق كل import/export، بس التأكيد الكامل (`npm run typecheck` أو `npm run build`) لازم يتعمل من عندك قبل ما تثق في التغيير ده 100%.

**محتاج من صاحب المشروع:** روابط مباشرة (مش بحث) للعناصر التالتة الأخيرة في الدفعة (Nmap، Wireshark، Active Directory Fundamentals) في الدفعة الجاية.

---

## اكتشاف مهم: لوحة التحكم (Admin Dashboard) مسار منفصل تمامًا عن المولّد

صاحب المشروع سأل هل ينفع يستخدم لوحة التحكم بدل ما يطلب مني أدفع الكود مباشرة، عشان يوفر وقت. فحصت اللوحة بالكامل ولقيت حقيقتين مهمتين:

### 1. اللوحة موجودة وشغالة، وفكرتها مطابقة لطلبه بالظبط
`src/pages/Admin.tsx` فيه textarea بتقبل JSON خام (مش نموذج بحقول منفصلة)، بيتفحص عن طريق `server/admin/validate.ts`، وبيتكتب مباشرة على `src/content/*.json` عبر GitHub API. يعني فعلاً ممكن أجهز JSON جاهز، والمستخدم يلزقه في اللوحة بدل ما يستنى دفع كود مني.

### 2. لكن لقيت مسارين منفصلين تمامًا بيكتبوا على نفس الملفات، وده خطر حقيقي
- **مسار المولّد** (اللي بنستخدمه طول اليوم): `scripts/generator/*.mjs` + `*_CONTENT` arrays + `validation.mjs` — فيه كل قواعد الأمان اللي بنينها (رفض التكرار، فحص التصنيف، دعم قوائم التشغيل).
- **مسار اللوحة**: `server/admin/validate.ts` — **نسخة منفصلة تمامًا** من نفس منطق الفحص، **كانت ناقصة حمايتين حقيقيتين**:
  1. **مفيش فحص للـ subcategory خالص** — أي نص كان بيتقبل كـ subcategoryId حتى لو مش موجود في القائمة المسموحة (عكس المولّد اللي بيرفضه بـ `assertSubcategory`)
  2. **مفيش دعم لقوائم التشغيل خالص** — أي رابط playlist كان هيترفض برسالة خطأ، حتى بعد ما ضفنا الدعم في المولّد النهاردة

**الإصلاح:** أضفنا نفس الحمايتين لـ `server/admin/validate.ts`:
- نسخة من `ALLOWED_SUBCATEGORIES` بترفض أي تصنيف فرعي غير مسموح لنفس الفئة
- `extractYouTubePlaylistId()` ودعم `youtubePlaylistId` في فحص الفيديو، بنفس منطق المولّد

**تحقق حقيقي هالمرة (مش مراجعة يدوية بس):** قدرت أشغّل `npx tsc --noEmit` فعليًا على الملفات المعدَّلة بشكل منعزل (بدون pnpm الكامل) وعدّت من غير أخطاء تركيبية.

### ⚠️ تحذير مهم لازم يُراعى مستقبلًا
**لسه فيه خطر تعارض حقيقي بين المسارين:** لو حد ضاف محتوى عن طريق اللوحة، وبعدين أنا شغّلت سكريبت المولّد وكتبت فوق `src/content/*.json` بالكامل (زي ما كنت بعمل النهاردة)، **هينمسح أي حاجة اتضافت عن طريق اللوحة** لأنها مش موجودة في `TOPIC_CONTENT`/`VIDEO_CONTENT` بتاعتي. **الحل الآمن مستقبلًا:** أي تحديث للملفات لازم يستخدم منطق الدمج الموجود في `merge.mjs` (`loadExisting` + `mergeLists`) بدل الكتابة الكاملة المباشرة، أو نتفق على قاعدة واضحة مين بيضيف فين.

---

## اكتشاف أخطر: النسخة الحية فعليًا من اللوحة (على Vercel) مش نفس اللي صلّحتها

بعد الإصلاح السابق مباشرة، لقيت إن `server/admin/validate.ts` **مش الكود اللي شغال فعليًا على الموقع**. Vercel بيشغّل `api/cms/[...path].ts` بدل منه — وهو **نسخة منفصلة مكررة يدويًا بالكامل** من كل منطق اللوحة (بسبب قيود في bundler الخاص بـVercel مع استيراد ملفات فرعية، حسب تعليق في الكود نفسه). يعني عندنا **نفس المنطق الحرج مكرر في مكانين مختلفين قابلين للانحراف عن بعض بصمت** — وده بالظبط اللي حصل: نفس الثغرتين (فحص subcategory، ودعم القوائم) موجودين في النسخة الحية بعد ما صلّحتهم في النسخة التانية.

**التوصية:** إزالة لوحة التحكم بالكامل والاعتماد على الموقع static 100% — القرار النهائي لصاحب المشروع.

## استخدام الأداة الآمنة الموجودة أصلًا للدمج (`index.mjs --append`)

لاحظ صاحب المشروع (بحق) إن المولّد المفروض "يزود على الموجود مش يمسحه". اكتشفت إن `scripts/generator/index.mjs` **فيه أصلًا وضع دمج آمن جاهز** (`--append` بيحمّل المحتوى الموجود عبر `loadExisting()`/`mergeLists()` من `merge.mjs` قبل ما يضيف أي حاجة جديدة)، وكنت بستخدم بدله سكريبتات يدوية بسيطة (`generateArticles()` + الكتابة المباشرة) طول اليوم — دي كانت آمنة بس لأن المصفوفات كانت المصدر الوحيد للمحتوى، مش لأنها الطريقة الصح.

**من دلوقتي فصاعدًا:** أي إضافة محتوى هتستخدم `node scripts/generator/index.mjs --type=X --append --apply` بدل الكتابة المباشرة، عشان الدمج يبقى مضمون دايمًا بغض النظر عن أي حاجة تانية ضافت محتوى.

أضفنا `artifacts/techpulse-ar/content/generated/` لـ`.gitignore` (مجلد staging مؤقت بيتولّد من الأداة دي، مش المفروض يتحفظ في git).

---

## تنفيذ التوصية: إزالة لوحة التحكم بالكامل — الموقع static 100% الآن

بعد التوضيح الكامل لصاحب المشروع (ثغرتين أمان + نسخة الكود المكررة اللي بتنحرف بصمت + خطر التعارض مع المولّد)، تم الاتفاق على إزالة اللوحة بالكامل.

**اتشال:**
- `src/pages/Admin.tsx`, `src/pages/adminTabs.tsx`, `src/lib/adminApi.ts`, `src/components/admin/`
- `server/admin/` بالكامل (cookies, github, router, store, token, validate)
- `api/cms/` بالكامل (الدالة الفعلية اللي كانت شغالة على Vercel)

**اتصلّح تبعًا لكده (عشان الموقع يفضل شغال بدون أي كسر):**
- `src/App.tsx`: حذف route `/admin` واستيراد `Admin`
- `src/components/layout/Footer.tsx`: حذف رابط اللوحة من الفوتر
- `src/hooks/useAllArticles.ts`: كان بيحاول يجيب المقالات من `/api/cms/public/articles` أولًا (مع fallback للملف الثابت) — بقى يعتمد على الملف الثابت مباشرة بس، مطابق تمامًا لقرار "static بالكامل"
- `server/render-server.ts`: حذف كل منطق التعامل مع `/cms/api/*` (لسيرفرات زي Render اللي مش Vercel)
- `vercel.json`: حذف قاعدة إعادة التوجيه لـ`/api/cms/*`
- `package.json`: حذف تبعية `@vercel/node` (كانت مستخدمة بس لدالة اللوحة)

**تحقق:** فحص شامل (`grep`) للتأكد من عدم وجود أي إشارة متبقية لـ`api/cms` أو `/admin` أو `adminApi` في أي مكان بالكود — صفر نتائج. فحص TypeScript معزول على الملفات المعدَّلة الرئيسية أكّد عدم وجود أخطاء تركيبية حقيقية (الأخطاء الوحيدة الظاهرة كانت بسبب عدم توفر إعداد الـpath-aliases في الاختبار المعزول، مش أخطاء منطقية).

**الموقع دلوقتي مصدر حقيقة واحد بس:** `scripts/generator/*.mjs` (بوضع `--append --apply`) → `src/content/*.json` → مبني ومنشور. مفيش أي مسار كتابة تاني، فمفيش أي احتمال تعارض أو انحراف بين نسختين من نفس المنطق تاني.

---

## استباق مشكلة نمو الحجم: فصل بيانات القوائم عن نص المقال الكامل

صاحب المشروع سأل سؤال استباقي مهم: هل ملفات المحتوى (خصوصًا المقالات) هتكبر مع نمو المحتوى وتسبب مشكلة؟

**الوضع الحالي:** `articles.json` = 40 كيلوبايت لـ20 مقال (صغير جدًا، مفيش مشكلة الآن). **لكن المشكلة الحقيقية:** الملف ده بيتحمّل بالكامل (بما فيه نص كل مقال كامل) في **كل صفحة** بتستخدم `useAllArticles()` — بما فيها صفحات القوائم اللي بتعرض عنوان وملخص بس، مش النص الكامل. مع مقالات أطول وأكتر (الهدف الفعلي)، ده هيبقى ميجا بايتات بتتحمّل لكل زائر حتى لو مفتحش أي مقال، وهيبطّئ الموقع كله.

**الحل (مطبَّق الآن، قبل ما يبقى مشكلة فعلية):**
- المولّد دلوقتي بيكتب ملفين لكل تشغيلة `--apply`: `articles.json` (كامل، فيه النص) و**`articles-index.json`** (خفيف، بدون حقل `body`) — `writeJsonIndex()` جديدة في `utils.mjs`
- `useAllArticles()` بقى بيستخدم النسخة الخفيفة بس (مستخدمة في كل صفحات القوائم والصفحة الرئيسية)
- Hook جديد `useArticleBody(slug)` بيعمل `import()` ديناميكي لملف المقالات الكامل **بس لما حد يفتح مقال محدد فعليًا** — Vite بيقسّمه لملف JS منفصل تلقائيًا، فمحتوى كل المقالات الكاملة مش جزء من الحزمة الأساسية للموقع خالص

**النتيجة:** حجم الحزمة الأساسية للموقع دلوقتي بيكبر بس مع عدد المقالات وملخصاتها (صغير جدًا)، مش مع طول كل مقال. لو وصلنا لـ500 مقال بمتوسط 2000 كلمة، النص الكامل هيتحمّل بس لمين فاتح المقال ده تحديدًا، مش لكل زائر.

**التحقق:** فحصت كل الكود ولقيت صفر أماكن تانية بتستخدم حقل `body` غير صفحة تفاصيل المقال نفسها، فالتغيير آمن 100% لباقي الصفحات. اختبرت التوليد الفعلي (20 مقال → 20 كيلوبايت index مقابل 38 كيلوبايت كامل).

---

## خطة التوسع لحجم كبير جدًا (100 ألف مقال+) — للمرجعية المستقبلية

صاحب المشروع وضّح هدفه: موقع أشمل من المنافسين، بمحتوى متخصص قد يصل لـ100,000 مقال. الخطة موثّقة هنا عشان أي جلسة شغل جاية تكمل منها بدل ما تعيد التفكير من الصفر.

### نقاط التحوّل بالأرقام (مش قرارات فورية، بس خريطة طريق)

| الحجم | الإجراء |
|---|---|
| **لحد ~500 مقال إجمالي** (الوضع الحالي) | لا تغيير — `articles.json` + `articles-index.json` كافيين تمامًا |
| **~500 – 5,000 مقال** | تقسيم لملف منفصل **لكل فئة رئيسية** (`articles-cybersecurity.json`, `articles-windows.json`...)، مع pagination جوه كل فئة (مش تحميل الفئة كاملة مرة واحدة) |
| **آلاف لعشرات آلاف** | تقسيم أعمق (لكل subcategory، أو نطاق زمني)، + إعادة نظر في استضافة static بالكامل |
| **عشرات آلاف فأكثر (الهدف النهائي: 100,000)** | **خدمة بحث متخصصة إلزامية** (Algolia / Meilisearch / Typesense) — البحث النصي السريع على هذا الحجم مستحيل من غير index بحث حقيقي منفصل عن تخزين المحتوى، ومحاولة عمله بملفات JSON فقط هترجّع نفس مشكلة "تحميل حاجة ضخمة لكل زائر" اللي حلّيناها بس على المقالات |

### الرسالة الأهم
**العنق الحقيقي للزجاجة عند الحجم ده هو إنتاج محتوى حقيقي متخصص وغير مكرر، مش الكود أو التخزين.** المعمارية قابلة للتوسع خطوة بخطوة زي الجدول فوق، لكن الوصول لـ100,000 مقال حقيقي (مش مولَّد آليًا بنفس أخطاء بداية المشروع) هدف طويل المدى يحتاج إنتاج محتوى مستمر، مش قرار تقني واحد.

**لما يوصل عدد المقالات الفعلي لـ~200-300 مقال حقيقي، دي نقطة تنفيذ فعلي أول خطوة (التقسيم حسب الفئة) بعينة حقيقية بدل التخمين المبكر دلوقتي.**

---

## دفعة محتوى جديدة: 8 مقالات + 6 مقارنات (باستخدام أداة الدمج الآمنة `--append --apply`)

أول استخدام فعلي للأداة الصح (`scripts/generator/index.mjs --append --apply`) بدل السكريبتات اليدوية — نتائج نظيفة: `+8 new, ~0 merged` للمقالات و`+6 new, ~0 merged` للمقارنات (يعني كل المحتوى القديم اتحافظ عليه صح، مفيش أي دمج غير متوقع).

**8 مقالات جديدة** (IT/أمن شبكات): VLAN أساسيات، مراقبة SNMP، مصادقة 802.1X، الاحتفاظ بالسجلات، استراتيجية تحديثات Windows، DHCP Failover، خادم Syslog مركزي، تقسيم الشبكة للامتثال.

**6 مقارنات جديدة:** VMware vSphere vs Proxmox VE، pfSense vs OPNsense، Zabbix vs Nagios، UniFi vs Meraki، Ansible vs PowerShell DSC، Cloudflare vs Akamai.

**العدد الحالي:** 28 مقال، 33 مقارنة، 16 فيديو، 9 مجموعات.

**مراجعة تصنيف يدوية (زي المعتاد):** لقيت مقارنتين (VMware/Proxmox وAnsible/DSC) اتحطوا تلقائيًا تحت "أمن الشبكات" بس هما فعليًا أدوات بنية تحتية/برمجيات، مش أدوات أمان بالمعنى الحرفي — صلّحتهم لـ"برمجيات وخدمات" بنفس المنطق اللي اتطبّق قبل كده على RDS/Citrix وVeeam/Acronis.

**ملاحظة تقنية مهمة:** التصحيح ده اتعمل بتعديل مباشر على الملف الحي، **مش عن طريق إعادة تشغيل أداة الدمج** — لأن منطق الدمج (`mergeRecord`) بيفضّل القيمة الموجودة أصلًا لو كانت متاحة، يعني إعادة التوليد كانت هتتجاهل التصحيح وتسيب القيمة القديمة الغلط. الدرس: **أداة الدمج مصممة لإضافة محتوى جديد، مش لتصحيح محتوى موجود** — أي تصحيح على بيانات حية لازم يتعمل بتعديل مباشر ومقصود، مش عبر إعادة التوليد.

**التحقق:** صفر أخطاء تحقق، صفر تكرار، صفر روابط مكسورة في الـcollections، صفر صور مكررة في كل الـ6 مقارنات الجديدة.

---

## دفعة محتوى إضافية: 7 مقالات + 6 مقارنات (تنفيذًا لـ"كمل")

**7 مقالات جديدة** (خطة كانت 8، لقيت نفسي كتبت 7 فعليًا — والنظام أمسك الفرق ده تلقائيًا برسالة تحذير واضحة `capping at 7 instead of 8` بدل ما يفترض العدد المطلوب، بالظبط الحماية اللي بنينها): Hyper-V Checkpoints، هجمات MFA Fatigue، قراءة Event Viewer، Wi-Fi 6 مقابل 5، مراقبة الدارك ويب، SSD مقابل HDD للسيرفرات، مبدأ أقل الصلاحيات.

**6 مقارنات جديدة:** Duo Security vs Microsoft Authenticator، Terraform vs Ansible، Datto vs Veeam، Qualys vs Nessus، Google Workspace vs Microsoft 365، Tailscale vs VPN تقليدي.

**تحديث الـcollections:** ربطت المحتوى الجديد المناسب بـ"أفضل أدوات IAM" و"أفضل أدوات SIEM ومراقبة الأمن".

**العدد الحالي:** 35 مقال، 39 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء تحقق، صفر تكرار، صفر روابط مكسورة، صفر صور مكررة.

---

## إصلاح عاجل: كسرت النشر (Vercel Build) بسبب حذف تبعية بدون تحديث lockfile

**المشكلة (مسؤوليتي بالكامل):** لما شلت لوحة التحكم، شلت `@vercel/node` من `package.json` — بس معنديش `pnpm` في بيئة العمل عشان أحدّث `pnpm-lock.yaml` بنفس الوقت. النتيجة: **كل نشر بعد كوميت الإزالة كان بيفشل فورًا** بخطأ `ERR_PNPM_OUTDATED_LOCKFILE` لأن Vercel بيستخدم `--frozen-lockfile` (بيرفض أي عدم تطابق بين الملفين).

**اكتشفتها من صاحب المشروع بعد ما بعتلي لوج الخطأ الفعلي من Vercel.**

**الإصلاح:** رجّعت `@vercel/node@^3.2.0` لـ`package.json` بالظبط زي ما `pnpm-lock.yaml` متوقّع (نفس الـspecifier). التبعية دلوقتي مش مستخدمة فعليًا (الكود اللي كانت بتخدمه اتشال)، لكن إبقاؤها موجودة كتبعية غير مستخدمة أهون بكتير من كسر النشر بالكامل.

**الدرس للمستقبل:** أي تعديل على `package.json` في مشروع بيستخدم `pnpm` **لازم يتحقق منه بتشغيل `pnpm install` فعليًا** قبل الدفع، مش بس بمراجعة الكود يدويًا — ومفيش `pnpm` في بيئة العمل دي، فأي تعديل تبعيات مستقبلي **لازم يتفحص من صاحب المشروع محليًا قبل الدفع**، أو يُتجنّب تمامًا لو ممكن.

---

## دفعة محتوى: 7 مقالات + 6 مقارنات (بعد تصليح مشكلة النشر)

**7 مقالات جديدة:** أول ساعة بعد اكتشاف Ransomware، تقليل فاتورة السحابة، أمان الطابعات، عزل المتصفح، Shadow IT، التحكم في USB، مراقبة انتهاء الشهادات.

**6 مقارنات جديدة:** Bitwarden Business vs Keeper، Rapid7 InsightVM vs Tenable.io، Postman vs Insomnia، GitHub Actions vs Jenkins، Grafana vs Kibana، AnyDesk vs TeamViewer.

**العدد الحالي:** 42 مقال، 45 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار، صفر صور مكررة.

---

## توضيح ورّد على ملاحظة الصور: مش لوجوهات، مجرد "صورة ذات صلة"

صاحب المشروع وضّح إن قصده مش شعارات حقيقية إلزامية — بس صورة "ذات صلة" بالمحتوى، الشعار كان مجرد مثال للتبسيط.

**راجعت الموضوع من الزاوية الصح:** فحصت الحالات اللي كان الطرفين فيها بنفس الـtheme بالظبط (يعني احتمال يحصل تعارض ويرجع صورة عامة غير مرتبطة):
- **PS5 vs Xbox** (console+console): طلعت فعلًا صورة **غير مرتبطة خالص** (لوحة دوائر إلكترونية عامة) — **صلّحتها** بإضافة ربط منطقي (`console → gpu`، كرت الشاشة له علاقة حقيقية بمكونات أجهزة الألعاب).
- **الساعات** (Apple Watch vs Galaxy Watch): طلعت **مظبوطة فعلًا من غير تدخل** — النظام بيلاقي "Apple" و"Samsung" في الاسم نفسه ويرجّع شعاراتهم الحقيقية تلقائيًا.
- **ChatGPT vs Claude**: طلعت صورة تقنية عامة مقبولة (مرتبطة بالبرمجة/التقنية)، مش مثالية 100% بس مش غلط بالكامل.

**الخلاصة:** من كل الحالات اللي فيها خطر تعارض، حالة واحدة بس كانت فعلًا محتاجة تصليح، وده يعطي طمأنينة إن النظام شغال صح في معظم الحالات — مش محتاج مراجعة شاملة لكل الـ45 مقارنة.

---

## دفعة محتوى: 7 مقالات + 6 مقارنات (اتفقنا على "كمل" في كل جلسة)

**7 مقالات جديدة:** تمارين محاكاة الحوادث (Tabletop)، إرشادات NIST لكلمات المرور، NAC أساسيات، النسخ الاحتياطي السحابي مقابل المحلي، فحص الثغرات مقابل اختبار الاختراق، أمان DNS، تشفير الأقراص بـBitLocker.

**6 مقارنات جديدة:** BitLocker vs VeraCrypt، Burp Suite vs OWASP ZAP، Snort vs Suricata، GitLab vs GitHub، Docker vs Podman، Cisco ISE vs Aruba ClearPass.

**تحديث الـcollections:** ربطت المحتوى الجديد بـ"أفضل أدوات IAM" و"أفضل أدوات SIEM والمراقبة".

**فحص خاص (بعد درس PS5/Xbox):** راجعت كل المقارنات الجديدة للتأكد إن مفيش طرفين بنفس الـtheme بالظبط (السبب اللي أدى لمشكلة الصورة غير المرتبطة قبل كده) — كل الـ6 مقارنات دي كل طرف فيها بـtheme مختلف عن التاني، فمفيش خطر تعارض من الأساس.

**العدد الحالي:** 49 مقال، 51 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار، صفر روابط مكسورة، صفر صور مكررة.

---

## دفعة محتوى: 7 مقالات + 6 مقارنات

**7 مقالات جديدة:** قواعد Windows Firewall المتقدمة، برامج محاكاة التصيد، ثغرات XSS، Server Core مقابل Desktop Experience، إدارة مفاتيح API بأمان، الأمان الفيزيائي لغرفة السيرفرات، هجمات سلسلة التوريد.

**6 مقارنات جديدة:** Sysmon vs Windows Default Auditing، Have I Been Pwned vs خدمات مراقبة مؤسسية، Nextcloud vs ownCloud، Prometheus vs Datadog، Metasploit vs الاستغلال اليدوي، Microsoft Purview vs أدوات DLP تقليدية.

**العدد الحالي:** 56 مقال، 57 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار، صفر صور مكررة.

---

## دفعة محتوى: 7 مقالات + 6 مقارنات

**7 مقالات جديدة:** فحص أمان صور الحاويات، عزل شبكة الضيوف، SPF/DKIM/DMARC، التأمين السيبراني (إيه اللي بيغطيه فعليًا)، إدارة التغيير في IT، تصنيف البيانات، مقارنة طرق المصادقة الثنائية (SMS/تطبيق/مفتاح مادي).

**6 مقارنات جديدة:** YubiKey vs تطبيق مصادقة، Palo Alto Prisma Access vs Zscaler، Elastic Stack vs Splunk، Rclone vs rsync، Netskope vs Prisma SaaS، WSUS vs Intune.

**العدد الحالي:** 63 مقال، 63 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار، صفر صور مكررة.

---

## تحسين الصفحة الرئيسية: مقدمة نصية قبل صورة المقال المميز

**المشكلة:** أول حاجة زائر جديد بيشوفها في الموقع كانت صورة مقال محدد (مثلًا "دليل 2FA") مع نص متراكب فوقها — صورة ضيقة الموضوع مش بتعبّر عن الموقع ككل (أمن شبكات، Windows، سحابة، مقارنات...). اتأكدت كمان إن مفيش أي صور فاضية أو مكسورة في البيانات نفسها (فحصت كل الـ138 عنصر) — المشكلة كانت في العرض، مش في البيانات.

**الحل:** أضفنا قسم مقدمة نصية واضح **قبل** قسم المقال المميز مباشرة — اسم الموقع + الوصف التعريفي الموجود بالفعل في الفوتر (لضمان اتساق النص عبر الموقع، مش نص جديد مُخترع). كده أول حاجة الزائر بيشوفها هوية الموقع نفسه، بعدين المحتوى.

**ملاحظة تحقق:** الملف بيستخدم JSX، ومقدرش أعمل `pnpm install` كامل للتحقق النهائي — راجعت الكود يدويًا وعملت فحص TypeScript معزول (نفس القيود المعروفة من قبل)، محتاج `npm run typecheck` أو معاينة فعلية بعد النشر للتأكد الكامل.

---

## دفعة محتوى: 6 مقالات + 6 مقارنات

**6 مقالات جديدة:** حقن SQL، أتمتة المهام بـTask Scheduler، التهديد الداخلي، SD-WAN، قائمة تحقق للعمل عن بُعد الآمن، تدوير كلمة مرور المدير المحلي (LAPS).

**6 مقارنات جديدة:** LAPS vs الإدارة اليدوية، Wazuh vs OSSEC، Twingate vs VPN تقليدي، SolarWinds NPM vs PRTG، Burp Suite vs Nikto، Wireshark vs tcpdump.

**العدد الحالي:** 69 مقال، 69 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار، صفر صور مكررة.

---

## إصلاح Bug حقيقي: المساحة الفاضية تحت صورة المقال المميز

صاحب المشروع بعت صور فعلية من الموقع الحي، وده كشف مشكلة أوضح بكتير مما كنا نتخيل.

**السبب الجذري (اتأكد منه بالكود مباشرة):** صورة المقال المميز كان لها ارتفاع ثابت (400-500 بكسل)، لكن عمود "الأخبار الشائعة" جنبها بيحتوي على 3 مقالات وبيطلع أطول من كده. CSS Grid بيمدّ العمودين ليتساووا في الطول تلقائيًا (السلوك الافتراضي)، فالحاوية اللي حوالين الصورة بتتمدد، لكن **الصورة نفسها كانت مثبّتة بارتفاع محدد ومبتكبرش معاها** — فبيفضل فراغ فاضي بالظبط بقد الفرق، وده اللي ظهر في الصورة التانية.

**الإصلاح:** غيّرنا ارتفاع الصورة من قيمة ثابتة (`h-[400px] md:h-[500px]`) إلى `h-full` (تمتلئ الحاوية بالكامل مهما كان ارتفاعها) مع `min-h-[400px]` كحد أدنى أمان. دلوقتي الصورة هتتمدد تلقائيًا لتطابق ارتفاع عمود الأخبار الشائعة، مفيش فراغ.

**بخصوص كون الصورة "معبّرة عن الموقع":** الصورة الحالية (قفل أحمر على لوحة مفاتيح بإضاءة خضراء) صورة نمطية معروفة لمواقع الأمن السيبراني/التقنية عمومًا — أعتقد إنها مقبولة كصورة عامة تمثيلية، مش لازم تكون "صورة الموقع الرسمية" بقدر ما هي انطباع بصري أول مناسب. لو لسه حاسس إنها مش مناسبة بعد ما تشوف الإصلاح، قولّي وأغيّرها لصورة تانية.

**تحقق:** فحص تركيبي معزول لملف `ArticleCard.tsx` — لا أخطاء حقيقية (الأخطاء الظاهرة كلها بسبب عدم توفر أنواع React في بيئة الاختبار المعزولة، نفس القيد المعروف من قبل).

---

## تصحيح الإصلاح السابق: `h-full` كان حل غلط، صلّحناه صح

صاحب المشروع نبّهني (وكان محق تمامًا): خلي الصورة تتمدد (`h-full`) عشان تطابق ارتفاع عمود الأخبار الشائعة كان **حل أسوأ من المشكلة الأصلية** — لو عمود الأخبار الشائعة طويل، الصورة كانت هتطول معاه بشكل غير طبيعي وتاخد طول الصفحة كله.

**الحل الصح:** بدل ما نخلي أي عمود "يتمدد" ليطابق التاني، خلينا الاتنين ياخدوا ارتفاعهم الطبيعي بس (`items-start` بدل السلوك الافتراضي `items-stretch` في CSS Grid). كده:
- صورة المقال المميز ترجع لحجمها الثابت المعقول (400-500 بكسل) زي الأصل
- عمود الأخبار الشائعة ياخد طوله الطبيعي (سواء أطول أو أقصر من الصورة)
- **مفيش تمدد قسري لأي حاجة، ومفيش فراغ فاضي** — كل عمود مستقل بطوله الحقيقي

ده حل أنضف وأصح هندسيًا من الفكرة الأولى، وشلنا الـ`h-full` الزيادة من الكود بعد ما بقى غير محتاج.

---

## تنفيذ اقتراحات تحسين الصفحة الرئيسية

**1. قائمة "الأخبار الشائعة" أصبحت مدمجة:** بدل 3 كروت كاملة (صورة كبيرة + عنوان + ملخص + بيانات)، بقت قائمة مرقّمة مدمجة (صورة مصغّرة 64×64 + عنوان بس). الطول الإجمالي دلوقتي ~300-325 بكسل تقريبًا، قريب جدًا من طول صورة المقال المميز (400-500 بكسل) — توازن بصري أفضل بكتير، مفيش عمود أطول بكتير من التاني.

**2. قسم المقارنات:** اتأكدت إنه **موجود بالفعل** في الصفحة الرئيسية (قسم منفصل تحت "أحدث المقالات" مباشرة)، فمكانش محتاج إضافة قسم مكرر — بس اتأكدت من مكانه ومحتواه.

**تحقق:** فحص توازن الأقواس + فحص TypeScript معزول لملف `Home.tsx` — لا أخطاء حقيقية جديدة (بعد استبعاد نفس أخطاء البيئة المعزولة المعروفة من قبل).

---

## أول دفعة أخبار حقيقية حالية + إصلاح جوهري في منطق "الشائع الآن"

صاحب المشروع طلب نركّز على "أحدث الأخبار" — ده استراتيجية التميّز اللي اتفقنا عليها من البداية. بحثت فعليًا في مصادر أمن سيبراني حقيقية (SecurityWeek، بتاريخ 1-3 أغسطس 2026) وكتبت **5 مقالات إخبارية حقيقية** (مش أدلة عامة)، كل واحدة بمصدر حقيقي مذكور ورابط للمقال الأصلي:

1. ثغرات SonicWall SMA1000 مُستغلة فعليًا في هجمات فدية (عصابة INC)
2. ثغرة N-central (CVE-2026-18577) استُغلّت بعد تجاوز الترقيع الأول
3. ثغرة CosmosEscape في Azure Cosmos DB
4. حملة رش كلمات مرور ضخمة ضد Azure CLI
5. Ruby on Rails تُصلح ثغرة RCE حرجة غير مُصادَق عليها

كل مقال فيه: الخبر نفسه (بارافريز كامل، مفيش اقتباس مباشر طويل)، ليه مهم لمدير النظام، خطوات عملية فورية، ورابط المصدر الأصلي للشفافية.

### اكتشاف واكتشاف مهم أثناء الإضافة

**المشكلة 1:** المولّد بيوزّع التواريخ بالتساوي حسب ترتيب الإضافة في المصفوفة، مش حسب التاريخ الحقيقي — فالأخبار دي طلعت بتواريخ من مارس-يونيو 2026 بدل التاريخ الحقيقي (1-3 أغسطس). صلّحتها بإضافة حقل `realDate` اختياري لعناصر المحتوى الإخباري تحديدًا، يتجاوز التوزيع التلقائي.

**المشكلة 2 (الأهم):** "الشائع الآن" على الصفحة الرئيسية كان بيتحدد حسب **ترتيب المقال في المصفوفة**، مش حسب التاريخ الفعلي! يعني مقالات من 2022 كانت لسه معلّمة "شائع الآن" بينما أخبار اليوم الحقيقية مكانتش هتظهر خالص. **صلّحت المنطق بالكامل**: دلوقتي المقال المميز و"الشائع الآن" بيتحددوا بترتيب التاريخ الفعلي (الأحدث أولًا)، مش بموضع المقال في الكود — إصلاح جذري يضمن إن أي خبر حقيقي جديد نضيفه هيظهر فورًا كـ"شائع" تلقائيًا من غير أي تعديل يدوي إضافي مستقبلًا.

**النتيجة الحالية:** المقال المميز والـ3 "شائع الآن" كلهم أخبار حقيقية من 1-3 أغسطس 2026.

**العدد الحالي:** 74 مقال (منهم أول 5 أخبار حقيقية)، 69 مقارنة، 16 فيديو، 9 مجموعات.

---

## إصلاح جزئي: صور المقالات المتكررة (4 أغسطس 2026)

صاحب المشروع لاحظ إن صور المقالات متكررة وبعضها مش مرتبط بالمحتوى. فحصت وأكدت المشكلة رقميًا: **74 مقال بيرجعوا لـ10 صور بس فعليًا** (صورة واحدة اتكررت 14 مرة).

### السبب الجذري
- المخزون الحقيقي للصور المُتحقّق منها (`P` object في `images.mjs`) فيه **19 صورة فعلية بس**
- أسوأ من كده: 34 اسم "theme" مختلف كانوا بيترجموا لنفس الصور دي بتكرار كبير (مثلًا 4 أسماء themes مختلفة كانوا بيرجعوا **نفس الصورة بالظبط**)
- بما إن كل مقال كتبته له `theme` ثابت، ومعظم مقالات IT/أمن الشبكات بتستخدم themes متشابهة (security, network, windows)، النتيجة كانت تكرار شديد وواضح

### الإصلاح المُنفَّذ
- أضفت نظام "تجميعات" (`THEME_POOLS`): بدل ما كل theme يرجّع صورة واحدة ثابتة، بيختار من مجموعة صور مرتبطة بصريًا (2-4 صور) باستخدام hash ثابت من الـslug — نفس المقال دايمًا بياخد نفس الصورة (ثبات عند إعادة البناء)، لكن مقالات مختلفة بنفس الـtheme بتتوزع على صور مختلفة
- أضفت صورة حقيقية جديدة واحدة (تم التحقق منها فعليًا عبر فتح صفحتها على Unsplash والتأكد إنها **مجانية** مش Unsplash+ مدفوعة) لموضوعات التصيد/البريد الإلكتروني

### النتيجة الصادقة
تحسّن من **10 صور فريدة إلى 13** من أصل 74 مقال. **تحسين حقيقي لكنه جزئي، مش حل كامل.**

### ليه مكملتش لحل كامل
التحقق من كل صورة جديدة يدويًا (فتح صفحتها على Unsplash، التأكد إنها مجانية مش مدفوعة، استخراج رابط CDN الحقيقي) عملية بطيئة جدًا لكل صورة — جربتها 4 مرات، اتنين طلعوا صور موجودة أصلًا أو مدفوعة، واحدة بس كانت جديدة وصالحة فعليًا.

### الحل الكامل يحتاج قرار
1. **الأسرع:** مفتاح API حقيقي من Unsplash (مجاني، بيدّي بحث آلي عن صور مجانية بالفعل بدون تحقق يدوي لكل صورة) — يحتاج تسجيل حساب مطور على unsplash.com
2. **البديل:** استمرار في التحقق اليدوي صورة بصورة على عدة جلسات (بطيء لكن ممكن)
3. **الأبسط:** تقليل الاعتماد على صور "عامة" أصلًا، والتركيز على صور مرتبطة حرفيًا بموضوع كل مقال (يحتاج نفس عملية البحث اليدوي بس بتنويع أكبر)

**التوصية:** لو حابب حل كامل وسريع، الحصول على مفتاح Unsplash API (مجاني للاستخدام غير التجاري بحجم معقول) هو الأنسب.

---

## دفعة محتوى: 7 مقالات + 6 مقارنات

**7 مقالات جديدة:** الفخاخ الرقمية (Honeypots)، قياس فعالية تدريب الوعي الأمني، الشبكات المعزولة فيزيائيًا، أخطاء إعداد التخزين السحابي (S3)، تحديد معدل طلبات API، الرقابة المزدوجة، نمذجة التهديدات بـSTRIDE.

**6 مقارنات جديدة:** Okta vs JumpCloud، CrowdStrike vs Microsoft Sentinel، AWS GuardDuty vs Defender for Cloud، HashiCorp Vault vs AWS Secrets Manager، Datadog vs New Relic، Auth0 vs Firebase Authentication.

**العدد الحالي:** 81 مقال، 75 مقارنة، 16 فيديو، 9 مجموعات — صفر أخطاء، صفر تكرار slugs، صفر صور مكررة في المقارنات الجديدة. (79/81 صورة مقال فريدة — تكرار بسيط 2x لصورتين بس، مقبول عند هذا الحجم بدون استخدام API.)

---

## تحوّل استراتيجي: محتوى أعمق بدل محتوى أكتر (4 أغسطس 2026)

صاحب المشروع طلب تحوّل واضح: الهدف مش عدد أكبر من المقالات/المقارنات، الهدف موقع يبقى **مرجع حقيقي (Knowledge Base)** — محتوى الناس فعلًا ترجعله، مش ملخص سريع. حتى لو ده معناه دفعات أصغر لكل مقال.

**أول مقال بالمعيار الجديد:** "الدليل الشامل لإعداد وإدارة Active Directory من الصفر" — **~6000 حرف** (مقابل متوسط 597 حرف للمقالات السابقة، يعني أطول بـ10 أضعاف تقريبًا). بيغطي: المتطلبات، خطوات تثبيت تفصيلية بأوامر PowerShell حقيقية، تصميم هيكل OU، أساسيات Group Policy، ممارسات أمان، **3 مشاكل شائعة حقيقية وحلولها**، وقسم أسئلة شائعة (FAQ) كامل.

**الخطة القادمة:** لو المستوى ده مناسب، هستمر بنفس العمق (دفعات أصغر عددًا، 1-3 مقالات لكل دفعة بدل 6-7، لكن كل واحد بعمق مماثل) بدل التوسع الأفقي السريع.

---

## 🔴 إصلاح حرج: صفحات المقالات كانت فاضية لكل المستخدمين (مش مشكلة إنترنت)

صاحب المشروع بلّغ إن صفحات المقالات فاضية، وافترض إنها مشكلة إنترنت عنده. **راجعت الكود ولقيت الحقيقة: bug برمجي حقيقي مني، بيأثر على كل مستخدم بيفتح أي صفحة مقال.**

### السبب بالتفصيل

قاعدة أساسية في React: أي Hook (`useState`, `useEffect`, `useSEO`...) **لازم يتنادى بنفس الترتيب في كل مرة يترندر فيها الكومبوننت، من غير أي شرط**. لما بنيت `useArticleBody` (التحميل الديناميكي لنص المقال الكامل) قبل كده، ضفت شرطين `return` مبكرين (لو لسه بيحمّل، أو لو المقال مش موجود) — **لكن نداء `useSEO(...)` كان موجود أصلًا في الكود من قبل، تحت الشرطين دول**.

النتيجة: أول مرة الصفحة بتترندر، `isLoading` بيكون `true`، فالكومبوننت بيرجع (return) قبل ما يوصل لـ`useSEO` خالص. لما التحميل يخلص، الكومبوننت بيترندر تاني وهالمرة بيوصل لـ`useSEO` — **يعني عدد الـHooks المستدعاة اختلف بين الرندرين**. React بيرفض ده تمامًا وبيوقع (crash) — وفي بيئة الإنتاج (production build)، الخطأ ده غالبًا بيظهر كصفحة فاضية بدل رسالة خطأ واضحة.

### الإصلاح

نقلت `useSEO(...)` لأول الكومبوننت، **قبل** أي شرط return، واستخدمت `article?.title?.[language]` (استعلام آمن) بدل `article.title[language]` عشان يشتغل حتى قبل ما يتحمّل المقال. راجعت باقي صفحات الموقع (المقارنات، الفيديوهات، الفئات، البحث، الصفحات العامة) — **كلها كانت صح من الأساس**، المشكلة كانت في `ArticleDetail.tsx` بس.

### الاعتذار والدرس

المشكلة دي بسببي أنا، مش الإنترنت عندك. الدرس: أي تعديل مستقبلي على كومبوننت فيه Hooks لازم يتراجع بعناية للتأكد إن كل الـHooks بتتنادى بنفس الترتيب في كل الحالات (تحميل، خطأ، نجاح) — مش بس نتأكد من التركيب اللغوي للكود.

---

## ترقية أول 4 مقالات أساسية لمعيار "المرجع" الجديد

بعد موافقة صاحب المشروع على معيار مقال Active Directory، بدأنا فعليًا نرفّع مستوى المقالات القديمة (مش بس المحتوى الجديد) — ابتدأنا بأهم 4 مقالات أساسية (الأكتر احتمالًا لزيارات بحث عضوية):

| المقال | قبل | بعد |
|---|---|---|
| المصادقة الثنائية (2FA) | 629 حرف | 2942 حرف |
| التصيد الإلكتروني | 388 حرف | 2084 حرف |
| مديرو كلمات المرور | 384 حرف | 2274 حرف |
| VPN أساسيات | 186 حرف | 2306 حرف |

كل مقال دلوقتي فيه أقسام حقيقية متعددة (مش بس مقدمة وخلاصة)، تفاصيل تقنية دقيقة (زي أنواع بروتوكولات VPN، معمارية Zero-Knowledge لمديري كلمات المرور، أنواع التصيد المختلفة)، وأسئلة شائعة حقيقية.

**ملاحظة تقنية:** التحديث ده كان **تصحيح لمحتوى موجود**، مش إضافة جديدة — يعني اتطبّق بتعديل مباشر على `TOPIC_CONTENT` في المصدر + تصحيح مباشر للملف الحي (نفس الدرس من قبل كده: أداة الدمج بتفضّل القيمة الموجودة، فمش تصلح للتصحيحات).

**الخطة القادمة:** هنكمل ترقية باقي المقالات القديمة تدريجيًا على دفعات، بالتوازي مع كتابة محتوى جديد بنفس المعيار من الأساس.

---

## دفعة "الاتنين مع بعض": ترقية 3 مقالات قديمة + مقال جديد عميق

**3 مقالات اتترقّوا لمعيار المرجع الجديد:**
- Zero Trust: 278 → 2395 حرف (ركائز NIST الست، خطة تطبيق تدريجية على 3 مراحل)
- أساسيات Group Policy: 316 → 2792 حرف (LSDOU بالتفصيل، Security/WMI Filtering، أدوات تشخيص، أشهر الأخطاء)
- قاعدة النسخ الاحتياطي 3-2-1: 296 → 2224 حرف (تطبيق حسب 3 مستويات ميزانية، أخطر أخطاء النسخ الاحتياطي)

**مقال جديد بمعيار العمق من الأول:** "الدليل الشامل لاستخدام PowerShell في إدارة الأنظمة" — 3591 حرف، بأمثلة كود PowerShell حقيقية قابلة للنسخ مباشرة (فحص خدمات متوقفة، إدارة AD، معالجة أخطاء بـTry/Catch).

**ملاحظة تقنية مهمة:** واجهت مشكلة escaping حقيقية وأنا بكتب كود PowerShell (علامات اقتباس متداخلة جوه نص JS) — أول محاولة كسرت الملف. الحل: استخدمت `json.dumps()` في بايثون لتوليد الـstring الجاهز للـJS بدل الكتابة اليدوية، وده ضمن عدم وجود أي مشكلة escaping تانية.

**العدد الحالي:** 83 مقال — 7 منهم دلوقتي بمعيار المرجع العميق (AD، 2FA، تصيد، مديرو كلمات مرور، VPN، Zero Trust، Group Policy، النسخ الاحتياطي، PowerShell).

---

## دفعة تانية "الاتنين مع بعض": 3 ترقيات + مقال جديد

**3 مقالات اتترقّوا:**
- Forcepoint SSL VPN + RADIUS: توسّع بخطوات تفصيلية لكل مرحلة، وقسم "التحقق من نجاح الإعداد"
- FortiGate SSL VPN: تشخيص مفصّل لكل عطل شائع بدل قائمة مختصرة
- أمان الراوتر المنزلي: 259 → 1788 حرف (7 خطوات مرتبة بالأولوية + علامات اختراق حقيقية)

**مقال جديد:** "كيف تبني خطة استجابة للحوادث الأمنية من الصفر" — المراحل الست حسب NIST، قائمة تحقق لأول ساعة، وأشهر خطأ (إعادة تشغيل الجهاز بسرعة بيمسح أدلة التحقيق).

**ملاحظة تقنية:** استخدمت أسلوب `json.dumps()` الآمن من البداية هالمرة (مش بعد ما يحصل خطأ زي المرة اللي فاتت) — صفر مشاكل escaping.

**العدد الحالي:** 84 مقال — 11 منهم دلوقتي بمعيار المرجع العميق.

---

## دفعة تالتة "الاتنين مع بعض": 3 ترقيات + دليل Wireshark جديد

**3 مقالات اتترقّوا:**
- Palo Alto Security Policy: 512 → 2354 حرف (ترتيب القواعد بالتفصيل، مثال قاعدة كاملة، أشهر الأخطاء)
- مهام AD اليومية بـPowerShell: 493 → 2521 حرف (سكريبتات دفعية جاهزة من CSV، تعطيل حسابات غير نشطة تلقائيًا)
- منطقة DNS العكسية: 412 → 2185 حرف (أوامر تحقق PowerShell حقيقية، تشخيص مشاكل شائعة)

**مقال جديد:** "الدليل الشامل لتحليل حركة الشبكة باستخدام Wireshark" — فلاتر التقاط وعرض حقيقية، 4 سيناريوهات تشخيص عملية (بطء، DNS مشبوه، فشل TLS، تتبع محادثات).

**العدد الحالي:** 85 مقال — 15 منهم دلوقتي بمعيار المرجع العميق.

---

## دفعة رابعة "الاتنين مع بعض": 3 ترقيات + دليل Kerberos جديد

**3 مقالات اتترقّوا:**
- Kaspersky Security Center Tags: 430 → 2137 حرف (الفرق بين Administration Groups وTags، خطوات تطبيق كاملة)
- RDP/RDS Licensing: 406 → 2390 حرف (الفرق بين Per User وPer Device بالتفصيل، مكونات RDS)
- Windows Server Evaluation→Standard: 390 → 2498 حرف (أوامر DISM كاملة مع شرح كل خطوة)

**مقال جديد:** "فهم Kerberos: كيف تعمل المصادقة فعليًا في Active Directory" — تسلسل العملية كامل (AS، TGS، TGT، Service Ticket)، ليه مزامنة الوقت حرجة، وشرح توعوي لهجمات Pass-the-Ticket وGolden Ticket.

**العدد الحالي:** 86 مقال — 19 منهم دلوقتي بمعيار المرجع العميق.

---

## دفعة خامسة "الاتنين مع بعض": 3 ترقيات + دليل PKI جديد

**3 مقالات اتترقّوا:**
- بوابة أمان البريد الإلكتروني: 312 → 1971 حرف (4 وظائف أساسية بالتفصيل، متى الاستثمار الإضافي يستاهل)
- خادم Syslog مركزي: 533 → 1978 حرف (مقارنة أدوات حسب حجم البيئة، تحذير من "التجميع بدون مراجعة")
- مراقبة انتهاء الشهادات: 538 → 1968 حرف (شرح ACME/Let's Encrypt، أمر تحقق OpenSSL جاهز)

**مقال جديد:** "فهم PKI وسلسلة الثقة: كيف تعرف أن الشهادة حقيقية فعلًا" — زوج المفاتيح، سلسلة الثقة كاملة (Root CA → وسيطة → شهادة الموقع)، أنواع DV/OV/EV، وليه تحذير "شهادة غير موثوقة" خطير فعلًا.

**العدد الحالي:** 87 مقال — 23 منهم دلوقتي بمعيار المرجع العميق.

---

## دفعة سادسة "الاتنين مع بعض": 3 ترقيات + دليل DRP جديد

**3 مقالات اتترقّوا:**
- أساسيات VLAN: 585 → 2209 حرف (شرح Access/Trunk بالتفصيل، Inter-VLAN Routing)
- تقسيم الشبكة للامتثال: 564 → 2163 حرف (الفرق بين العزل الكامل والمنطقي، فايدة تقليل نطاق المراجعة)
- أمان الطابعات: 561 → 2009 حرف (3 مخاطر ملموسة بالتفصيل، 5 خطوات حماية)

**مقال جديد:** "أساسيات خطة التعافي من الكوارث (DRP)" — الفرق بين النسخ الاحتياطي وDRP كاملة، RTO/RPO بالمثال، 3 مستويات استراتيجية (Cold/Warm/Hot Site).

**العدد الحالي:** 88 مقال — 27 منهم دلوقتي بمعيار المرجع العميق.

---

## دفعة سابعة: أخيرًا رقّينا أقصر 3 مقالات في الموقع + دليل Nmap جديد

**3 أقصر مقالات في الموقع اتترقّوا أخيرًا** (كانوا قابعين في القاع من أول جلسة "المرجع الجديد"):
- تنظيف قرص Windows: 215 → 1849 حرف
- مواصفات لابتوب الطالب: 138 → 1922 حرف (أقصر مقال في الموقع كله)
- ChatGPT في المذاكرة: 175 → 1891 حرف

**مقال جديد:** "الدليل الشامل لاستخدام Nmap في فحص الشبكة" — أنواع فحص حقيقية بأوامر جاهزة، مع تحذير قانوني واضح قبل أي استخدام.

**العدد الحالي:** 89 مقال — 31 منهم دلوقتي بمعيار المرجع العميق. أقصر مقال متبقي دلوقتي 562 حرف (`log-retention-siem-basics`)، لسه فيه ~15 مقال تحت 700 حرف محتاجين ترقية في الدفعات الجاية.

---

## دفعة ثامنة: 3 ترقيات + دليل إدارة الثغرات الجديد

**3 مقالات اتترقّوا:**
- الاحتفاظ بالسجلات: 562 → 1835 حرف (استراتيجية التخزين المتدرج ساخن/بارد)
- DHCP Failover: 571 → 2001 حرف (الفرق بين Hot Standby وLoad Balance بالتفصيل، أمر PowerShell للتحقق)
- هجمات MFA Fatigue: 586 → 1903 حرف (5 طرق حماية عملية بدل 4)

**مقال جديد:** "بناء برنامج إدارة ثغرات ناجح" — دورة الحياة الكاملة (اكتشاف/تقييم/إصلاح/تحقق)، نظام أولويات غير CVSS بس (استغلال فعلي، تعرّض للإنترنت)، وجدول أطر زمنية مقترحة.

**العدد الحالي:** 90 مقال — 37 منهم دلوقتي فوق 1500 حرف (تقريبًا 41% من المحتوى كله).

---

## دفعة تاسعة: 3 ترقيات + دليل EDR جديد

**3 مقالات اتترقّوا:**
- مراقبة SNMP: 574 → 2378 حرف (الفرق بين v1/v2c وv3 بالتفصيل، أشهر 3 أخطاء أمنية)
- استراتيجية Patch Management: 587 → 1972 حرف (نظام الحلقات بالتفصيل، استثناء Zero-Day، مقارنة أدوات WSUS/SaaS/Intune)
- Hyper-V Checkpoints: 567 → 1887 حرف (تأثير التراكم على الأداء والتخزين، خطوات استخدام آمنة)

**مقال جديد:** "كيف يعمل EDR فعليًا" — الفرق التقني بين التوقيعات الثابتة والتحليل السلوكي، ليه بيكتشف الهجمات بدون ملفات، وقيوده الواقعية.

**العدد الحالي:** 91 مقال — 41 منهم فوق 1500 حرف (~45% من المحتوى، تحقق مباشر).

---

## دفعة عاشرة: 3 ترقيات + دليل أمان الحاويات الجديد

**3 مقالات اتترقّوا:**
- قراءة سجلات Event Viewer: 609 → 1867 حرف (شرح تفصيلي لكل Event ID، ليه 1102 أقوى علامة تحذير)
- مراقبة الدارك ويب: 571 → 1876 حرف (الفرق بين اكتشاف ومنع، ليه التنبيه بدون خطة استجابة استثمار ضائع)
- SSD مقابل HDD: 591 → 1889 حرف (استراتيجية الهجين Hybrid، سيناريو تطبيقي واضح)

**مقال جديد:** "أساسيات أمان الحاويات (Container Security)" — 4 مخاطر مختلفة عن أمان الأجهزة الافتراضية التقليدي، 5 خطوات حماية من فحص الصور لسياسات الشبكة.

**العدد الحالي:** 92 مقال — 45 منهم فوق 1500 حرف (~49% من المحتوى، تحقق مباشر).

---

## دفعة حادية عشر: 3 ترقيات + دليل BYOD جديد

**3 مقالات اتترقّوا:**
- تقليل فاتورة السحابة: 584 → 2125 حرف (4 أسباب شائعة، خصومات الالتزام طويل المدى)
- عزل المتصفح: 605 → 1901 حرف (ليه فعّال ضد يوم الصفر تحديدًا)
- سياسة USB: 617 → 1999 حرف (4 مستويات تحكم متدرّج، خطوات Group Policy)

**مقال جديد:** "سياسة BYOD (استخدام الجهاز الشخصي للعمل)" — الفرق بين MDM وMAM، وعناصر سياسة عملية موثّقة.

**العدد الحالي:** 93 مقال — 49 منهم فوق 1500 حرف (~53% من المحتوى، أكتر من نص الموقع دلوقتي).

---

## دفعة ثانية عشر: 3 ترقيات + دليل SSDLC جديد

**3 مقالات اتترقّوا:**
- Shadow IT: 636 → 1851 حرف (ليه المنع بيغيّر مكان المخاطرة، مثال عملي كامل)
- الشبكات المعزولة فيزيائيًا: 604 → 1809 حرف (لماذا التهديد الداخلي لسه موجود رغم العزل)
- أخطاء إعداد التخزين السحابي: 615 → 1887 حرف (5 خطوات وقاية تفصيلية بدل 4)

**مقال جديد:** "دورة تطوير البرمجيات الآمنة (SSDLC)" — الست مراحل ودمج الأمان في كل واحدة، DevSecOps وربط الفحص بـCI/CD.

**العدد الحالي:** 94 مقال — 53 منهم فوق 1500 حرف (~56% من المحتوى، تحقق مباشر).

---

## دفعة ثالثة عشر: 3 ترقيات + دليل SIEM جديد

**3 مقالات اتترقّوا:**
- أول ساعة بعد Ransomware: 645 → 1895 حرف (خطوات مرقّمة بالتفصيل، 3 أخطاء بتزود الضرر)
- الأمان الفيزيائي لغرفة السيرفرات: 629 → 1761 حرف (سيناريو توضيحي لموظف سابق بمفتاح قديم)
- قياس فعالية تدريب الوعي الأمني: 615 → 1821 حرف (خطوات عملية لبرنامج قياس أفضل)

**مقال جديد:** "كيف يعمل SIEM فعليًا" — الفرق بين تجميع السجلات والقيمة الحقيقية (الربط الذكي)، سيناريو Impossible Travel كمثال واضح.

**العدد الحالي:** 95 مقال — 57 منهم فوق 1500 حرف (~60% من المحتوى، تحقق مباشر).

---

## دفعة رابعة عشر: 3 ترقيات + دليل WAF جديد

**3 مقالات اتترقّوا:**
- المصادقة بالشهادات 802.1X: 639 → 2235 حرف (الفرق بين EAP-TLS وPEAP، خطوات تطبيق كاملة)
- مبدأ أقل الصلاحيات: 650 → 2161 حرف (5 خطوات تطبيق آمن بدل 4، Role-Based Access)
- النسخ الاحتياطي السحابي مقابل المحلي: 655 → 1929 حرف (5 عوامل مقارنة تفصيلية بدل 3)

**مقال جديد:** "جدار حماية تطبيقات الويب (WAF)" — الفرق الجوهري عن جدار الحماية الشبكي التقليدي، 4 أنواع هجمات، وضعي المراقبة والحجب.

**العدد الحالي:** 96 مقال — 61 منهم فوق 1500 حرف (~64% من المحتوى، تحقق مباشر).

---

## دفعة خامسة عشر: 3 ترقيات + دليل DLP جديد

**3 مقالات اتترقّوا:**
- Wi-Fi 6 مقابل Wi-Fi 5: 624 → 1987 حرف (تقنية OFDMA بالتفصيل، نصيحة عملية قبل الشراء)
- تحديد معدل طلبات API: 645 → 1938 حرف (أين تطبّق التحديد فنيًا: Gateway مقابل التطبيق)
- الرقابة المزدوجة: 642 → 2087 حرف (آلية موافقة سريعة كشرط أساسي للنجاح)

**مقال جديد:** "منع تسريب البيانات (DLP)" — 4 طرق كشف، 3 نقاط تطبيق (شبكة/جهاز/سحابة)، وتحدي التنبيهات الكاذبة.

**العدد الحالي:** 97 مقال — 65 منهم فوق 1500 حرف (~67% من المحتوى، تحقق مباشر).

---

## دفعة سادسة عشر: 3 ترقيات + دليل إدارة التهديد الداخلي الجديد

**3 مقالات اتترقّوا:**
- برامج محاكاة التصيد: 655 → 2163 حرف (سيناريو مقارنة بين فريقين يوضّح ليه القياس مش بس نسبة الوقوع)
- عزل شبكة الضيوف: 673 → 1858 حرف (5 خطوات إعداد بدل 4، تغيير كلمة مرور دوري)
- نمذجة التهديدات STRIDE: 654 → 2246 حرف (أمثلة حقيقية لكل فئة، مثال تطبيقي كامل لنظام تسجيل دخول)

**مقال جديد:** "بناء برنامج إدارة التهديد الداخلي" — 3 فئات مختلفة (خبيث/مهمل/مخترق)، علامات تحذيرية سلوكية، والتوازن الحساس بين الأمان والثقة.

**ملاحظة تقنية:** واجهت عدم تطابق نصي دقيق في واحدة من عمليات الاستبدال (Python matching) — استخدمت أداة `str_replace` المباشرة كبديل موثوق بدل التصحيح اليدوي للنص.

**العدد الحالي:** 98 مقال — 69 منهم فوق 1500 حرف (~70% من المحتوى، تحقق مباشر).

---

## دفعة سابعة عشر: 3 ترقيات + دليل Authentication vs Authorization جديد

**3 مقالات اتترقّوا:**
- NAC: 677 → 2091 حرف (سيناريو عملي مفصّل، ليه التفعيل المفاجئ أشهر خطأ)
- فحص الثغرات مقابل اختبار الاختراق: 677 → 2193 حرف (مثال عملي للفرق في النتائج، إزاي يكمّلوا بعض)
- Honeypots: 686 → 2344 حرف (الفرق بين Low/High-Interaction، نصيحة العزل الصارم)

**مقال جديد:** "المصادقة مقابل التفويض (Authentication vs Authorization)" — الفرق الجوهري بين "مين إنت" و"مسموح لك تعمل إيه"، نماذج RBAC/ABAC/ACL، ومثال عملي يوضّح ليه الخلط بينهم يسبب ثغرات حقيقية.

**العدد الحالي:** 99 مقال — 73 منهم فوق 1500 حرف (~74% من المحتوى، تحقق مباشر).

---

## دفعة ثامنة عشر: 3 ترقيات + دليل OWASP Top 10 جديد — 🎉 وصلنا لـ100 مقال

**3 مقالات اتترقّوا:**
- إرشادات NIST لكلمات المرور: 694 → 2293 حرف (مثال عملي يقارن قوة كلمة معقدة قصيرة مقابل عبارة طويلة)
- ثغرات XSS: 697 → 2395 حرف (3 أنواع بدل 2 — أضفنا DOM-based، مثال كامل خطوة بخطوة)
- فحص أمان صور الحاويات: 692 → 2222 حرف (سياسة واضحة لمستويات الخطورة)

**مقال جديد:** "نظرة شاملة على OWASP Top 10" — أهم الفئات بالتفصيل، ليه القائمة بتتغيّر كل بضع سنين، وإزاي تستخدمها كأداة أولويات عملية.

**العدد الحالي:** 🎉 **100 مقال بالظبط** — 77 منهم فوق 1500 حرف (77% من المحتوى، تحقق مباشر).

---

## دفعة تاسعة عشر: 3 ترقيات + دليل CVSS جديد

**3 مقالات اتترقّوا:**
- تمارين المحاكاة: 706 → 2163 حرف (5 خطوات تنظيم بدل 4)
- Windows Server Core مقابل Desktop Experience: 706 → 2303 حرف (استراتيجية انتقال تدريجي، Windows Admin Center كجسر)
- التأمين ضد المخاطر السيبرانية: 707 → 2406 حرف (نصيحة مراجعة البوليصة مع خبير أمني، مش بس قانوني)

**مقال جديد:** "فهم درجة CVSS" — 4 مكونات أساسية بتشكّل الدرجة، ليه السياق أهم من الرقم المجرد، ودور قوائم KEV.

**العدد الحالي:** 101 مقال — 81 منهم فوق 1500 حرف (~80% من المحتوى، تحقق مباشر).

---

## دفعة عشرون: 3 ترقيات + دليل SOC جديد

**3 مقالات اتترقّوا:**
- أمان DNS: 733 → 2321 حرف (ليه DNS نقطة تحكم استراتيجية، إزاي فلترة DNS بتشتغل تقنيًا)
- SD-WAN: 732 → 2227 حرف (التوجيه الذكي حسب نوع التطبيق، نقطة حرجة عن الخلط بين إدارة الشبكة والأمان)
- LAPS: 731 → 2311 حرف (ليه صلاحية قراءة كلمات المرور المخزّنة أهم نقطة في التطبيق كله)

**مقال جديد:** "مركز العمليات الأمنية (SOC)" — 3 مستويات فريق تقليدية، تحدي التغطية الزمنية 24/7 (داخلي مقابل MSSP)، ومقاييس MTTD/MTTR.

**العدد الحالي:** 102 مقال — 85 منهم فوق 1500 حرف (~83% من المحتوى، تحقق مباشر).

---

## دفعة واحدة وعشرون: 3 ترقيات + دليل Immutable Backups جديد

**3 مقالات اتترقّوا:**
- قواعد Windows Firewall المتقدمة: 740 → 2356 حرف (ليه الترافيك الصادر مهم بنفس قدر الوارد)
- هجمات سلسلة التوريد: 741 → 2230 حرف (3 أمثلة حقيقية موثّقة بالتفصيل)
- SPF/DKIM/DMARC: 736 → 2300 حرف (شرح تقني لكل سجل، تسلسل آمن للتطبيق التدريجي)

**مقال جديد:** "النسخ الاحتياطية غير القابلة للتعديل (Immutable Backups)" — ليه المهاجمين بيستهدفون النسخ الاحتياطية نفسها عمدًا، وإزاي القفل التقني على مستوى التخزين مختلف عن مجرد صلاحيات الوصول.

**العدد الحالي:** 103 مقال — 89 منهم فوق 1500 حرف (~86% من المحتوى، تحقق مباشر).

---

## دفعة اثنان وعشرون: 3 ترقيات + دليل TLS Handshake جديد

**3 مقالات اتترقّوا:**
- إدارة مفاتيح API: 743 → 2328 حرف (ليه مسح المفتاح من الكود مش كافٍ إطلاقًا بسبب طبيعة Git)
- إدارة التغيير في IT: 755 → 2154 حرف (نصيحة التطبيق التدريجي بدل التعقيد من أول يوم)
- التهديد الداخلي: 755 → 2451 حرف (فرّقناه عن مقال "بناء برنامج إدارة التهديد الداخلي" الأشمل بالتركيز على علامات الاكتشاف تحديدًا)

**مقال جديد:** "فهم TLS Handshake" — 5 خطوات بالتفصيل، ليه TLS 1.3 أسرع تقنيًا، وإزاي الفهم ده بيساعد في تشخيص مشاكل الشهادات.

**العدد الحالي:** 104 مقال — 93 منهم فوق 1500 حرف (~89% من المحتوى، تحقق مباشر). الباقي أساسًا 5 مقالات إخبارية قصيرة بالتصميم (أخبار أمنية عاجلة، مش أدلة).

---

## دفعة ثلاث وعشرون: 3 ترقيات + دليل Zero-Day جديد

**3 مقالات اتترقّوا:**
- BitLocker: 783 → (دور TPM بالتفصيل، ليه نسيان مفتاح الاستعادة كارثة حقيقية)
- تصنيف البيانات: 799 → (نظام 4 مستويات بالتفصيل، ليه التصنيف الشامل من أول يوم بيفشل المشروع)
- Task Scheduler: 768 → (ليه استخدام حساب المستخدم الشخصي أشهر سبب فشل صامت)

**مقال جديد:** "ثغرات يوم الصفر (Zero-Day)" — دورة الحياة الكاملة، ليه الحماية التقليدية عاجزة عن اكتشافها، و3 استراتيجيات دفاعية رغم استحالة المنع الكامل.

**العدد الحالي:** 105 مقال — 97 منهم فوق 1500 حرف (~92% من المحتوى). الباقي أساسًا مقالات إخبارية عاجلة (قصيرة بالتصميم).

---

## تنويع المجالات: 8 مقالات جديدة خارج cybersecurity

صاحب الموقع طلب تنويع المحتوى عبر باقي فئات الموقع (مش تركيز حصري على cybersecurity)، فحصت التوزيع الفعلي ولقيت: cybersecurity 84 مقال، windows 12، لكن mobile وai وtechnology وlaptops كانت شبه فاضية.

**8 مقالات جديدة عميقة عبر 5 فئات مختلفة:**
- **mobile (2):** إطالة عمر بطارية الهاتف، Wi-Fi مقابل بيانات الموبايل
- **ai (2):** كتابة طلبات فعّالة (Prompt Engineering)، كيف تعمل النماذج اللغوية الكبيرة (LLM)
- **technology (2):** كيف يعمل GPS فعليًا، كيف تعمل رموز QR
- **laptops (1):** اختيار لابتوب للمبرمجين
- **howto (1):** نظام تنظيم الملفات الرقمية

كل مقال بنفس معيار العمق المُتبع (شرح تقني حقيقي، أمثلة عملية، خلاصة واضحة) — مش محتوى سطحي "تعبئة" بس عشان الرقم.

**التوزيع الجديد:** cybersecurity 84، windows 12، howto 6، technology 4، ai 3، laptops 2، mobile 2.

**العدد الكلي:** 113 مقال — صفر أخطاء تحقق، صفر تكرار slugs.

---

## دفعة تنويع ثانية: 4 مقالات إضافية

- **howto:** مدير كلمات المرور المدمج مقابل المستقل
- **ai:** كيف يعمل توليد الصور بالذكاء الاصطناعي
- **technology:** كيف يعمل التخزين السحابي فعليًا
- **mobile:** iOS مقابل Android للاختيار

**التوزيع المحدّث:** cybersecurity 84، windows 12، howto 7، technology 5، ai 4، mobile 3، laptops 2.

**العدد الكلي:** 117 مقال — صفر أخطاء تحقق، صفر تكرار slugs.
