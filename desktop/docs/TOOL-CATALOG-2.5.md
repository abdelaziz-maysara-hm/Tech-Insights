# NetSec Atlas Tools 2.5 catalogue

**Scope:** 35 existing Windows utilities + 66 distinct new local workflows = **101 app tools**. Home, sidebar search, sub-options, reference rows and format variants are not counted. The website download is separately versioned; until the release/tag and site pin are updated, the public build remains 2.4.0 (35 tools).

## Why these families

- **Network planning:** real NetSec Atlas query signals include subnetting, DHCP and enterprise IPv6; these informed use cases such as IPv6 prefix planning, address containment and DHCP capacity. See the site’s [Search Console-driven proposals](../../CHANGELOG.md#6-december-2026-cairo-article-proposals-from-search-console-docs).
- **Logs and email:** the existing site records impressions for syslog and Event Viewer. The new utilities tackle imported logs locally, including IIS, JSONL and Windows Events XML, rather than adding more network listeners. DMARC report summarization is separate from the existing DNS-record analyzer.
- **Files, certificates and data:** these tasks complement existing Windows and OpenSSL flows: inspecting file properties or architecture, matching public keys, comparing certificate material, and converting or validating common configuration and exchange formats.
- These are use-case and site-impression signals, not keyword search-volume measurements. No paid keyword estimates or guaranteed traffic claims. After release, prioritize organic search follow-up for IPv6 subnetting, subnet overlap, DHCP capacity, Windows event XML, certificate/CSR match, JSON formatting, CSV conversion and duplicate files. Compare actual impressions and clicks before investing in a dedicated web guide for each.

## Guardrails and test plan

- The 66 additions run locally. No uploader, scanning, probing, command execution, network discovery, or persistence was added. Windows paths reject UNC/device paths and reparse points; directory work is capped and read-only. ZIP inspection does not extract content. Certificate layout is name-based and does not validate trust. Scrubbing is partial: review before sharing.
- Sidebar search supports Arabic, English, and stable tool IDs; regular navigation keeps its existing scroll behavior. Not all technical output labels are translated; input instructions and tool names are bilingual.
- Each new tool has a known-output sample checked under English and Arabic cultures. The shared test rejects empty and oversized input; extra tests cover XML entity rejection and UNC paths. Windows CI compiles both x64 and ARM64 builds and runs a UI sample for every tool; publication is gated on the actual Windows results.
- Conventional deployment: merge reviewed desktop code, tag the version, verify SHA-256 checksums for both Windows downloads, then update the site release pin and counts in a separate site change. Do not claim code signing: no signing configuration is provided.

## The 66 additions

### Network planning (17)

| ID | English | العربية |
|---|---|---|
| `ipv6-prefix-plan` | IPv6 Prefix Planner | مخطط بادئات IPv6 |
| `cidr-contains` | CIDR Membership | التحقق من انتماء عنوان إلى شبكة |
| `cidr-overlap` | Subnet Overlap Check | فحص تداخل الشبكات الفرعية |
| `dns-reverse-name` | Reverse DNS Name Builder | إنشاء اسم DNS العكسي |
| `vlan-normalize` | VLAN List Normalizer | تنظيم قائمة VLAN |
| `vlan-compare` | VLAN Config Comparison | مقارنة إعدادات VLAN |
| `mtu-payload-budget` | MTU Payload Budget | حساب الحمولة حسب MTU |
| `file-transfer-time` | Transfer Time Estimate | تقدير زمن نقل الملفات |
| `link-utilization` | Link Utilization from Counters | حساب استخدام الوصلة من العدادات |
| `poe-power-budget` | PoE Switch Budget | ميزانية طاقة PoE |
| `ethernet-packet-rate` | Ethernet Packet Rate | حساب معدل حزم Ethernet |
| `fiber-optic-budget` | Fiber Optic Link Budget | ميزانية وصلة الألياف الضوئية |
| `dhcp-pool-capacity` | DHCP Pool Capacity | حساب سعة نطاق DHCP |
| `cidr-aggregate` | CIDR Set Aggregation | دمج بادئات CIDR |
| `dscp-ecn-decode` | DSCP and ECN Decoder | فك ترميز DSCP وECN |
| `bandwidth-delay-product` | Bandwidth–Delay Product | حاصل ضرب عرض النطاق وزمن الوصول |
| `route-prefix-choice` | Longest Prefix Route Choice | تحديد المسار حسب أطول بادئة |

### Data and configuration (17)

| ID | English | العربية |
|---|---|---|
| `json-format` | JSON Format & Validate | تنسيق JSON والتحقق منه |
| `json-compare` | JSON Compare | مقارنة JSON |
| `csv-json` | CSV to JSON | تحويل CSV إلى JSON |
| `csv-profile` | CSV Profile | إحصاءات أعمدة CSV |
| `tsv-columns` | TSV Column Selector | اختيار أعمدة TSV |
| `xml-format` | XML Format & Validate | تنسيق XML والتحقق منه |
| `ini-parser` | INI Section Parser | قارئ أقسام INI |
| `hosts-validator` | Windows Hosts File Validator | التحقق من ملف Hosts في ويندوز |
| `url-components` | URL Component Parser | تحليل مكونات الرابط |
| `line-cleanup` | Sort & Deduplicate Lines | ترتيب السطور وحذف التكرار |
| `list-diff` | Two-List Difference | الفرق بين قائمتين |
| `unicode-inspector` | Unicode Code Point Inspector | فحص محارف Unicode |
| `guid-batch` | GUID Batch Generator | توليد مجموعة معرفات GUID |
| `semver-compare` | Semantic Version Compare | مقارنة الإصدارات الدلالية |
| `byte-size` | Byte Size Converter | تحويل وحدات سعة البيانات |
| `http-header-fields` | HTTP Header Fields | تحليل حقول ترويسات HTTP |
| `http-status-reference` | HTTP Status Quick Reference | مرجع رموز حالة HTTP |

### Logs and operations (17)

| ID | English | العربية |
|---|---|---|
| `dmarc-report-summary` | DMARC aggregate report | ملخص تقرير DMARC |
| `smtp-enhanced-status` | SMTP enhanced status | حالة SMTP المفصّلة |
| `pasted-syslog-summary` | Pasted syslog summary | ملخص سجل Syslog |
| `iis-w3c-summary` | IIS W3C log summary | ملخص سجل IIS W3C |
| `ssh-auth-summary` | SSH authentication log summary | ملخص سجل مصادقة SSH |
| `windows-event-xml-summary` | Windows Event XML summary | ملخص أحداث ويندوز XML |
| `jsonl-log-summary` | JSON Lines log summary | ملخص سجل JSON Lines |
| `key-value-log-inspector` | Key=value log inspector | فاحص سجل مفتاح وقيمة |
| `log-severity-tally` | Log severity tally | إحصاء مستويات خطورة السجل |
| `incident-report-scrubber` | Incident report scrubber | إخفاء بيانات تقرير الحادث |
| `maintenance-window-check` | Maintenance window overlap | تداخل نوافذ الصيانة |
| `slo-error-budget` | Uptime SLO error budget | ميزانية التوقف حسب هدف الإتاحة |
| `incident-availability` | Availability from downtime | الإتاحة من فترات الانقطاع |
| `latency-percentiles` | Latency percentiles | مئينات زمن الاستجابة |
| `event-rate-buckets` | Event Rate by Time Bucket | معدل الأحداث حسب الفترات |
| `log-storage-sizing` | Log storage sizing | تقدير سعة تخزين السجل |
| `event-timeline-sort` | Sort event timeline | ترتيب الخط الزمني للأحداث |

### Files and certificates (15)

| ID | English | العربية |
|---|---|---|
| `certificate-compare` | Certificate Comparison | مقارنة شهادتين |
| `pem-bundle-inventory` | PEM Certificate Bundle Inventory | جرد حزمة شهادات PEM |
| `certificate-chain-layout` | Certificate Chain Layout | ترتيب سلسلة الشهادات |
| `csr-certificate-match` | CSR and Certificate Key Match | مطابقة مفتاح طلب التوقيع والشهادة |
| `ssh-public-key-fingerprint` | SSH Public Key Fingerprint | بصمة مفتاح SSH العام |
| `known-hosts-inventory` | SSH Known Hosts Inventory | جرد خوادم SSH المعروفة |
| `file-signature` | File Signature Identifier | التعرّف على نوع الملف من البصمة |
| `file-time-properties` | File Size and UTC Timestamps | حجم الملف وتوقيته بالتوقيت العالمي |
| `folder-inventory` | Folder Inventory Manifest | جرد ملفات المجلد |
| `folder-manifest-diff` | Folder Manifest Comparison | مقارنة جرد مجلدين |
| `duplicate-file-finder` | Duplicate Files by Content | كشف الملفات المكررة بالمحتوى |
| `largest-files-report` | Largest Files Report | تقرير أكبر الملفات |
| `zip-contents-inventory` | ZIP Contents Inventory | جرد محتويات ZIP |
| `text-file-newlines` | Text File Encoding Mark & Line Endings | علامة ترميز الملف ونهايات السطور |
| `pe-file-architecture` | Windows Executable Architecture | معمارية ملف ويندوز التنفيذي |
