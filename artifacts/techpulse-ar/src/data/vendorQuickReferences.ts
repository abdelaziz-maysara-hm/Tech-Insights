type Bilingual = { ar: string; en: string };

export const vendorQuickReferences: Record<string, { text: Bilingual; source: string; comparisons?: string[] }> = {
  broadcom: {
    text: {
      ar: 'يساعد Symantec DLP على اكتشاف البيانات الحساسة ومراقبة نقلها وفق سياسات المؤسسة. قبل تطبيق سياسة جديدة، راجع أنواع البيانات والقنوات التي تغطيها، ثم اختبر الأحداث على بيانات اصطناعية بدلًا من الملفات الحساسة الفعلية.',
      en: 'Symantec DLP helps identify sensitive data and monitor its movement according to your organization’s policies. Before applying a new policy, check which data types and channels it covers, then test with synthetic records rather than real sensitive files.',
    },
    source: 'https://docs.broadcom.com/doc/data-loss-prevention-core-solution',
  },
  trellix: {
    text: {
      ar: 'يضم Trellix Endpoint Security وحدات لحماية الأجهزة، منها الحماية من التهديدات وجدار الحماية والتحكم في الويب. ابدأ بمراجعة الوحدات المفعّلة وسياسة كل وحدة، وجرّب أي تغيير على مجموعة صغيرة قبل تعميمه.',
      en: 'Trellix Endpoint Security includes modules such as Threat Prevention, Firewall and Web Control. Start by checking which modules are enabled and which policy applies to each. Pilot policy changes on a small group before rolling them out.',
    },
    source: 'https://docs.trellix.com/docs/overview-of-trellix-endpoint-security-ens',
  },
  splunk: {
    text: {
      ar: 'يفهرس Splunk Enterprise السجلات والأحداث لتتمكن من البحث فيها وتحليلها. عند تقييمه بجانب Elastic أو Wazuh، جرّب نفس عينة السجلات وتحقق من سهولة البحث وتكلفة الاستيعاب ومتطلبات الاحتفاظ بالبيانات.',
      en: 'Splunk Enterprise indexes logs and events so you can search and analyze them. When comparing it with Elastic or Wazuh, use the same sample logs and check search usability, ingestion cost and retention requirements.',
    },
    source: 'https://help.splunk.com/en/splunk-enterprise/get-started/overview/10.0/about-splunk-enterprise/about-splunk-enterprise',
    comparisons: ['elastic-stack-elk-vs-splunk', 'splunk-vs-wazuh'],
  },
};
