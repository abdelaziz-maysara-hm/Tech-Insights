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
    en: "Kiwi CatTools Alternatives: Free Config Backups vs NCM",
  },
  excerpt: {
    ar: "متى يكفي تحديث CatTools ومتى يستحق الانتقال؟ مقارنة Oxidized وRANCID وrConfig وUnimus وNetmiko مع مثال Python لتنفيذ الأوامر وخطوات انتقال آمنة.",
    en: "Replacing Kiwi CatTools? Compare free Oxidized and RANCID for backups with SolarWinds NCM for managed change workflows, plus a migration checklist.",
  },
  body: body("kiwi-cattools-alternatives"),
};
