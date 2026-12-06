تشابه الاسمين يسبب لبساً حقيقياً في الاجتماعات ونتائج البحث. **Microsoft Sentinel** خدمة سحابية من مايكروسوفت من نوع SIEM وSOAR: تجمع السجلات من كل الأنظمة وتربط بينها وتنفذ استجابات آلية. أما **SentinelOne** فشركة مستقلة منتجها الأساسي منصة Singularity لحماية الأجهزة الطرفية EDR/XDR، أي وكيل يُثبَّت على كل جهاز ليمنع التهديدات ويحقق فيها. المنتجان يحلان مشكلتين مختلفتين، وكثير من المؤسسات تستخدمهما معاً.

## باختصار: من يفعل ماذا؟

| | Microsoft Sentinel | SentinelOne |
|---|---|---|
| الفئة | SIEM + SOAR | حماية الأجهزة EDR/XDR |
| مصدر البيانات | سجلات من أنظمة كثيرة | وكيل على كل جهاز |
| لغة الاستعلام | KQL | لغة SentinelOne الخاصة |
| هل يوقف برمجية خبيثة على حاسوب؟ | ليس بنفسه | نعم على الجهاز نفسه |
| نموذج التسعير الغالب | حسب حجم البيانات المستوعبة والاحتفاظ | حسب عدد الأجهزة والفئة |

راجع الأسعار الحالية في صفحات المصنّعين لأنها تتغير.

## Microsoft Sentinel بالتفصيل

يستقبل Sentinel السجلات من Microsoft 365 وEntra ID وAzure والجدران النارية وsyslog في لينكس والسحب الأخرى عبر موصلات البيانات. يكتشف التهديدات بقواعد تحليل مكتوبة بلغة KQL ومحتوى جاهز من Content hub، ويجمع التنبيهات في حوادث، وينفذ الاستجابة عبر playbooks مبنية على Logic Apps.

ملاحظة مهمة: الخدمة تنتقل إلى بوابة Microsoft Defender، وأعلنت مايكروسوفت أن دعمها في بوابة Azure ينتهي بعد 31 مارس 2027. إذا كنتم تبدأون الآن فابدأوا من بوابة Defender.

## SentinelOne بالتفصيل

وكيل على ويندوز وmacOS ولينكس وأحمال السحابة، يمنع ويكتشف السلوك المشبوه على الجهاز، مع إمكانية التراجع عن التغييرات على أنظمة ويندوز المدعومة. يعطي المحلل شجرة العمليات والخط الزمني وأدوات الاستجابة عن بعد مثل عزل الجهاز. وتوسعت المنصة لتشمل الهوية والسحابة ومنتج SIEM خاصاً بها ومساعد Purple AI.

## متى تختار ماذا؟

- **تحتاج حماية للأجهزة:** Sentinel لا يغني عن EDR. قارن SentinelOne مع Defender for Endpoint وغيره في [مقارنة Microsoft Defender وSentinelOne](/comparison/microsoft-defender-vs-sentinelone).
- **تحتاج SIEM:** وكيل SentinelOne وحده لا يجمع سجلات الجدار الناري والـVPN وتطبيقات SaaS. راجع [دليل الاستجابة للحوادث في SOC](/article/soc-incident-response-guide).
- **تستخدم الاثنين:** ثبّت حل SentinelOne من Content hub في Sentinel لتظهر تنبيهات الأجهزة بجانب أحداث الهوية والشبكة، ثم اكتب قواعد ربط، مثل اكتشاف من SentinelOne على جهاز يتبعه دخول خطر من نفس المستخدم.

## أسئلة قبل الشراء

1. ما السجلات التي يجب الاحتفاظ بها، ولأي مدة، وكم تكلف؟
2. ما الأجهزة وأنظمة التشغيل المطلوب حمايتها، بما فيها الخوادم ولينكس؟
3. من يتعامل مع التنبيهات خارج أوقات العمل: فريقنا أم مزود خدمة مُدارة؟
4. كيف ستُربط الاكتشافات بإطار MITRE ATT&CK؟ يساعد في ذلك مقال [تحويل ATT&CK إلى اكتشافات](/article/mitre-attack-to-detections).

## الأسئلة الشائعة

### هل Microsoft Sentinel هو SentinelOne؟

لا. الأول خدمة SIEM وSOAR سحابية من مايكروسوفت، والثاني شركة أمن مستقلة معروفة بحماية الأجهزة الطرفية.

### هل يغني SentinelOne عن SIEM؟

تبيع SentinelOne منتج SIEM، لكن وكيل الأجهزة وحده لا يجمع سجلات الجدران النارية ومزودي الهوية. القرار يعتمد على البيانات التي تحتاج تجميعها.

### هل يتضمن Sentinel حماية للأجهزة؟

لا، هو يجمع التنبيهات ويربطها. الحماية تأتي من EDR مثل Defender for Endpoint أو SentinelOne.

## المراجع

- [Microsoft Learn: ما هو Microsoft Sentinel](https://learn.microsoft.com/en-us/azure/sentinel/overview)
- [Microsoft Learn: Sentinel في بوابة Defender](https://learn.microsoft.com/en-us/azure/sentinel/microsoft-sentinel-defender-portal)
- [Microsoft Learn: إدارة محتوى Content hub](https://learn.microsoft.com/en-us/azure/sentinel/sentinel-solutions-deploy)
- [منصة SentinelOne Singularity](https://www.sentinelone.com/platform/)
- [MITRE ATT&CK](https://attack.mitre.org/)
