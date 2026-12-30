type Bilingual = { ar: string; en: string };

type ReferenceLink = { path: string; label: Bilingual };
type VendorReference = {
  text: Bilingual;
  source: string;
  checklist?: Bilingual[];
  links?: ReferenceLink[];
  comparisons?: string[];
};

export const vendorQuickReferences: Record<string, VendorReference> = {
  broadcom: {
    text: {
      ar: 'يساعد Symantec DLP على اكتشاف البيانات الحساسة ومراقبة نقلها وفق سياسات المؤسسة. قبل تطبيق سياسة جديدة، راجع أنواع البيانات والقنوات التي تغطيها، ثم اختبر الأحداث على بيانات اصطناعية بدلًا من الملفات الحساسة الفعلية.',
      en: 'Symantec DLP helps identify sensitive data and monitor its movement according to your organization’s policies. Before applying a new policy, check which data types and channels it covers, then test with synthetic records rather than real sensitive files.',
    },
    source: 'https://docs.broadcom.com/doc/data-loss-prevention-core-solution',
    checklist: [
      { ar: 'ابدأ بجرد أماكن تخزين البيانات ومسارات نقلها؛ فحماية الملفات المخزنة تختلف عن مراقبة البيانات التي تُنقل عبر الشبكة أو التي يستخدمها الموظفون على أجهزتهم. تحقق من قنوات الحماية المتاحة في حزمة DLP المنشورة لديك قبل افتراض أن كل قناة تخضع للمراقبة.', en: 'Start with a map of where sensitive records reside and where they travel. Finding exposed files in a repository is a different problem from inspecting information sent over a network or used on an endpoint. Confirm the channels covered by your deployed DLP components instead of assuming that every channel is monitored.' },
      { ar: 'صمّم سياسة تجريبية واحدة لبيانات محددة، مثل ملفات وهمية تحمل أرقام سجلات اصطناعية. سجّل حالات الكشف الصحيحة والخاطئة، وحدد من يراجع التنبيهات والمدة التي يحتاجها، ولا تفعّل إجراء المنع على نطاق واسع قبل التأكد من أن الاستثناءات المشروعة ومسار التصعيد يعملان.', en: 'Design one pilot policy around a clearly defined data class, for example dummy files containing synthetic record identifiers. Record true and false detections, assign an incident reviewer, and measure the review time. Before enabling blocking broadly, confirm business exceptions and the escalation process work as intended.' },
      { ar: 'عند مقارنة حلول DLP، اسأل عن نطاق التغطية الفعلي لكل قناة، وطريقة تصنيف البيانات ودقة الأحداث، وإمكان مراجعة السياسات وتطبيقها تدريجيًا. اختبر الحلول بمجموعة بيانات واحدة وقواعد متكافئة بدل مقارنة عدد التنبيهات وحده.', en: 'When comparing DLP deployments, evaluate actual channel coverage, classification quality, incident accuracy and the process for changing policy. Use the same test documents and equivalent business rules for every candidate; alert volume alone is not a measure of protection.' },
    ],
    links: [
      { path: '/article/data-loss-prevention-dlp-guide', label: { ar: 'دليل DLP: تغطية القنوات وتقليل ضوضاء التنبيهات', en: 'DLP guide: cover channels without alert fatigue' } },
      { path: '/comparison/microsoft-purview-vs-traditional-dlp-tools', label: { ar: 'مقارنة Microsoft Purview وأدوات DLP المستقلة', en: 'Compare Microsoft Purview with standalone DLP tools' } },
    ],
  },
  trellix: {
    text: {
      ar: 'يضم Trellix Endpoint Security وحدات لحماية الأجهزة، منها الحماية من التهديدات وجدار الحماية والتحكم في الويب. ابدأ بمراجعة الوحدات المفعّلة وسياسة كل وحدة، وجرّب أي تغيير على مجموعة صغيرة قبل تعميمه.',
      en: 'Trellix Endpoint Security includes modules such as Threat Prevention, Firewall and Web Control. Start by checking which modules are enabled and which policy applies to each. Pilot policy changes on a small group before rolling them out.',
    },
    source: 'https://docs.trellix.com/docs/what-is-installed-with-trellix-endpoint-security-ens-10-7-x',
    checklist: [
      { ar: 'ابدأ بتوثيق إصدار ENS ونظام التشغيل والوحدات المثبتة على مجموعات الأجهزة. في بيئة ePO يتيح تثبيت امتدادات المنتج إدارة السياسات والمهام، لكن وجود السياسة في لوحة الإدارة لا يثبت أن الجهاز تلقاها. تحقق من حالة الاتصال وتطبيق السياسة على عينة فعلية من الأجهزة.', en: 'Record the ENS release, operating system and installed modules for each endpoint group. In an ePO deployment, product extensions provide policy and task management, but the presence of a policy in the console does not establish that a client has received it. Confirm communication and policy enforcement on representative managed endpoints.' },
      { ar: 'قسّم الاختبار حسب الوحدة: افحص حالة تحديث محرك الحماية، وراجع قواعد جدار الحماية والأحداث المسجلة، وتحقق من سياسة التحكم في الويب وفق صلاحيات المستخدم. استخدم أنشطة اختبار آمنة وأعد الاختبار بعد تغييرات السياسة، مع تسجيل حالة الجهاز قبل التغيير وبعده.', en: 'Separate the health check by protection module: inspect the protection update status, review firewall rules and recorded events, and verify web policy behavior for the intended user role. Use benign test activity and record endpoint status before and after a policy change, so you can distinguish policy problems from deployment or connectivity problems.' },
      { ar: 'خطط لمجموعة تجريبية تشمل الأجهزة الحساسة للأداء والتطبيقات المهمة. قارن الأداء والأحداث وعمليات الاتصال قبل وبعد التعديل، وحدد معيار التراجع إلى الإعداد السابق إذا ظهر تأثير غير متوقع. راجع توافق الإصدارات رسميًا قبل ترقية مكونات ENS.', en: 'Include performance-sensitive workstations and key business software in a small pilot group. Compare performance, event reporting and client connectivity before and after the change, and agree when to roll back if unexpected disruption occurs. Check official compatibility guidance before changing ENS component versions.' },
    ],
    links: [
      { path: '/article/endpoint-vulnerability-management-guide', label: { ar: 'دليل حماية الأجهزة وإدارة تصحيحاتها', en: 'Endpoint hardening, EDR and patching guide' } },
      { path: '/article/how-edr-actually-works', label: { ar: 'كيف يعمل EDR وما الفرق عن مضاد الفيروسات؟', en: 'Understand how EDR differs from antivirus' } },
    ],
  },
  splunk: {
    text: {
      ar: 'يفهرس Splunk Enterprise السجلات والأحداث لتتمكن من البحث فيها وتحليلها. عند تقييمه بجانب Elastic أو Wazuh، جرّب نفس عينة السجلات وتحقق من سهولة البحث وتكلفة الاستيعاب ومتطلبات الاحتفاظ بالبيانات.',
      en: 'Splunk Enterprise indexes logs and events so you can search and analyze them. When comparing it with Elastic or Wazuh, use the same sample logs and check search usability, ingestion cost and retention requirements.',
    },
    source: 'https://help.splunk.com/en/splunk-enterprise/administer/manage-indexers-and-indexer-clusters/10.4/indexing-overview/indexers-in-a-distributed-deployment',
    checklist: [
      { ar: 'في البنية الموزعة يختلف دور Forwarder الذي يجمع البيانات ويرسلها عن Indexer الذي يعالج الأحداث ويخزنها، وعن Search Head الذي يدير عمليات البحث الموزعة. ابدأ بمخطط بسيط لمصدر السجل ومسار انتقاله حتى نتائج البحث، قبل مناقشة التوسع أو التجميع.', en: 'In a distributed Splunk deployment, forwarders collect and send data, indexers process and store events, and search heads coordinate searches across indexers. Draw the path from a representative log source to the search results before making decisions about scale or clustering.' },
      { ar: 'ابدأ بمصدرين معروفين من سجلات الأنظمة والشبكة. تأكد من وصول الأحداث ضمن الفترة المتوقعة، وصحة التوقيت والمنطقة الزمنية، ومن تمييز المضيف والمصدر ونوع المصدر. قارن عدد الأحداث قبل الإرسال وبعده ولا تعتمد على لوحة تنبيهات فارغة لإثبات أن التجميع يعمل.', en: 'Start onboarding with two known sources, such as system logs and firewall events. Check that events arrive within the expected delay, the timestamps and timezone are correct, and the host, source and source type distinguish each input. Compare source event counts with the searchable data; an empty alert dashboard does not establish collection health.' },
      { ar: 'لتقييم الاحتفاظ بالسجلات، سجّل حجم البيانات اليومي والفترة المطلوبة للاستجابة للحوادث، واختبر زمن البحث عن حدث معروف. عند المقارنة مع منصات أخرى، استخدم السيناريو نفسه ومجموعة البيانات ذاتها، واحسب التكلفة حسب نموذج الترخيص الفعلي وليس حجم السجلات وحده.', en: 'For retention planning, document daily data volume and the time window your incident response process needs, then measure the time to retrieve a known event. Compare other platforms with the same dataset and search scenario. Estimate costs using the actual commercial terms rather than assuming that log volume is the sole pricing factor.' },
    ],
    links: [
      { path: '/article/how-siem-actually-works', label: { ar: 'من السجلات الخام إلى تنبيه SIEM قابل للتحقيق', en: 'How a SIEM turns raw logs into useful alerts' } },
      { path: '/article/log-retention-siem-basics', label: { ar: 'تحديد سياسة الاحتفاظ بالسجلات', en: 'Plan log retention for investigation and recovery' } },
    ],
    comparisons: ['elastic-stack-elk-vs-splunk', 'splunk-vs-wazuh'],
  },
};
