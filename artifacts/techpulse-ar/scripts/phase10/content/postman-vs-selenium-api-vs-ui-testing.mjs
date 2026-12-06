import { body } from '../md.mjs';

export default {
  id: "art-p10-008",
  date: "2026-12-06",
  slug: "postman-vs-selenium-api-vs-ui-testing",
  heroFrom: "api-rate-limiting-basics",
  categoryId: "technology", subcategoryId: "guides-tips",
  tags: ["postman", "selenium", "api-testing", "test-automation", "qa"],
  domainIds: ["troubleshooting"], topicIds: ["network-troubleshooting"],
  contentType: "comparison", vendorIds: [], productIds: [],
  title: {
    ar: "Postman أم Selenium؟ الفرق بين اختبار الواجهة البرمجية واختبار المتصفح",
    en: "Postman vs Selenium: API Testing and Browser Testing Are Different Jobs",
  },
  excerpt: {
    ar: "Postman يختبر واجهات API وSelenium يتحكم في المتصفح. متى تستخدم كلاً منهما، وكيف تجمعهما في هرم الاختبارات داخل CI، مع أمثلة كود لكل أداة.",
    en: "Postman checks APIs over HTTP; Selenium drives a real browser. Where each belongs in the test pyramid, how they run in CI, and short examples of both.",
  },
  body: body("postman-vs-selenium-api-vs-ui-testing"),
};
