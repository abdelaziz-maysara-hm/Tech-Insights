import { body } from '../md.mjs';

export default {
  id: "art-p10-012",
  date: "2026-12-06",
  slug: "passkeys-fido2-enterprise-rollout",
  heroFrom: "2fa-practical-guide",
  categoryId: "cybersecurity", subcategoryId: "identity",
  tags: ["passkeys", "fido2", "webauthn", "mfa", "entra-id"],
  domainIds: ["cybersecurity"], topicIds: ["iam-pam", "zero-trust"],
  contentType: "guide", vendorIds: ["microsoft"], productIds: [],
  title: {
    ar: "مفاتيح المرور وFIDO2 في المؤسسات: متزامنة أم مرتبطة بجهاز وخطة تطبيق",
    en: "Passkeys and FIDO2 at Work: Synced vs Device-Bound and a Safe Rollout",
  },
  excerpt: {
    ar: "مفاتيح المرور تقاوم التصيد لأنها مرتبطة بنطاق الموقع. الفرق بين المتزامنة والمرتبطة بجهاز، وموقف NIST، وخطة تطبيق تبدأ بالتسجيل والاسترداد.",
    en: "Passkeys resist phishing because they are bound to the real site. Synced vs device-bound, what NIST SP 800-63B-4 allows, and a rollout built on recovery.",
  },
  body: body("passkeys-fido2-enterprise-rollout"),
};
