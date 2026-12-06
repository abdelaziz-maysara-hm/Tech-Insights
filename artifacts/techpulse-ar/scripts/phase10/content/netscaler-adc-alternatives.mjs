import { body } from '../md.mjs';

export default {
  id: "art-p10-007",
  date: "2026-12-06",
  slug: "netscaler-adc-alternatives",
  heroFrom: "enterprise-network-security-guide",
  categoryId: "cybersecurity", subcategoryId: "network-security",
  tags: ["netscaler", "citrix-adc", "load-balancer", "haproxy", "f5"],
  domainIds: ["networking", "infrastructure"], topicIds: ["load-balancing", "network-security"],
  contentType: "comparison", vendorIds: ["f5"], productIds: [],
  title: {
    ar: "بدائل NetScaler: كيف تستبدل موازن الأحمال والبوابة دور بدور",
    en: "NetScaler Alternatives: Replacing the ADC, WAF and Gateway Role by Role",
  },
  excerpt: {
    ar: "NetScaler يجمع موازنة الأحمال وTLS وGSLB وWAF والبوابة. نفصل الأدوار ونقارن F5 وHAProxy وNGINX وKemp والخيارات السحابية، مع خطوات ترحيل عملية.",
    en: "NetScaler bundles load balancing, TLS offload, GSLB, WAF and the Citrix Gateway. Split the roles and compare F5, HAProxy, NGINX, Kemp and cloud options.",
  },
  body: body("netscaler-adc-alternatives"),
};
