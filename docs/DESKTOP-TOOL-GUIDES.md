# Windows tool catalogue and guide progress

The 2.5 Windows release registers 101 distinct tools. The Arabic and English web catalogue lists all 101. 46 tools have distinct, substantive web guides: the original 35 plus 11 bilingual worked examples. The other 55 have clearly labelled searchable cards, not indexed guide pages. This is a site change only; the Windows app and download version are unchanged.

Batch 1: IPv6 prefix planning, subnet overlap, DHCP range capacity, Windows Event XML, and public-key CSR/certificate matching.

Batch 2: CIDR membership, exact CIDR aggregation, formatting JSON, CSV-to-JSON conversion, duplicate-file reporting, and aggregate DMARC XML. Examples are traced to the app core and its built-in examples. No remade screenshots or claims of new Windows binary testing.

Next batch: consider DNS reverse name, VLAN list comparison, JSON comparison, CSV column profiling, folder inventory, certificate chain layout, and metadata comparison. Add a localized worked example, expected result, limits, and internal links before considering the guide complete.

## Exact backlog (55 unpublished guides)

### Network planning (12)

- [ ] `dns-reverse-name` — Reverse DNS Name Builder / إنشاء اسم DNS العكسي
- [ ] `vlan-normalize` — VLAN List Normalizer / تنظيم قائمة VLAN
- [ ] `vlan-compare` — VLAN Config Comparison / مقارنة إعدادات VLAN
- [ ] `mtu-payload-budget` — MTU Payload Budget / حساب الحمولة حسب MTU
- [ ] `file-transfer-time` — Transfer Time Estimate / تقدير زمن نقل الملفات
- [ ] `link-utilization` — Link Utilization from Counters / حساب استخدام الوصلة من العدادات
- [ ] `poe-power-budget` — PoE Switch Budget / ميزانية طاقة PoE
- [ ] `ethernet-packet-rate` — Ethernet Packet Rate / حساب معدل حزم Ethernet
- [ ] `fiber-optic-budget` — Fiber Optic Link Budget / ميزانية وصلة الألياف الضوئية
- [ ] `dscp-ecn-decode` — DSCP and ECN Decoder / فك ترميز DSCP وECN
- [ ] `bandwidth-delay-product` — Bandwidth–Delay Product / حاصل ضرب عرض النطاق وزمن الوصول
- [ ] `route-prefix-choice` — Longest Prefix Route Choice / تحديد المسار حسب أطول بادئة

### Data & configuration (15)

- [ ] `json-compare` — JSON Compare / مقارنة JSON
- [ ] `csv-profile` — CSV Profile / إحصاءات أعمدة CSV
- [ ] `tsv-columns` — TSV Column Selector / اختيار أعمدة TSV
- [ ] `xml-format` — XML Format & Validate / تنسيق XML والتحقق منه
- [ ] `ini-parser` — INI Section Parser / قارئ أقسام INI
- [ ] `hosts-validator` — Windows Hosts File Validator / التحقق من ملف Hosts في ويندوز
- [ ] `url-components` — URL Component Parser / تحليل مكونات الرابط
- [ ] `line-cleanup` — Sort & Deduplicate Lines / ترتيب السطور وحذف التكرار
- [ ] `list-diff` — Two-List Difference / الفرق بين قائمتين
- [ ] `unicode-inspector` — Unicode Code Point Inspector / فحص محارف Unicode
- [ ] `guid-batch` — GUID Batch Generator / توليد مجموعة معرفات GUID
- [ ] `semver-compare` — Semantic Version Compare / مقارنة الإصدارات الدلالية
- [ ] `byte-size` — Byte Size Converter / تحويل وحدات سعة البيانات
- [ ] `http-header-fields` — HTTP Header Fields / تحليل حقول ترويسات HTTP
- [ ] `http-status-reference` — HTTP Status Quick Reference / مرجع رموز حالة HTTP

### Logs & operations (15)

- [ ] `smtp-enhanced-status` — SMTP enhanced status / حالة SMTP المفصّلة
- [ ] `pasted-syslog-summary` — Pasted syslog summary / ملخص سجل Syslog
- [ ] `iis-w3c-summary` — IIS W3C log summary / ملخص سجل IIS W3C
- [ ] `ssh-auth-summary` — SSH authentication log summary / ملخص سجل مصادقة SSH
- [ ] `jsonl-log-summary` — JSON Lines log summary / ملخص سجل JSON Lines
- [ ] `key-value-log-inspector` — Key=value log inspector / فاحص سجل مفتاح وقيمة
- [ ] `log-severity-tally` — Log severity tally / إحصاء مستويات خطورة السجل
- [ ] `incident-report-scrubber` — Incident report scrubber / إخفاء بيانات تقرير الحادث
- [ ] `maintenance-window-check` — Maintenance window overlap / تداخل نوافذ الصيانة
- [ ] `slo-error-budget` — Uptime SLO error budget / ميزانية التوقف حسب هدف الإتاحة
- [ ] `incident-availability` — Availability from downtime / الإتاحة من فترات الانقطاع
- [ ] `latency-percentiles` — Latency percentiles / مئينات زمن الاستجابة
- [ ] `event-rate-buckets` — Event Rate by Time Bucket / معدل الأحداث حسب الفترات
- [ ] `log-storage-sizing` — Log storage sizing / تقدير سعة تخزين السجل
- [ ] `event-timeline-sort` — Sort event timeline / ترتيب الخط الزمني للأحداث

### Files & certificates (13)

- [ ] `certificate-compare` — Certificate Comparison / مقارنة شهادتين
- [ ] `pem-bundle-inventory` — PEM Certificate Bundle Inventory / جرد حزمة شهادات PEM
- [ ] `certificate-chain-layout` — Certificate Chain Layout / ترتيب سلسلة الشهادات
- [ ] `ssh-public-key-fingerprint` — SSH Public Key Fingerprint / بصمة مفتاح SSH العام
- [ ] `known-hosts-inventory` — SSH Known Hosts Inventory / جرد خوادم SSH المعروفة
- [ ] `file-signature` — File Signature Identifier / التعرّف على نوع الملف من البصمة
- [ ] `file-time-properties` — File Size and UTC Timestamps / حجم الملف وتوقيته بالتوقيت العالمي
- [ ] `folder-inventory` — Folder Inventory Manifest / جرد ملفات المجلد
- [ ] `folder-manifest-diff` — Folder Manifest Comparison / مقارنة جرد مجلدين
- [ ] `largest-files-report` — Largest Files Report / تقرير أكبر الملفات
- [ ] `zip-contents-inventory` — ZIP Contents Inventory / جرد محتويات ZIP
- [ ] `text-file-newlines` — Text File Encoding Mark & Line Endings / علامة ترميز الملف ونهايات السطور
- [ ] `pe-file-architecture` — Windows Executable Architecture / معمارية ملف ويندوز التنفيذي
