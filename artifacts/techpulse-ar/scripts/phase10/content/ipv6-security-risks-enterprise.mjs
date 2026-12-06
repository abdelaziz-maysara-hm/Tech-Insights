import { body } from '../md.mjs';

export default {
  id: "art-p10-017",
  date: "2026-12-06",
  slug: "ipv6-security-risks-enterprise",
  heroFrom: "enterprise-network-security-guide",
  categoryId: "cybersecurity", subcategoryId: "network-security",
  tags: ["ipv6", "ra-guard", "dhcpv6", "icmpv6", "network-security"],
  domainIds: ["networking", "cybersecurity"], topicIds: ["network-security", "routing-switching"],
  contentType: "guide", vendorIds: [], productIds: [],
  title: {
    ar: "مخاطر أمان IPv6 في الشبكات التي تظن أنها IPv4 فقط",
    en: "IPv6 Security Risks in Networks That Think They Are IPv4-Only",
  },
  excerpt: {
    ar: "IPv6 يعمل على أجهزتك حتى لو لم تخطط له. أشهر مخاطره في المؤسسات: إعلانات الراوتر المزيفة، وقواعد الجدار الناري الناقصة، وICMPv6، والأنفاق، مع ضوابط عملية.",
    en: "IPv6 is running on your network whether you planned it or not. Rogue RAs and DHCPv6, firewall gaps, ICMPv6 filtering, tunnels and logging, with fixes.",
  },
  body: body("ipv6-security-risks-enterprise"),
};
