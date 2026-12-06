import { body } from '../md.mjs';

export default {
  id: "art-p10-019",
  date: "2026-12-06",
  slug: "prompt-injection-llm-security-soc",
  heroFrom: "soc-incident-response-guide",
  categoryId: "cybersecurity", subcategoryId: "concepts",
  tags: ["prompt-injection", "llm-security", "ai-security", "soc", "owasp"],
  domainIds: ["cybersecurity"], topicIds: ["siem-soc", "threat-detection"],
  contentType: "guide", vendorIds: [], productIds: [],
  title: {
    ar: "حقن الأوامر في نماذج اللغة: دليل فرق SOC للحماية والاكتشاف",
    en: "Prompt Injection for SOC Teams: Protecting AI Assistants and Detecting Abuse",
  },
  excerpt: {
    ar: "حقن الأوامر هو الخطر الأول في قائمة OWASP لتطبيقات نماذج اللغة. كيف يهدد مساعدات SOC ووكلاء الذكاء الاصطناعي، وما الضوابط والسجلات التي تقلل الأثر فعلاً.",
    en: "Prompt injection tops the OWASP LLM Top 10. How it threatens SOC assistants and AI agents, and the controls, logs and detections that actually limit the damage.",
  },
  body: body("prompt-injection-llm-security-soc"),
};
