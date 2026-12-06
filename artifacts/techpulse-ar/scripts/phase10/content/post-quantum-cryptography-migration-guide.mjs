import { body } from '../md.mjs';

export default {
  id: "art-p10-001",
  date: "2026-12-06",
  slug: "post-quantum-cryptography-migration-guide",
  heroFrom: "tls-handshake-explained",
  categoryId: "cybersecurity", subcategoryId: "concepts",
  tags: ["post-quantum", "ml-kem", "ml-dsa", "tls", "pki", "nist"],
  domainIds: ["cybersecurity"], topicIds: ["pki-certificates", "network-security"],
  contentType: "guide", vendorIds: [], productIds: [],
  title: {
    ar: "التشفير ما بعد الكمّي: خطة انتقال عملية مع ML-KEM وTLS الهجين",
    en: "Post-Quantum Cryptography Migration: A Practical Plan for IT Teams",
  },
  excerpt: {
    ar: "ما الذي غيّرته معايير NIST FIPS 203 و204 و205، ولماذا نبدأ بتبادل المفاتيح الهجين X25519MLKEM768 في TLS، وخطة من خمس خطوات للجرد والاختبار.",
    en: "What FIPS 203, 204 and 205 changed, why hybrid X25519MLKEM768 key exchange comes before certificates, and a step-by-step inventory and testing plan.",
  },
  body: body("post-quantum-cryptography-migration-guide"),
};
