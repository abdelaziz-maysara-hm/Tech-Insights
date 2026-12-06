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

---

## Batch 2 (6 December 2026)

### 6. Kiwi CatTools alternatives

**English**

Kiwi CatTools still works, and SolarWinds still maintains it. So why do so many network teams search for alternatives?

- If the only problem is an old version, upgrading (legacy 3.12.7 or the newer KCT NG line) is the cheapest fix.
- Move when you need what it wasn't built for: Git history, Linux or containers, an API, multi-user web access.
- Oxidized turns every config change into a Git commit; `git log -p` becomes your change report.
- Simple "command-run" jobs translate to a few lines of Python with Netmiko; Nornir or Ansible for anything larger.
- Run old and new side by side for a few backup cycles before switching off.

https://netsecatlas.com/en/article/kiwi-cattools-alternatives

#NetworkAutomation #NetDevOps #NetworkEngineering #Python #Git

**العربية**

Kiwi CatTools ما زال يعمل وما زالت SolarWinds تطوره، فلماذا تبحث فرق كثيرة عن بديل؟

- إذا كانت المشكلة إصداراً قديماً فقط، فالترقية هي الحل الأرخص.
- الانتقال منطقي عندما تحتاج Git أو لينكس أو API أو وصول ويب لعدة مستخدمين.
- Oxidized يحوّل كل تغيير في الإعدادات إلى commit في Git.
- مهام تنفيذ الأوامر تتحول إلى أسطر قليلة بـPython وNetmiko.

https://netsecatlas.com/ar/article/kiwi-cattools-alternatives

#أتمتة_الشبكات #هندسة_الشبكات #Python #NetDevOps

---

### 7. NetScaler alternatives

**English**

Replacing NetScaler is rarely a like-for-like swap, because it does five jobs at once.

- Split it into roles: load balancing, TLS offload, GSLB, WAF and the Citrix Gateway.
- For many teams the Gateway is the only role that really ties them to NetScaler.
- F5 BIG-IP is the closest in breadth; HAProxy and NGINX suit automation-led teams; cloud load balancers remove the appliance.
- There is no reliable automatic converter for rewrite and responder policies. Plan to translate them by hand.
- If you stay, keep firmware current, restrict management interfaces, and end active sessions after Gateway vulnerabilities, not just patch.

https://netsecatlas.com/en/article/netscaler-adc-alternatives

#NetScaler #LoadBalancing #NetworkSecurity #F5 #HAProxy

**العربية**

استبدال NetScaler نادراً ما يكون استبدالاً مباشراً، لأنه يقوم بخمسة أدوار معاً.

- افصل الأدوار: موازنة الأحمال، وTLS، وGSLB، وWAF، والبوابة.
- كثير من الفرق تكتشف أن البوابة هي ما يربطها فعلاً بـNetScaler.
- F5 الأقرب في الاتساع، وHAProxy وNGINX للفرق التي تعتمد الأتمتة، والموازنات السحابية تلغي الجهاز.
- سياسات rewrite وresponder تُترجم يدوياً.

https://netsecatlas.com/ar/article/netscaler-adc-alternatives

#NetScaler #موازنة_الأحمال #أمن_الشبكات #F5

---

### 8. Postman vs Selenium

**English**

"Postman vs Selenium" is a popular search, but they are not competitors.

- Postman tests the API layer over HTTP: fast, stable, no browser.
- Selenium drives a real browser through the W3C WebDriver standard and catches what users actually see.
- Since Selenium 4.6, Selenium Manager fetches browser drivers automatically.
- Follow the test pyramid: many API tests, a few critical UI journeys.
- Avoid fixed sleeps in UI tests; explicit waits remove most flakiness.

https://netsecatlas.com/en/article/postman-vs-selenium-api-vs-ui-testing

#SoftwareTesting #QA #Postman #Selenium #TestAutomation

**العربية**

«Postman أم Selenium؟» سؤال شائع، لكن الأداتين لا تتنافسان.

