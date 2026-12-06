import { body } from '../md.mjs';

export default {
  id: "art-p10-011",
  date: "2026-12-06",
  slug: "disable-ntlm-windows-migration-guide",
  heroFrom: "kerberos-authentication-explained",
  categoryId: "windows", subcategoryId: "guides-tips",
  tags: ["ntlm", "kerberos", "active-directory", "windows-server", "authentication"],
  domainIds: ["infrastructure", "cybersecurity"], topicIds: ["active-directory", "iam-pam"],
  contentType: "how-to", vendorIds: ["microsoft"], productIds: ["active-directory", "windows-server"],
  title: {
    ar: "تعطيل NTLM في ويندوز: خطة تدقيق وانتقال إلى Kerberos قبل التعطيل الافتراضي",
    en: "Disabling NTLM: An Audit-First Migration Plan Before Windows Turns It Off",
  },
  excerpt: {
    ar: "مايكروسوفت ستعطّل NTLM افتراضياً في الإصدار الرئيسي القادم. كيف تكتشف من يستخدمه ولماذا، وتصلح أسباب الرجوع إليه، ثم تحظره على مراحل دون أعطال.",
    en: "Microsoft plans to disable NTLM by default in the next major Windows release. Find who still uses it and why, fix the root causes, then block it in rings.",
  },
  body: body("disable-ntlm-windows-migration-guide"),
};
