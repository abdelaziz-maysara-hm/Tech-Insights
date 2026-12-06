import { body } from '../md.mjs';

export default {
  id: "art-p10-018",
  date: "2026-12-06",
  slug: "wpa3-enterprise-vs-wpa2-enterprise",
  heroFrom: "802-1x-certificate-authentication",
  categoryId: "cybersecurity", subcategoryId: "network-security",
  tags: ["wpa3", "wpa2", "802.1x", "wifi-security", "eap-tls"],
  domainIds: ["networking", "cybersecurity"], topicIds: ["wireless", "nac"],
  contentType: "comparison", vendorIds: [], productIds: [],
  title: {
    ar: "WPA3-Enterprise مقابل WPA2-Enterprise: ما الذي يتغير فعلاً في Wi-Fi الشركات",
    en: "WPA3-Enterprise vs WPA2-Enterprise: What Actually Changes on Corporate Wi-Fi",
  },
  excerpt: {
    ar: "ما الذي يضيفه WPA3-Enterprise: حماية إطارات الإدارة إلزامية، وثلاثة أوضاع، وشرط نطاق 6 جيجاهرتز، ولماذا يبقى التحقق من شهادة الخادم أهم إصلاح.",
    en: "What WPA3-Enterprise adds over WPA2: mandatory PMF, three modes, the 6 GHz rule, and why server certificate validation is still the fix that matters most.",
  },
  body: body("wpa3-enterprise-vs-wpa2-enterprise"),
};