- Postman يختبر الواجهة البرمجية عبر HTTP بسرعة واستقرار.
- Selenium يتحكم في متصفح حقيقي ويكشف ما يراه المستخدم.
- هرم الاختبارات: اختبارات API كثيرة، واختبارات واجهة قليلة للرحلات الحرجة.
- الانتظار الثابت sleep هو السبب الأول لتذبذب اختبارات الواجهة.

https://netsecatlas.com/ar/article/postman-vs-selenium-api-vs-ui-testing

#اختبار_البرمجيات #QA #Postman #Selenium

---

### 9. Microsoft Sentinel vs SentinelOne

**English**

Microsoft Sentinel and SentinelOne sound alike and get confused in meetings. They do different jobs.

- Microsoft Sentinel is a cloud SIEM and SOAR: logs from everywhere, KQL detections, Logic Apps playbooks.
- SentinelOne Singularity is endpoint protection and EDR: an agent that blocks and investigates on the device.
- Sentinel can't replace an EDR, and an endpoint agent alone doesn't collect firewall or SaaS logs.
- Many SOCs run both, feeding SentinelOne alerts into Sentinel through the Content hub.
- Sentinel is moving into the Defender portal; Azure portal support ends after 31 March 2027.

https://netsecatlas.com/en/article/microsoft-sentinel-vs-sentinelone

#SIEM #EDR #SOC #MicrosoftSentinel #SentinelOne

**العربية**

Microsoft Sentinel وSentinelOne اسمان متشابهان لمنتجين مختلفين.

- Sentinel خدمة SIEM وSOAR سحابية من مايكروسوفت.
- SentinelOne منصة لحماية الأجهزة الطرفية EDR.
- لا يغني أحدهما عن الآخر، وكثير من فرق SOC تستخدم الاثنين معاً.
- Sentinel ينتقل إلى بوابة Defender، وينتهي دعمه في بوابة Azure بعد 31 مارس 2027.

https://netsecatlas.com/ar/article/microsoft-sentinel-vs-sentinelone

#SIEM #EDR #مركز_العمليات_الأمنية #أمن_المعلومات

---

### 10. Tailscale vs ZeroTier vs NetBird

**English**

Tailscale, ZeroTier and NetBird look alike from the outside. The differences that matter sit underneath.

- Tailscale and NetBird use WireGuard at Layer 3; ZeroTier uses its own protocol and emulates Layer 2 Ethernet.
- Self-hosting: NetBird's server is officially open source (AGPLv3); Tailscale needs the community Headscale project; ZeroTier's controller is source-available with commercial-use limits.
- Choose ZeroTier when you need broadcast or multicast across the overlay.
- Whatever you pick, start from default-deny rules; a flat overlay undoes your segmentation.
- Treat subnet routers and exit nodes as the high-risk part of the design.

https://netsecatlas.com/en/article/tailscale-vs-zerotier-vs-netbird

#WireGuard #ZeroTrust #Tailscale #NetBird #Networking

**العربية**

Tailscale وZeroTier وNetBird تبدو متشابهة، لكن الفروق المهمة في التفاصيل.

- Tailscale وNetBird يستخدمان WireGuard في الطبقة الثالثة، وZeroTier يحاكي الطبقة الثانية.
- الاستضافة الذاتية: خادم NetBird مفتوح رسمياً برخصة AGPLv3، وTailscale عبر مشروع Headscale، ووحدة تحكم ZeroTier بقيود على الاستخدام التجاري.
- ابدأ دائماً بقواعد المنع الافتراضي.
- موجّهات الشبكات الفرعية وعُقد الخروج هي الجزء الأعلى خطورة.

https://netsecatlas.com/ar/article/tailscale-vs-zerotier-vs-netbird

#WireGuard #الثقة_الصفرية #Tailscale #الشبكات

---

## Batch 3 (6 December 2026)

### 11. Disabling NTLM

