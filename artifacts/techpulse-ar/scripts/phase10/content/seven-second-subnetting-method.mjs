import { body } from '../md.mjs';

export default {
  id: "art-p10-015",
  date: "2026-12-06",
  slug: "seven-second-subnetting-method",
  heroFrom: "subnetting-cheat-sheet-cidr",
  categoryId: "howto", subcategoryId: "guides-tips",
  tags: ["subnetting", "cidr", "ipv4", "network-plus", "ccna"],
  domainIds: ["networking"], topicIds: ["routing-switching", "dhcp-ipam"],
  contentType: "how-to", vendorIds: [], productIds: [],
  title: {
    ar: "تقسيم الشبكات في سبع ثوانٍ: طريقة الجدول السريع مع أمثلة محلولة",
    en: "Seven-Second Subnetting: The Table Method with Worked Examples",
  },
  excerpt: {
    ar: "طريقة ذهنية سريعة لتقسيم شبكات IPv4 بجدول واحد وطرح بسيط، مع أمثلة محلولة لعنوان الشبكة والبث وعدد الأجهزة، وحدود الطريقة مع /31 والتجميع.",
    en: "A quick mental method for IPv4 subnetting: one small table, block sizes and simple subtraction, with worked examples and the cases where you still need binary.",
  },
  body: body("seven-second-subnetting-method"),
};
