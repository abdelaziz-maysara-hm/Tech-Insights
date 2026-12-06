import { body } from '../md.mjs';

export default {
  id: "art-p10-005",
  date: "2026-12-06",
  slug: "infoblox-netmri-alternatives",
  heroFrom: "syslog-server-setup-basics",
  categoryId: "cybersecurity", subcategoryId: "guides-tips",
  tags: ["netmri", "infoblox", "ncm", "network-automation", "config-backup"],
  domainIds: ["networking", "infrastructure"], topicIds: ["routing-switching", "network-troubleshooting"],
  contentType: "comparison", vendorIds: ["infoblox"], productIds: [],
  title: {
    ar: "بدائل Infoblox NetMRI بعد إعلان نهاية العمر: كيف تختار",
    en: "Infoblox NetMRI Alternatives: Planning the Move Before End of Life",
  },
  excerpt: {
    ar: "NetMRI يقترب من نهاية عمره في 2027. نقسّم وظائفه ونطابق كل وظيفة ببدائل مفتوحة المصدر وتجارية مثل Oxidized وrConfig وNetBrain وIP Fabric، مع خطوات الترحيل.",
    en: "NetMRI reaches end of life in April 2027. Map each of its jobs to open-source and commercial replacements, from Oxidized and rConfig to NetBrain and IP Fabric.",
  },
  body: body("infoblox-netmri-alternatives"),
};