**English**

Microsoft says NTLM will be disabled by default in the next major Windows Server and client release. Nothing breaks on today's versions, but the preparation takes months.

- In-market versions (Server 2019/2022/2025, Windows 10/11) keep NTLM; it can also be re-enabled by policy at first.
- Start with auditing: enhanced NTLM auditing on Windows 11 24H2+ and Server 2025 logs the process and the reason Kerberos wasn't used.
- Most NTLM comes from a few root causes: IP-address connections, missing or duplicate SPNs, hard-coded NTLM in apps.
- Microsoft is clear it cannot fix your SPNs; `setspn -Q` and `setspn -X` are your friends.
- Block in rings, starting with privileged accounts in Protected Users.

https://netsecatlas.com/en/article/disable-ntlm-windows-migration-guide

#ActiveDirectory #Kerberos #WindowsServer #IdentitySecurity #SysAdmin

**العربية**

مايكروسوفت ستعطّل NTLM افتراضياً في الإصدار الرئيسي القادم من ويندوز. لا شيء يتعطل في الإصدارات الحالية، لكن الاستعداد يستغرق شهوراً.

- الإصدارات الحالية تحتفظ بـNTLM، ويمكن إعادة تفعيله بسياسة في البداية.
- ابدأ بالتدقيق: التدقيق المحسّن يسجل العملية وسبب عدم استخدام Kerberos.
- أغلب الاستخدام من أسباب قليلة: الاتصال بعناوين IP، وSPN مفقود أو مكرر، وتطبيقات تطلب NTLM صراحة.
- احظر على مراحل بدءاً بالحسابات ذات الصلاحيات في Protected Users.

https://netsecatlas.com/ar/article/disable-ntlm-windows-migration-guide

#ActiveDirectory #Kerberos #ويندوز_سيرفر #أمن_الهوية

---

### 12. Passkeys and FIDO2 at work

**English**

Passkeys can't be phished: the browser only signs for the exact site the key was registered on. Rolling them out at work is mostly about enrolment and recovery.

- Synced passkeys survive a lost phone; device-bound keys give the organisation full control.
- NIST SP 800-63B-4 accepts syncable authenticators at AAL2 under conditions; AAL3 needs non-exportable keys.
- A common split: synced passkeys for most staff, hardware keys for admins and finance.
- If recovery falls back to SMS, attackers will target recovery. Fix that first.
- Enforce phishing-resistant methods for admins and sensitive apps before widening.

https://netsecatlas.com/en/article/passkeys-fido2-enterprise-rollout

#Passkeys #FIDO2 #MFA #IdentitySecurity #ZeroTrust

**العربية**

مفاتيح المرور لا يمكن اصطيادها، لأن المتصفح لا يوقّع إلا للموقع الحقيقي. وتطبيقها في العمل يعتمد أساساً على التسجيل والاسترداد.

- المفاتيح المتزامنة تبقى بعد فقدان الهاتف، والمرتبطة بجهاز تمنح المؤسسة تحكماً كاملاً.
- NIST SP 800-63B-4 يقبل المتزامنة عند AAL2 بشروط، وAAL3 يحتاج مفاتيح غير قابلة للتصدير.
- إذا كان الاسترداد عبر SMS فسيستهدفه المهاجم، فأصلحه أولاً.

https://netsecatlas.com/ar/article/passkeys-fido2-enterprise-rollout

#مفاتيح_المرور #FIDO2 #المصادقة_متعددة_العوامل #أمن_الهوية

---

### 13. NordVPN Meshnet vs Tailscale

**English**

Still reading that NordVPN Meshnet is shutting down? It isn't. NordVPN reversed that decision on 29 September 2025.

- Meshnet stays supported and is planned to be open-sourced; its client library, libtelio, is already on GitHub.
- Meshnet suits NordVPN users who want to reach their own devices with no extra install.
- Tailscale suits teams: identity-provider sign-in, central ACLs, subnet routers, audit logs.
- In both, routing and LAN access are the most powerful permissions. Grant them deliberately.

