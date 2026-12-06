import { body } from '../md.mjs';

export default {
  id: "art-p10-009",
  date: "2026-12-06",
  slug: "microsoft-sentinel-vs-sentinelone",
  heroFrom: "soc-incident-response-guide",
  categoryId: "cybersecurity", subcategoryId: "endpoint",
  tags: ["microsoft-sentinel", "sentinelone", "siem", "edr", "soc"],
  domainIds: ["cybersecurity"], topicIds: ["siem-soc", "endpoint-security"],
  contentType: "comparison", vendorIds: ["microsoft"], productIds: ["microsoft-sentinel"],
  title: {
    ar: "Microsoft Sentinel مقابل SentinelOne: نظام SIEM أم حماية أجهزة؟",
    en: "Microsoft Sentinel vs SentinelOne: A SIEM and an EDR, Not Rivals",
  },
  excerpt: {
    ar: "تشابه الاسمين يسبب لبساً: Sentinel خدمة SIEM وSOAR من مايكروسوفت، وSentinelOne منصة حماية أجهزة EDR. الفرق ومتى تحتاج كلاً منهما وكيف يعملان معاً.",
    en: "Similar names, different jobs: Microsoft Sentinel is a cloud SIEM and SOAR, SentinelOne is endpoint protection and EDR. When you need each, and using both.",
  },
  body: body("microsoft-sentinel-vs-sentinelone"),
};
