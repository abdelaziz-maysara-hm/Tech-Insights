# منشورات LinkedIn جاهزة / Ready LinkedIn posts — December 2026

One post per article published in December 2026 (phase 10), English and Arabic. **Nothing here has been posted.** The owner's other bot publishes them on LinkedIn. Links point to the live pages; check each link opens before posting.

Format: hook, 3–5 takeaways, article URL, 3–5 hashtags. No clickbait, no urgency copy.

---

## Batch 1 (6 December 2026)

### 1. Post-quantum cryptography migration

**English**

NIST published its first post-quantum standards in August 2024. Two years on, hybrid post-quantum key exchange is already switched on in Chrome and available in OpenSSL 3.5. So where should an IT team actually start?

- Key exchange comes before certificates: "harvest now, decrypt later" is the near-term risk, forged signatures are not yet.
- Hybrid TLS (X25519MLKEM768, now RFC 10024) stays safe if either the classical or the post-quantum half holds.
- NIST IR 8547 (final, October 2026) marks RSA and ECC as deprecated after 2030 and disallowed after 2035 for US federal systems.
- Test middleboxes: larger ClientHello messages trip some older firewalls and TLS inspection devices.
- Start with an inventory of where public-key crypto lives, ranked by how long the data must stay secret.

Full plan, with a one-line OpenSSL test: https://netsecatlas.com/en/article/post-quantum-cryptography-migration-guide

#PostQuantum #Cryptography #TLS #PKI #CyberSecurity

**العربية**

أصدر NIST أول معايير التشفير ما بعد الكمّي في أغسطس 2024، والآن تبادل المفاتيح الهجين مفعّل في Chrome ومتاح في OpenSSL 3.5. من أين يبدأ فريق تقنية المعلومات فعلاً؟

- تبادل المفاتيح قبل الشهادات، لأن الخطر القريب هو «اجمع الآن وفُكّ لاحقاً».
- TLS الهجين (X25519MLKEM768، أصبح RFC 10024) يبقى آمناً إذا صمد أي من النصفين.
- وثيقة NIST IR 8547 النهائية (أكتوبر 2026) تعتبر RSA وECC متقادمة بعد 2030 وغير مسموح بها بعد 2035 في الأنظمة الفيدرالية الأمريكية.
- اختبر الأجهزة الوسيطة، فرسالة ClientHello أصبحت أكبر.
- ابدأ بجرد أماكن التشفير بالمفتاح العام ورتّبها حسب عمر البيانات.

الخطة كاملة مع أمر اختبار OpenSSL: https://netsecatlas.com/ar/article/post-quantum-cryptography-migration-guide

#التشفير_ما_بعد_الكمي #أمن_المعلومات #PKI #TLS

---

### 2. Common PKI vulnerabilities

**English**

Most PKI incidents have nothing to do with broken cryptography. They come from how the PKI is run.

- ESC1-style templates (client auth + requester-supplied subject + broad enrolment) are still a direct path to domain admin.
- Domain controllers moved to Full Enforcement of strong certificate mapping (KB5014754) in September 2025: reissue certificates, don't look for a way back.
- An enterprise CA is Tier 0. Treat its key, backups and admin logons accordingly.
- Revocation only helps if clients can reach it, and Let's Encrypt ended OCSP in August 2025.
- Locksmith, PSPKIAudit and certutil find most of this; run them on a schedule.

https://netsecatlas.com/en/article/pki-vulnerabilities-common-weaknesses

#PKI #ActiveDirectory #ADCS #IdentitySecurity #CyberSecurity

**العربية**

أغلب حوادث البنية التحتية للشهادات لا علاقة لها بكسر التشفير، بل بطريقة الإدارة.

- قوالب من نوع ESC1 ما زالت طريقاً مباشراً لصلاحيات مسؤول النطاق.
- وحدات التحكم بالنطاق تطبق الربط القوي للشهادات (KB5014754) إلزامياً منذ سبتمبر 2025.
- جهة الإصدار المؤسسية أصل من المستوى صفر، ومفتاحها ونسخها الاحتياطية تستحق الحماية نفسها.
- الإبطال لا يفيد إلا إذا وصل إليه العملاء، وLet's Encrypt أوقفت OCSP في أغسطس 2025.
- أدوات مثل Locksmith وcertutil تكشف معظم ذلك إذا شُغّلت دورياً.

https://netsecatlas.com/ar/article/pki-vulnerabilities-common-weaknesses

#PKI #ActiveDirectory #أمن_الهوية #أمن_المعلومات