https://netsecatlas.com/en/article/nordvpn-meshnet-vs-tailscale

#Tailscale #NordVPN #WireGuard #Networking #RemoteAccess

**العربية**

هل ما زلت تقرأ أن Meshnet من NordVPN سيتوقف؟ هذا غير صحيح، فقد تراجعت الشركة عن القرار في 29 سبتمبر 2025.

- Meshnet مدعوم ومن المخطط فتح مصدره، ومكتبته libtelio منشورة على GitHub.
- يناسب مستخدمي NordVPN للوصول لأجهزتهم دون تثبيت إضافي.
- Tailscale يناسب الفرق: دخول عبر مزود الهوية، وقواعد مركزية، وسجلات.

https://netsecatlas.com/ar/article/nordvpn-meshnet-vs-tailscale

#Tailscale #NordVPN #WireGuard #الشبكات

---

### 14. Trusted Thin Client: from Forcepoint to Everfox

**English**

Searching for "Forcepoint Trusted Thin Client"? The product is now Everfox Trusted Thin Client. Forcepoint Federal became Everfox in January 2024.

- TTC lets one endpoint show sessions from several networks at different classification levels, with no data flow between them.
- Everfox states it meets the NCDSMO "Raise the Bar" baseline.
- In February 2026 Microsoft approved TTC for all Azure clouds with Azure Virtual Desktop.
- Treat the management server as a high-value asset: whoever controls policy controls which networks an endpoint reaches.

https://netsecatlas.com/en/article/forcepoint-trusted-thin-client-everfox

#CrossDomain #Everfox #VDI #AzureVirtualDesktop #CyberSecurity

**العربية**

تبحث عن Forcepoint Trusted Thin Client؟ المنتج أصبح Everfox Trusted Thin Client بعد تحول Forcepoint Federal إلى Everfox في يناير 2024.

- يعرض جلسات من عدة شبكات بتصنيفات مختلفة على جهاز واحد دون انتقال بيانات بينها.
- اعتمدته مايكروسوفت في فبراير 2026 لكل سحب Azure مع Azure Virtual Desktop.
- خادم الإدارة أصل عالي القيمة لأن من يتحكم في السياسة يتحكم في الوصول.

https://netsecatlas.com/ar/article/forcepoint-trusted-thin-client-everfox

#الحلول_عبر_النطاقات #Everfox #VDI #أمن_المعلومات

---

### 15. Seven-second subnetting

**English**

Subnetting doesn't have to mean converting everything to binary. The table method popularised by Professor Messer makes most questions a lookup and a subtraction.

- Memorise one row: 128, 192, 224, 240, 248, 252, 254, 255.
- Block size = 256 minus the mask value in the interesting octet.
- Network = largest multiple of the block size not above the address; broadcast = next network minus one.
- Usable hosts = 2^(32 − prefix) − 2, except /31 (RFC 3021) and /32.
- Ten random addresses a day for a week and it becomes automatic.

https://netsecatlas.com/en/article/seven-second-subnetting-method

#Subnetting #NetworkPlus #CCNA #Networking #IPv4

**العربية**

تقسيم الشبكات لا يعني بالضرورة التحويل للنظام الثنائي. طريقة الجدول التي اشتهرت عن البروفيسور Messer تجعل معظم الأسئلة نظرة وطرحاً.

- احفظ صفاً واحداً: 128، 192، 224، 240، 248، 252، 254، 255.
- حجم الكتلة = 256 ناقص قيمة القناع.
- الشبكة = أكبر مضاعف لا يتجاوز العنوان، والبث = الشبكة التالية ناقص واحد.
- عشرة عناوين يومياً لمدة أسبوع وتصبح تلقائية.

https://netsecatlas.com/ar/article/seven-second-subnetting-method

#تقسيم_الشبكات #NetworkPlus #CCNA #الشبكات
