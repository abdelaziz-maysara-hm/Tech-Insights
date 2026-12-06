جهاز NetScaler (الذي حمل اسم Citrix ADC لبضع سنوات قبل أن يعود اسمه الأصلي في 2023) يقوم بأدوار كثيرة في وقت واحد: موازنة الأحمال، وإنهاء TLS، وموازنة الأحمال بين المواقع GSLB، وجدار حماية تطبيقات الويب، والبوابة Gateway التي توصل المستخدمين إلى تطبيقات وأسطح مكتب Citrix. لهذا السبب لا يوجد بديل واحد يحل محله بالكامل.

عادة يبدأ البحث عن بديل بعد عرض تجديد مرتفع، أو قرار انتقال للسحابة، أو بعد دورات تحديث عاجلة مثل ثغرة CitrixBleed (CVE-2023-4966) ثم CVE-2025-5777 في 2025، وكلتاهما في وظائف Gateway وAAA.

## الخطوة الأولى: فصل الأدوار

- **موازنة الأحمال (ADC):** بدائلها F5 BIG-IP LTM وHAProxy وNGINX وProgress Kemp LoadMaster وA10 Thunder.
- **إنهاء TLS:** أي من السابق، أو موازن الأحمال السحابي.
- **GSLB:** خدمة BIG-IP DNS، أو توجيه حركة DNS السحابي، أو Cloudflare Load Balancing.
- **جدار حماية التطبيقات WAF:** F5 Advanced WAF، أو WAF السحابي، أو Cloudflare وAkamai.
- **البوابة Gateway:** خدمة البوابة السحابية من Citrix، أو F5 BIG-IP APM الذي يوثّق التكامل مع Citrix، أو منتج وصول ZTNA للتطبيقات غير Citrix.

كثير من المؤسسات تكتشف أن البوابة هي الدور الوحيد الذي يربطها فعلاً بـNetScaler، وأن موازنة الأحمال يمكن نقلها بسهولة.

## الخطوة الثانية: الاختيار حسب البيئة

| البيئة | الخيار الأقرب |
|---|---|
| مؤسسة كبيرة داخل مراكز بيانات | F5 BIG-IP لأنه الأقرب في الاتساع |
| فريق هندسي يفضّل الأتمتة والتكلفة الأقل | HAProxy أو NGINX مع الإعدادات في Git |
| مؤسسة متوسطة تفضّل الواجهة الرسومية | Kemp LoadMaster أو A10 Thunder |
| انتقال إلى السحابة | موازنات AWS وAzure وGoogle مع WAF المزوّد |
| الوصول عن بعد لتطبيقات غير Citrix | منتج ZTNA بدلاً من بوابة جديدة |

للخيار الأخير راجع [شرح الثقة الصفرية عملياً](/article/zero-trust-explained-practically).

## مثال بسيط على HAProxy

```text
frontend web_https
    bind :443 ssl crt /etc/haproxy/certs/site.pem alpn h2,http/1.1
    default_backend app_servers

backend app_servers
    balance roundrobin
    option httpchk GET /health
    server app1 10.0.10.11:8080 check
    server app2 10.0.10.12:8080 check
```

انقل الشهادات إلى المنصة الجديدة مع إبقائها تحت [مراقبة انتهاء الشهادات](/article/certificate-expiry-monitoring)، فنقل الشهادات من أكثر نقاط الفشل عند التحويل.

## خطوات الترحيل

1. صدّر الإعداد الحالي بالأمر `show ns runningConfig` واحصر كل خادم افتراضي ومجموعة خدمات وفحص صحة وسياسة وشهادة.
2. ترجم سياسات rewrite وresponder يدوياً، فلا يوجد محوّل تلقائي موثوق بين المصنّعين.
3. ابنِ فحوصات الصحة أولاً وتأكد منها قبل نقل أي حركة.
4. انقل تطبيقاً واحداً في كل مرة عبر DNS أو التوجيه، مع طريق رجوع سريع.
5. راجع قواعد الجدار الناري للعناوين الجديدة واحذف القديمة، كما في [مراجعة أخطاء الجدار الناري](/article/firewall-misconfigurations-audit).

## متى يكون البقاء هو الخيار الصحيح؟

إذا كانت البوابة محور بيئة Citrix لديكم فالبقاء منطقي، بشرط تحديث البرنامج الثابت باستمرار، ومتابعة نشرات الأمان، وقصر واجهات الإدارة على شبكة إدارية، وبعد أي ثغرة في البوابة تطبيق إرشادات إنهاء الجلسات النشطة وليس التحديث فقط.

## الأسئلة الشائعة

### ما أقرب بديل لـNetScaler؟

داخل مراكز البيانات F5 BIG-IP، ولموازنة الأحمال فقط HAProxy وNGINX.

### هل يمكن استبدال بوابة NetScaler لتطبيقات Citrix؟

نعم لكن الخيارات أقل: خدمة البوابة السحابية من Citrix أو F5 BIG-IP APM. اختبر حركة HDX/ICA بعناية.

### هل NetScaler هو نفسه Citrix ADC؟

نعم، تغيّر الاسم إلى Citrix ADC تقريباً في 2018 ثم عاد إلى NetScaler في 2023.

## المراجع

- [سجل CVE-2023-4966](https://www.cve.org/CVERecord?id=CVE-2023-4966)
- [سجل CVE-2025-5777](https://www.cve.org/CVERecord?id=CVE-2025-5777)
- [توثيق NetScaler](https://docs.netscaler.com/)
- [توثيق HAProxy](https://docs.haproxy.org/)
- [إرشادات CISA بشأن CitrixBleed](https://www.cisa.gov/news-events/cybersecurity-advisories/aa23-325a)
