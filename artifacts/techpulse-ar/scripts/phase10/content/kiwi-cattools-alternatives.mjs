import { body } from '../md.mjs';

export default {
  id: "art-p10-006",
  date: "2026-12-06",
  slug: "kiwi-cattools-alternatives",
  heroFrom: "syslog-server-setup-basics",
  categoryId: "cybersecurity", subcategoryId: "guides-tips",
  tags: ["cattools", "network-automation", "config-backup", "oxidized", "netmiko"],
  domainIds: ["networking", "infrastructure"], topicIds: ["routing-switching", "network-troubleshooting"],
  contentType: "comparison", vendorIds: [], productIds: [],
  title: {
    ar: "بدائل Kiwi CatTools: نسخ إعدادات الشبكة في Git وأتمتة الأوامر",
    en: "Kiwi CatTools Alternatives: Config Backups in Git and Scripted Changes",
  },
  excerpt: {
    ar: "متى يكفي تحديث CatTools ومتى يستحق الانتقال؟ مقارنة Oxidized وRANCID وrConfig وUnimus وNetmiko مع مثال Python لتنفيذ الأوامر وخطوات انتقال آمنة.",
    en: "When upgrading CatTools is enough and when to move: Oxidized, RANCID, rConfig, Unimus and Python/Netmiko compared, with a Git-backed backup example.",
  },
  body: body("kiwi-cattools-alternatives"),
};
