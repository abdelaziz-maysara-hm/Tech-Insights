أوضحت مايكروسوفت موقفها من NTLM بشكل صريح. في صفحة الأسئلة الشائعة «Retiring NTLM» التي نشرها فريق ويندوز في سبتمبر 2026 (وحُدّثت في أكتوبر) جاء أن NTLM بروتوكول متقادم، وأنه **سيُعطَّل افتراضياً في الإصدار الرئيسي القادم من Windows Server وويندوز للعملاء** (موعد مستهدف قابل للتغيير)، وأن الكود سيبقى فترة حتى يتمكن المسؤول من إعادة تفعيله بسياسة. الإصدارات الموجودة حالياً، ومنها Windows Server 2019 و2022 و2025 وويندوز 10 و11، تستمر في دعمه.

إذن لن يتعطل شيء غداً، لكن العمل الذي يحدد صعوبة التغيير، أي معرفة من يستخدم NTLM ولماذا، يستغرق شهوراً ويمكن أن يبدأ اليوم.

## لماذا يجب التخلص من NTLM؟

لا يوفر NTLM مصادقة متبادلة ويعتمد على تشفير ضعيف، وهو أساس هجمات تمرير بيانات الاعتماد (Relay) وPass-the-Hash التي تظهر في أغلب اختبارات الاختراق الداخلية. أما Kerberos الذي يفضله ويندوز أصلاً فيتجنب معظم هذه العيوب، وتفاصيله في [شرح مصادقة Kerberos](/article/kerberos-authentication-explained).

وNTLMv1 انتهى فعلاً: حظرته مايكروسوفت بدءاً من ويندوز 11 الإصدار 24H2 وWindows Server 2025. انتبه لأثر جانبي موثق: بعض مسارات MS-CHAPv2 المستخدمة في Wi-Fi و802.1X السلكي والـVPN تعتمد على بيانات مشتقة من NTLMv1، فقد يتأثر الدخول الموحد فيها.

## المرحلة الأولى: التدقيق

لا تغيّر شيئاً قبل أن تعرف الصورة:

- **التدقيق المحسّن لـNTLM** متاح في ويندوز 11 (24H2 و25H2) وWindows Server 2025، ويسجل الحساب والجهاز والعملية والهدف و**سبب الرجوع إلى NTLM**: SPN مفقود، أو استخدام عنوان IP، أو عدم الوصول لوحدة تحكم بالنطاق، أو حساب محلي، أو NTLM مكتوب صراحة في التطبيق.
- في الإصدارات الأقدم استخدم سجل **NTLM Operational** وسياسات «Restrict NTLM: Audit»، مع الحدث الأمني **4624** الذي يوضح حزمة المصادقة لكل دخول.
- على جهاز العميل، الأمر `klist` فحص سريع: إذا توقعت Kerberos ولا توجد تذكرة للهدف، فقد استُخدم NTLM.

اجمع بيانات عدة أسابيع من وحدات التحكم والخوادم والأجهزة، وأرسلها إلى نظام SIEM.

## المرحلة الثانية: التجميع حسب السبب

- **الاتصال بعنوان IP** مثل `\\10.1.2.30\share`: استخدم أسماء DNS، وللأهداف التي لا يمكن تغييرها يوجد إعداد `TryIPSPN` مع تسجيل SPN بعنوان IP.
- **SPN مفقود أو مكرر:** الأمر `setspn -Q` للبحث و`setspn -X` لكشف التكرار. مايكروسوفت تقول صراحة إنها لا تستطيع إصلاح هذا نيابة عنك.
- **تطبيق يطلب NTLM صراحة:** غيّره ليطلب Negotiate، وافتح طلبات لدى المصنّعين.
- **حسابات محلية عبر الشبكة:** ميزة LocalKDC (تجريبية حالياً) تغطي كثيراً من الحالات.
- **لا يوجد وصول لوحدة التحكم:** ميزة IAKerb (تجريبية) تسمح للخادم بتمرير رسائل Kerberos.

تقول مايكروسوفت إن IAKerb وLocalKDC متاحتان في إصدارات Insider وستصلان إلى الإتاحة العامة لـWindows Server 2025 وويندوز 11 «خلال الأشهر القادمة». لا تنتظرهما لبدء الإصلاحات السهلة.

## المرحلة الثالثة: الحظر على مراحل

ابدأ بالحسابات الأهم والخدمات الأقل حساسية: أضف الحسابات ذات الصلاحيات العالية إلى مجموعة Protected Users التي لا تستطيع استخدام NTLM، ثم احظر NTLM على مجموعة تجريبية من الخوادم بسياسات Restrict NTLM مع استثناءات محددة، ووسّع الدائرة كلما بقيت بيانات التدقيق هادئة.

اربط ذلك بممارسات [أمان هوية Active Directory](/article/active-directory-identity-security-guide) و[أساسيات Group Policy](/article/group-policy-basics-for-sysadmins).

## الأسئلة الشائعة

### هل سيتوقف NTLM على Windows Server 2022 أو ويندوز 11؟

لا. وفق مايكروسوفت، التعطيل الافتراضي يخص الإصدار الرئيسي القادم فقط.

### هل يمكن إعادة تفعيله بعد التعطيل الافتراضي؟

في البداية نعم عبر Group Policy أو السجل، وتقول مايكروسوفت إن هذا الخيار سيضيق مع الوقت.

### ما أهم خطوة أولى؟

تفعيل تدقيق NTLM على وحدات التحكم بالنطاق وجمع بيانات بضعة أسابيع، فبدونها ستخمّن أي التطبيقات ستتعطل.

## المراجع

- [مايكروسوفت: الأسئلة الشائعة حول إيقاف NTLM](https://techcommunity.microsoft.com/blog/windows-itpro-blog/retiring-ntlm-frequently-asked-questions/4550522)
- [مايكروسوفت: تغييرات NTLMv1 في ويندوز 11 24H2 وWindows Server 2025](https://support.microsoft.com/en-us/topic/upcoming-changes-to-ntlmv1-in-windows-11-version-24h2-and-windows-server-2025-c0554217-cdbc-420f-b47c-e02b2db49b2e)
- [Microsoft Learn: سياسات Restrict NTLM](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-10/security/threat-protection/security-policy-settings/network-security-restrict-ntlm-audit-ntlm-authentication-in-this-domain)
- [Microsoft Learn: Kerberos مع عناوين IP](https://learn.microsoft.com/en-us/windows-server/security/kerberos/configuring-kerberos-over-ip)
- [Microsoft Learn: مجموعة Protected Users](https://learn.microsoft.com/en-us/windows-server/security/credentials-protection-and-management/protected-users-security-group)
