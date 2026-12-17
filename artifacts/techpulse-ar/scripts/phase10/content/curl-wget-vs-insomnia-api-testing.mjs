import { body } from '../md.mjs';

export default {
  id: "art-p10-004",
  date: "2026-12-06",
  slug: "curl-wget-vs-insomnia-api-testing",
  heroFrom: "api-rate-limiting-basics",
  categoryId: "technology", subcategoryId: "guides-tips",
  tags: ["curl", "wget", "insomnia", "api", "http"],
  domainIds: ["networking", "troubleshooting"], topicIds: ["network-troubleshooting", "linux"],
  contentType: "comparison", vendorIds: [], productIds: [],
  title: {
    ar: "curl وwget أم Insomnia؟ متى تستخدم كل أداة لاختبار واجهات API",
    en: "curl vs wget vs Insomnia: API Requests or Downloads?",
  },
  excerpt: {
    ar: "مقارنة عملية بين curl وwget وبرنامج Insomnia: ما تتميز به كل أداة، وأوامر curl المفيدة لقياس زمن الطلب، وكيف تنقل الطلبات بين سطر الأوامر والواجهة.",
    en: "Use curl for scripted HTTP requests, Insomnia for saved API requests, and wget for downloads. See a JSON example and how to move it between curl and Insomnia.",
  },
  body: body("curl-wget-vs-insomnia-api-testing"),
};
