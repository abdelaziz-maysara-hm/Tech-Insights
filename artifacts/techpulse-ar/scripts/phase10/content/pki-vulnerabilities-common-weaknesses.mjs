import { body } from '../md.mjs';

export default {
  id: "art-p10-002",
  date: "2026-12-06",
  slug: "pki-vulnerabilities-common-weaknesses",
  heroFrom: "pki-certificate-authority-explained",
  categoryId: "cybersecurity", subcategoryId: "identity",
  tags: ["pki", "ad-cs", "certificates", "active-directory", "esc1"],
  domainIds: ["cybersecurity", "infrastructure"], topicIds: ["pki-certificates", "active-directory"],
  contentType: "guide", vendorIds: ["microsoft"], productIds: ["active-directory", "windows-server"],
  title: {
    ar: "ثغرات PKI الشائعة: من قوالب AD CS إلى قوائم الإبطال المنسية",
    en: "Common PKI Vulnerabilities: AD CS Templates, Weak Mapping and Revocation Gaps",
  },
  excerpt: {
    ar: "أشهر نقاط الضعف في البنية التحتية للشهادات وخدمات AD CS: قوالب ESC1، والربط الضعيف، وتمرير NTLM، وحماية جهة الإصدار، مع أدوات الفحص والعلاج.",
    en: "The PKI weaknesses assessments keep finding: ESC1-style templates, weak certificate mapping, NTLM relay to enrolment, an unprotected CA and broken revocation.",
  },
  body: body("pki-vulnerabilities-common-weaknesses"),
};
