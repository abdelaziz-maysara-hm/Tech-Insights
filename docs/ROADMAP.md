# خارطة طريق NetSec Atlas / Roadmap

آخر تحديث: 12 ديسمبر 2026 (مسار برامج ويندوز العامة). سجل الموقع السابق في هذا الملف مؤرَّخ 6 ديسمبر 2026 (توقيت القاهرة، UTC+2).  
هذا ملف الخطة. سجل ما تم إنجازه موجود في [README.md](../README.md) و[CHANGELOG.md](../CHANGELOG.md).

This is the forward plan. Completed work is listed in the README and changelog.

---

**Current website work (10 December 2026):** [Maintain existing pages only](WEBSITE-MAINTENANCE-2026-12-10.md#next-checks). The December 6 phase below is historical; do not use it as publication approval.

<a id="phase-top-100-windows"></a>

## برامج ويندوز العامة / General Windows programs (12 ديسمبر 2026)

الخطة الكاملة: **[TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](TOP-100-WINDOWS-PROGRAMS-ROADMAP.md)**. مئة أداة عامة في ثماني حزم بدل مئة مستودع، وصفحة `/ar/tools/<slug>` و`/en/tools/<slug>` لكل أداة عندما يُنشر البرنامج. ورق PDF وNetSec Atlas Tools لا يُعاد بناؤهما. الدفعة 1 هي **Atlas Media Studio** (عشر أدوات فيديو وصوت وصور في 1.0) في [abdelaziz-maysara-hm/atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio). لا صفحات ولا ملفات تنفيذية في هذا المستودع قبل اجتياز اختبار ويندوز x64 الموصوف هناك. صيانة الموقع أعلاه تبقى كما هي؛ هذا مسار البرامج وليس إذنًا بنشر مقالات.

The catalog, licenses, and the Batch 1 handoff are in [TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](TOP-100-WINDOWS-PROGRAMS-ROADMAP.md). Start in [atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio). Do not add site pages for those tools until the Windows x64 gate in that document has passed.

<a id="phase-indexing-dec6"></a>

## المرحلة الحالية / Current phase (6 ديسمبر 2026): مراجعة الفهرسة وCTR

طلب المالك (6 ديسمبر): مراجعة مشاكل الفهرسة وجلب زيارات أكثر بطرق مشروعة فقط. وافق المالك في 6 ديسمبر على كتابة المقالات الأكثر بحثاً من القائمة مع موضوعات حديثة (مثل التشفير ما بعد الكمّي).

- [x] فحص الخريطة كاملة (804 رابط، كلها 200 وcanonical ذاتي) وURL Inspection على 34 رابطًا: 29 مفهرس، 3 «Page with redirect» من زحف قديم قبل إصلاح الشرطة المائلة (كلها 200 الآن)، 2 «Discovered» (`/ar/articles`، `/ar/vendors/cisco`).
- [x] صفحات المواضيع الخمسون كانت تأخذ عنوان ووصف الرئيسية في HTML المولّد؛ أصلحها [PR #75](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/75) بعناوين وأوصاف خاصة لكل موضوع ومورد (`src/content/taxonomy-seo.json`).
- [x] عنوانا `postman-vs-insomnia` و`microsoft-365-security-settings`.
- [ ] بعد النشر: إعادة إرسال `sitemap.xml` و`video-sitemap.xml`، ثم مقارنة أداء صفحات `/topic/` و`/vendors/` بعد 4 أسابيع.
- [x] قائمة مقترحات مقالات (6 ديسمبر): [docs/ARTICLE-PROPOSALS-2026-12.md](ARTICLE-PROPOSALS-2026-12.md) — 15 موضوعًا من Search Console (`sc-domain:netsecatlas.com`، كامل التاريخ 29 أغسطس–5 ديسمبر 2026 وآخر 3 أشهر) و5 موضوعات من الطلب العام فقط (إكمال جوجل، بلا بيانات Search Console). **لا يُكتب ولا يُنشر مقال إلا بعد موافقة المالك على الموضوع.**
- [x] موافقة المالك (6 ديسمبر): اكتبوا الأكثر قراءة وبحثاً، قديم وحديث. خط إنتاج جديد `artifacts/techpulse-ar/scripts/phase10/` (معرّف ثابت `art-p10-NNN` وتاريخ حقيقي لكل مقال، واختبار `test:phase10` في CI). يُشغَّل وحده: إعادة تشغيل phase7/phase8 تُرجع تعديلات SEO اللاحقة.
- [x] الدفعة 1 (6 ديسمبر): التشفير ما بعد الكمّي، ثغرات PKI، فحص صحة PKI، curl/wget مقابل Insomnia، بدائل NetMRI.
- [x] الدفعة 1 نُشرت: [PR #77](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/77)، وأُعيد إرسال sitemap.xml.
- [x] الدفعة 2 (6 ديسمبر): بدائل CatTools، بدائل NetScaler، Postman مقابل Selenium، Sentinel مقابل SentinelOne، Tailscale/ZeroTier/NetBird.
- [x] الدفعة 2 نُشرت: [PR #78](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/78)، وأُعيد إرسال sitemap.xml.
- [x] الدفعة 3 (6 ديسمبر): Meshnet مقابل Tailscale، Trusted Thin Client (Everfox)، تقسيم الشبكات في 7 ثوانٍ، تعطيل NTLM، Passkeys/FIDO2 للمؤسسات.
- [x] الدفعة 3 نُشرت: [PR #79](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/79)، وأُعيد إرسال sitemap.xml.
- [x] الدفعة 4 (6 ديسمبر): NIS2، مخاطر أمان IPv6، WPA3-Enterprise، حقن الأوامر في LLM لفرق SOC.
- [ ] بعد 4–6 أسابيع: مقارنة ظهور مقالات phase10 في Search Console (الانطباعات والترتيب لكل استعلام مستهدف في ARTICLE-PROPOSALS-2026-12.md)، ومراجعة تقنية بشرية للمقالات (technicalStatus ما زال needs-review).
- [ ] لاحقاً (غير منفذ): إصلاح عدّاد `test:sitemap` (يتوقع رابطين أقل لكل لغة منذ صفحات البرامج في #73)، وموضوعات المقترحات المتبقية.
- [x] منشورات LinkedIn جاهزة لكل المقالات الـ19 (عربي وإنجليزي) في [docs/LINKEDIN-POSTS-2026-12.md](LINKEDIN-POSTS-2026-12.md)؛ ينشرها بوت آخر، لم يُنشر شيء من هنا.

Indexing is healthy. Most queries sit at positions 50-90, so more traffic needs better or new pages for those queries (owner approval required), not snippet tweaks. The ranked proposal list is in [ARTICLE-PROPOSALS-2026-12.md](ARTICLE-PROPOSALS-2026-12.md).

---

<a id="phase-nsa-tools-2-4"></a>

## المرحلة السابقة / Previous phase (2–4 ديسمبر 2026): NetSec Atlas Tools 2.3 → 2.4 وصفحة التطبيقات

بقرار المالك (2 ديسمبر): رُفع تجميد 2.2.0 **لهذا النطاق فقط**: إصلاح رجوع القائمة الجانبية لأعلى، إضافة أدوات عليها بحث، وصف SEO، وتحسين صفحة `/tools`. قاعدة «لا تُضاف أدوات» في مرحلة 30 نوفمبر بالأسفل لم تعد سارية على `desktop/`؛ باقي قواعدها (البرامج العادية منفصلة، اختبار ويندوز قبل النشر، عدم رفع ملفات تنفيذية للمستودع) ما زالت سارية.

The owner lifted the 2.2.0 freeze on 2 December for this scope only. Every build is tested on real Windows (GitHub `windows-latest` x64 and `windows-11-arm`) before a tag.

- [x] 2.3.0 ([PR #69](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/69), وسم `desktop-v2.3`): القائمة لا تُبنى من جديد مع كل ضغطة، و3 أدوات (DNS Lookup، IP Conflict Checker، DKIM Record Checker). 32 أداة.
- [x] صفحة التطبيقات ومزامنة تحميل 2.3.0 مثبتة بـ `releaseTag` ([PR #70](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/70)).
- [x] 2.4.0 ([PR #72](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/72)، يحل محل #71 المغلق): إكمال إصلاح القائمة (الضغط بالماوس لا يحرّك القائمة إطلاقًا؛ رأس الأداة انتقل لعمود المحتوى)، و3 أدوات من بيانات Search Console: **TLS Checker** (`tlscheck`)، **Syslog Server** (`syslogserver`)، **Windows Event ID Lookup** (`eventid`)، ومرجع منافذ 65 منفذًا. 35 أداة.
- [x] CI ويندوز أخضر على x64 وARM64 (118 وحدات، 54 واجهة على كل منهما) → دمج `0aa1a49` → وسم [`desktop-v2.4`](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.4) → إصدار GitHub (4 ديسمبر، 11:27 مساءً القاهرة). على ARM64 لا يصل ضغط الماوس الاصطناعي أحيانًا فيختار T28 الصف عبر UI Automation بنفس الشروط.
- [x] PR للموقع ([PR #73](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/73)): `desktop-program.json` → 2.4.0 و`desktop-v2.4` والهاشات والأحجام، صفحات الأدوات الثلاث بالعربي والإنجليزي بلقطات حقيقية من CI، سجل تغييرات وأسئلة شائعة وأحجام ملفات في `/tools`، وصف SEO لكل أداة، وإعادة تصميم `/tools` (بحث، أحجام، متطلبات، سجل تغييرات، أسئلة شائعة)، وكل اللقطات أعيد التقاطها من 2.4.
- [x] بعد الدمج (`970c25d`، نشر ناجح): التحقق الحي 4 ديسمبر، 11:45 مساءً القاهرة: `/en/tools` و`/ar/tools` وصفحات الأدوات الثلاث 200 بالعناوين الجديدة؛ `/downloads/NetSecAtlasTools.exe` (61,941,379 بايت) و`NetSecAtlasTools-arm64.exe` (58,093,784 بايت) نُزّلا وطابقا `SHA256SUMS.txt`.
- [x] إعادة إرسال `sitemap.xml` في Search Console (4 ديسمبر).
- [ ] متابعة ظهور الصفحات الجديدة واستعلامات TLS/Syslog/Event ID في Search Console بعد أسبوعين.

**مرشحات لاحقة (غير مبدوءة) من استعلامات Search Console:** أداة Kerberos (استعلامات "kerberos" و"how to audit kerberos authentication services" و"event code 4769")، اختبار DHCP ("windows dhcp" و"dhcp failover")، توقيع الكود، DoH في DNS Lookup، MTA-STS/BIMI.

---

<a id="phase-separate-programs"></a>

## المرحلة السابقة / Previous phase (30 نوفمبر 2026): برامج ويندوز منفصلة للعادي، وتجميد NetSec Atlas Tools (التجميد رُفع في 2 ديسمبر لنطاق 2.3/2.4)

بدأت: 30 نوفمبر 2026، 3:55 صباحًا (توقيت القاهرة، UTC+2)، بقرار المالك: إيقاف إضافة أدوات الشبكات والأمان إلى البرنامج المجمّع، ومتابعة الأدوات العادية كبرامج ويندوز منفصلة. ضع علامة على الصناديق عند اكتمال كل بند حتى يمكن استكمال العمل من منتصف المرحلة.

Started: 30 November 2026, 3:55am (Africa/Cairo, UTC+2).

**قرار 30 نوفمبر / 30 November decision**

- **NetSec Atlas Tools يُجمَّد عند الإصدار 2.2.0 / 29 أداة.** لا تُضاف أدوات إلى `desktop/`، ولا يُقطع وسم `desktop-v*` جديد، ولا يُغيَّر `NetSecAtlasTools.exe`.
- البرامج العادية/العامة تبقى **برامج ويندوز منفصلة**، ولا تُضاف أبدًا إلى `NetSecAtlasTools.exe`.
- البرامج الحالية بايثون/PyInstaller؛ **لا تُعاد كتابتها إلى C# في هذه المرحلة.**
- كل برنامج يُختبر فعليًا على ويندوز (بناء، تشغيل، تمرين كل ميزة ظاهرة للمستخدم) قبل النشر. لا يُنشر بناء غير مختبر.
- نقل ملفات zip المنشورة أصلًا إلى `netsecatlas.com/downloads/` هو إصلاح استضافة، وليس نشرًا جديدًا. لا يُستبدل ملف حي ببناء جديد إلا إذا نجحت اختبارات ويندوز.

**قيود سارية / Constraints**

- عمل المقالات **لم يعد موقوفًا** لتحسين المقالات الحالية (عناوين، وصف، FAQ، ربط داخلي، حداثة). نُشر بموافقة صريحة في 1 ديسمبر 2026 مقال `free-windows-pdf-editor` ومقارنة `postman-vs-cypress`. أي مقال جديد بعدهما ما زال يحتاج طلبًا صريحًا. Article work on existing pages is unpaused. The two approved 1 December guides are published; further new articles still need an explicit ask.
- لا تُعاد بناء أدوات المتصفح/الويب؛ المالك لديه [adawaty.tools](https://adawaty.tools).
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- يُترك stash صفحة `/programs` غير المكتملة كما هو.
- Search Console مربوط على `sc-domain:netsecatlas.com`. لا تُخترع أرقام: دفعة الصباح استخدمت بيانات حقيقية لآخر 3 أشهر (18 نقرة / 3122 ظهورًا) وآخر 28 يومًا. أُعيد نشر مقالي الواي فاي ذوي الظهور العالي، وحُسّنت عناوين وFAQ لصفحات في مسافة الضرب. في المساء: stubs للشرطة المائلة، وإصلاح Breadcrumb JSON-LD، وتقديم `video-sitemap.xml` (164 مدخلًا، 0 أخطاء)، ومقال PDF ومقارنة Postman/Cypress بعد طلب صريح. أي مقال جديد إضافي ما زال يحتاج طلبًا صريحًا. بعد النشر الحي تُعاد تقديم `sitemap.xml`.
- التحميل يبدأ مباشرة من الموقع (`https://netsecatlas.com/downloads/...`) ولا يفتح GitHub. الملف حقيقي (Content-Type ليس HTML، ويفضَّل `attachment` / `octet-stream`)، لا 200 ناعم لصفحة `/tools`.
- لا تُخترع مواصفات أو ميزات. النص العربي والإنجليزي يُكتبان بشكل مستقل من سلوك البرنامج وREADME/واجهة المستخدم، وليسا ترجمة لبعضهما. بلا أسلوب تخويف أو استعجال (مثل «remove.bg يُغلق»).
- لا تُخترع أرقام قياس. لا تُلتزم ملفات zip في مستودع git.
- فحص `sha256sum -c SHA256SUMS.txt` الحالي يبقى لملفات NetSec Atlas Tools فقط؛ إن لزم ملف مبالغ منفصل لتطبيقات Atlas يُتحقق منه في النشر دون كسر الفحص الحالي.

**الهدف / Goal**

استضافة ملفات Atlas الخمسة المنشورة على `/downloads/` وإصلاح أزرار التحميل في `/tools` حتى لا تشير إلى GitHub؛ ثم نشر Waraq PDF وAtlas BG Remover كبرنامجين منفصلين (بعد اختبار ويندوز أخضر) مع صفحات هبوط وروابط تحميل مباشرة. Atlas Subtitles وثلاثة برامج محلية فقط تُؤجَّل وتُسجَّل في الخطة.

**تحديث 6 ديسمبر 2026 (Waraq PDF 0.7.1):** نُشر 0.7.1 على `/downloads/WaraqPDF.exe` بعد ملاحظات المالك (تحويل PDF أقرب إلى iLovePDF، ومربع التعديل أكبر). SHA-256 `a7acb45e65b4ecbfd323aebe57050920584c4a08384bbd69135a27ada24ff7b5`. مستودع ورق: [PR #7](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/7) (`d68082e`، 0.7.0) و[PR #8](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/8) (`bcab770`، 0.7.1)، ووسم [v0.7.1](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.7.1). ملاحظات تسليم المطوّر التالي في `docs/ROADMAP.md` بمستودع ورق. ما زال المؤجّل: ملاحظات الزملاء وتوقيع المالك للملف.

**حالة البنود 1–3 (بعد التحقق الحي، 30 نوفمبر 2026 ≈ 19:06 القاهرة):** مكتملة. استضافة زيبات Atlas الخمسة ([PR #51](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/51))، ثم Waraq PDF (الآن v0.6.0 على الموقع، [PR #64](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/64)، بعد [PR #62](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/62) الذي نشر 0.5.0 و[PR #60](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/60) الذي نشر 0.4.0 و[PR #55](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/55) الذي نشر 0.3.0 و[PR #52](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/52) الذي نشر 0.2.1) وAtlas BG Remover v0.1.1 ([PR #53](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/53))، بعد اختبار ويندوز أخضر على الملف المجمّد. نشر Pages لـ 0.6.0: [46468952009](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46468952009). الخريطة الحية **784** رابطًا (392 ع + 392 إن)، فيديو **164**. الزحف 871 رابطًا و`bad` 0. هاشات NetSec (desktop-v2.2) وزيبات Atlas وAtlas BG Remover ما زالت كما هي. المؤجَّل أدناه يبقى بلا علامة، والمرحلة لا تُغلق.

### خط الأساس / Baseline (بعد #49، الرئيسي `469e872`)

- NetSec Atlas Tools **2.2.0** / **29** أداة، صفحات هبوط 58، التحميل من `/downloads/` مع تطابق SHA-256 لوسم `desktop-v2.2`.
- الخريطة الحية: **780** رابطًا، **164** مدخل فيديو. الزحف بعد #48: 846/846 HTTP 200. الترطيب 20/20.
- خمسة تطبيقات Atlas ظاهرة على `/ar/tools` و`/en/tools`، لكن `APPS[].download` يشير إلى زيبات GitHub: Capture وClip وPDF وSound من وسم `v2.0`، وScreen Recorder من `v2.3`. المستودع: [atlas-recorders](https://github.com/abdelaziz-maysara-hm/atlas-recorders) (محليًا `/workspace/atlas-recorders`). وسم `v2.3` (27 أغسطس 2026) يحتوي الملفات الخمسة كلها؛ الأحجام قريبة جدًا من `v2.0` ما عدا Screen. سير `build-windows.yml` يبني وينشر عند الوسوم فقط، ولا يشغّل البرنامج ولا يمرّن الميزات — تُستضاف الزيبات المنشورة كما هي، مع تفضيل أحدث وسم يحتوي الملف، بلا إعادة بناء.
- **Waraq PDF:** [waraq-pdf](https://github.com/abdelaziz-maysara-hm/waraq-pdf)، محليًا `/workspace/apps/waraq-pdf`. آخر تشغيل أخضر 40859197449 (29 أكتوبر): الأثر `WaraqPDF-windows` ≈49MB (`WaraqPDF.exe`) و`windows-screenshots`. بلا GitHub Release وغير موجود على الموقع. صندوق PDF أوسع من Atlas PDF؛ يُحتفظ بالاثنين ما لم يتبيّن أنهما المنتج نفسه (لا يُحذف Atlas PDF).
- **Atlas BG Remover:** [atlas-bg-remover](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover)، محليًا `/workspace/apps/atlas-bg-remover`. آخر تشغيل أخضر 40647560814 (28 أكتوبر): أثر ≈51MB. بلا GitHub Release وغير موجود على الموقع.
- **مؤجَّل هذه المرحلة:** Atlas Subtitles (حجم الزيب ≈243MB، يُترك للاحق). محلي فقط بلا remote: `atlas-image-enhancer` و`atlas-audio-cleaner` و`atlas-voice-typing` تحت `/workspace/apps/` — تُسجَّل في الخطة كالتالي، بلا إنشاء مستودعات أو نشر في هذه المرحلة.

### 1) استضافة زيبات Atlas الخمسة / Host the five existing Atlas zips

- [x] توسيع `.github/workflows/deploy-pages.yml` لنسخ الزيبات المنشورة من إصدارات `atlas-recorders` العامة إلى `artifacts/techpulse-ar/dist/public/downloads/` (نفس أسلوب `NetSecAtlasTools.exe`). لا تُلتزم الزيبات في git.
- [x] اختيار أحدث وسم منشور يحتوي كل ملف (اليوم `v2.3` للخمسة). لا يُستبدل ملف حي ببناء جديد إلا بعد اختبار ويندوز أخضر.
- [x] الإبقاء على `sha256sum -c SHA256SUMS.txt` لملفات NetSec فقط. ملف مبالغ منفصل لتطبيقات Atlas إن لزم، والتحقق منه في النشر.
- [x] تحديث روابط `APPS` في `Tools.tsx` إلى `https://netsecatlas.com/downloads/<filename>`. الإبقاء على `/tools#anchor`. أي 404: يُصلح إن كان مفيدًا، وإلا يُحذف.
- [x] عدم كسر تحميل NetSec Atlas Tools وهاشات `desktop-v2.2`.

### 2) نشر Waraq PDF وAtlas BG Remover / Publish Waraq and BG Remover

- [x] مراجعة ما يمرّنه CI الحالي فعليًا لكل برنامج. إن وُجدت ميزة ظاهرة للمستخدم بلا تمرين: إضافة اختبارات (pytest و/أو أتمتة واجهة على `windows-latest`) وإعادة التشغيل حتى الاخضرار. لا نشر إن فشلت الاختبارات.
- [x] بعد الاخضرار: إنشاء GitHub Release في مستودع كل برنامج من البناء المختبر (zip أو exe كما يُشحن أصلًا) مع SHA-256. ثم نسخ الأصول إلى `/downloads/` عبر `deploy-pages` بنفس الأسلوب.
- [x] إضافة بطاقتين على `/tools` خارج قسم NetSec Atlas Tools، مع تحميل مباشر وSHA-256. الإبقاء على Atlas PDF وWaraq معًا.
- [x] صفحات هبوط `/ar/...` و`/en/...` بنفس أسلوب صفحات أدوات سطح المكتب: نسخة من السلوك الفعلي وREADME/الواجهة فقط، عربي وإنجليزي مستقلان، JSON-LD (`SoftwareApplication` + `WebPage` + `BreadcrumbList`)، لقطات حقيقية من CI ويندوز إن وُجدت. ربط في الخريطة (يجب أن تتحدث)، ورسم الروابط الداخلية (بلا يتيم جديد، عمق ≤3)، والترطيب إن لزم. لا مقالات.
- [x] إن ضاق الوقت: إتمام البند 1 ثم Waraq حتى النهاية، ثم BG Remover. لا تُتخطى اختبارات ويندوز.

### 3) التحقق الحي والتوثيق / Live verify and docs

- [x] بعد الدمج ونشر Pages: `curl` لكل ملف في `/downloads/` — الحجم وSHA-256 مطابقان، وContent-Type ليس HTML. التأكد أن أزرار `/ar/tools` و`/en/tools` لا تشير إلى `github.com`. التأكد أن تحميل NetSec Atlas Tools وهاشاته ما زالت تطابق `desktop-v2.2`.
- [x] زحف بـ `/workspace/audit/crawl.py`. ذكر عدد الخريطة وأي 404.
- [x] تحديث ROADMAP (تعليم الصناديق)، README وCHANGELOG، و`AGENT_HANDOFF` إن وُجد. الدمج بعد اخضرار ما يلزم من CI.

### مؤجَّل يُسجَّل في الخطة / Deferred (recorded, not this phase)

- [ ] Atlas Subtitles — مؤجَّل للحجم (~243MB) ويُترك لمرحلة لاحقة.
- [ ] `atlas-image-enhancer` و`atlas-audio-cleaner` و`atlas-voice-typing` — موجودة محليًا فقط، بلا remote. بلا إنشاء مستودعات أو نشر في هذه المرحلة؛ تُذكر كالتالي في قسم البرامج.

---

<a id="phase-tool-pages"></a>

## مرحلة مكتملة / Completed phase (29 نوفمبر 2026): صفحات هبوط الأدوات وروابط الأدوات القديمة

آخر تحديث لهذه المرحلة: 29 نوفمبر 2026، 11:10 مساءً (توقيت القاهرة، UTC+2). اكتملت بعد [PRs #44](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/44)–[#48](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/48) وتوثيق النتائج في [#49](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/49).  
Started: 29 November 2026, 10:10pm (Africa/Cairo, UTC+2).

**قيود سارية / Constraints**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة. تصحيح روابط داخل مقالات موجودة إلى صفحات الأدوات مسموح، بلا نص مقال جديد. Articles are still paused; no new articles. Link fixes in existing articles are OK.
- لا تُعاد بناء أدوات المتصفح/الويب؛ المالك لديه [adawaty.tools](https://adawaty.tools). Do not rebuild browser/web tools.
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- Search Console يبقى متخطى في هذه المرحلة.
- لا تُخترع مواصفات أو أوامر أو أحجام بحث أو ميزات غير موجودة في شيفرة C# أو في `dar`/`den` داخل `src/content/desktop-program.json`. Arabic and English copy are written independently, not as a translation of each other.
- التحميل يكون مباشرًا من `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` وملف ARM64 و`SHA256SUMS.txt` — لا يُوجَّه المستخدم إلى GitHub للتحميل.
- لا يُعاد الاستبدال عند أول تفاعل، ولا يُحمَّل كتالوج المقارنات الكامل في الرئيسية. AdSense ما زال ينتظر أول إدخال أو 30 ثانية.
- لا تُخترع أرقام قياس؛ كل درجة Lighthouse من وسيط ثلاث تشغيلات موبايل على الصفحات العشر نفسها، مع قياس صفحة أداة عربية وصفحة أداة إنجليزية.
- إن تعذّر جعل اختبارات ويندوز خضراء: **لا يُنشر** ملف exe جديد. تُنشر صفحات الأدوات الـ27 وتبقى صفحتا SPF/DMARC تحويلات حتى تُختبر الأداتان. If Windows tests cannot be made green, do not publish the new exe.

**الهدف / Goal**

كل أداة من أدوات NetSec Atlas Tools الحالية تحصل على صفحة قابلة للفهرسة `/ar/tools/<id>` و`/en/tools/<id>`، وتصبح روابط `/tools/...` الأربعة القديمة مفيدة من جديد. صفحة `/tools` تبقى محور البرنامج، وروابط `/tools#anchor` تبقى صالحة.

### خط الأساس / Baseline (بعد #42/#43، الرئيسي `c0c8173`)

- البرنامج الحالي: NetSec Atlas Tools **2.1.0**، **27** أداة. لا توجد صفحات فردية للأدوات؛ المحور هو `/tools` مع مراسي `#`.
- المعرّفات المستقرة (`--tool` / `ToolRegistry`): healthcheck, hashchecker, passwordcheck, wificheck, reputation, startup, wifiqr, netdoctor, pingmonitor, dnsbench, portcheck, subnet, vlsm, range, ipconvert, mac, rdap, publicip, traceroute, lockouttracer, certexpiry, headeranalyzer, certdecode, encoding, timestamp, jwt, regex.
- في `src/config/content-redirects.json` أربعة روابط تحوّل كلها إلى `/tools`: `/tools/vlsm-subnet-calculator`، `/tools/ip-range-to-cidr-wildcard`، `/tools/spf-record-analyzer`، `/tools/dmarc-record-analyzer`.
- الخريطة الحية: **722** رابطًا في `sitemap.xml`، **164** مدخلًا في `video-sitemap.xml`. الزحف: 740/740 HTTP 200، صفر مكسور.
- ترطيب CI: **18/18**. فحص الروابط الداخلية: كل صفحة قابلة للفهرسة ≥3 روابط سياقية واردة، عمق النقر ≤3، صفر غير قابلة للوصول.
- Lighthouse موبايل (وسيط 3، بعد #42، 28 نوفمبر ≈ 04:15 القاهرة): الرئيسية ع 91 / E 90، مقال ع 89 / E 89، فيديو ع 90 / E 91، `/tools` ع 90 / E 91، بدائل ع 88 / E 88. الوصولية وتحسين محركات البحث 100 على الصفحات العشر.
- لقطات FlaUI موجودة تحت `/workspace/screenshots-v21/` (بعض الأدوات بلا لقطة عربية؛ تُستخدم اللقطة الحقيقية المتوفرة دون اختلاق صورة).

### 1) التشخيص / Diagnose

- [x] تأكيد قائمة المعرّفات الـ27 من `desktop/src/NetSecAtlasTools/Shell/ToolRegistry.cs` ومطابقتها مع `desktop-program.json`.
- [x] جرد لقطات FlaUI المتوفرة (عربي/إنجليزي) لكل أداة.
- [x] جرد SHA-256 الحالي من `SHA256SUMS.txt` المنشور على `/downloads/`.
- [x] جرد روابط المقالات التي ما زالت تشير إلى الروابط الأربعة القديمة.
- [x] التحقيق في كيف يعرض GitHub Pages/prerender التحويلات للزاحف (HTTP مقابل عميل مقابل صفحة تحويل مسبقة الرسم): هل الزاحف يرى 200 لصفحة خاطئة؟

### 2) صفحات هبوط الأدوات / Tool landing pages

- [x] إضافة `/ar/tools/<id>` و`/en/tools/<id>` لكل أداة من الـ27. صفحة المنتج/الأداة وليست مقالًا أو دليلًا طويلًا: ماذا تفعل الأداة فعليًا، كيف تُفتح في البرنامج، روابط تحميل مباشرة + SHA-256، لقطة حقيقية إن وُجدت، محتوى ذو صلة عبر النظام الحالي، فتات الخبز + JSON-LD (WebPage / SoftwareApplication / BreadcrumbList حسب المناسبة، صالح).
- [x] الإبقاء على `/tools` محورًا للبرنامج. روابط `/tools#anchor` تبقى تعمل (تحويل أو مراسٍ صالحة).
- [x] الصفحات تُرسم مسبقًا وتُرطَّب بنظافة. ترطيب CI يبقى 18/18؛ تُضاف صفحة أداة عربية وصفحة أداة إنجليزية إلى عيّنة الترطيب إن ناسب النمط الحالي.
- [x] الخريطة تضم الصفحات الجديدة تلقائيًا عند البناء، مع `lastmod` حقيقي (وليس وقت البناء). روابط التحويل فقط تبقى خارج الخريطة. فحص تغطية CI يبقى ناجحًا.
- [x] فحص الروابط الداخلية يبقى ناجحًا: كل صفحة قابلة للفهرسة ≥3 روابط سياقية واردة، عمق النقر ≤3، صفر غير قابلة للوصول. `/tools` يربط إلى صفحات الأدوات؛ الكتل ذات الصلة ومحاور الموضوع تلتقطها حين يتطابق الموضوع.

### 3) الروابط الأربعة القديمة / Four old `/tools/...` URLs

- [x] `/tools/vlsm-subnet-calculator` → صفحة أداة مخطط VLSM (`/tools/vlsm`).
- [x] `/tools/ip-range-to-cidr-wildcard` → صفحة أداة تحويل المدى إلى CIDR (`/tools/range`).
- [x] `/tools/spf-record-analyzer` و`/tools/dmarc-record-analyzer`: إن شُحنت أداتا سطح المكتب في v2.2 تصبحان صفحتي الأداتين الحقيقيتين (الإبقاء على الslug المفيد). وإلا تبقيان تحويلات إلى `/tools` حتى تُختبر الأداتان.
- [x] تصحيح روابط المقالات التي ما زالت تشير إلى الروابط الأربعة لتذهب إلى صفحة الأداة الصحيحة (تصحيح رابط، لا نص مقال جديد).
- [x] تحديث الاختبارات التي تؤكد حاليًا أن هذه الأربعة تحوّل إلى `/tools` (`scripts/web-tools.test.mjs` وأي غيرها).
- [x] جعل الوجهة الصفحة الحقيقية أو تحويلًا سليمًا، لا 200 ناعم لصفحة خاطئة. توثيق ما وُجد عن سلوك GitHub Pages/prerender.

### 4) إصدار v2.2 إن أمكن / Desktop v2.2 if tests are green

- [x] إضافة أداتي SPF وDMARC كأدوات WPF في فئة «الإدارة والبريد»: بحث DNS TXT للنطاق الذي يكتبه المستخدم، تحليل SPF/DMARC، شرح النتيجة بالعربي والإنجليزي، آمنة دون اتصال ما عدا استعلام DNS الذي طلبه المستخدم. بلا مفاتيح API. اتباع نمط الأدوات الحالية (منطق Core + اختبارات وحدات، Page، اختبار FlaUI يفتح الأداة ويشغّل مثالًا ويتحقق من النتيجة، لقطات عربي+إنجليزي). لا تُنفَّذ أداة متصفح.
- [x] اختبارات سطح المكتب على `windows-latest` و`windows-11-arm` خضراء (وحدات + تشغيل/دخان + FlaUI) قبل أي إصدار.
- [x] إن اخضرّت: وسم `desktop-v2.2` بنفس أسلوب v2.1، الإبقاء على اسم `NetSecAtlasTools.exe`، التأكد أن `/downloads/` فيه الملفات الجديدة المطابقة لـSHA256SUMS، تحديث `desktop-program.json` إلى 2.2.0 وعدد الأدوات 27→29، صفحة `/tools`، JSON-LD لـSoftwareApplication، و`desktop/README.md`.
- [ ] إن تعذّر الاخضرار: لا يُنشر exe جديد؛ تُشحن صفحات الـ27 وتبقى SPF/DMARC تحويلات. يُذكر السبب بوضوح. — لم يُحتج هذا المسار: الاختبارات اخضرّت ونُشر 2.2.

### 5) الاختبارات والدمج / Tests and merge

- [x] تشغيل مجموعة اختبارات/بناء الموقع كاملة، فحص الروابط الداخلية، الترطيب، وفحص الخريطة. الدمج عند الاخضرار. انتظار نشر Pages.

### 6) التحقق الحي / Live verify

- [x] زحف الخريطة + روابط إضافية من نفس الأصل. ذكر الأعداد وأي 404 (إصلاح المفيد، حذف غير المفيد).
- [x] تأكيد سلوك الروابط الأربعة القديمة: تصل لصفحة الأداة الصحيحة أو تحويل سليم.
- [x] تأكيد عدد روابط الخريطة وخريطة الفيديو. IndexNow يعمل مع النشر.

### 7) Lighthouse والتوثيق / Lighthouse and docs

- [x] وسيط ثلاث تشغيلات موبايل على الصفحات العشر نفسها، بالإضافة إلى صفحة أداة عربية وصفحة أداة إنجليزية. الوصولية وتحسين محركات البحث ideally 100. إبلاغ أي تراجع بصدق.
- [x] تحديث ROADMAP (تعليم الصناديق)، README وCHANGELOG بالأرقام الحقيقية وروابط الـPR والتواريخ بتوقيت القاهرة. الدمج.

**النتيجة / Outcome (29 نوفمبر ≈ 11:10 مساءً القاهرة)**

- لا مقالات جديدة. لم تُعد بناء أدوات المتصفح. لم يُأرشف netsecatlas-apps. Search Console ما زال متخطى.
- **58** صفحة هبوط قابلة للفهرسة (29 أداة × عربي/إنجليزي) مثل [حاسبة الشبكات الفرعية](https://netsecatlas.com/ar/tools/subnet) و[Subnet Calculator](https://netsecatlas.com/en/tools/subnet) و[محلل سجل SPF](https://netsecatlas.com/ar/tools/spf-record-analyzer) و[DMARC Record Analyzer](https://netsecatlas.com/en/tools/dmarc-record-analyzer). `/tools` يبقى محور البرنامج، ومراسي `/tools#anchor` التاريخية ما زالت على المحور وتُحل أيضاً إلى `/tools/<id>` من الفيديو/القوائم.
- الخريطة الحية **780** رابطاً (390 عربي + 390 إنجليزي؛ كانت 722 بعد #42 ثم 776 بعد صفحات الـ27). `video-sitemap.xml` ما زال **164**. صفحات التحويل فقط خارج الخريطة. IndexNow يعمل مع كل نشر.
- زحف حي بعد #48: **846/846 HTTP 200**، صفر مكسور (780 من الخريطة + روابط إضافية من نفس الأصل). بعد #45 ظهر 24 رابط 404 لأن المراسي التاريخية عوملت كمسارات؛ أُصلح في #47 وأعيد الزحف: 842/842 ثم 846/846 بعد #48.
- رسم الروابط من `dist` بعد #48: **390** صفحة قابلة للفهرسة لكل لغة، صفر يتيم، صفر شبه يتيم، صفر دون 3 وارد سياقي، عمق نقر أقصى **3**، صفر غير قابلة للوصول. توزيع الوارد السياقي (عربي / إنجليزي): 3 = 20/20، 4 = 7/7، 5 = 7/7، 6 = 6/4، 7 = 14/12، 8 = 9/12، 9 = 20/17، 10+ = 307/311. عمق النقر: 0 = 1، 1 = 33، 2 = 305، 3 = 51 لكل لغة.
- ترطيب CI: **20/20** (كانت 18؛ أُضيفت `/ar/tools/subnet` و`/en/tools/subnet`). نجح محلياً وفي نشر Pages.
- **إصدار desktop-v2.2** نُشر في 29 نوفمبر 22:47 القاهرة بعد اخضرار الاختبارات على `windows-latest` و`windows-11-arm`: **89** اختبار وحدات، **45** واجهة FlaUI، واختبار تشغيل. الوسم على دمج #46 (`3873871`). الملفات على `/downloads/` تطابق `SHA256SUMS.txt`:
  - `NetSecAtlasTools.exe` (x64، 61,860,576 بايت): `98383a8c10bfa0eebe1f0b8cd0846eb3a91bb5223a929bff016084fb37b9339f`
  - `NetSecAtlasTools-arm64.exe` (58,012,980 بايت): `1068dee2b0cfcb18b093b0aa3bccd6e53e75a338091fcedbdb1010bf09fe8733`
  - نشر `desktop-ci` على دفع `main` بعد #48 (تشغيل 46309319675) نجح، ووظيفة الإصدار **لم تُنشئ** إصداراً ثانياً (تعمل على الوسوم فقط).
- البرنامج في الموقع: الإصدار **2.2.0**، **29** أداة، JSON-LD من نوع `SoftwareApplication`، وتحميل مباشر من `/downloads/` مع SHA-256 في الصفحة. لا يُوجَّه الزائر إلى GitHub للتحميل.

**سلوك الروابط الأربعة القديمة / Four old URLs**

GitHub Pages **لا يُصدر HTTP 301/302**. التحويلات صفحات HTML مسبقة الرسم بحالة **200**، مع `rel=canonical` للوجهة، و`<meta http-equiv="refresh" content="0; url=...">`، و`location.replace`. هذا ليس 200 ناعم لصفحة خاطئة: الـcanonical والتحديث يشيران إلى صفحة الأداة الحقيقية. المسارات بلا بادئة لغة تذهب افتراضياً إلى العربية، كبقية محتوى الموقع.

| الرابط القديم | الحي الآن |
|---|---|
| `/tools/vlsm-subnet-calculator` و`/ar` و`/en` | stub → `/ar/tools/vlsm` أو `/en/tools/vlsm` (صفحة مخطط VLSM) |
| `/tools/ip-range-to-cidr-wildcard` و`/ar` و`/en` | stub → `/ar/tools/range` أو `/en/tools/range` |
| `/ar/tools/spf-record-analyzer` و`/en/tools/spf-record-analyzer` | صفحة الأداة الحقيقية (canonical ذاتي، SoftwareApplication، تحميل وSHA-256) |
| `/tools/spf-record-analyzer` بلا بادئة | stub إلى `/ar/tools/spf-record-analyzer` (نفس نمط المسارات غير المسبوقة) |
| نفس المنطق لـ DMARC مع slug `dmarc-record-analyzer` | |

روابط داخل المقالات: لا بقية تشير إلى `vlsm-subnet-calculator` أو `ip-range-to-cidr-wildcard`؛ أصبحت `/tools/vlsm` و`/tools/range`. مقالات SPF/DMARC تستخدم الـslug المحتفظ به `/tools/spf-record-analyzer` و`/tools/dmarc-record-analyzer`.

رصد Lighthouse موبايل بعد #48 (وسيط 3، 29 نوفمبر ≈ 11:10 القاهرة) مقابل بعد #42 (28 نوفمبر ≈ 04:15). **كل الصفحات العشر 85+.** الوصول 100 وSEO 100 وأفضل ممارسات 100 على الصفحات العشر وصفحتي العيّنة. أفضل ممارسات المختبر 100 لأن AdSense ينتظر تفاعلاً أو 30 ث.

| الصفحة | بعد #42 (التشغيلات) | بعد #48 (التشغيلات) | LCP #42 → #48 |
|---|---|---|---|
| الرئيسية ع | **91** (86 / 91 / 91) | **95** (95 / 93 / 95) | 3.2 ث → 2.9 ث |
| الرئيسية إن | **88** (95 / 88 / 88) | **93** (97 / 93 / 93) | 3.1 ث → 2.9 ث |
| المقال ع | **88** (88 / 88 / 87) | **91** (87 / 91 / 96) | 3.5 ث → 3.2 ث |
| المقال إن | **95** (95 / 96 / 89) | **90** (91 / 90 / 89) | 2.7 ث → 3.2 ث |
| الفيديو ع | 89 (87 / 93 / 89) | 92 (89 / 92 / 92) | 3.1 ث → 3.2 ث |
| الفيديو إن | 91 (91 / 91 / 95) | 94 (92 / 94 / 95) | 3.1 ث → 3.0 ث |
| `/tools` ع | 97 (98 / 96 / 97) | **100** (97 / 100 / 100) | 2.1 ث → 1.1 ث |
| `/tools` إن | 97 (97 / 97 / 97) | **92** (92 / 92 / 96) | 2.1 ث → 1.0 ث |
| البدائل ع | 97 (97 / 97 / 98) | **100** (100 / 100 / 99) | 2.1 ث → 1.0 ث |
| البدائل إن | 97 (97 / 98 / 97) | **99** (99 / 100 / 99) | 2.1 ث → 0.9 ث |
| `/tools/subnet` ع | — (لم تكن موجودة) | **100** (98 / 100 / 100)، وصول 100 | LCP 1.1 ث |
| `/tools/subnet` إن | — (لم تكن موجودة) | **97** (96 / 100 / 97)، وصول 100 | LCP 0.9 ث |

تراجع صادق مع بقاء 85+: المقال إن **95→90** (LCP 2.7→3.2 ث)، و`/tools` إن **97→92** رغم تحسّن LCP إلى ≈1 ث. صفحات الأدوات قبل إصلاح التسطير في #48 كانت وصول 96 (`link-in-text-block` على رابط اسم البرنامج)؛ بعد التسطير الدائم صارت 100. قياس 22:42 القاهرة قبل #48 ليس الرصد النهائي.

PRs: [#44](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/44) قائمة المرحلة (`ad11ecc`)، [#45](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/45) صفحات الـ27 (`475cf63`)، [#47](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/47) إصلاح المراسي (`a475179`)، [#46](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/46) أداتا SPF/DMARC والوسم `desktop-v2.2` (`3873871`)، [#48](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/48) صفحات 2.2.0 والهاشات والتسطير (`9a2c8d5`).


---

<a id="phase-internal-links"></a>

## مرحلة مكتملة / Completed phase (28 نوفمبر 2026): الربط الداخلي والصفحات اليتيمة

آخر تحديث لهذه المرحلة: 28 نوفمبر 2026، 4:15 صباحًا (توقيت القاهرة، UTC+2). اكتملت بعد [PR #42](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/42).  
Started: 28 November 2026, 3:43am (Africa/Cairo, UTC+2). Tick the boxes as each item finishes, so anyone can continue mid-stream.

**قيود سارية / Constraints**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة. العمل على الروابط السياقية وكتل «ذات صلة» في المحتوى الموجود فقط (جمل ربط قصيرة داخل المقالات الحالية مسموحة). Articles are still paused; no new articles. Small linking sentences in existing articles are OK.
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- لا تُخترع أرقام قياس؛ كل درجة Lighthouse من وسيط ثلاث تشغيلات موبايل على الصفحات العشر نفسها.
- لا يُعاد الاستبدال عند أول تفاعل، ولا يُحمَّل كتالوج المقارنات الكامل في الرئيسية.
- لا تُختصر فهرسة SEO. الخريطة اليوم 672 رابطًا و164 مدخل فيديو. إن أُضيفت صفحات محاور مواضيع (`/topic/...`) تُحدَّث الخريطة بأمان ويُذكر العدد الجديد.
- نص الرابط وصفي بلغة الصفحة؛ بلا حشو تطابق تام (exact-match spam). لا تُخترع صفحات بدائل جديدة.

**الهدف / Goal**

كل صفحة قابلة للفهرسة تحصل على **≥3 روابط داخلية سياقية واردة**، وعمق النقر من الرئيسية **≤3**.

- **رابط سياقي وارد:** `<a href>` داخل `<main id="main-content">` من صفحة أخرى بنفس اللغة. يُستثنى الرأس والتذييل والتنقل وخريطة الموقع.
- **عمق النقر:** BFS من `/ar/` و`/en/` عبر كل الروابط الداخلية في الصفحة (بما فيها التنقل والتذييل) — هذا مسار الزائر والزاحف. يُبلَّغ أيضًا عمق «سياقي فقط» للتشخيص، والهدف الملزم هو العمق بكل الروابط ≤3 (والصفحات غير القابلة للوصول تُعد فشلاً).
- كتل «ذات صلة» تلقائية: مقال ↔ فيديو/قائمة تشغيل ↔ أداة سطح المكتب (`/tools#anchor`) ↔ بدائل/مقارنات، تُبنى من الوسوم والمواضيع حتى يربط المحتوى الجديد نفسه.
- BreadcrumbList مرئي وJSON-LD على كل نوع صفحة.
- صفحات محور موضوع تربط كل محتوى ذلك الموضوع.
- فحص CI يفشل عند صفحة يتيمة جديدة (0–1 وارد سياقي، باستثناء الرئيسية) أو عمق >3.
- الإبقاء على أداء 85+ في الصفحات العشر، واختبار الترطيب 18/18.

**خط الأساس = رسم الروابط من بناء dist بعد #39 (28 نوفمبر ≈ 03:46 القاهرة)، 336 رابطًا قابلاً للفهرسة لكل لغة (672 إجماليًا):**

توزيع الوارد السياقي (عربي / إنجليزي):

| الوارد | عربي | إنجليزي |
|---|---|---|
| 0 | 7 | 7 |
| 1 | 91 | 91 |
| 2 | 4 | 4 |
| 3 | 1 | 1 |
| 4 | 2 | 2 |
| 5 | 4 | 3 |
| 6 | 8 | 6 |
| 7 | 14 | 15 |
| 8 | 9 | 8 |
| 9 | 18 | 13 |
| 10+ | 178 | 186 |

- **يتيم (0 وارد سياقي، بدون الرئيسية):** 7 لكل لغة: `/categories`، ثلاث صفحات `/domain/*`، و`/page/about` و`/page/team` و`/page/terms`.
- **شبه يتيم (1 وارد):** 91 لكل لغة: 66 مقارنة (رابطها الوحيد من قائمة `/comparisons`)، 15 صفحة مورّد، 5 صفحات قانونية، صفحتا بدائل المنتجات، و`/comparisons` و`/guides` و`/troubleshooting` (من الرئيسية فقط).
- **أقل من 3 وارد (بدون الرئيسية):** 102 لكل لغة (يشمل أيضاً `/articles` بواردين، ومقارنتين مميزتين في الرئيسية، و`/page/editorial-policy`).
- المقالات (135) والفيديوهات (82) وقوائم التشغيل وصفحة `/tools` تحقق ≥3 وارد سلفاً. صفحة قائمة البدائل عند 3. صفحة `/page/contact` عند 6 وارد لكن العنقود القانوني غير قابل للوصول سياقياً من الرئيسية.
- **عمق النقر بكل الروابط:** الحد الأقصى 3، لكن **4 صفحات غير قابلة للوصول** من الرئيسية حتى عبر الرأس/التذييل: `/categories` وثلاث `/domain/*` (غير مذكورة في التنقل ولا التذييل ولا متن الرئيسية). توزيع العربي: عمق 0 = 1، 1 = 29، 2 = 232، 3 = 70، غير قابلة للوصول = 4.
- **عمق سياقي فقط (تشخيص):** حد أقصى 4 (36 صفحة فيديو)، و30 غير قابلة للوصول (صفحات قانونية، شجرة المورّدين، التصنيفات، النطاقات) لأن الرئيسية لا تربط إليها من `<main>`.

**خط أساس الأداء = الرصد الحي بعد #39 (وسيط 3، 28 نوفمبر ≈ 03:20 القاهرة):**

| الصفحة | أداء (التشغيلات) | LCP |
|---|---|---|
| الرئيسية ع | **91** (92 / 90 / 91) | 3.1 ث |
| الرئيسية إن | **92** (91 / 92 / 94) | 2.9 ث |
| المقال ع | **93** (93 / 93 / 92) | 3.1 ث |
| المقال إن | **92** (92 / 92 / 95) | 3.0 ث |
| الفيديو ع | 92 (89 / 92 / 94) | 3.0 ث |
| الفيديو إن | 94 (94 / 94 / 93) | 2.9 ث |
| `/tools` ع | 97 (97 / 97 / 98) | 2.0 ث |
| `/tools` إن | 98 (98 / 99 / 98) | 2.0 ث |
| البدائل ع | 98 (98 / 98 / 98) | 2.0 ث |
| البدائل إن | 97 (97 / 97 / 98) | 2.1 ث |

الوصول 100 وSEO 100. أفضل ممارسات المختبر 100 لأن AdSense ينتظر تفاعلاً أو 30 ث. اختبار الترطيب 18/18.

---

### 1) التشخيص والتجهيز / Diagnose and set up

- [x] قائمة هذه المرحلة في الخارطة (هذا القسم) حتى يمكن المتابعة من المنتصف
- [x] بناء رسم الروابط الداخلية من الموقع المبني (`dist/public` + الخريطة)، عربي وإنجليزي منفصلين: عدد الوارد السياقي لكل رابط قابل للفهرسة، اليتيم وشبه اليتيم (0–1)، وعمق النقر من الرئيسية (الأرقام أعلاه)
- [x] تثبيت سكربت الرسم في المستودع (يُعاد استخدامه في CI)

---

### 2) التنفيذ / Implement

- [x] ربط المقالات الأقدم بمقالات الدفعة 10 والعكس، حيث الموضوع مرتبط حقاً (أمثلة الخارطة: دليل VLAN → ورقة CIDR، أحداث ويندوز → قفل الحساب 4740، دليل PowerShell → أوامر الشبكة). جمل قصيرة داخل المتون الحالية فقط؛ بلا مقالات جديدة
- [x] كتل «ذات صلة» تلقائية عبر الأنواع: مقال ↔ فيديو/قائمة تشغيل ↔ `/tools#anchor` ↔ بدائل/مقارنات، من الوسوم و`topicIds`/التصنيف/المورّد، حتى يربط المحتوى الجديد نفسه. توسيع `src/lib/relatedContent.ts` (اليوم مقالات فقط) واستخدامه في المقال والفيديو والمقارنة والبدائل والأدوات
- [x] نص رابط وصفي بلغة الصفحة؛ بلا حشو تطابق تام
- [x] فتات خبز مرئي (مكوّن React مشترك، ليس فقط صفحات الفيديو) وJSON-LD `BreadcrumbList` على كل نوع صفحة، بmarkup متطابق للترطيب
- [x] صفحات محور موضوع (`/topic/:id` أو تحت النطاقات) تربط كل محتوى ذلك الموضوع. تُفهرس المواضيع التي لها محتوى كافٍ فقط، وتُدرج في الخريطة بعدد صادق. المحاور نفسها يجب أن تحقق ≥3 وارد وعمق ≤3 (روابط من صفحات النطاق والكتل ذات الصلة؛ تجنب حشو شريط التنقل)
- [x] معالجة الصفحات اليتيمة الأخرى: ربط `/categories` و`/domain/*` من مسار يمكن الزحف إليه (مثلاً الرئيسية أو صفحات النطاق/التصنيف)؛ ربط تبادلي بين الصفحات القانونية في المتن؛ وروابط واردة إضافية للمقارنات والمورّدين والبدائل عبر الكتل ذات الصلة وفتات الخبز
- [x] الهدف: كل صفحة قابلة للفهرسة ≥3 وارد سياقي وعمق نقر ≤3 (الرئيسية مستثناة من شرط الوارد)
- [x] فحص CI يقرأ `dist` ويفشل عند يتيم جديد (0–1 وارد سياقي) أو عمق >3. يُربط من `package.json` و`/workspace/runtests.sh` ومن `deploy-pages.yml` إن أمكن

---

### 3) الاختبارات والدمج والتحقق الحي / Tests, merge, and live checks

- [x] تشغيل كل اختبارات الموقع والبناء (`pnpm` في `artifacts/techpulse-ar`، بما فيها prerender والـsitemap والـtypecheck وفحص الروابط الجديد واختبار الترطيب) وإصلاح أي فشل. الترطيب يبقى 18/18
- [x] الدمج بعد اخضرار الاختبارات — قائمة المرحلة [PR #41](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/41)، التنفيذ [PR #42](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/42) (`645f5f2`). نشر Pages نجح، بما فيه فحص الروابط الداخلية واختبار الترطيب 18/18 في Actions.
- [x] التحقق الحي: إعادة زحف **740/740 HTTP 200**، صفر روابط مكسورة (722 من الخريطة + 18 رابطاً داخلياً إضافياً)
- [x] الخريطة **722** رابطاً (361 عربي + 361 إنجليزي) بعد إضافة 25 محور موضوع × لغتين. `video-sitemap` ما زال **164**.
- [x] رصد Lighthouse بعد النشر (وسيط 3) على الصفحات العشر نفسها، مع الإبقاء على 85+، وجدول قبل/بعد مقابل بعد #39. لا تُخترع درجات
- [x] تحديث README و`CHANGELOG.md` وصناديق هذا القسم

**بعد التنفيذ (رسم محلي مطابق للنشر، 28 نوفمبر ≈ 04:15 القاهرة)، 361 رابطاً قابلاً للفهرسة لكل لغة (722 إجماليًا):**

| الوارد السياقي | عربي | إنجليزي | قبل (عربي / إنجليزي، 336 صفحة) |
|---|---|---|---|
| 0 | 0 | 0 | 7 / 7 |
| 1 | 0 | 0 | 91 / 91 |
| 2 | 0 | 0 | 4 / 4 |
| 3 | 20 | 20 | 1 / 1 |
| 4 | 4 | 4 | 2 / 2 |
| 5 | 7 | 7 | 4 / 3 |
| 6 | 6 | 4 | 8 / 6 |
| 7 | 14 | 12 | 14 / 15 |
| 8 | 10 | 13 | 9 / 8 |
| 9 | 24 | 21 | 18 / 13 |
| 10+ | 276 | 280 | 178 / 186 |

- يتيم وشبه يتيم: **0** لكل لغة (كانت 7 + 91). لا صفحات دون 3 وارد سياقي (كانت 102).
- عمق النقر بكل الروابط: حد أقصى **3**، صفر غير قابلة للوصول (كانت 4: `/categories` وثلاث `/domain/*`). توزيع العربي: عمق 0 = 1، 1 = 33، 2 = 276، 3 = 51. العمق السياقي فقط أصبح أيضاً ≤3.

رصد Lighthouse موبايل بعد #42 (وسيط 3، 28 نوفمبر ≈ 04:15 القاهرة) مقابل بعد #39. **كل الصفحات العشر 85+.** الوصول 100 وSEO 100. أفضل ممارسات المختبر 100 لأن AdSense ينتظر تفاعلاً أو 30 ث. اختبار الترطيب 18/18.

| الصفحة | بعد #39 (التشغيلات) | بعد #42 (التشغيلات) | LCP #39 → #42 |
|---|---|---|---|
| الرئيسية ع | **91** (92 / 90 / 91) | **91** (86 / 91 / 91) | 3.1 ث → 3.2 ث |
| الرئيسية إن | **92** (91 / 92 / 94) | **88** (95 / 88 / 88) | 2.9 ث → 3.1 ث |
| المقال ع | **93** (93 / 93 / 92) | **88** (88 / 88 / 87) | 3.1 ث → 3.5 ث |
| المقال إن | **92** (92 / 92 / 95) | **95** (95 / 96 / 89) | 3.0 ث → 2.7 ث |
| الفيديو ع | 92 (89 / 92 / 94) | 89 (87 / 93 / 89) | 3.0 ث → 3.1 ث |
| الفيديو إن | 94 (94 / 94 / 93) | 91 (91 / 91 / 95) | 2.9 ث → 3.1 ث |
| `/tools` ع | 97 (97 / 97 / 98) | 97 (98 / 96 / 97) | 2.0 ث → 2.1 ث |
| `/tools` إن | 98 (98 / 99 / 98) | 97 (97 / 97 / 97) | 2.0 ث → 2.1 ث |
| البدائل ع | 98 (98 / 98 / 98) | 97 (97 / 97 / 98) | 2.0 ث → 2.1 ث |
| البدائل إن | 97 (97 / 97 / 98) | 97 (97 / 98 / 97) | 2.1 ث → 2.1 ث |

انخفضت بعض الصفحات 3–5 نقاط عن #39 (خصوصاً الرئيسية إن والمقال ع) وبقيت فوق 85. المقال إن ارتفع إلى 95.

---

<a id="phase-app-ssr"></a>

## مرحلة مكتملة / Completed phase (28 نوفمبر 2026): ترطيب شجرة `<App />` الحقيقية

آخر تحديث لهذه المرحلة: 28 نوفمبر 2026، 3:20 صباحًا (توقيت القاهرة، UTC+2). اكتملت بعد [PR #39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39).  
Started: 28 November 2026, 2:29am (Africa/Cairo, UTC+2). Tick the boxes as each item finishes, so anyone can continue mid-stream.

**قيود سارية / Constraints**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة. Articles are still paused; do not write any.
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- لا تُخترع أرقام قياس؛ كل درجة Lighthouse من وسيط ثلاث تشغيلات موبايل على الصفحات العشر نفسها.
- لا يُختصر الـSEO: نفس العناوين والوصف وcanonical وhreflang وJSON-LD في الـHTML الثابت. توليد `sitemap.xml` و`video-sitemap.xml` وRSS يبقى كما هو في المخرجات (672 رابطًا و164 مدخل فيديو بعد #29/#34، أو محدَّث بأمان إن تغيّر المحتوى).
- لا يُترك استبدال عند أول تفاعل: بعد هذا العمل تكتمل الصفحة قبل أي إدخال.

**الهدف / Goal**

توليد شجرة `<App />` الحقيقية لكل مسار في البناء (`renderToString` أو `renderToPipeableStream` مع مسار ثابت وبيانات مضمَّنة)، ثم `hydrateRoot` بحيث يطابق الـmarkup. بلا شجرة مبسطة وبلا انتظار لأول نقرة.

- صفر تحذيرات اختلاف ترطيب (hydration mismatch) على كل أنواع المسارات، عربيًا وإنجليزيًا: الرئيسية، المقال، المقارنة، الفيديو، قائمة التشغيل، `/tools`، البدائل، البحث (noindex)، و404.
- أجزاء المسارات الكسولة (`React.lazy`) تُحلّ في وقت البناء، ويُحمَّل جزء المسار (`modulepreload` / استيراد مسبق) قبل `hydrateRoot`.
- أداء: كل الصفحات العشر في رصد Lighthouse موبايل (وسيط 3) **85+**. الهدف مضاهاة أو تجاوز رصد بعد #34؛ إن انخفضت صفحة يُذكر ذلك بصدق.

**خط الأساس = الرصد الحي بعد #34 (وسيط 3، 28 نوفمبر ≈ 02:06 القاهرة):**

| الصفحة | أداء (التشغيلات) | LCP |
|---|---|---|
| الرئيسية ع | **93** (92 / 93 / 94) | 2.9 ث |
| الرئيسية إن | 94 (81 / 96 / 94) | 2.7 ث |
| المقال ع | **92** (92 / 92 / 94) | 2.9 ث |
| المقال إن | **96** (96 / 95 / 96) | 2.7 ث |
| الفيديو ع | 94 (94 / 97 / 94) | 2.5 ث |
| الفيديو إن | 94 (93 / 96 / 94) | 2.8 ث |
| `/tools` ع | 95 (95 / 95 / 98) | 2.0 ث |
| `/tools` إن | 98 (99 / 96 / 98) | 2.0 ث |
| البدائل ع | 98 (98 / 93 / 98) | 2.0 ث |
| البدائل إن | 97 (98 / 96 / 97) | 2.2 ث |

---

### 1) التشخيص والتجهيز / Diagnose and set up

- [x] قائمة هذه المرحلة في الخارطة (هذا القسم) حتى يمكن المتابعة من المنتصف
- [x] حصر مصادر اختلاف الترطيب: `ThemeProvider`/`LanguageProvider` و`localStorage`/`window`، `useArticleBody` الذي يجلب المتن بعد الرسم، `React.lazy` وSuspense، ووصلة wouter في الخادم
- [x] تصميم إدخال الخادم: مسار ثابت (StaticRouter أو `ssrPath`) وبيانات مضمَّنة لكل مسار يحتاج متنًا (مثل جسم المقال)

---

### 2) التنفيذ / Implement

- [x] بناء حزمة SSR واستدعاؤها من `seo-prerender` لكل مسار: `renderToString` أو `renderToPipeableStream` لشجرة `<App />` الحقيقية
- [x] تضمين البيانات اللازمة في الـHTML حتى أول رسم في الخادم والعميل متطابق
- [x] `hydrateRoot` على `#root` بعد تحميل جزء المسار مسبقًا؛ إزالة كود الاستبدال عند أول تفاعل من `main.tsx`
- [x] الإبقاء على حقن SEO الحالي (title/meta/canonical/hreflang/JSON-LD) والتحقق أن مخرجات الخريطة وRSS لم تتغيّر بغير قصد
- [x] اختبار CI: بناء، خدمة الملفات، فتح صفحات عيّنة بلا رأس، والفشل عند أخطاء hydration أو أخطاء console
- [x] صفر اختلاف ترطيب على: الرئيسية، مقال، مقارنة، فيديو، قائمة تشغيل، `/tools`، بدائل، بحث (noindex)، 404 — عربي وإنجليزي

---

### 3) الاختبارات والدمج والتحقق الحي / Tests, merge, and live checks

- [x] تشغيل كل اختبارات الموقع والبناء (`pnpm` في `artifacts/techpulse-ar`، بما فيها prerender والـsitemap والـtypecheck واختبار الترطيب الجديد) وإصلاح أي فشل
- [x] الدمج بعد اخضرار الاختبارات — [PR #37](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/37) (`6088a9b`). نشر Pages نجح، بما فيه اختبار الترطيب في Actions.
- [x] التحقق الحي: إعادة زحف **690/690 HTTP 200**، صفر روابط مكسورة (672 من الخريطة + 18 رابطاً داخلياً إضافياً)
- [x] الخريطة ما زالت صحيحة: 672 رابطاً و164 مدخل فيديو (كما بعد #34)
- [x] فحص بصري أن الصفحة مكتملة قبل أي إدخال: `/workspace/screenshots/app-ssr/home-ar-before-input.png` و`/workspace/screenshots/app-ssr/article-ar-before-input.png`
- [x] رصد Lighthouse بعد النشر (وسيط 3، 28 نوفمبر ≈ 03:00 القاهرة) على الصفحات العشر، مع جدول قبل/بعد مقابل بعد #34. **لم يتحقق شرط كل الصفحات 85+:** الرئيسية ع وسيط **84** (84 / 89 / 82)، LCP 3.5 ث. الرئيسية إن 86 (كانت 94). الثماني الأخرى 92–98. التفاصيل في README وCHANGELOG.
- [x] تحديث README و`CHANGELOG.md` وصناديق هذا القسم

### 4) متبقٍّ بعد الترطيب / Leftover after hydration

- [x] إعادة الرئيسية العربية إلى **85+** — [PR #39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39)، رصد 28 نوفمبر ≈ 03:20 القاهرة: وسيط **91** (92 / 90 / 91)، LCP 3.1 ث. بلا إعادة الاستبدال عند أول تفاعل.
- [x] استعادة الرئيسية الإنجليزية نحو 94: وسيط **92** (91 / 92 / 94)، LCP 2.9 ث (كانت 86 / 3.7 ث بعد #37، وكانت 94 بعد #34).

كل الصفحات العشر **85+**. اختبار الترطيب 18/18. الخريطة 672 وvideo-sitemap 164. زحف حي 690/690، صفر روابط مكسورة.

---

<a id="phase-lcp-85"></a>

## مرحلة مكتملة / Completed phase (28 نوفمبر 2026): رفع LCP للرئيسية والمقال إلى 85+

آخر تحديث لهذه المرحلة: 28 نوفمبر 2026، 2:10 صباحًا (توقيت القاهرة، UTC+2).  
Started: 28 November 2026, 1:30am (Africa/Cairo, UTC+2). Tick the boxes as each item finishes, so anyone can continue mid-stream.

**قيود سارية / Constraints**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة. Articles are still paused; do not write any.
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- لا تُخترع أرقام قياس؛ كل درجة Lighthouse من وسيط ثلاث تشغيلات موبايل على الصفحات العشر نفسها.
- لا يُتراجع أداء أي من الصفحات السبع التي كانت 85+ في الرصد السابق (بعد #29).

**الهدف / Goal**

رفع أداء Lighthouse موبايل (وسيط 3 تشغيلات) للصفحات الثلاث التي بقيت تحت 85+ بعد [PR #29](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/29):

- الرئيسية العربية: 75 → **85+**
- مقال `2fa-practical-guide` العربي: 75 → **85+**
- المقال الإنجليزي لنفس الصفحة: 72 → **85+**

بدون انخفاض الصفحات السبع الأخرى عن رصد 27 نوفمبر ~23:00 القاهرة (بعد #29). الوصول 100 وSEO 100 يجب أن يبقيا. أفضل ممارسات 79 (كوكيز AdSense) متوقعة.

**خط الأساس = الرصد الحي بعد #29 (وسيط 3، أداء / وصول / أفضل ممارسات / SEO، ووسيط LCP):**

| الصفحة | أداء (التشغيلات) | LCP | CLS |
|---|---|---|---|
| الرئيسية ع | **75** (76 / 75 / 75) | 6.9 ث | 0 |
| الرئيسية إن | 97 (95 / 97 / 98) | 2.2 ث | 0 |
| المقال ع | **75** (76 / 75 / 75) | 6.5 ث | 0 |
| المقال إن | **72** (72 / 75 / 72) | 6.5 ث | 0 |
| الفيديو ع | 96 (97 / 95 / 96) | 2.5 ث | 0 |
| الفيديو إن | 95 (95 / 96 / 90) | 2.6 ث | 0 |
| `/tools` ع | 98 (97 / 98 / 98) | 2.0 ث | 0 |
| `/tools` إن | 98 (99 / 98 / 97) | 2.2 ث | 0 |
| البدائل ع | 98 (98 / 98 / 98) | 2.0 ث | 0 |
| البدائل إن | 98 (98 / 98 / 97) | 2.2 ث | 0 |

---

### 1) التشخيص / Diagnose LCP

من رصد بعد #29 (الملفات في `/tmp/lh/after-p3`، التشغيل 2 كمثال):

- الرئيسية العربية: عنصر LCP هو صورة المقال المميز من Unsplash (`img` في البطاقة البارزة). التقسيم: TTFB 600ms (9٪)، تأخير التحميل 2312ms (33٪)، زمن التحميل 524ms (7٪)، **تأخير الرسم 3567ms (51٪)**. لا يوجد preload لصورة الرئيسية؛ تدقيق `prioritize-lcp-image` قدّر توفيراً 750ms. ملف CSS واحد يحجب الرسم (~23 كيلو، 339ms).
- المقال ع/إن: عنصر LCP هو صورة الـhero من Unsplash. التقسيم: TTFB 600ms (9٪)، تأخير التحميل ~330ms (5٪)، زمن التحميل 0.6–0.8 ث، **تأخير الرسم 4.7–5.0 ث (73–77٪)**. الـpreload موجود لكن الرسم يتأخر كثيراً.
- الرئيسية الإنجليزية بلغت 97 لأن LCP كان عنصر النص `h1` في الـHTML الجاهز (~2.3 ث) وليس الصورة.
- سبب محتمل لتأخير الرسم: في `main.tsx` تُرسم شجرة React بـ`visibility:hidden` حتى تصبح جاهزة أو حتى **مهلة 6 ثوان**، ثم يُستبدل الـHTML الجاهز بعنصر `img` جديد فيصبح هو LCP عند الاستبدال. `Home` و`ArticleDetail` يُحمَّلان بـ`React.lazy`، فيتأجل الاستبدال إلى ما بعد تحميل الجزء تحت اختناق موبايل Lighthouse (معالج ×4).

- [x] تسجيل خط الأساس من الرصد الحي بعد #29 (وسيط 3، الصفحات العشر) — الموقع الحي لم يتغيّر منذ ذلك الرصد (PR #30 وثائق فقط)
- [x] تأكيد عنصر LCP وTTFB / تأخير التحميل / زمن التحميل / تأخير الرسم على الصفحات الثلاث (من الرصد السابق وأثناء الإصلاح)
- [x] تحديد إن كان تأخير الرسم ناتجاً عن استبدال الـprerender، أو عن `lazy()`، أو عن الصورة/CSS — السبب الأساسي مهلة الاستبدال 6 ثوان مع `React.lazy`؛ الثانوية: preload غير مطابق / غائب في الرئيسية، وCSS حاجب ~23 كيلو

---

### 2) الإصلاح / Fix

- [x] صورة LCP: `sizes` صحيحة و`decoding="sync"` على صور الرئيسية والمقال؛ preload بـ`imagesrcset`/`imagesizes` يطابق 400/800/1200 (بما فيها صورة الرئيسية المميزة)؛ preconnect لـUnsplash. الصور ما زالت AVIF/WebP من Unsplash `auto=format`
- [x] CSS الحاجب للرسم: تضمين ملف الأنماط المُبنى داخل `<style data-critical="1">` عندما يوجد الملف على القرص (في الاختبارات يبقى `/assets/index-TEST.css` كرابط). لا ملف CSS حاجب في صفحات الإنتاج
- [x] جافاسكربت: `Home` و`ArticleDetail` بقيا `React.lazy` حتى لا يكبر مدخل الصفحات السبع؛ `modulepreload` لجزء المسار (و`ArticleCard` الصغير في الرئيسية) من `manifest.json`. AdSense يبقى عند التفاعل، ومهلة الخمول من 4 ث إلى 10 ث
- [x] `hydrateRoot` لشجرة `<App />` الكاملة غير آمن في هذا المرور: الـprerender ما زال شجرة مبسطة قابلة للزحف وليست `renderToString(<App />)`. بدلاً من ذلك: الاستبدال يتم فور ظهور `h1`/`h2`/`img` أو نص قصير بعد زوال `aria-busy`، والمهلة الاحتياطية 2.5 ث لا 6 ث
- [x] رصد **بعد** الإصلاح (وسيط 3 تشغيلات على الصفحات العشر، 28 نوفمبر ≈ 02:06 القاهرة، بعد #34). الثلاث صفحات المستهدفة بلغت 85+: الرئيسية ع **93**، المقال ع **92**، المقال إن **96**. أربع من السبع الأخرى انخفضت 1–3 نقاط عن خط الأساس بعد #29 (انظر الجدول أدناه). لم يُنفَّذ `hydrateRoot` لشجرة `<App />` الكاملة (الـprerender ما زال شجرة مبسطة).

**رصد بعد #34 (وسيط 3) مقابل بعد #29:**

| الصفحة | بعد #29 (التشغيلات) | بعد #34 (التشغيلات) | LCP قبل → بعد |
|---|---|---|---|
| الرئيسية ع | 75 (76 / 75 / 75) | **93** (92 / 93 / 94) | 6.9 ث → 2.9 ث |
| الرئيسية إن | 97 (95 / 97 / 98) | 94 (81 / 96 / 94) | 2.2 ث → 2.7 ث |
| المقال ع | 75 (76 / 75 / 75) | **92** (92 / 92 / 94) | 6.5 ث → 2.9 ث |
| المقال إن | 72 (72 / 75 / 72) | **96** (96 / 95 / 96) | 6.5 ث → 2.7 ث |
| الفيديو ع | 96 (97 / 95 / 96) | 94 (94 / 97 / 94) | 2.5 ث → 2.5 ث |
| الفيديو إن | 95 (95 / 96 / 90) | 94 (93 / 96 / 94) | 2.6 ث → 2.8 ث |
| `/tools` ع | 98 (97 / 98 / 98) | 95 (95 / 95 / 98) | 2.0 ث → 2.0 ث |
| `/tools` إن | 98 (99 / 98 / 97) | **98** (99 / 96 / 98) | 2.2 ث → 2.0 ث |
| البدائل ع | 98 (98 / 98 / 98) | **98** (98 / 93 / 98) | 2.0 ث → 2.0 ث |
| البدائل إن | 98 (98 / 98 / 97) | 97 (98 / 96 / 97) | 2.2 ث → 2.2 ث |

الوصول 100، SEO 100، أفضل ممارسات 79. تشغيل الرئيسية إن 81 كان TBT 420ms (التشغيلان الآخران 96 و94). `/tools` ع ظهرت فيها CLS 0.085 في تشغيلين من ثلاثة.

- [x] متبقٍّ اختياري نُقل إلى المرحلة الحالية: ترطيب شجرة `<App />` الحقيقية واستعادة أي انخفاض — انظر [#phase-app-ssr](#phase-app-ssr).

---

### 3) الاختبارات والدمج والتحقق الحي / Tests, merge, and live checks

- [x] تشغيل كل اختبارات الموقع والبناء (`pnpm` في `artifacts/techpulse-ar`، بما فيها prerender والـsitemap والـtypecheck) وإصلاح أي فشل — كلها نجحت محلياً قبل فتح الـPR
- [x] الدمج بعد اخضرار الاختبارات — [PR #32](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/32)، [#33](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/33)، [#34](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/34) (قائمة المرحلة كانت [#31](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/31))
- [x] التحقق الحي: إعادة زحف بصفر روابط مكسورة — 682/682 HTTP 200 بعد #32 وبعد #34
- [x] الخريطة ما زالت صحيحة: 672 رابطاً و164 مدخل فيديو (كما بعد #29)
- [x] رصد Lighthouse بعد النشر (وسيط 3) وكتابة جدول قبل/بعد للصفحات العشر — انظر القسم 2 أعلاه
- [x] تحديث README و`CHANGELOG.md` وصناديق هذا القسم

---

<a id="phase-perf-videos"></a>

## مرحلة مكتملة / Completed phase (27 نوفمبر 2026، مساءً): أداء الموبايل وتوسيع صفحة الفيديو

آخر تحديث لهذه المرحلة: 27 نوفمبر 2026 (توقيت القاهرة، UTC+2).  
Started: 27 November 2026 evening (Africa/Cairo, UTC+2). Tick the boxes as each item finishes, so anyone can continue mid-stream.

**قيود سارية / Constraints**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة. Articles are still paused; do not write any.
- لا تُخترع معرّفات يوتيوب ولا بيانات وصفية. كل `youtubeId` يُتحقق منه عبر oEmbed (`https://www.youtube.com/oembed?url=…&format=json`) قبل الدمج. فضّل القنوات الموثوقة (الرسمية أو التعليمية المعروفة).
- مستودع netsecatlas-apps يُترك كما هو، بدون أرشفة.
- لا تُخترع أحجام بحث أو أرقام غير مُتحقَّق منها.

**الوضع الحالي للمحتوى والفيديو / Starting point**

- الموقع الحي على NetSec Atlas Tools **2.1** ([desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1)).
- نقطة البداية: **60** فيديو في **7** قوائم تشغيل: `firewalls-vpn` (12)، `network-fundamentals` (11)، `soc-incident-response` (10)، `identity-active-directory` (7)، `endpoint-vulnerability` (7)، `email-web-security` (6)، `certifications-career` (7). المسارات: `/videos`، `/videos/:playlist`، `/video/:slug`.
- **التقدّم (27 نوفمبر مساءً، قبل الدمج):** المكتبة أصبحت **82** فيديو في **10** قوائم (60 الأصلية + 22 فيديو جديدًا بعد التحقق بـoEmbed). القوائم الجديدة: `wifi-wireless` (5)، `tls-certificates` (5)، `subnetting` (7 أجزاء Subnetting Mastery). أُضيف إلى القوائم القائمة: `network-fundamentals` 11→13 (Wireshark 4.0 الرسمي + درس DNS من Grow with Google)، `identity-active-directory` 7→10 (جلستا Windows LAPS من Windows At Work + شرح Passkeys من Computerphile). FortiGate وPalo Alto وVPN تبقى في `firewalls-vpn` (لا تقسيم لقلّة فيديوهات رسمية جديدة فوق الموجودة). لم تُنشأ قائمة منفصلة لأمن ويندوز لأن جلستي LAPS أُلحقتا بمسار الهوية (مقال دوران كلمة مرور المسؤول المحلي). فيديو Netgate القصير عن pfSense لم يُضف وحده لأن الحد الأدنى للقائمة هو 5 فيديوهات موثّقة.
- خط الأساس لأداء 2.0 (موبايل، رصد واحد، 27 نوفمبر قبل نشر 2.1) يُستخدم كحد أدنى مستهدف. رصد 2.1 بعد النشر أظهر تراجعًا في عدة صفحات عربية وفي صفحة البدائل.

---

### 1) إصلاح أداء الموبايل / Mobile performance

الهدف: لا صفحة من العشر تنخفض عن خط أساس 2.0، ويُفضَّل 85+ في الأداء. القياس: Lighthouse موبايل، **وسيط ثلاث تشغيلات** لكل صفحة من الصفحات العشر نفسها (الرئيسية، مقال `2fa-practical-guide`، فيديو FortiGate policy، `/tools`، `/alternatives` — عربي وإنجليزي).

**خط أساس 2.0 (أداء / وصول / أفضل ممارسات / SEO):**

| الصفحة | ع | إن |
|---|---|---|
| الرئيسية | 68 / 92 / 79 / 100 | 73 / 92 / 79 / 92 |
| المقال | 65 / 94 / 79 / 100 | 53 / 94 / 79 / 100 |
| الفيديو | 79 / 94 / 79 / 100 | 69 / 94 / 79 / 100 |
| `/tools` | 77 / 89 / 79 / 100 | 77 / 89 / 79 / 100 |
| البدائل | 90 / 93 / 79 / 100 | 93 / 93 / 79 / 100 |

تراجع 2.1 الذي يجب إصلاحه خصوصًا: الرئيسية العربية 68→57، `/tools` العربية 77→57، البدائل 90→79 و93→79. الوصول وSEO تحسّنا في 2.1 (وصول 100، SEO 100) ويجب ألا يتراجعا.

**رصد قبل الإصلاح (الموقع الحي 2.1، وسيط 3 تشغيلات، 27 نوفمبر 2026 مساءً، القاهرة):** الأداء متفاوت بين التشغيلات بسبب CLS. الوسيط:

| الصفحة | أداء (التشغيلات) | وصول | أفضل ممارسات | SEO | وسيط CLS | وسيط LCP (ث) |
|---|---|---|---|---|---|---|
| الرئيسية ع | 71 (72 / 56 / 71) | 100 | 79 | 100 | 0.045 | 6.27 |
| الرئيسية إن | 72 (91 / 72 / 71) | 100 | 79 | 100 | 0.402 | 2.86 |
| المقال ع | 62 (71 / 62 / 61) | 100 | 79 | 100 | 0.212 | 6.32 |
| المقال إن | 54 (75 / 54 / 53) | 100 | 79 | 100 | 0.402 | 6.52 |
| الفيديو ع | 80 (80 / 77 / 80) | 100 | 79 | 100 | 0.181 | 3.52 |
| الفيديو إن | 68 (86 / 68 / 68) | 100 | 79 | 100 | 0.402 | 3.47 |
| `/tools` ع | 59 (91 / 59 / 56) | 100 | 79 | 100 | 0.331 | 5.12 |
| `/tools` إن | 72 (94 / 72 / 51) | 100 | 79 | 100 | 0.402 | 2.80 |
| البدائل ع | 84 (84 / 85 / 84) | 100 | 79 | 100 | 0.257 | 2.11 |
| البدائل إن | 72 (73 / 72 / 64) | 100 | 79 | 100 | — | — |

مقارنة بوسيط قبل الإصلاح مع خط أساس 2.0: الرئيسية ع 71 (فوق 68)، الرئيسية إن 72 (تحت 73)، المقال ع 62 (تحت 65)، المقال إن 54 (فوق 53)، الفيديو ع 80 (فوق 79)، الفيديو إن 68 (تحت 69)، tools ع 59 (تحت 77)، tools إن 72 (تحت 77)، البدائل ع 84 (تحت 90)، البدائل إن 72 (تحت 93). الهدف بعد الإصلاح: لا صفحة تحت خط 2.0.

- [x] رصد **قبل** الإصلاح على الموقع الحي الحالي: وسيط 3 تشغيلات لكل من الصفحات العشر، مع تسجيل CLS وLCP أيضًا
- [x] الخطوط وتأثيرها على CLS: استضافة مجموعة فرعية من خط عربي (Cairo) وInter محليًا في `public/fonts` (ترخيص SIL OFL)، `preload` حسب لغة الصفحة، `font-display: optional`، وfallback بمقاييس `size-adjust`. أُزيلت Google Fonts من `index.html` والمسار الحرج
- [x] الاستبدال عند الترطيب: `hydrateRoot` عندما يكون `#root[data-hydrate="app"]` (مطابقة لشجرة App). الـprerender الحالي شجرة مبسّطة للزحف وليست `renderToString(<App/>)`، لذلك المسار الافتراضي يُبقي الـHTML الجاهز في التدفق ويستبدل بدون `display:none` لتقليل CLS. الترطيب الكامل لشجرة App يبقى متابعة لاحقة
- [x] حجم جافاسكربت: المسارات كانت مقسّمة بـ`React.lazy`؛ أُجِّل AdSense إلى أول تفاعل أو `requestIdleCallback` (مهلة 4 ثوان) دون إزالة وسم الحساب
- [x] أولوية صورة LCP: preload لصورة المقال/الفيديو في `seo-prerender.mjs` عندما تتوفر صورة SEO
- [x] رصد **بعد** الإصلاح (وسيط 3 تشغيلات، 27 نوفمبر 2026 ≈ 23:00 القاهرة) على الموقع الحي بعد نشر #29. كل الصفحات العشر **فوق** خط أساس 2.0 في الأداء، وCLS الوسيط = 0 في الكل. الوصول 100 وSEO 100، وأفضل ممارسات 79 (كوكيز AdSense كما سبق). الهدف المثالي 85+ لم يتحقق في الرئيسية العربية (75) ومقال العربية (75) والإنجليزية (72) بسبب LCP ما زال حوالي 6.5 ث في تلك الصفحات العربية/المقال؛ بقية الصفحات 95–98.

| الصفحة | أساس 2.0 | قبل (وسيط 2.1) | بعد (وسيط هذا النشر) |
|---|---|---|---|
| الرئيسية ع | 68 | 71 | **75** |
| الرئيسية إن | 73 | 72 | **97** |
| المقال ع | 65 | 62 | **75** |
| المقال إن | 53 | 54 | **72** |
| الفيديو ع | 79 | 80 | **96** |
| الفيديو إن | 69 | 68 | **95** |
| `/tools` ع | 77 | 59 | **98** |
| `/tools` إن | 77 | 72 | **98** |
| البدائل ع | 90 | 84 | **98** |
| البدائل إن | 93 | 72 | **98** |


---

### 2) توسيع صفحة الفيديوهات / Videos page expansion

إضافة فيديوهات شبكات وأمان مناسبة، منظّمة في قوائم حسب المواضيع المنشورة، مع قوائم جديدة حيث يوجد محتوى في الموقع (مثل FortiGate، Palo Alto، Active Directory، الواي فاي، VPN، TLS، أمن ويندوز، ومواضيع قسم البدائل وأدوات البرنامج).

- [x] جرد المواضيع المنشورة (مقالات، مقارنات، بدائل، أدوات سطح المكتب) وتحديد الفجوات في القوائم الحالية
- [x] اختيار فيديوهات إضافية من قنوات موثوقة، والتحقق من **كل** `youtubeId` (القديم والجديد) عبر YouTube oEmbed قبل الدمج — أُعيد فحص الـ60 القديمة (كلها 200؛ `RzHxR72Rpk4` نجح بعد مهلة عابرة) و22 الجديدة. إعادة الفحص: `node scripts/phase7/verify-youtube-oembed.mjs`
- [x] تنظيم الفيديوهات في قوائم حسب الموضوع، وإضافة قوائم جديدة: `wifi-wireless`، `tls-certificates`، `subnetting` (مع قائمة يوتيوب الرسمية Subnetting Mastery). 82 فيديو / 10 قوائم في `videos.json` و`video-playlists.json`
- [x] لكل فيديو: وصف فريد مفيد (عربي وإنجليزي، ليست نسخًا مكررة)، و`VideoObject` JSON-LD، ورابط لمقال أو لأداة في `/tools#…` (الأدوات الجديدة لها مراسي؛ أُزيلت روابط محللات SPF/DMARC المحذوفة)
- [x] تحسين التجربة: تصفية حسب الموضوع/القناة/اللغة، بحث في المكتبة، صفحات القوائم، وبطاقة «شاهد التالي» مع قائمة جانبية
- [x] الواجهة والمحتوى بالعربي والإنجليزي
- [x] `video-sitemap.xml` و`sitemap.xml` يتحدّثان تلقائيًا مع كل نشر. بعد النشر الحي: **672** رابطًا في `sitemap.xml` و**164** مدخلًا في `video-sitemap.xml` (82×2)

---

### 3) الاختبارات والدمج والتحقق الحي / Tests, merge, and live checks

- [x] تشغيل كل اختبارات الموقع (`pnpm` في `artifacts/techpulse-ar`، بما فيها prerender والـsitemap والـtypecheck): كلها نجحت محليًا، بما فيها `test:phase7` (10 قوائم، أوصاف فريدة، روابط الأدوات). بناء GitHub Pages (#29) نجح أيضًا بما فيها اختبارات المحتوى وSEO
- [x] الدمج: [PR #29](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/29) (squash إلى `2ef0a84`) في 27 نوفمبر 2026، 22:53 القاهرة. النشر: [workflow 46066625878](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46066625878)
- [x] التحقق الحي: إعادة زحف 672 رابط خريطة + 10 روابط داخلية إضافية = **682/682 HTTP 200، صفر روابط مكسورة**
- [x] عدد روابط `video-sitemap.xml` الحي: **164** (82 فيديو × عربي وإنجليزي)، يطابق المنشور
- [x] رصد Lighthouse بعد النشر (وسيط 3 تشغيلات) — الجدول في القسم 1 أعلاه. لا صفحة تحت خط أساس 2.0
- [x] تحديث README و`CHANGELOG.md` وصناديق هذا القسم

---

<a id="phase-2-1"></a>

## مرحلة مكتملة / Completed phase (27 نوفمبر 2026): أدوات 2.1 وتحسين الموقع

آخر تحديث لهذه المرحلة: 27 نوفمبر 2026 (توقيت القاهرة، UTC+2).  
Started: 27 November 2026 (Africa/Cairo, UTC+2). Checkboxes below should be ticked as each item finishes, so anyone can pick the work up mid-stream.

**قيود سارية / Constraints still in effect**

- المقالات ما زالت موقوفة: لا تُكتب مقالات جديدة في هذه المرحلة. Articles are still paused; do not write any.
- مستودع [netsecatlas-apps](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps) يُترك كما هو، **بدون أرشفة**.
- لا تُخترع أحجام بحث أو أرقام غير مُتحقَّق منها. Justify tool choices qualitatively only.
- البرنامج الحالي: [desktop-v2.0](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.0)، 18 أداة. الهدف: إصدار **desktop-v2.1** ثم تحسين الموقع (بدون مقالات).

---

### 1) أدوات desktop-v2.1 / New tools

إضافة 6–10 أدوات عامة مفيدة للشبكات والأمان وتقنية المعلومات، لا تغطيها الأدوات الثماني عشرة الحالية. عربي/إنجليزي، وتندرج في أقسام الشريط الجانبي الحالية (الأمان اليومي، الشبكات، الإدارة والبريد، أدوات مساعدة).

#### المرشحون والقرار / Candidates and decisions

| مرشح / Candidate | القرار / Decision | السبب / Why |
|---|---|---|
| مساعد سمعة ملف/رابط (روابط VirusTotal العامة فقط، بدون مفتاح API) | **تُضاف** (`reputation`) | تكملة لفاحص البصمة: الحساب محليًا، والفتح في المتصفح فقط، بدون إرسال الملف من البرنامج |
| فك JWT | **تُضاف** (`jwt`) | حاجة يومية لفك الرأس والحمولة ورؤية الانتهاء، بدون تحقق توقيع (لا مفاتيح) |
| فك شهادة / طلب CSR | **تُضاف** (`certdecode`) | فاحص TLS الحالي يتصل بالمضيف؛ هذه الأداة تفسّر شهادة أو CSR ملصقة بدون شبكة |
| بحث WHOIS / RDAP | **تُضاف** (`rdap`) | RDAP عام وبدون مفتاح؛ بديل حديث لـ WHOIS لنطاق أو عنوان |
| عنوان IP العام والموقع التقريبي | **تُضاف** (`publicip`) | سؤال متكرر عند ضبط جدار ناري أو VPN؛ مصادر HTTPS معروفة وبدون مفتاح |
| تتبع المسار (traceroute) مع عرض القفزات | **تُضاف** (`traceroute`) | مشخّص الشبكة فيه تتبع نصي داخل تقرير أطول؛ هنا أداة مخصّصة بجدول قفزات وعرض بصري |
| عارض الاتصالات المفتوحة / المنافذ المستمعة (مثل netstat مع اسم العملية) | **لا** | موجودة أصلًا داخل «المنافذ والخدمات» (استماع + اتصالات قائمة + اسم العملية) |
| عارض برامج بدء التشغيل / الثبات (persistence) | **تُضاف** (`startup`) | فحص الصحة لا يعرض مفاتيح Run ومجلد Startup؛ العرض للقراءة فقط (بدون حذف) |
| ماحية ملفات / حذف آمن (file shredder) | **لا** | مؤجلة عمدًا لخطر الإنذار الكاذب من مضادات الفيروسات، حتى يتم توقيع الشيفرة (انظر أعلاه) |
| مولّد QR لشبكة Wi-Fi | **تُضاف** (`wifiqr`) | عملي لمكتب أو شبكة ضيوف: صيغة `WIFI:T:…` المعيارية |
| مولّد MAC/UUID عشوائي | مؤجّل (أولوية أقل) | مفيد للمختبرات لكن أضعف من التسعة المختارة؛ يمكن إضافته لاحقًا |
| مختبر تعبيرات منتظمة (regex) | **تُضاف** (`regex`) | عمل يومي لمديري الأنظمة عند فحص السجلات والقواعد، ويعمل بدون إنترنت |
| اختبار سرعة (speed test) | **لا** | لا توجد واجهة رسمية مجانية يمكن استخدامها بوضوح دون مخالفة شروط الخدمة |
| فاحص ملف Base64/Hex | **لا** (تغطية جزئية) | «ترميز وفك ترميز» يغطي النص؛ لا داعي لأداة منفصلة في هذا الإصدار |

**التسعة المختارة (18 → 27 أداة)** — مع معرّف مستقر لـ `--tool` والاختبارات ولقطات الشاشة:

| القسم / Category | المعرّف / Id | الأداة / Tool |
|---|---|---|
| Everyday | `reputation` | File / URL reputation (public lookup links only) |
| Everyday | `startup` | Startup & persistence viewer (read-only) |
| Everyday | `wifiqr` | Wi-Fi QR generator |
| Networking | `rdap` | RDAP lookup (domain or IP) |
| Networking | `publicip` | Public IP & geolocation |
| Networking | `traceroute` | Traceroute with visual hops |
| Admin & email | `certdecode` | Certificate / CSR decoder |
| Utilities | `jwt` | JWT decoder |
| Utilities | `regex` | Regex tester |

#### قائمة تنفيذ البرنامج / Desktop implementation

- [x] المنطق في `desktop/src/NetSecAtlas.Core/` مع اختبارات وحدات (قابلة للتشغيل على لينكس حيث لا تحتاج واجهة ويندوز) — 79 اختبارًا نجحت محليًا على لينكس (67 سابقة + 12 جديدة)
- [x] صفحات WPF في `Pages/`، عربي/إنجليزي، وتسجيلها في `Shell/ToolRegistry.cs` مع `OnDemoAsync` لكل أداة
- [x] رفع الإصدار إلى **2.1.0** في `desktop/Directory.Build.props` و`artifacts/techpulse-ar/src/content/desktop-program.json`
- [x] تحديث جدول الأدوات ومعرّفات سطر الأوامر في `desktop/README.md`

#### اختبارات إلزامية قبل الإصدار / Mandatory tests before release

قاعدة المالك: لا إصدار إلا بعد نجاح كل هذا على ويندوز **x64** (`windows-latest`) و**ARM64** (`windows-11-arm`) عبر `.github/workflows/desktop-ci.yml`:

- [x] اختبارات الوحدات (الجديدة + القديمة) ناجحة على المعماريّتين — 79/79 على win-x64 وwin-arm64 (CI run 46039605585 ووسم 46040551674)
- [x] اختبار التشغيل (`smoke.ps1`): النافذة تظهر وتبقى تعمل، ووضع اللقطة يخرج بنجاح بالعربي والإنجليزي — نجح على المعماريّتين
- [x] اختبارات واجهة FlaUI تفتح **كل** أداة (القديمة والجديدة) وتشغّل مثالها وتتحقق من النتيجة — 42/42 على win-x64 وwin-arm64
- [x] لقطات الشاشة تُنزَّل إلى `/workspace/screenshots` (78 صورة لكل معمارية، منها نسخ في `/workspace/screenshots-v21` لأن مجلد screenshots قد يُمسح)
- [x] الإصدار لا يُنشأ إلا إذا نجح كل ما سبق (هذا هو سلوك `desktop-ci.yml` عند الوسم `desktop-v*`) — وظيفة release في وسم `desktop-v2.1` نجحت بعد اخضرار الاختبارات

---

### 2) الإصدار والتحميل / Release and downloads

- [x] بعد اخضرار CI: `git tag desktop-v2.1 && git push origin desktop-v2.1` — الوسم 27 نوفمبر 2026 الساعة 19:16 (توقيت القاهرة، UTC+2) على الدمج `5e74701`
- [x] التحقق أن صفحة الإصدار تحتوي `NetSecAtlasTools.exe` و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt` و`screenshots.zip`: [desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1)
- [x] تحديث صفحة `/tools`: قائمة الأدوات الجديدة، العدد (18 → 27)، و`SoftwareApplication` بالإصدار 2.1.0 — منشور حيًا (JSON-LD `softwareVersion` 2.1.0 على `/ar/tools` و`/en/tools`)
- [x] دمج تغييرات الموقع؛ سير `deploy-pages.yml` ينسخ ملفات آخر إصدار إلى `https://netsecatlas.com/downloads/` — بعد الوسم (run 46041218393)
- [x] التحقق الحي: التحميل مباشر (200 و`application/octet-stream`)، والملفات تطابق `SHA256SUMS.txt` (`959ad379…` للـx64، `82d2e84a…` للـARM64)، وJSON-LD يظهر 2.1.0

---

### 3) تحسين الموقع (بدون مقالات) / Site polish (no articles)

تمريرة Lighthouse (أداء، وصول، SEO) على القوالب الأساسية بالعربي والإنجليزي: الرئيسية، مقال، فيديو، `/tools`، `/alternatives`. تُعالَج المشاكل الحقيقية فقط:

- [x] رصد نتائج **قبل** التعديل (موبايل، 27 نوفمبر 2026، توقيت القاهرة): الصفحة الرئيسية 68/73 (ع/إن) أداء، 92 وصول، 79 أفضل ممارسات، 100/92 SEO؛ المقال 65/53، 94، 79، 100؛ الفيديو 79/69، 94، 79، 100؛ `/tools` 77/77، 89، 79، 100؛ البدائل 90/93، 93، 79، 100
- [x] أحجام الصور والتحميل الكسول (lazy loading): مصغرات Unsplash تطلب حجمًا مناسبًا، وsrcset للصور الكبيرة، وأبعاد width/height على البطاقات
- [x] CLS (انزياح التخطيط): الخط حسب `html[lang]` من أول رسم، إسقاط Tajawal، وتقليل الأوزان. بعد النشر ما زال CLS يظهر في معظم القوالب (تبادل الخطوط واستبدال HTML الجاهز عند تحميل React)؛ لم يُحل بالكامل
- [x] طول العناوين وأوصاف الميتا أو تكرارها: أوصاف `/tools` حُدّثت (27 أداة). روابط «اقرأ المزيد» على الرئيسية صارت «المزيد من المقالات/المقارنات/الفيديوهات» (كانت تخفّض SEO الإنجليزية). لا تكرار جديد في العناوين ظهر في الرصد
- [x] نصوص بديلة (alt) الناقصة: رصد Lighthouse نجح على القوالب الخمسة؛ لا صور بدون alt
- [x] اتساق canonical وhreflang: رصد Lighthouse نجح على القوالب الخمسة (AR/EN)
- [x] صلاحية البيانات المنظمة (JSON-LD): رصد Lighthouse لم يسجّل خطأ؛ SoftwareApplication محدّث إلى 2.1.0 في الشيفرة
- [x] رصد نتائج **بعد** التعديل (موبايل، 27 نوفمبر 2026 بعد النشر): الوصول 100 على القوالب العشرة (كان 89–94)، SEO 100 بما فيها الرئيسية الإنجليزية (كانت 92 بسبب «Read More»). أفضل الممارسات بقيت 79 بسبب كوكيز AdSense. الأداء متذبذب (انظر CHANGELOG للمقارنة كاملة)

---

### 4) أعمال ختامية / Housekeeping

- [x] خريطة الموقع تتحدث تلقائيًا مع كل نشر؛ `/ar/tools` و`/en/tools` في الخريطة الحيّة بـ`<lastmod>2026-11-27</lastmod>` (622 رابطًا)
- [x] إعادة زحف بعد النشر: 622 رابطًا في الخريطة + 10 روابط داخلية إضافية = 632، كلها 200، صفر 404
- [x] تحديث سجل README و`CHANGELOG.md` وصناديق هذا القسم
- [x] الدمج بعد نجاح الاختبارات ([PR #26](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/26))، ثم التحقق الحي للإصدار والتحميل وJSON-LD والخريطة والزحف

**ما يحتاج المالك:** توقيع الشيفرة / SmartScreen، وحساب Microsoft Store إن رغب (لم يتغير). Search Console ما زال اختياريًا كما في القسم 4.

---

## 1) برامج ويندوز / Windows programs

### الحالة (22 نوفمبر 2026): برنامج واحد

**NetSec Atlas Tools 2.0** في `desktop/` (WPF، .NET 10 LTS). دُمج فيه تطبيق WinForms (v1.3، عشر أدوات) وبرامج WPF الأحد عشر من `netsecatlas-apps`. بعد حذف المكرر: **18 أداة** في 4 أقسام (الأمان اليومي، الشبكات، الإدارة والبريد، أدوات مساعدة)، عربي/إنجليزي مع RTL. التفاصيل في [desktop/README.md](../desktop/README.md).

- **الإصدار:** [desktop-v2.0](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.0): `NetSecAtlasTools.exe` (x64) و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt` و`screenshots.zip`. نفس اسم الملف ونفس أسلوب الوسوم القديم، فرابط `releases/latest/download/NetSecAtlasTools.exe` ما زال يعمل.
- **التحميل من الموقع:** مباشر من نفس النطاق: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe`. سير النشر ينسخ ملفات آخر إصدار إلى `/downloads/` ويعيد النشر تلقائيًا بعد أي إصدار `desktop-v*` ناجح.
- **الاختبارات قبل كل إصدار** (`.github/workflows/desktop-ci.yml`، على `windows-latest` و`windows-11-arm`): 67 اختبار وحدات، اختبار تشغيل (النافذة تظهر وتبقى تعمل، ووضع اللقطة يخرج بنجاح)، و32 اختبار واجهة FlaUI تفتح كل أداة وتشغّل مثالها وتتحقق من النتيجة، مع لقطات شاشة عربي وإنجليزي. الإصدار لا يُنشأ إلا إذا نجح كل ذلك.
- **مستودع netsecatlas-apps:** مذكور فيه أنه مستبدل، ومحفوظ للتاريخ. بطلب المالك في 23 نوفمبر: يُترك كما هو، **لا يُؤرشف**.
- **صفحات `/programs` غير المكتملة:** لم تُستكمل؛ صفحة `/tools` صارت صفحة البرنامج، و`/programs` و`/downloads` يحوّلان إليها. العمل غير المكتمل ما زال محفوظًا في `git stash` محليًا فقط.

### الخطوات التالية للبرامج

1. **مقال مرافق** (عربي + إنجليزي) يشرح البرنامج وأهم 5 أدوات، وروابط من المقالات القديمة ذات الصلة (البصمة، كلمات المرور، DNS، المنافذ، قفل الحسابات). مؤجل حاليًا بطلب المالك (لا مقالات الآن).
2. **إصدار desktop-v2.1 (تم في 27 نوفمبر 2026):** التفاصيل في [المرحلة المكتملة](#phase-2-1). الإصدار: [desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1). التحميل: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe`.
2ب. **أداء الموبايل وتوسيع الفيديو (مكتمل، #29/#30):** [التفاصيل](#phase-perf-videos).
2ج. **رفع LCP إلى 85+ (مكتمل، #32–#35):** [التفاصيل](#phase-lcp-85). الثلاث صفحات المستهدفة بلغت 85+؛ بعض الصفحات الأخرى انخفضت 1–3 نقاط.
2د. **ترطيب شجرة App الحقيقية (مكتملة):** الخطة والنتيجة في [#phase-app-ssr](#phase-app-ssr) (PRs #37 و#39). المقالات ما زالت موقوفة.
2هـ. **الربط الداخلي والصفحات اليتيمة (مكتملة، #41/#42):** [التفاصيل](#phase-internal-links). الخريطة 722 بعد محاور الموضوع. المقالات ما زالت موقوفة.
2و. **صفحات هبوط الأدوات وروابط الأدوات القديمة (مكتملة، #44–#48، ووسم desktop-v2.2):** [التفاصيل](#phase-tool-pages). الخريطة 780. البرنامج 2.2.0 / 29 أداة.
2ز. **تجميد NetSec Atlas Tools عند 2.2.0 / 29 أداة (قرار 30 نوفمبر 2026):** لا تُضاف أدوات شبكات أو أمان إلى البرنامج المجمّع، ولا يُقطع وسم desktop جديد. الأدوات العادية تُكمَّل كبرامج ويندوز منفصلة. المرحلة الجارية: [#phase-separate-programs](#phase-separate-programs).

3. **النشر على Microsoft Store** يحتاج حساب المالك (التسجيل للأفراد مجاني عبر [storedeveloper.microsoft.com](https://storedeveloper.microsoft.com)). التغليف المقترح: MSIX، والمتجر يعيد التوقيع فيزيل تحذير SmartScreen لمستخدمي المتجر.
4. **توقيع الشيفرة للتحميل المباشر:** غير متوفر حاليًا. Azure Artifact Signing للأفراد في الولايات المتحدة وكندا فقط، فالأنسب للمالك في مصر شهادة OV (~150–300 دولار/سنة). شهادات EV منذ 2024 لم تعد تتخطى SmartScreen فورًا. SignPath Foundation قد ترفض أدوات «المسح» مثل فاحص المنافذ. السمعة تُبنى مع الوقت حتى بعد التوقيع.
5. أدوات أُجِّلت عمدًا لارتفاع خطر الإنذار الكاذب: ضبط الخصوصية، المشفّر/الماحي، ماسح الشبكة المحلية، فاحص التصلب، فرز السجلات. تُعاد بعد التوقيع.

### ما يحتاج المالك فعله بنفسه

- فتح حساب Microsoft Store إن أراد النشر هناك.
- شراء شهادة توقيع OV (أو قبول SmartScreen مؤقتًا مع عرض SHA-256 بوضوح، كما هو الآن).
- تقرير الإنذارات الكاذبة إلى Microsoft Defender عند ظهورها.
- (أُلغي) أرشفة مستودع `netsecatlas-apps`: المالك طلب تركه كما هو.

---

## 2) المحتوى / Content calendar

### بقي من الخطة بعد الدفعة 10 (لم يُكتب بعد)

المواضيع التالية اقترحت كدفعة 11، بعربية + إنجليزية مستقلة، بنفس أسلوب الدفعة 10 (FAQ، مراجع رسمية، حد الكلمات، فرع → دمج → تحقق حي):

- تشخيص نفق VPN/IPsec عندما يسقط
- أخطاء Kerberos الشائعة
- مشاكل تجوال Wi-Fi (roaming)
- استرداد مفتاح BitLocker
- استثناءات Microsoft Defender بشكل آمن

وكذلك، عند مناسبة كل مقال قديم: إضافة روابط داخلية إلى مقالات الدفعة 10 (مثل دليل VLAN → ورقة CIDR، أحداث ويندوز → قفل الحساب 4740، دليل PowerShell → أوامر الشبكة). **هذا بند الربط نُقل إلى المرحلة الحالية** ([#phase-internal-links](#phase-internal-links))؛ لا يُكتب محتوى جديد من أجله.

صفحات البدائل: حاليا صفحتان فقط (FortiGate وPalo Alto). يمكن توسيعها لاحقًا (Cisco، Check Point، Splunk، إلخ) بعد مراجعة بشرية للمحتوى الحالي.

### مراجعة تقنية وبشرية (أولوية)

كل المحتوى المكتوب بمساعدة الذكاء الاصطناعي معلّم أنه يحتاج مراجعة. لا تُضبَط `translationStatus: reviewed` ولا `humanReviewedBy` إلا بعد أن يراجع شخص مُسمّى النصين. ابدأ بالدفعة 10 والأدلة الأساسية والمقارنات الأكثر زيارة.

### أفكار محتوى لاحقة

مراقبة الشهادات في المؤسسة، أخطاء Kerberos التفصيلية إن لم تُغطَّ بالكامل، سياسات USB، عزل شبكة الضيوف بعمق، تمارين طاولة للاستجابة للحوادث، وموضوعات عليها طلب بحث بعد النظر في Search Console (عندما تُربَط).

---

## 3) الموقع التقني / Site follow-ups

- **قاعدة: كل نشر يحدّث خريطة الموقع تلقائيًا.** `sitemap.xml` و`video-sitemap.xml` وRSS تُولَّد في `pnpm run build` من المقالات والمقارنات والفيديو والبدائل و`/tools` ومسارات التطبيق الجديدة. `<lastmod>` من تاريخ تحديث العنصر أو آخر commit في git (سير النشر يستخدم `fetch-depth: 0` لهذا). صفحات noindex مثل `/search` والتحويلات فقط تُستبعد. اختبار `test:build-output` يفشل إذا نقصت صفحة قابلة للفهرسة من الخريطة أو إذا ذكرت الخريطة رابط تحويل أو noindex (ما لن يكون 200 مفهرسًا). لا تُحرَّر الخريطة يدويًا.
- التحقق بعد كل نشر أن `/ar/alternatives` و`/en/alternatives` و`/tools` تعمل (أُصلح كسر البناء في 22 نوفمبر لهذا السبب)، وأن الخريطة الحيّة تضمّها ولا تضم `/search`.
- إعادة صياغة روابط المقالات التي ما زالت تشير إلى `/tools/spf-record-analyzer` ونظائرها، لتشير إلى أداة حقيقية على أداتي متى وُجدت، أو إلى تطبيق سطح المكتب للحسابات الشبكية. حاليًا هذه الروابط تُحوَّل إلى `/tools` حتى لا تُكسر.
- صفحة `/tools`: تم توحيدها في 22 نوفمبر (البرنامج الموحّد أولًا، ثم تطبيقات Atlas، ثم أداتي).
- فحص الروابط (404) تم في 22 نوفمبر على كل روابط خريطة الموقع وكل الروابط الداخلية عربي وإنجليزي. يُعاد بعد كل دفعة محتوى كبيرة.
- عدم إعادة بناء أدوات ويب داخل هذا الموقع ما دام المالك يعتمد أداتي لذلك.

---

## 4) البحث والتحليلات / Search Console and analytics

جاهز تقنيًا وغير مفعّل حتى يطلب المالك ذلك:

- متغيرات GitHub: `GA_MEASUREMENT_ID`، `GOOGLE_SITE_VERIFICATION`، `BING_SITE_VERIFICATION`.
- ملف تحقق Search Console موجود في `public/googlec09262aa424a656e.html`.

بعد كل نشر ناجح يُرسل IndexNow (Bing والشركاء) تلقائيًا بقائمة روابط الخريطة. الملف `https://netsecatlas.com/13a10f8dd925f0cae8bb47017b2b8ba2.txt` هو مفتاح IndexNow (عام عمدًا).

عندما يريد المالك: إضافة الموقع في Search Console، تأكيد التحقق، إرسال `https://netsecatlas.com/sitemap.xml` (مرة، ثم Google يزورها بعد التحديثات)، وربط GA4 إن رغب. لا تُخترع أحجام بحث.

---

## 5) أفكار أبعد / Later ideas

- حساب Microsoft Store لبرامج Atlas وNetSec Atlas Tools.
- قائمة winget بعد استقرار الاسم والناشر.
- توسيع البدائل ومحتوى المقارنة بحذر مع الحفاظ على دقة المواصفات.
- قائمة winget لـ NetSec Atlas Tools بعد التوقيع.