---

### 3. PKI health check

**English**

A PKI rarely fails loudly. It degrades quietly until Wi-Fi, VPN and smart-card logons all fail on the same morning. A quarterly health check catches it early.

- `certutil -verify -urlfetch` is the single most useful test: can a normal client fetch every CRL and CA certificate?
- The offline root's CRL is published by hand, and it is the one most often forgotten. Put it in the calendar.
- Review every template for client auth, requester-supplied subject, and who can enrol or edit.
- A CA backup only counts once a restore has been tested.
- Keep the report short: findings, owner, due date, and the next dates that matter.

https://netsecatlas.com/en/article/pki-health-check-checklist

#PKI #WindowsServer #ADCS #SysAdmin #CyberSecurity

**العربية**

البنية التحتية للشهادات نادراً ما تتعطل فجأة، بل تتدهور بهدوء حتى يتوقف Wi-Fi والـVPN والبطاقات الذكية في صباح واحد. الفحص الربع سنوي يكشف ذلك مبكراً.

- الأمر `certutil -verify -urlfetch` هو أهم اختبار منفرد.
- قائمة إبطال الجذر غير المتصل تُنشر يدوياً وكثيراً ما تُنسى.
- راجع كل قالب: المصادقة كعميل، ومن يكتب الاسم، ومن يسجّل أو يعدّل.
- النسخة الاحتياطية لا تُحسب إلا بعد تجربة الاستعادة.

https://netsecatlas.com/ar/article/pki-health-check-checklist

#PKI #ويندوز_سيرفر #مدير_أنظمة #أمن_المعلومات

---

### 4. curl and wget vs Insomnia

**English**

curl, wget or Insomnia for API work? They overlap less than most people assume.

- wget is a downloader first: resume, retry, mirror.
- curl is the shared language for HTTP requests; every client can import and export it.
- `curl -w` timing (DNS, TLS, first byte) quickly separates a slow API from a slow network.
- Insomnia earns its place with environments, auth helpers and collections, plus Inso CLI for CI.
- A practical flow: build in Insomnia, copy as curl for tickets and servers, automate the repeatable checks.

https://netsecatlas.com/en/article/curl-wget-vs-insomnia-api-testing

#API #curl #DevOps #NetworkEngineering #Insomnia

**العربية**

curl أم wget أم Insomnia لاختبار واجهات API؟ التداخل بينها أقل مما يظن كثيرون.

- wget أداة تنزيل قبل أي شيء.
- curl هي اللغة المشتركة لطلبات HTTP، وكل البرامج تستورد أوامرها وتصدّرها.
- خيار `-w` في curl يفرّق بسرعة بين واجهة بطيئة وشبكة بطيئة.
- Insomnia مفيد للبيئات المتعددة والمصادقة والمجموعات، ومعه Inso CLI للـCI.

https://netsecatlas.com/ar/article/curl-wget-vs-insomnia-api-testing

#API #curl #DevOps #هندسة_الشبكات

---

### 5. Infoblox NetMRI alternatives

**English**

NetMRI reaches end of life on 30 April 2027 (last order date was 30 April 2025). Time to plan the replacement without a last-quarter rush.

- Start by listing which NetMRI jobs you actually use: discovery, config backup, compliance, job automation, port tracking.
- Config backup and diffs: Oxidized, RANCID or rConfig's open-source core.
- One-console NCM: ManageEngine, SolarWinds or Unimus.
- Network assurance (does the network match intent?): IP Fabric or NetBrain.
- Run old and new side by side for a few weeks and compare compliance findings before switching off.

https://netsecatlas.com/en/article/infoblox-netmri-alternatives

#NetworkAutomation #NetworkEngineering #NetMRI #Infoblox #NetDevOps

**العربية**

يصل NetMRI إلى نهاية عمره في 30 أبريل 2027. خطط للبديل الآن بدلاً من الشهور الأخيرة.

- ابدأ بحصر الوظائف التي تستخدمها فعلاً من NetMRI.
- للنسخ الاحتياطي وتتبع التغييرات: Oxidized أو RANCID أو rConfig.
- لمنتج واحد متكامل: ManageEngine أو SolarWinds أو Unimus.
- لضمان سلامة الشبكة ككل: IP Fabric أو NetBrain.
- شغّل النظامين معاً بضعة أسابيع وقارن النتائج قبل الإيقاف.

https://netsecatlas.com/ar/article/infoblox-netmri-alternatives

#أتمتة_الشبكات #هندسة_الشبكات #NetMRI #Infoblox
