import { body } from '../md.mjs';

export default {
  id: "art-p10-003",
  date: "2026-12-06",
  slug: "pki-health-check-checklist",
  heroFrom: "certificate-expiry-monitoring",
  categoryId: "cybersecurity", subcategoryId: "guides-tips",
  tags: ["pki", "ad-cs", "certutil", "crl", "health-check"],
  domainIds: ["cybersecurity", "infrastructure"], topicIds: ["pki-certificates", "windows-server"],
  contentType: "how-to", vendorIds: ["microsoft"], productIds: ["windows-server"],
  title: {
    ar: "فحص صحة PKI: قائمة مراجعة دورية لخدمات شهادات AD CS",
    en: "PKI Health Check: A Quarterly Checklist for AD CS and Internal CAs",
  },
  excerpt: {
    ar: "خمسة فحوصات دورية للبنية التحتية للشهادات: السلسلة وقوائم الإبطال، والقوالب، والشهادات الصادرة، والمفاتيح، والنسخ الاحتياطي، مع أوامر certutil جاهزة.",
    en: "Five checks to run every quarter on an internal PKI: chain and CRL reachability, templates, issued certificates, keys and algorithms, and tested backups.",
  },
  body: body("pki-health-check-checklist"),
};
