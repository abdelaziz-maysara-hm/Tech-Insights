# NetSec Atlas

الموقع الحي: [https://netsecatlas.com](https://netsecatlas.com) — معرفة عملية بالعربية والإنجليزية في الشبكات وأمن المعلومات وأنظمة ويندوز.

Live site: [https://netsecatlas.com](https://netsecatlas.com) — practical Arabic and English guides on networking, information security and Windows administration.

المستودع: [abdelaziz-maysara-hm/Tech-Insights](https://github.com/abdelaziz-maysara-hm/Tech-Insights)  
التطبيق: `artifacts/techpulse-ar` (React, Vite, TypeScript, pnpm). النشر التلقائي إلى GitHub Pages عبر `.github/workflows/deploy-pages.yml` مع كل دفع إلى `main`.

---

## الحالة الآن / Where things stand

**آخر تحديث للموقع (10 ديسمبر 2026):** راجع [تسليم صيانة الموقع والفهرسة](docs/WEBSITE-MAINTENANCE-2026-12-10.md) للحالة الحالية والخطوة التالية. الأرقام والقرارات أدناه سجلٌّ تاريخي وليست حالة اليوم.

- **المحتوى المنشور:** 138 مقالًا و70 مقارنة، لكل منها نسخة عربية ونسخة إنجليزية مكتوبة بشكل مستقل (ليست ترجمة حرفية). لم يراجع أي نص بشريًا بعد (`humanReviewed=0`، و`translationStatus` ليس `reviewed`).
- **الموقع الحي قبل إصلاح 22 نوفمبر:** المقالات والمقارنات والفيديوهات وصفحة التطبيقات `/tools` تعمل. صفحات **البدائل** `/alternatives` كانت موجودة في `main` منذ 21 نوفمبر لكن **لم تُنشر** لأن عملية البناء فشلت بعد حذف أدوات الويب (تفاصيل الإصلاح أدناه).
- **أدوات المتصفح داخل هذا الموقع أُزيلت** في 21 نوفمبر (المالك لديه موقع أدوات منفصل: [adawaty.tools](https://adawaty.tools)). الروابط الأربعة القديمة لم تعد تذهب إلى محور `/tools`: `/tools/vlsm-subnet-calculator` و`/tools/ip-range-to-cidr-wildcard` يحوّلان إلى صفحتي `/tools/vlsm` و`/tools/range`، و`/tools/spf-record-analyzer` و`/tools/dmarc-record-analyzer` هما صفحتا الأداتين (مع الإبقاء على الslug). GitHub Pages لا يُصدر HTTP 301؛ التحويل صفحة 200 مسبقة الرسم مع canonical وتحديث فوري.
- **برنامج ويندوز واحد: NetSec Atlas Tools 2.0** (22 نوفمبر). دُمج تطبيق WinForms (v1.3، عشر أدوات) مع برامج WPF الأحد عشر في برنامج واحد فيه **18 أداة** بالعربي والإنجليزي، تحت `desktop/`. كل إصدار يمر باختبارات وحدات واختبار تشغيل واختبار واجهة آلي لكل أداة على ويندوز x64 وARM64 قبل النشر. الإصدار: [desktop-v2.0](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.0). التحميل المباشر من الموقع: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` (و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt`).
- **برنامج ويندوز: NetSec Atlas Tools 2.1** (27 نوفمبر). تسع أدوات جديدة (المجموع **27**). الإصدار: [desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1). التحميل المباشر: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` (و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt`). الاختبارات قبل النشر: 79 وحدات و42 واجهة وتشغيل، على x64 وARM64. الخطة المكتملة: [docs/ROADMAP.md#phase-2-1](docs/ROADMAP.md#phase-2-1).
- **برنامج ويندوز: NetSec Atlas Tools 2.2** (29 نوفمبر، 22:47 القاهرة). أداتا محلل SPF ومحلل DMARC (المجموع **29**). الإصدار: [desktop-v2.2](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.2). التحميل المباشر: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` (و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt`؛ الملفات تطابق الهاشات المنشورة). الاختبارات قبل النشر: 89 وحدات و45 واجهة وتشغيل، على x64 وARM64. لكل أداة صفحة `/ar/tools/<id>` و`/en/tools/<id>`. الخطة المكتملة: [docs/ROADMAP.md#phase-tool-pages](docs/ROADMAP.md#phase-tool-pages).
- **برنامج ويندوز: NetSec Atlas Tools 2.3 و2.4** (2 و4 ديسمبر). رُفع التجميد لهذا النطاق بقرار المالك. 2.3 ([PR #69](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/69)): DNS Lookup وIP Conflict Checker وDKIM Record Checker. 2.4 ([PR #72](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/72)، الوسم [desktop-v2.4](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.4)): الضغط على أي أداة لا يحرّك القائمة الجانبية إطلاقًا، و3 أدوات اختيرت من استعلامات Search Console: فاحص TLS وخادم Syslog ودليل أرقام أحداث ويندوز، ومرجع المنافذ صار 65 منفذًا (المجموع **35**). الاختبارات قبل النشر على x64 وARM64: 118 وحدات و54 واجهة. التحميل: `https://netsecatlas.com/downloads/NetSecAtlasTools.exe` و`NetSecAtlasTools-arm64.exe` و`SHA256SUMS.txt`.
- **الفهرسة (6 ديسمبر):** الفهرسة سليمة (29 من 34 رابطًا مفحوصًا مفهرسة، والباقي زحف قديم أو صفحات لم تُزحف بعد). [PR #75](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/75) أصلح صفحات المواضيع الخمسين التي كانت تحمل عنوان ووصف الرئيسية، وأعطى كل موضوع ومورد عنوانًا ووصفًا خاصًا (`artifacts/techpulse-ar/src/content/taxonomy-seo.json`). معظم الاستعلامات في المراتب 50-90، فزيادة الزيارات تحتاج صفحات أفضل لهذه الاستعلامات (بموافقة المالك). التفاصيل في [CHANGELOG.md](CHANGELOG.md) و[docs/ROADMAP.md](docs/ROADMAP.md#phase-indexing-dec6).
- **مقترحات مقالات (6 ديسمبر):** قائمة فقط، بلا كتابة أو نشر. [docs/ARTICLE-PROPOSALS-2026-12.md](docs/ARTICLE-PROPOSALS-2026-12.md) فيها 15 موضوعًا من Search Console (`sc-domain:netsecatlas.com`، كامل التاريخ وآخر 3 أشهر) و5 من الطلب العام (إكمال جوجل، بلا بيانات Search Console). العناوين عربي/إنجليزي مستقلة. لا يُكتب مقال إلا بعد موافقة المالك على الموضوع. الخطة: [docs/ROADMAP.md#phase-indexing-dec6](docs/ROADMAP.md#phase-indexing-dec6).
- **مقالات ديسمبر 2026 (phase10):** بعد موافقة المالك في 6 ديسمبر. كل مقال في `artifacts/techpulse-ar/scripts/phase10/` (`md/<slug>.ar.md` و`.en.md` مكتوبان باستقلال، و`content/<slug>.mjs` بمعرّف `art-p10-NNN` وتاريخ يوم الإضافة). التطبيق: `node scripts/phase10/apply-content.mjs` وحده (لا تُعِد تشغيل phase7/phase8). الاختبار: `pnpm run test:phase10` (أسئلة شائعة ≥3 تُنتج FAQPage، مراجع أولية ≥3، روابط داخلية صحيحة، عناوين وأوصاف فريدة). منشورات LinkedIn الجاهزة: [docs/LINKEDIN-POSTS-2026-12.md](docs/LINKEDIN-POSTS-2026-12.md).
- **صفحة** `/tools` تبدأ بالبرنامج المجمّع (قائمة الأدوات وأزرار تحميل مباشر من `/downloads/`)، ثم تطبيقات Atlas المسجّلة (لقطة، حافظة، PDF، تسجيل الشاشة، تسجيل الصوت) بتحميل مباشر من `https://netsecatlas.com/downloads/` (زيبات v2.3، [PR #51](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/51))، ثم قسم **برامج ويندوز أخرى** لبرامج منفصلة خارج NetSec Atlas Tools. منذ 4 ديسمبر: لقطة حقيقية، أزرار تحميل بالإصدار وحجم الملف، المتطلبات، بحث في الأدوات، سجل التغييرات، أسئلة شائعة، وعنوان ووصف SEO منفصلان بالعربي والإنجليزي لكل أداة. البيانات في `src/content/desktop-program.json` و`desktop-tool-pages.json`؛ `releaseTag` يحدد إصدار GitHub الذي تُنسخ ملفاته إلى `/downloads/` عند النشر.
- **Waraq PDF 0.7.1 (6 ديسمبر 2026، [PR](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/8)):** تحويل PDF إلى Word صار يحافظ على شكل الصفحة (جداول Word حقيقية، وصور في أماكنها، وأعمدة، وخطوط) مع فقرات عربية من اليمين لليسار؛ ومربع تعديل النص يفتح بحجم يعرض النص كله مع زرّي «موافق» و«إلغاء» ظاهرين دائمًا. التحميل: `https://netsecatlas.com/downloads/WaraqPDF.exe` (SHA-256 `a7acb45e65b4ecbfd323aebe57050920584c4a08384bbd69135a27ada24ff7b5`، 190,831,395 بايت). اختبارات ويندوز على الملف المجمّد في وسم [v0.7.1](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.7.1) (تشغيل [47648069422](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/47648069422): pytest 124 ناجحة و6 متخطاة، CLI 19/19، المحرر على الملف المجمّد 101/101، العارض 40/40، صندوق الأدوات 37/37). تفاصيل التحويل وحدوده في `docs/conversion.md` داخل مستودع ورق. غير موقّع. الفقرة التالية تصف 0.6.0 وما قبله.
- **Waraq PDF 0.6.0** (30 نوفمبر، نُشر حيًا بعد نشر Pages [46468952009](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46468952009)، آخر تعديل Mon, 30 Nov 2026 17:06:28 GMT = 7:06 مساءً القاهرة): برنامج ويندوز منفصل لملفات PDF، فيه عارض ومحرر وصندوق أدوات. يضيف 0.6.0 إعادة لفّ الفقرة: تعديل النص يفتح الفقرة كلها في صندوق واحد، وعند الحفظ تُحذف الحروف الأصلية (إخفاء نصّي فقط) ويُعاد لفّ النص الجديد داخل المستطيل الأصلي مع المحاذاة — بما فيها المحاذاة المبررة عند اتضاحها — والتباعد وحجم الخط ولونه؛ العربية من اليمين لليسار مع تشكيل الحروف واتجاه النص، والنصوص المختلطة عربية/إنجليزية. إن طال النص يُصغَّر الخط أو يُوسَّع المستطيل إلى أسفل، مع تنبيه إن كان التوسيع سيغطي محتوى تحته؛ لا تُحذف الكلمات الزائدة في صمت. قدرات 0.5.0 باقية: علامة مائية، وترويسة وتذييل وترقيم Bates، وروابط، وحقول نماذج، وتحرير الفهرس بما فيه العناوين العربية، وتعديل النص في موضعه، وتحرير صور الصفحة، ولوحة الترتيب، والبحث مع الاستبدال. «حفظ» لا يستبدل الملف الأصلي بهدوء. لا يضع توقيعًا رقميًا تشفيريًا (ختم الصورة وحقل التوقيع الفارغ موضعان فقط). إعادة اللفّ تبقى داخل مستطيل الفقرة الأصلي ولا تنتقل إلى الصفحة التالية ولا تدور حول صورة في وسط الفقرة؛ الجداول والأعمدة غير المنتظمة والنص على مسار والأسطر المتباعدة جدًا قد تُعدَّل سطرًا سطرًا. القص CropBox فقط؛ الخط الأصلي قد لا يُعاد استخدامه إن كان مجزّأً (أميري أو نوتو المدمجان، والواجهة تخبرك). النسخة الرسمية تضمّن PyMuPDF (AGPL-3.0)، وشيفرة ورق نفسها تبقى MIT. الصفحات تعرضه كبرنامج ويندوز مجاني يغطي مهامًا يومية يلجأ الناس من أجلها إلى محررات مدفوعة مثل Adobe Acrobat وFoxit PDF Editor، دون ادّعاء انتماء أو تطابق كامل. التحميل: `https://netsecatlas.com/downloads/WaraqPDF.exe` (SHA-256 `2ec390a87fc94c91a420fb8ef7a60385c6237cfe8754c67c7556c82a46248672`، 141,344,527 بايت؛ ملف PE32+ x86-64 حقيقي، `application/octet-stream`، ليس HTML ولا تحويلًا إلى GitHub). المبالغ: `WARAQ_SHA256SUMS.txt`. الصفحات: `/ar/tools/waraq-pdf` و`/en/tools/waraq-pdf`. اختبارات ويندوز على الملف المجمّد في وسم [v0.6.0](https://github.com/abdelaziz-maysara-hm/waraq-pdf/releases/tag/v0.6.0) (تشغيل الوسم [46464359205](https://github.com/abdelaziz-maysara-hm/waraq-pdf/actions/runs/46464359205): pytest 110 ناجحة و5 متخطاة، CLI 16/16، محرك المحرر على الملف المجمّد 90/90، تحقق PyMuPDF، العارض 40/40، صندوق الأدوات 31/31؛ وتعرّف ويندوز العربي المعلوماتي نجح). المستودع: [PR #6](https://github.com/abdelaziz-maysara-hm/waraq-pdf/pull/6) على `d9a4194`. الموقع: [PR #64](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/64).
- **أطلس إزالة الخلفية / Atlas BG Remover 0.1.1** (30 نوفمبر، نُشر حيًا بعد نشر Pages [46351324985](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46351324985)، آخر تعديل Mon, 30 Nov 2026 04:11:14 GMT = 06:11 صباحًا القاهرة): برنامج ويندوز منفصل لإزالة خلفية الصور، دون رفع أو علامة مائية. التحميل: `https://netsecatlas.com/downloads/Atlas_BG_Remover_Win.zip` (SHA-256 `9431d8bbe7cef922c1515cc43ac0933d2074f63d2383a1cf677fae0fd2b63837`، 53,334,581 بايت؛ أرشيف zip حقيقي، ليس HTML ولا تحويلًا إلى GitHub). المبالغ: `ATLAS_BG_SHA256SUMS.txt` (منفصل عن `ATLAS_SHA256SUMS.txt` لزيبات المسجّل). الصفحات: `/ar/tools/atlas-bg-remover` و`/en/tools/atlas-bg-remover`. اختبارات ويندوز على الملف المجمّد في وسم [v0.1.1](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover/releases/tag/v0.1.1) (pytest 43/1 skipped، `--selftest`، تشغيل الواجهة، و`--gui-drive` 42/42). الموقع: [PR #53](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/53).
- **تحسين مقالات محركات البحث (30 نوفمبر، بعد نشر Pages [46416674534](https://github.com/abdelaziz-maysara-hm/Tech-Insights/actions/runs/46416674534)، آخر تعديل Mon, 30 Nov 2026 12:17:23 GMT = 2:17 مساءً القاهرة):** المالك راجع Search Console ولاحظ ظهورًا عاليًا على المقالات؛ أُلغي إيقاف عمل المقالات لتحسين الموجود لا لكتابة مقالات جديدة من غير طلب. [PR #57](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/57) قصّر 43 عنوانًا إنجليزيًا و13 عربيًا كانت ≥70 حرفًا، وضبط 95 وصفًا إنجليزيًا إلى 110–160 حرفًا و7 أوصاف عربية، بلا عناوين ترهيب أو أرقام مختلقة. أُضيفت أقسام أسئلة شائعة عربية مستقلة لـ93 مقالًا كانت بلاها، وSchema من نوع FAQPage حيث يوجد سؤال وجواب حقيقيان، و`dateModified` / `article:modified_time` من تاريخ git لكل slug لا من ساعة البناء، و21 مقالًا رُبطت بأدوات ويندوز المناسبة. [PR #58](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/58) يعيد محاولة حذف مجلد Chrome بعد فحص الترطيب حتى لا يفشل النشر بـ`ENOTEMPTY` بعد نجاح 20/20. التحقق الحي: العناوين والوصف وFAQ وBreadcrumb وhreflang و`dateModified` ظاهرة على عيّنات مثل `/en/article/endpoint-vulnerability-management-guide` و`/ar/article/tls-certificate-errors-troubleshooting` و`/en/article/certificate-expiry-monitoring` (مع رابط `/tools/certexpiry`). الخريطة ما زالت **784** (392+392). lastmod **2026-11-30** على 258 عنوان مقال تغيّر (129 مقالًا × لغتين)؛ 6 مقالات لم تُمس بقيت على تاريخها السابق (19 أو 28 أو 29 نوفمبر). زحف 784 رابط خريطة: 782×200 في الجولة الأولى، و503 عابران على `/ar/article/2fa-practical-guide` و`/ar/comparison/qualys-vs-nessus` ثم 200 عند إعادة المحاولة؛ صفر 404. لا توجد لدينا بيانات Search Console بعد؛ تصدير Pages وQueries لآخر 3 أشهر يفيد الدفعة التالية.
- **Search Console مربوط + تحسين المقالات حسب الأرقام (1 ديسمبر 2026):** الخاصية `sc-domain:netsecatlas.com` (صلاحية المالك). آخر 3 أشهر (1 سبتمبر–30 نوفمبر 2026، `dataState=all`): 18 نقرة و3122 ظهورًا، CTR 0.58%، متوسط ترتيب 29.5. آخر 28 يومًا: 5 نقرات و2234 ظهورًا، CTR 0.22%، متوسط ترتيب 37.7. معظم الظهور الجديد بدأ 24 نوفمبر عندما زحف Google صفحات أكثر بترتيب أضعف. العربي يجلب النقرات (16 نقرة من 1154 ظهورًا، CTR 1.39%) بينما الإنجليزي عليه ظهور أكثر ونقرات أقل (2 من 2000، CTR 0.10%). مصر أول دولة من حيث النقرات (3/303). صفحتا `/ar/article/wifi-vs-mobile-data-when-to-use` (124 ظهورًا، نقرتان، ترتيب 6.8) و`/ar/article/wifi-connection-problems-fixes` (58 ظهورًا، ترتيب ≈8) كانتا تحوّلان إلى أهداف لا تجيب على الاستعلام؛ أُعيد نشرهما كمقالين مهنيين مستقلين بالعربي والإنجليزي على نفس الـslug. عُدّلت عناوين ووصف FAQ في مقالات الطابعة والترقيع وقياس الوعي الأمني وCVSS، وفي مقارنتي Postman/Insomnia وAnsible/PowerShell DSC. الخريطة المحلية بعد البناء **788** (394+394). صفحة ورق PDF غير معروفة لمحرك Google بعد (الخريطة قُدّمت آخر مرة 30 أغسطس 2026 وفيها 622 رابطًا حينها). بعد النشر الحي تُعاد تقديم الخريطة.
- **تكرار الشرطة المائلة + مقالتان جديدتان + خريطة الفيديو (1 ديسمبر 2026، مساءً):** الصفحات القانونية بقيت على الشكل بدون شرطة أخيرة (ما عدا `/ar/` و`/en/`). المتغير بشرطة أخيرة `/path/` أصبح صفحة تحويل خفيفة (canonical + noindex + meta refresh) بدل نسخة HTML كاملة، لأن GitHub Pages لا يرسل 301. Breadcrumb JSON-LD يستخدم `item: { "@id", name }` ويتخطى الأسماء الفارغة. نُشر مقال `free-windows-pdf-editor` (دليل محرر PDF مجاني لويندوز، يعرض ورق 0.6.0 بحدوده الحقيقية) ومقارنة `postman-vs-cypress` (عميل واجهات مقابل اختبار متصفح من طرف إلى طرف) مع ربط مقابل `postman-vs-insomnia`. الخريطة المحلية بعد البناء **792** (396+396). قُدّمت `https://netsecatlas.com/video-sitemap.xml` في Search Console في 1 ديسمبر 2026، 8:16 مساءً (توقيت القاهرة): 164 مدخلًا، 0 أخطاء و0 تحذيرات. تُعاد تقديم `sitemap.xml` بعد النشر الحي.
- مستودع [netsecatlas-apps](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps) أصبح **مستبدلًا** (مذكور في ملف README الخاص به) ولم يُحذف. بطلب المالك (23 نوفمبر) يُترك كما هو، **دون أرشفة**.
- **قاعدة SEO:** مع كل نشر يُحدَّث تلقائيًا `sitemap.xml` و`video-sitemap.xml` وRSS من المحتوى والمسارات الفعلية. لا تُحرَّر خريطة الموقع يدويًا. `<lastmod>` يأتي من تاريخ تحديث العنصر أو آخر commit لمسه في git، وليس من وقت البناء. صفحات noindex مثل `/search` وصفحات التحويل فقط لا تُدرج. اختبار البناء يفشل إذا سقطت صفحة قابلة للفهرسة من الخريطة أو إذا ذكرت الخريطة رابطًا غير 200. بعد كل نشر يُرسل IndexNow لمحركات البحث الشريكة.
- مولّد المقالات الآلي (generator) **محذوف**. إضافة المحتوى تتم يدويًا كما هو موضّح أدناه.
- **مكتبة الفيديو (27 نوفمبر مساءً، [PR #29](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/29)):** 82 فيديو في 10 قوائم تشغيل (كانت 60 في 7). أُضيفت قوائم Wi-Fi وTLS/الشهادات وتقسيم الشبكات، مع بحث وتصفية و«شاهد التالي». كل معرّف يوتيوب موثّق عبر oEmbed. الحي: 672 رابطًا في الخريطة، **164** مدخل فيديو، وزحف 682/682 بلا روابط مكسورة. التفاصيل: [docs/ROADMAP.md#phase-perf-videos](docs/ROADMAP.md#phase-perf-videos).

الخطة القادمة كلها في ملف منفصل: **[docs/ROADMAP.md](docs/ROADMAP.md)**. برامج ويندوز العامة المئة (ثماني حزم بدل مئة مستودع، والدفعة 1 هي Atlas Media Studio) موثّقة في **[docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md)**؛ ذلك الملف خطة فقط ولا يغيّر صفحات الموقع. المرحلة السابقة للبرنامج المجمّع: NetSec Atlas Tools 2.4.0 / 35 أداة وتحسين صفحة `/tools` ([docs/ROADMAP.md#phase-nsa-tools-2-4](docs/ROADMAP.md#phase-nsa-tools-2-4)). المرحلة السابقة: برامج ويندوز منفصلة للعادي ([docs/ROADMAP.md#phase-separate-programs](docs/ROADMAP.md#phase-separate-programs))؛ تجميد 2.2.0 فيها رُفع في 2 ديسمبر لنطاق 2.3/2.4 فقط. بنود الاستضافة ونشر Waraq وBG Remover مكتملة بعد التحقق الحي (PRs #51–#53؛ ثم Waraq 0.6.0 في [PR #64](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/64) بعد 0.5.0 في #62 و0.4.0 في #60 و0.3.0 في #55؛ الخريطة **784**، الزحف 871/871). المؤجَّل في نفس المرحلة يبقى مفتوحًا: Atlas Subtitles، وImage Enhancer، وAudio Cleaner، وVoice Typing. قرار 30 نوفمبر (لا أدوات جديدة) رُفع في 2 ديسمبر لنطاق 2.3/2.4؛ البرامج العادية ما زالت منفصلة. المتبقي كذلك: مقال البرنامج المؤجل، رزنامة المحتوى (تحسين المقالات الحالية لم يعد موقوفًا؛ المقالات الجديدة ما زالت تُطلب صراحة)، حساب Microsoft Store وتوقيع الشيفرة، وبيانات Search Console (تصدير Pages/Queries) لتركيز الدفعة التالية. مرحلة صفحات هبوط الأدوات مكتملة ([docs/ROADMAP.md#phase-tool-pages](docs/ROADMAP.md#phase-tool-pages)، PRs #44–#48 ووسم desktop-v2.2): 58 صفحة أداة، البرنامج 2.2.0 / 29 أداة. مرحلة الربط الداخلي والصفحات اليتيمة مكتملة ([docs/ROADMAP.md#phase-internal-links](docs/ROADMAP.md#phase-internal-links)، PRs #41 و#42). مرحلة ترطيب شجرة App الحقيقية مكتملة ([docs/ROADMAP.md#phase-app-ssr](docs/ROADMAP.md#phase-app-ssr)، PRs #37 و#39). مرحلة رفع LCP إلى 85+ السابقة: [docs/ROADMAP.md#phase-lcp-85](docs/ROADMAP.md#phase-lcp-85)، PRs #32–#34. مرحلة أداء الموبايل وتوسيع الفيديو مكتملة ([PR #29](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/29)). مرحلة 2.1 مكتملة: [docs/ROADMAP.md#phase-2-1](docs/ROADMAP.md#phase-2-1).

---

## سجل العمل / Changelog of work so far

التواريخ أدناه بتوقيت القاهرة (UTC+2). روابط الطلبات: [قائمة الـ Pull Requests](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pulls?q=is%3Apr).

Dates below are Africa/Cairo (UTC+2).

### المراحل الأساسية على الموقع (19 نوفمبر 2026)

| PR | ماذا أُنجز |
| --- | --- |
| [#2](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/2) | تحسينات SEO: صفحات ثابتة قابلة للزحف، عناوين إنجليزية، إصلاح RSS، روابط داخلية، صفحتا «حول» و«اتصل بنا» حقيقيتان. |
| [#3](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/3) | المرحلة 7: قوائم تشغيل فيديو حسب الموضوع، دفعة المحتوى الأولى، تحويلات، وتحسينات على الصفحة. |
| [#4](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/4) | المرحلة 8: 13 مقالًا جديدًا، إعادة كتابة إنجليزية مستقلة، **إزالة مولّد المقالات**، وتحسين الأداء. |
| [#5](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/5) | المرحلة 9 دفعة 1: علامة `englishEdition: independent` (بدون ادعاء مراجعة بشرية)، 16 إعادة كتابة إنجليزية، تحويل 3 شروحات استهلاكية، وترقية إجراءات GitHub Pages. |
| [#6](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/6) | إصلاح النشر: تتبع مجلد `comparisons-en`. |
| [#7](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/7) – [#11](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/11) | دفعات الإنجليزية 2–6: عشرات المقالات بنسخة إنجليزية مستقلة (دفعة 5 تشمل OWASP Top 10:2025). |
| [#12](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/12) | دفعة 7: أربع إعادة كتابات إنجليزية + تحديث مقال OWASP العربي إلى 2025. |
| [#13](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/13) | دفعة 8: النسخة الإنجليزية للأدلة الخمسة الأساسية؛ استبدال رابط CISA الميت بمصدر NSA. |
| [#14](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/14) | دفعة 9: إنجليزية مستقلة لكل المقارنات المتبقية (68). |
| [#15](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/15) | إصلاح أربع قيم مواصفات عربية كانت أرقامًا مجردة، مع اختبار يمنع تكرار ذلك. |
| [#16](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/16) | دفعة 10 (19 نوفمبر، 11:59): **12 مقالًا جديدًا** بالعربية والإنجليزية المستقلة: تقسيم الشبكات CIDR، المنافذ الشائعة، مصدر قفل حساب AD (4740)، حماية RDP، تقوية SSH، تحليل رؤوس البريد، أخطاء شهادات TLS، FortiGate debug flow، تشخيص DNS، حلقات STP، تعارض عناوين IP، وأوامر PowerShell للشبكات. المجموع: 135 مقالًا. |

تفاصيل نصية أقدم في [CHANGELOG.md](CHANGELOG.md) و[docs/AGENT_HANDOFF.md](docs/AGENT_HANDOFF.md).

### عمل المالك في 21 نوفمبر 2026 (بعد الدفعة 10)

هذه الالتزامات **ليست من دفعة المقالات السابقة**؛ دفعها المالك (أو جلسة ساعدته) في الغالب مباشرة إلى `main`، مع ثلاثة طلبات دمج في البداية. لم نلغِ أيًا من هذا العمل.

| متى (القاهرة) | ماذا حدث |
| --- | --- |
| 10:03 | [#17](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/17): تطبيق ويندوز C# (.NET 8 WinForms) داخل `desktop/NetSecAtlasTools` — حاسبة شبكة فرعية ومرجع منافذ. |
| 10:03 | [#18](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/18): أداتا ويب (حاسبة الشبكة الفرعية ومرجع المنافذ) داخل الموقع. *أُزيلتا لاحقًا في نفس اليوم.* |
| 10:04 | [#19](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/19): إضافة حاسبة VLSM لتطبيق سطح المكتب. |
| 10:09–10:31 | سير عمل بناء وإصدار ملف EXE، بطاقة تحميل على صفحة الأدوات، ثم إضافة: تحويل النطاق إلى CIDR، البصمة (Hash)، والترميز (Base64/hex). إصدارات [desktop-v1.0](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v1.0) و[v1.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v1.1). |
| 11:05–11:10 | مولّد كلمات مرور وتحويل IP، ثم إصلاح أخطاء تجميع، ثم [desktop-v1.2](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v1.2). |
| 13:50–13:53 | بحث مورّد MAC وتحويل الطوابع الزمنية، إعادة كتابة النافذة لعشر أدوات، ثم [desktop-v1.3](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v1.3) (الملف: `NetSecAtlasTools.exe`). |
| 14:08 | حذف أدوات الويب من الموقع (المسار، القسم، والملفات) لأن الأدوات أصبحت على أداتي / تطبيق سطح المكتب. **آخر نشر ناجح للموقع توقف عند هذه المرحلة تقريبًا.** |
| 14:11–14:12 | إضافة قسم **البدائل**: ملف `alternatives.json` (صفحتان: بدائل FortiGate وبدائل Palo Alto)، صفحات القائمة والتفاصيل، المسارات، رابط في القائمة، وبطاقة في الصفحة الرئيسية. **فشل النشر** لأن `Search.tsx` (واختبارات أخرى) ما زالت تستورد ملفات الأدوات المحذوفة. |

في 22 نوفمبر أُصلح كسر البناء (بدون التراجع عن عمل المالك) حتى يمكن نشر صفحات البدائل، وأُضيف هذا الملف وخارطة الطريق.

### مستودع البرامج WPF / netsecatlas-apps

في 19 نوفمبر 2026 (12:40–12:41 القاهرة) أُنشئ المستودع العام [netsecatlas-apps](https://github.com/abdelaziz-maysara-hm/netsecatlas-apps) (ترخيص MIT، .NET 10 LTS، WPF، واجهة عربي/إنجليزي مع RTL). فيه 11 برنامجًا وطبقة منطق مشتركة واختبارات. سير عمل GitHub Actions نجح في البناء والاختبار ونشر ملفات exe لـ x64 وARM64، لكن **خطوة إنشاء الإصدار تُتخطى ما لم يُدفع وسم `v*`**، لذلك لا توجد ملفات للتحميل من صفحة Releases بعد. صفحة البرامج على الموقع غير مكتملة (انظر الخطة).

هذا المستودع **منفصل** عن تطبيق WinForms ذي العشر أدوات في `desktop/` أعلاه. (في 22 نوفمبر دُمج الاثنان، انظر القسم التالي.)

### 22 نوفمبر 2026: برنامج واحد (NetSec Atlas Tools 2.0) وفحص روابط 404

| PR | ماذا أُنجز |
| --- | --- |
| [#22](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/22) | دمج تطبيق WinForms (v1.3) وبرامج WPF الأحد عشر في برنامج WPF واحد (.NET 10 LTS) تحت `desktop/`: 18 أداة في 4 أقسام، عربي/إنجليزي، ملف واحد x64 وARM64. حُذف المكرر (البصمة، مولّد كلمات المرور، قائمة المنافذ صارت داخل الأدوات الأكبر). أُصلحت أخطاء في حاسبات 1.x (‏`/0`، ومدى ينتهي بـ 255.255.255.255 كان لا ينتهي). اختبارات: 67 اختبار وحدات، اختبار تشغيل، و32 اختبار واجهة (FlaUI) تفتح كل أداة وتشغّلها، على `windows-latest` و`windows-11-arm`. سير العمل الجديد `desktop-ci.yml` لا ينشئ إصدارًا إلا بعد نجاح كل الاختبارات، وحلّ محل `build-desktop.yml`. |
| [#23](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/23) | صفحة `/tools` للبرنامج الموحّد مع تحميل مباشر من نفس النطاق (`/downloads/`)، وSoftwareApplication JSON-LD، ونص ثابت قابل للزحف. سير النشر ينسخ ملفات آخر إصدار إلى `/downloads/` ويعيد النشر بعد كل إصدار `desktop-v*`. إصلاح روابط 404 (التفاصيل في CHANGELOG). |

### 23 نوفمبر 2026: خريطة الموقع تُحدَّث مع كل نشر

| PR | ماذا أُنجز |
| --- | --- |
| [#24](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/24) | `sitemap.xml` و`video-sitemap.xml` وRSS تُولَّد في كل بناء من المحتوى والمسارات الحقيقية (المقالات، الفيديو، البدائل، `/tools`، وأي مسار جديد في التطبيق). `<lastmod>` دقيق لكل عنصر. استبعاد `/search` (كانت العربية مدرجة بالخطأ وكانت الصفحة قابلة للفهرسة). اختبار يغطي كل صفحة prerender قابلة للفهرسة، ورفض روابط التحويل أو غير 200. IndexNow بعد النشر. قاعدة موثّقة: كل نشر يحدّث الخريطة تلقائيًا. مستودع netsecatlas-apps يُترك كما هو (بدون أرشفة). |
| [#25](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/25) | قائمة المرحلة الحالية في `docs/ROADMAP.md#phase-2-1` (أدوات 2.1 المرشحة والمختارة، الاختبارات، الإصدار، تحسين الموقع) مع رابط من README. |

### 27 نوفمبر 2026: أدوات 2.1 وتحسين Lighthouse (لم يُنشر الإصدار بعد)

| PR | ماذا أُنجز |
| --- | --- |
| [#26](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/26) | NetSec Atlas Tools 2.1: تسع أدوات جديدة (سمعة الملفات بروابط عامة فقط، بدء التشغيل، QR للواي فاي، RDAP، IP العام، تتبع المسار، فك الشهادات، فك JWT، مختبر regex). نجاح CI على win-x64 وwin-arm64 (79 اختبار وحدات، 42 واجهة، واختبار تشغيل). الوسم [desktop-v2.1](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.1) والتحميل من `/downloads/` مع تطابق SHA-256. صفحة `/tools` وJSON-LD بالإصدار 2.1.0. تحسينات Lighthouse: الوصول 100 وSEO 100 على القوالب الخمسة بعد النشر. |

### 28 نوفمبر 2026: استعادة LCP الرئيسية بعد الترطيب ([PR #39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39))

| PR | ماذا أُنجز |
| --- | --- |
| [#39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39) | إيقاف التحميل المسبق لجزيرة المقارنات في الرئيسية (بدلاً من كتالوج 214 كيلو)، وثلاثة بطاقات فقط في `home-comparisons.json`، وتأجيل AdSense لأول تفاعل أو 30 ث. |

رصد Lighthouse موبايل (وسيط 3) بعد #39، 28 نوفمبر ≈ 03:20 القاهرة، مقابل بعد #37 (≈ 03:00) وبعد #34 (≈ 02:06):

| الصفحة | بعد #34 (التشغيلات) | بعد #37 (التشغيلات) | بعد #39 (التشغيلات) | LCP #37 → #39 |
|---|---|---|---|---|
| الرئيسية ع | **93** (92 / 93 / 94) | **84** (84 / 89 / 82) | **91** (92 / 90 / 91) | 3.5 ث → 3.1 ث |
| الرئيسية إن | 94 (81 / 96 / 94) | **86** (86 / 87 / 85) | **92** (91 / 92 / 94) | 3.7 ث → 2.9 ث |
| المقال ع | **92** (92 / 92 / 94) | **93** (93 / 89 / 93) | **93** (93 / 93 / 92) | 3.0 ث → 3.1 ث |
| المقال إن | **96** (96 / 95 / 96) | **95** (96 / 95 / 92) | **92** (92 / 92 / 95) | 2.7 ث → 3.0 ث |
| الفيديو ع | 94 (94 / 97 / 94) | 94 (97 / 90 / 94) | 92 (89 / 92 / 94) | 2.9 ث → 3.0 ث |
| الفيديو إن | 94 (93 / 96 / 94) | 92 (91 / 94 / 92) | 94 (94 / 94 / 93) | 2.7 ث → 2.9 ث |
| `/tools` ع | 95 (95 / 95 / 98) | 94 (94 / 97 / 94) | 97 (97 / 97 / 98) | 2.2 ث → 2.0 ث |
| `/tools` إن | 98 (99 / 96 / 98) | 96 (98 / 96 / 94) | 98 (98 / 99 / 98) | 2.1 ث → 2.0 ث |
| البدائل ع | 98 (98 / 93 / 98) | 98 (98 / 98 / 98) | 98 (98 / 98 / 98) | 2.0 ث → 2.0 ث |
| البدائل إن | 97 (98 / 96 / 97) | 97 (97 / 98 / 95) | 97 (97 / 97 / 98) | 2.2 ث → 2.1 ث |

الوصول 100 وSEO 100 على كل الصفحات. أفضل ممارسات **100** في هذا الرصد لأن AdSense لا يُحمَّل أثناء اختبار المختبر (ينتظر تفاعلاً أو 30 ث)؛ الزائر الحقيقي الذي يتفاعل ما زال يرى الإعلانات. الخريطة ما زالت 672 رابطاً و164 مدخل فيديو. زحف حي: **690/690 HTTP 200**، صفر روابط مكسورة. اختبار الترطيب 18/18. **كل الصفحات العشر 85+.** الرئيسية ع عادت إلى 91 (كانت 84)، والرئيسية إن إلى 92 (كانت 86). المقال إن والفيديو ع انخفضا نقطتين أو ثلاثاً عن #37 وما زالا فوق 85.


### 29 نوفمبر 2026: صفحات هبوط الأدوات وNetSec Atlas Tools 2.2 ([PRs #44](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/44)–[#48](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/48))

| PR | ماذا أُنجز |
| --- | --- |
| [#44](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/44) | قائمة المرحلة الحالية في `docs/ROADMAP.md#phase-tool-pages`. |
| [#45](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/45) | صفحات هبوط قابلة للفهرسة للـ27 أداة، مع لقطات FlaUI وتحميل مباشر وSHA-256 وJSON-LD، وإصلاح تحويلات VLSM/المدى. |
| [#47](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/47) | حل المراسي التاريخية (`/tools#ad-lockout-tracer` وأمثالها) إلى `/tools/<id>` بعد 24 رابط 404 في الزحف الأول. |
| [#46](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/46) | أداتا محلل SPF وDMARC في البرنامج، واختبارات وحدات وFlaUI، والوسم [desktop-v2.2](https://github.com/abdelaziz-maysara-hm/Tech-Insights/releases/tag/desktop-v2.2) بعد اخضرار CI على x64 وARM64 (89 وحدات، 45 واجهة، وتشغيل). |
| [#48](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/48) | صفحات 2.2.0 / 29 أداة، الهاشات واللقطات الجديدة، إزالة تحويلات SPF/DMARC، وتسطير رابط اسم البرنامج لإصلاح وصول صفحات الأدوات. |
| [#49](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/49) | توثيق النتائج في ROADMAP وREADME وCHANGELOG (أرقام حية، Lighthouse، وسلوك الروابط الأربعة). |

رصد Lighthouse موبايل (وسيط 3) بعد #48، 29 نوفمبر ≈ 11:10 القاهرة، مقابل بعد #42 (28 نوفمبر ≈ 04:15):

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
| `/tools/subnet` ع | — | **100** (98 / 100 / 100)، وصول 100 | LCP 1.1 ث |
| `/tools/subnet` إن | — | **97** (96 / 100 / 97)، وصول 100 | LCP 0.9 ث |

الوصول 100 وSEO 100 وأفضل ممارسات 100 على الصفحات العشر وصفحتي العيّنة. أفضل ممارسات المختبر 100 لأن AdSense ينتظر تفاعلاً أو 30 ث. **كل الصفحات العشر 85+.** تراجع صادق: المقال إن 95→90 و`/tools` إن 97→92، وكلاهما فوق 85. وصول صفحات الأدوات كان 96 قبل #48 وصار 100 بعد تسطير الرابط. الخريطة **780** رابطاً و`video-sitemap` 164. زحف حي: **846/846 HTTP 200**، صفر روابط مكسورة. رسم الروابط: 390 صفحة لكل لغة، صفر يتيم، عمق نقر أقصى 3. اختبار الترطيب **20/20**.

### 28 نوفمبر 2026: الربط الداخلي والصفحات اليتيمة ([PR #42](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/42))

| PR | ماذا أُنجز |
| --- | --- |
| [#41](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/41) | قائمة المرحلة الحالية في `docs/ROADMAP.md#phase-internal-links` مع خط أساس رسم الروابط. |
| [#42](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/42) | محاور موضوع، فتات خبز وBreadcrumbList، كتل «ذات صلة» عبر الأنواع، جمل ربط بين المقالات القديمة والدفعة 10، وفحص CI للأيتام وعمق النقر. |

رصد Lighthouse موبايل (وسيط 3) بعد #42، 28 نوفمبر ≈ 04:15 القاهرة، مقابل بعد #39 (≈ 03:20):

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

الوصول 100 وSEO 100 على كل الصفحات. أفضل ممارسات **100** في هذا الرصد لأن AdSense لا يُحمَّل أثناء اختبار المختبر (ينتظر تفاعلاً أو 30 ث). **كل الصفحات العشر 85+.** انخفضت الرئيسية إن إلى 88 والمقال ع إلى 88 عن #39 وبقيتا فوق 85؛ المقال إن ارتفع إلى 95. الخريطة **722** رابطاً (25 محور موضوع × لغتين أُضيفا إلى 672) و`video-sitemap` 164. زحف حي: **740/740 HTTP 200**، صفر روابط مكسورة (722 من الخريطة + 18 رابطاً داخلياً إضافياً). رسم الروابط: صفر يتيم، صفر شبه يتيم، عمق نقر أقصى 3، صفر صفحات غير قابلة للوصول. اختبار الترطيب 18/18.

### 28 نوفمبر 2026: ترطيب شجرة App الحقيقية ([PR #37](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/37))

| PR | ماذا أُنجز |
| --- | --- |
| [#36](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/36) | قائمة المرحلة الحالية في `docs/ROADMAP.md#phase-app-ssr`. |
| [#37](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/37) | توليد `renderToPipeableStream(<App />)` لكل مسار، بيانات المقال مضمَّنة، `hydrateRoot` بعد تحميل جزء المسار، إزالة الاستبدال عند أول تفاعل، واختبار ترطيب CI (18/18 بلا اختلاف، محلياً وفي Actions). |

رصد Lighthouse موبايل (وسيط 3) بعد #37، 28 نوفمبر ≈ 03:00 القاهرة، مقابل بعد #34 (≈ 02:06):

| الصفحة | بعد #34 (التشغيلات) | بعد #37 (التشغيلات) | LCP قبل → بعد |
|---|---|---|---|
| الرئيسية ع | **93** (92 / 93 / 94) | **84** (84 / 89 / 82) | 2.9 ث → 3.5 ث |
| الرئيسية إن | 94 (81 / 96 / 94) | **86** (86 / 87 / 85) | 2.7 ث → 3.7 ث |
| المقال ع | **92** (92 / 92 / 94) | **93** (93 / 89 / 93) | 2.9 ث → 3.0 ث |
| المقال إن | **96** (96 / 95 / 96) | **95** (96 / 95 / 92) | 2.7 ث → 2.7 ث |
| الفيديو ع | 94 (94 / 97 / 94) | 94 (97 / 90 / 94) | 2.5 ث → 2.9 ث |
| الفيديو إن | 94 (93 / 96 / 94) | 92 (91 / 94 / 92) | 2.8 ث → 2.7 ث |
| `/tools` ع | 95 (95 / 95 / 98) | 94 (94 / 97 / 94) | 2.0 ث → 2.2 ث |
| `/tools` إن | 98 (99 / 96 / 98) | 96 (98 / 96 / 94) | 2.0 ث → 2.1 ث |
| البدائل ع | 98 (98 / 93 / 98) | 98 (98 / 98 / 98) | 2.0 ث → 2.0 ث |
| البدائل إن | 97 (98 / 96 / 97) | 97 (97 / 98 / 95) | 2.2 ث → 2.2 ث |

الوصول 100 وSEO 100 وأفضل ممارسات 79 على كل الصفحات. الخريطة ما زالت 672 رابطاً و164 مدخل فيديو. زحف حي: **690/690 HTTP 200**، صفر روابط مكسورة (672 من الخريطة + 18 رابطاً داخلياً إضافياً من شجرة App الكاملة). الصفحة تكتمل قبل أي إدخال. **الرئيسية ع فاتت هدف 85+** (وسيط 84)؛ الرئيسية إن بقيت 85+ لكن انخفضت 8 نقاط. المختبر الآن يقيس تطبيق React بعد الترطيب، لا الشجرة المبسطة التي كان #34 يُبقيها حتى أول نقرة. استُعيدت في [PR #39](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/39) (الرئيسية ع 91، إن 92؛ كل الصفحات 85+).

### 28 نوفمبر 2026: رفع LCP للرئيسية والمقال إلى 85+ ([PRs #32](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/32)–[#34](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/34))

| PR | ماذا أُنجز |
| --- | --- |
| [#31](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/31) | قائمة المرحلة الحالية في `docs/ROADMAP.md#phase-lcp-85`. |
| [#32](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/32) | تسريع استبدال الـprerender، preload يطابق `srcset` (بما فيها صورة الرئيسية)، CSS مضمّن، `modulepreload` لأجزاء المسار فقط، وتأجيل AdSense للخمول 10 ث. |
| [#33](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/33) | رسم hero المقال من الفهرس فوراً، وتحميل المقارنات/المتن/videoLibrary بشكل كسول. |
| [#34](https://github.com/abdelaziz-maysara-hm/Tech-Insights/pull/34) | إبقاء HTML الجاهز على الشاشة حتى أول تفاعل حتى لا يُعاد تعيين LCP إلى `img` جديد في React. |

رصد Lighthouse موبايل (وسيط 3) بعد #34، 28 نوفمبر ≈ 02:06 القاهرة، مقابل بعد #29:

| الصفحة | بعد #29 | بعد #34 (التشغيلات) | LCP قبل → بعد |
|---|---|---|---|
| الرئيسية ع | 75 | **93** (92 / 93 / 94) | 6.9 ث → 2.9 ث |
| الرئيسية إن | 97 | 94 (81 / 96 / 94) | 2.2 ث → 2.7 ث |
| المقال ع | 75 | **92** (92 / 92 / 94) | 6.5 ث → 2.9 ث |
| المقال إن | 72 | **96** (96 / 95 / 96) | 6.5 ث → 2.7 ث |
| الفيديو ع | 96 | 94 (94 / 97 / 94) | 2.5 ث → 2.5 ث |
| الفيديو إن | 95 | 94 (93 / 96 / 94) | 2.6 ث → 2.8 ث |
| `/tools` ع | 98 | 95 (95 / 95 / 98) | 2.0 ث → 2.0 ث |
| `/tools` إن | 98 | **98** (99 / 96 / 98) | 2.2 ث → 2.0 ث |
| البدائل ع | 98 | **98** (98 / 93 / 98) | 2.0 ث → 2.0 ث |
| البدائل إن | 98 | 97 (98 / 96 / 97) | 2.2 ث → 2.2 ث |

الوصول 100 وSEO 100 وأفضل ممارسات 79 على كل الصفحات. الخريطة ما زالت 672 رابطاً و164 مدخل فيديو. زحف حي: 682/682 HTTP 200، صفر روابط مكسورة. الثلاث المستهدفة بلغت 85+. أربع من الصفحات السبع انخفضت 1–3 نقاط (تشغيل الرئيسية إن 81 كان مرتفع TBT 420ms). حتى أول نقرة أو تمرير يرى الزائر HTML الجاهز (قائمة أبسط في الرئيسية؛ صورة المقال موجودة فيه).

---

## هيكل الموقع والمستودع / How the site is structured

| المسار | الغرض |
| --- | --- |
| `artifacts/techpulse-ar/` | تطبيق الموقع |
| `artifacts/techpulse-ar/src/pages/` | الصفحات (المقالات، المقارنات، الفيديو، التطبيقات `/tools`، البدائل `/alternatives`، البحث، …) |
| `artifacts/techpulse-ar/src/content/` | البيانات المنشورة: `articles.json`، `comparisons.json`، الفيديو، الصفحات الثابتة |
| `artifacts/techpulse-ar/scripts/phase7/` و`scripts/phase8/` | **مصدر** المحتوى الجديد وإعادة الكتابة (يُمرَّر عبر سكربتات التطبيق ثم يُكتب إلى JSON) |
| `artifacts/techpulse-ar/src/config/` | سياسة hreflang، تحويلات المحتوى، إعدادات SEO |
| `desktop/` | برنامج NetSec Atlas Tools (WPF، 35 أداة في 2.4) والاختبارات. التفاصيل في [desktop/README.md](desktop/README.md) |
| `artifacts/techpulse-ar/src/content/desktop-program.json` | بيانات البرنامج المعروضة في `/tools` (الأدوات، روابط التحميل، الإصدار) |
| `.github/workflows/deploy-pages.yml` | بناء الموقع ونشره، ونسخ ملفات آخر إصدار للبرنامج إلى `/downloads/`، ثم إشعار IndexNow |
| `artifacts/techpulse-ar/scripts/generate-sitemap.mjs` و`sitemap-core.mjs` | توليد `sitemap.xml` و`video-sitemap.xml` من المحتوى والمسارات في كل بناء |
| `.github/workflows/desktop-ci.yml` | اختبارات البرنامج على ويندوز x64 وARM64، ثم الإصدار عند وسم `desktop-v*` |

المسارات العامة للموقع (كل منها له `/ar/` و`/en/`):

- `/` الصفحة الرئيسية، `/articles`، `/article/:slug`
- `/comparisons`، `/comparison/:slug`
- `/videos`، `/videos/:playlist`، `/video/:slug`
- `/tools` برنامج NetSec Atlas Tools (تحميل مباشر) وتطبيقات Atlas + رابط إلى أداتي. `/programs` و`/downloads` يحوّلان إلى `/tools`
- `/alternatives`، `/alternatives/:slug`
- `/guides`، `/troubleshooting`، `/vendors`، `/domain/:domain`، `/search`، `/categories`
- `/page/about` و`/page/contact`

العربية والإنجليزية ليستا نسختين متطابقتين جملة بجملة؛ المقالات تُكتب بشكل مستقل على نفس الموضوع، مع أقسام FAQ ومراجع رسمية، وتُعلَّم `englishEdition: 'independent'`.

---

## كيف تضيف مقالًا الآن / How to add content (generator removed)

مولّد المقالات لم يعد موجودًا. المصدر المعتمد هو ملفات المرحلة 8 ثم تشغيل سكربت التطبيق.

1. اكتب النصين بشكل مستقل (ليس ترجمة حرفية) في:
   - `artifacts/techpulse-ar/scripts/phase8/md/<slug>.ar.md`
   - `artifacts/techpulse-ar/scripts/phase8/md/<slug>.en.md`
2. يجب أن يتضمن كل نص عناوين `## الأسئلة الشائعة` / `## FAQ` و`## المراجع` / `## References`. الحد الأدنى للكلمات (بعد `split` على المسافات): العربية 500، الإنجليزية 540. العنوان ≤ 90 حرفًا. لا تضع `translationStatus: reviewed` إلا بعد مراجعة إنسان مُسمّى.
3. أنشئ وحدة المحتوى `artifacts/techpulse-ar/scripts/phase8/content/<slug>.mjs` بهذا الشكل:

```js
import { body } from '../md.mjs';
export default {
  slug: 'example-slug',
  heroFrom: 'an-existing-slug', // يعيد استخدام صورة مقال موجود
  categoryId: 'cybersecurity', subcategoryId: 'guides-tips',
  tags: ['example'],
  domainIds: ['cybersecurity'], topicIds: ['network-security'],
  contentType: 'how-to', vendorIds: [], productIds: [],
  title: { ar: '…', en: '…' },
  excerpt: { ar: '…', en: '…' },
  body: body('example-slug'),
};
```

4. حدّث العدّ في الاختبارات: `scripts/phase8-content.test.mjs` (`NEW.length`) و`scripts/translation-audit-phase4c.test.mjs` (عدد المقالات المقيَّمة).
5. طبّق المحتوى وابنِ واختبر:

```bash
cd artifacts/techpulse-ar
node scripts/phase7/apply-content.mjs && node scripts/phase8/apply-content.mjs
node scripts/translation-audit-phase4c.mjs
# ثم اختبارات المشروع (مثل /workspace/runtests.sh أو pnpm test بعد البناء)
```

6. اربط المقال من مقالات أقدم ذات صلة عندما يناسب. تحقّق من كل رابط خارجي. لا تخترع أرقام بحث أو اعتمادات للمؤلف. تاريخ المقال يكون يوم الإضافة الفعلي (لا ترجع التاريخ للخلف).
7. فرع → طلب دمج → بعد نجاح البناء ادفع إلى `main` (النشر يتم تلقائيًا) ثم تحقق من الصفحتين `/ar/article/<slug>` و`/en/article/<slug>` على الموقع الحي. **لا تعدّل `sitemap.xml` يدويًا** — خريطة الموقع وRSS يُعاد بناؤهما تلقائيًا مع كل نشر من المحتوى الجديد.

التصنيفات والمواضيع والموردون المسموح بهم موثّقون في الاختبارات ووحدات المرحلة 8 الحالية؛ انسخ وحدة موجودة عند الشك.

لتعديل مقال قديم: أفضل مسار هو ملف في `scripts/phase8/english/<slug>.md` أو `scripts/phase8/arabic/<slug>.md` ثم إعادة تشغيل `apply-content`، لا تعديل `articles.json` يدويًا إلا لإصلاح عاجل صغير.

المقارنات: إعادة الكتابة الإنجليزية في `scripts/phase8/comparisons-en/<slug>.json`. لا تضع قيمة مواصفات رقمًا مجردًا في أي لغة.

---

## التطوير المحلي والنشر / Local development and deploy

```bash
corepack enable
pnpm install
pnpm --filter @workspace/techpulse-ar run dev
```

البناء (`pnpm --filter @workspace/techpulse-ar run build`) ينفّذ: خريطة الموقع، RSS، ملفات أجسام المقالات، Vite، ثم `seo-prerender` (HTML ثابت لكل رابط في الخريطة + تحويلات للروابط القديمة غير المسبوقة بلغة). **كل نشر يحدّث الخريطة تلقائيًا.** تاريخ `<lastmod>` من تاريخ العنصر أو git، وصفحات مثل `/search` لا تُدرج. بعد نجاح النشر يُرسل إشعار IndexNow.

للتحقق محليًا: `pnpm --filter @workspace/techpulse-ar run test:sitemap` بعد توليد الخريطة، و`test:build-output` بعد البناء الكامل.

**تحليلات والتحقق من محركات البحث (اختياري، عندما يريد المالك):** متغيرات المستودع `GA_MEASUREMENT_ID` و`GOOGLE_SITE_VERIFICATION` و`BING_SITE_VERIFICATION`. ملف تحقق Search Console `googlec09262aa424a656e.html` موجود أصلًا في `public/`. لا تُحقَن أي شيفرة عندما تكون المتغيرات فارغة.

ملاحظات أقدم عن لوحة CMS وVercel/Netlify قد تكون من مرحلة سابقة؛ الإنتاج الحالي هو GitHub Pages على `netsecatlas.com`.

---

## الخطة / Plan

**برامج ويندوز العامة / general Windows programs:** [docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md). مئة أداة في ثماني حزم C# (WPF)، وصفحة هبوط لكل أداة على `/ar/tools/<slug>` و`/en/tools/<slug>` عندما يُنشر الملف لا قبل ذلك. ورق PDF وNetSec Atlas Tools يبقيان كما هما. الدفعة 1 هي **Atlas Media Studio** (فيديو وصوت وصور، عشر أدوات في 1.0) في [abdelaziz-maysara-hm/atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio). لا يُرفع أي `.exe` إلى `https://netsecatlas.com/downloads/` قبل اختبار البناء والتشغيل وكل أداة على ويندوز x64. تفاصيل المحركات والرخص ومعيار النشر في ذلك الملف.

The 100-tool plan, the eight suites, and the Batch 1 handoff live in [docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md](docs/TOP-100-WINDOWS-PROGRAMS-ROADMAP.md). Build Batch 1 in [atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio). Do not add the landing pages in this repo until that exe has passed the Windows gate described there.

الملف **[docs/ROADMAP.md](docs/ROADMAP.md)** فيه: ما تبقّى من عمل البرامج، رزنامة المحتوى، المراجعة البشرية، حساب Microsoft Store وتوقيع الشيفرة، Search Console/GA، وأفكار لاحقة. المرحلة الحالية للموقع (صيانة الصفحات الموجودة): [docs/WEBSITE-MAINTENANCE-2026-12-10.md](docs/WEBSITE-MAINTENANCE-2026-12-10.md). سجل البرامج المنفصلة وتجميد 2.2.0: [docs/ROADMAP.md#phase-separate-programs](docs/ROADMAP.md#phase-separate-programs). مرحلة صفحات هبوط الأدوات مكتملة: [docs/ROADMAP.md#phase-tool-pages](docs/ROADMAP.md#phase-tool-pages). مرحلة الربط الداخلي مكتملة: [docs/ROADMAP.md#phase-internal-links](docs/ROADMAP.md#phase-internal-links). مرحلة ترطيب شجرة App مكتملة: [docs/ROADMAP.md#phase-app-ssr](docs/ROADMAP.md#phase-app-ssr). مرحلة LCP 85+ مكتملة: [docs/ROADMAP.md#phase-lcp-85](docs/ROADMAP.md#phase-lcp-85). مرحلة الفيديو والأداء مكتملة: [docs/ROADMAP.md#phase-perf-videos](docs/ROADMAP.md#phase-perf-videos). مرحلة 2.1 مكتملة: [docs/ROADMAP.md#phase-2-1](docs/ROADMAP.md#phase-2-1).
