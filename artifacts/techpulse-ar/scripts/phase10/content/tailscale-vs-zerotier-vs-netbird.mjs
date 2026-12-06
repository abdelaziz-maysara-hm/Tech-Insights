import { body } from '../md.mjs';

export default {
  id: "art-p10-010",
  date: "2026-12-06",
  slug: "tailscale-vs-zerotier-vs-netbird",
  heroFrom: "vpn-basics-what-it-does",
  categoryId: "cybersecurity", subcategoryId: "vpn-remote",
  tags: ["tailscale", "zerotier", "netbird", "wireguard", "mesh-vpn"],
  domainIds: ["networking", "cybersecurity"], topicIds: ["vpn", "zero-trust"],
  contentType: "comparison", vendorIds: [], productIds: [],
  title: {
    ar: "Tailscale وZeroTier وNetBird: مقارنة شبكات VPN الشبكية والاستضافة الذاتية",
    en: "Tailscale vs ZeroTier vs NetBird: Protocols, Self-Hosting and Licences",
  },
  excerpt: {
    ar: "ثلاث أدوات لبناء شبكة خاصة بين الأجهزة: الفرق في البروتوكول والطبقة وخادم التحكم والرخص، ومتى تختار كل واحدة، مع نقاط أمان مشتركة.",
    en: "Three ways to build a private overlay network: WireGuard or Layer 2, hosted or self-hosted control, open-source licences, and access rules compared.",
  },
  body: body("tailscale-vs-zerotier-vs-netbird"),
};
