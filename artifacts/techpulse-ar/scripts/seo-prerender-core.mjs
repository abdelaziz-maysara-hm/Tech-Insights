/**
 * Build-time static SEO HTML injection for GitHub Pages (Phase 6A).
 * Sitemap-driven route materialization with route-specific metadata.
 * Not SSR — React hydrates from the Vite SPA shell.
 */
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gitItemLastmodMap, maxDate, parseIsoDate } from './sitemap-core.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');

// Keep the static page title in sync with the Apps catalogue.
const desktopProgramMeta = JSON.parse(readFileSync(new URL('../src/content/desktop-program.json', import.meta.url), 'utf8'));
const desktopToolCount = desktopProgramMeta.toolCount;
const desktopVersion = desktopProgramMeta.version;

export const SITE = {
  name: 'NetSec Atlas',
  url: 'https://netsecatlas.com',
  taglineEn: 'Practical Network, Security & IT Knowledge',
  taglineAr: 'معرفة عملية في الشبكات والأمن وتقنية المعلومات',
  descriptionEn:
    'Practical network, security and IT knowledge for cybersecurity professionals, network engineers, system administrators and infrastructure teams. Troubleshooting, guides, comparisons and professional tools.',
  descriptionAr:
    'معرفة عملية في الشبكات والأمن وتقنية المعلومات لمتخصصي الأمن السيبراني ومهندسي الشبكات ومسؤولي الأنظمة وفرق البنية التحتية. استكشاف الأعطال، أدلة عملية، مقارنات وأدوات احترافية.',
  defaultAuthorEn: 'NetSec Atlas',
  defaultAuthorAr: 'NetSec Atlas',
  organization: { name: 'NetSec Atlas', url: 'https://netsecatlas.com' },
};

const SECTION_META = {
  '/': {
    title: { ar: SITE.name, en: SITE.name },
    description: { ar: SITE.descriptionAr, en: SITE.descriptionEn },
  },
  '/articles': {
    title: { ar: 'المقالات', en: 'Articles' },
    description: {
      ar: 'مقالات عملية في الشبكات والأمن وتقنية المعلومات.',
      en: 'Practical articles on networking, security and IT.',
    },
  },
  '/comparisons': {
    title: { ar: 'مقارنات', en: 'Comparisons' },
    description: {
      ar: 'مقارنات احترافية بين حلول وتقنيات الشبكات والأمن.',
      en: 'Professional comparisons of network and security solutions.',
    },
  },
  '/troubleshooting': {
    title: { ar: 'استكشاف الأخطاء وإصلاحها', en: 'Troubleshooting' },
    description: {
      ar: 'حلول عملية لمشاكل الشبكات والأمن والأنظمة.',
      en: 'Practical fixes for network, security and systems problems.',
    },
  },
  '/guides': {
    title: { ar: 'أدلة', en: 'Guides' },
    description: {
      ar: 'أدلة عملية لتكوين وتشغيل تقنيات الشبكات والأمن.',
      en: 'Practical guides for configuring and operating network and security technologies.',
    },
  },
  '/tools': {
    title: { ar: 'برامج ويندوز مجانية حسب الفئة', en: 'Free Windows Programs by Category' },
    description: {
      ar: 'تصفّح برامج ويندوز المجانية للشبكات والأمان، وملفات PDF والصور، وتصوير الشاشة والتسجيل والحافظة. لكل برنامج صفحة وتنزيل مباشر.',
      en: 'Browse free Windows programs for network and security, PDF and images, screen capture, recording, and the clipboard. Each app has a detail page and a direct download.',
    },
  },
  '/tools/netsec-atlas-tools': {
    title: {
      ar: `NetSec Atlas Tools — تنزيل لويندوز (${desktopToolCount} أداة)`,
      en: `NetSec Atlas Tools — Windows download (${desktopToolCount} tools)`,
    },
    description: {
      ar: `نزّل NetSec Atlas Tools ${desktopVersion} مجانًا: ${desktopToolCount} أداة للشبكات والأمان لويندوز x64 وARM64، بدون تثبيت.`,
      en: `Download NetSec Atlas Tools ${desktopVersion} free: ${desktopToolCount} network and security tools for Windows x64 and ARM64, no installation.`,
    },
  },
  '/alternatives': {
    title: { ar: 'بدائل المنتجات', en: 'Product Alternatives' },
    description: {
      ar: 'بدائل عملية للمنتجات الشائعة في الشبكات والأمن.',
      en: 'Practical alternatives to popular network and security products.',
    },
  },
  '/vendors': {
    title: { ar: 'الموردون', en: 'Vendors' },
    description: {
      ar: 'موردو حلول الشبكات والأمن المؤسسية ومنتجاتهم.',
      en: 'Enterprise network and security vendors and their products.',
    },
  },
  '/categories': {
    title: { ar: 'الأقسام', en: 'Categories' },
    description: {
      ar: 'تصفح المحتوى حسب الأقسام التقنية.',
      en: 'Browse content by technical categories.',
    },
  },
  '/videos': {
    title: { ar: 'مكتبة الفيديو: قوائم تشغيل في الشبكات والأمن', en: 'Video Library: Network & Security Playlists' },
    description: {
      ar: 'قوائم تشغيل مرتبة حسب مسارات التعلم في جدران الحماية والشبكات وSOC والهوية وأمن البريد، مع ملخصات وملاحظات ومقالات مرتبطة.',
      en: 'Playlists ordered as learning tracks for firewalls, networking, SOC, identity and email security, with summaries, notes and related articles.',
    },
  },
  '/search': {
    title: { ar: 'بحث', en: 'Search' },
    description: {
      ar: 'ابحث في معرفة NetSec Atlas العملية.',
      en: 'Search NetSec Atlas practical knowledge.',
    },
  },
};

export function escapeHtml(value) {
  return String(value ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

export function escapeAttr(value) {
  return escapeHtml(value).replaceAll('`', '&#96;');
}

export function safeJsonLd(data) {
  return JSON.stringify(data)
    .replaceAll('<', '\\u003c')
    .replaceAll('>', '\\u003e')
    .replaceAll('&', '\\u0026');
}

export function pickLocalized(field, lang) {
  if (field == null) return '';
  if (typeof field === 'string') return field;
  if (typeof field === 'object') {
    const value = field[lang] ?? field.en ?? field.ar ?? '';
    return typeof value === 'string' ? value : '';
  }
  return '';
}

function loadJson(relativePath) {
  try {
    const value = JSON.parse(readFileSync(join(root, relativePath), 'utf8'));
    return Array.isArray(value) ? value : [];
  } catch {
    return [];
  }
}

function loadRedirects() {
  try {
    return JSON.parse(readFileSync(join(root, 'src/config/content-redirects.json'), 'utf8')).redirects || {};
  } catch {
    return {};
  }
}

function loadPolicy() {
  try {
    return JSON.parse(readFileSync(join(root, 'src/config/hreflang-policy.json'), 'utf8'));
  } catch {
    return { reviewedContentRoutes: [], eligibleDiscoveryRoutes: [] };
  }
}

export function parseTaxonomyDefs(source) {
  const items = [];
  const blockRe =
    /\{\s*id:\s*'([^']+)',\s*(?:shortLabel:[\s\S]*?,)?\s*label:\s*\{\s*ar:\s*'((?:\\'|[^'])*)'\s*,\s*en:\s*'((?:\\'|[^'])*)'\s*\}([\s\S]*?)(?=\n  \{|\n\];)/g;
  let match;
  while ((match = blockRe.exec(source))) {
    const id = match[1];
    const ar = match[2].replaceAll("\\'", "'");
    const en = match[3].replaceAll("\\'", "'");
    let description = { ar: '', en: '' };
    const tail = match[4] || '';
    const descMatch = tail.match(
      /description:\s*\{[\s\S]*?ar:\s*'([^']*)'[\s\S]*?en:\s*'([^']*)'/,
    );
    if (descMatch) {
      description = { ar: descMatch[1], en: descMatch[2] };
    }
    items.push({ id, label: { ar, en }, description });
  }
  const seen = new Set();
  return items.filter((item) => {
    if (seen.has(item.id)) return false;
    seen.add(item.id);
    return true;
  });
}

/** Topics are one-line entries: { id, domainId, label: { ar, en } }. */
export function parseTopicDefs(source) {
  const items = [];
  const re =
    /\{\s*id:\s*'([^']+)',\s*domainId:\s*'[^']*',\s*label:\s*\{\s*ar:\s*'((?:\\'|[^'])*)'\s*,\s*en:\s*'((?:\\'|[^'])*)'\s*\}/g;
  let match;
  while ((match = re.exec(source))) {
    items.push({
      id: match[1],
      label: { ar: match[2].replaceAll("\\'", "'"), en: match[3].replaceAll("\\'", "'") },
    });
  }
  return items;
}

function desktopToolAnchor(englishName) {
  return String(englishName)
    .toLowerCase()
    .replace(/&/g, 'and')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '');
}

export function loadContentIndexes() {
  const articles = loadJson('src/content/articles.json');
  const comparisons = loadJson('src/content/comparisons.json');
  const pages = loadJson('src/content/pages.json');
  const webTools = loadJson('src/content/web-tools.json');
  const alternatives = loadJson('src/content/alternatives.json');
  let desktopProgram = null;
  try {
    desktopProgram = JSON.parse(readFileSync(join(root, 'src/content/desktop-program.json'), 'utf8'));
  } catch {}
  let desktopToolPages = {};
  try {
    desktopToolPages = JSON.parse(readFileSync(join(root, 'src/content/desktop-tool-pages.json'), 'utf8')).tools || {};
  } catch {
    desktopToolPages = {};
  }
  let standalonePrograms = [];
  try {
    standalonePrograms = JSON.parse(readFileSync(join(root, 'src/content/standalone-programs.json'), 'utf8')).programs || [];
  } catch {
    standalonePrograms = [];
  }
  const standaloneTools = standalonePrograms.filter((p) => p?.id).map((p) => {
    const firstShot = Array.isArray(p.screenshots) ? p.screenshots[0] : undefined;
    return {
      id: p.id,
      slug: p.id,
      title: p.title,
      summary: p.summary,
      about: p.about,
      howto: p.howto || { ar: [], en: [] },
      metaDescription: p.summary,
      intro: p.about,
      features: p.features,
      limitations: p.limitations,
      notes: p.limitations,
      faq: p.faq || { ar: [], en: [] },
      screenshot: firstShot,
      download: p.download,
      sums: p.sums,
      sha256: p.sha256,
      filename: p.filename,
      version: p.version,
      operatingSystem: p.operatingSystem,
      processorRequirements: p.processorRequirements,
      requirements: p.requirements,
      license: p.license,
      repo: p.repo,
      standalone: true,
    };
  });
  const desktopTools = (desktopProgram?.categories || []).flatMap((cat) =>
    (cat.tools || [])
      .filter((tool) => tool?.id)
      .map((tool) => {
        const copy = desktopToolPages[tool.id] || {};
        const about = copy.about || { ar: tool.dar, en: tool.den };
        return {
          id: tool.id,
          slug: tool.id,
          title: { ar: tool.ar, en: tool.en },
          metaTitle: copy.seo?.title,
          summary: { ar: tool.dar, en: tool.den },
          about,
          howto: copy.howto || { ar: [], en: [] },
          metaDescription: copy.seo?.description || about,
          intro: about,
          topics: copy.topics || [],
          screenshot: copy.screenshot,
          categoryId: cat.id,
          categoryTitle: cat.title,
        };
      }),
  );
  const videos = loadJson('src/content/videos.json');
  const playlists = loadJson('src/content/video-playlists.json');
  const policy = loadPolicy();
  let vendors = [];
  let domains = [];
  let topics = [];
  try {
    topics = parseTopicDefs(readFileSync(join(root, 'src/data/taxonomy/topics.ts'), 'utf8'));
  } catch {}
  let taxonomySeo = null;
  try {
    taxonomySeo = JSON.parse(readFileSync(join(root, 'src/content/taxonomy-seo.json'), 'utf8'));
  } catch {}
  try {
    vendors = parseTaxonomyDefs(readFileSync(join(root, 'src/data/taxonomy/vendors.ts'), 'utf8'));
  } catch {}
  try {
    domains = parseTaxonomyDefs(readFileSync(join(root, 'src/data/taxonomy/domains.ts'), 'utf8'));
  } catch {}
  return {
    articlesBySlug: new Map(articles.map((a) => [a.slug, a])),
    comparisonsBySlug: new Map(comparisons.map((c) => [c.slug, c])),
    pagesBySlug: new Map(pages.map((p) => [p.slug, p])),
    toolsBySlug: new Map([
      ...webTools.filter((t) => t?.slug).map((t) => [t.slug, t]),
      ...desktopTools.map((t) => [t.slug, t]),
      ...standaloneTools.map((t) => [t.slug, t]),
    ]),
    desktopTools,
    standalonePrograms,
    standaloneTools,
    alternativesBySlug: new Map(alternatives.map((t) => [t.slug, t])),
    desktopProgram,
    desktopToolsByAnchor: new Map(
      (desktopProgram?.categories || []).flatMap((cat) =>
        (cat.tools || []).map((tool) => [desktopToolAnchor(tool.en), { ar: tool.ar, en: tool.en }]),
      ),
    ),
    videosBySlug: new Map(videos.map((v) => [v.slug, v])),
    playlistsBySlug: new Map(playlists.map((p) => [p.slug, p])),
    videos,
    playlists,
    redirects: loadRedirects(),
    vendorsById: new Map(vendors.map((v) => [v.id, v])),
    domainsById: new Map(domains.map((d) => [d.id, d])),
    topicsById: new Map(topics.map((t) => [t.id, t])),
    taxonomySeo,
    reviewedContentRoutes: new Set(policy.reviewedContentRoutes || []),
    eligibleDiscoveryRoutes: new Set(policy.eligibleDiscoveryRoutes || []),
    publishUnreviewedTranslations: policy.publishUnreviewedTranslations === true,
    articles,
    comparisons,
    pages,
    webTools,
    alternatives,
  };
}

export function routeIdentityFromPathname(pathname) {
  const cleaned = pathname.replace(/\/+/g, '/');
  const m = cleaned.match(/^\/(ar|en)(\/.*)?$/);
  if (!m) return cleaned.replace(/\/+$/, '') || '/';
  const rest = m[2] || '/';
  return rest.replace(/\/+$/, '') || '/';
}

export function detectLocale(pathname) {
  if (pathname === '/en' || pathname.startsWith('/en/')) return 'en';
  if (pathname === '/ar' || pathname.startsWith('/ar/')) return 'ar';
  return 'ar';
}

export function contentItemForIdentity(identity, indexes) {
  const m = identity.match(/^\/(article|comparison|page)\/([^/]+)$/);
  if (!m) return null;
  const map =
    m[1] === 'article'
      ? indexes.articlesBySlug
      : m[1] === 'comparison'
        ? indexes.comparisonsBySlug
        : indexes.pagesBySlug;
  return map?.get(m[2]) ?? null;
}

export function isHreflangEligibleForRoute(identity, indexes) {
  // Video hub, playlist and video pages are authored in both languages.
  if (/^\/(videos|videos\/[^/]+|video\/[^/]+)$/.test(identity)) return true;
  if (/^\/alternatives(\/[^/]+)?$/.test(identity)) return true;
  if (/^\/vendors\/[^/]+$/.test(identity) && indexes.vendorsById?.has(identity.slice('/vendors/'.length))) {
    return true;
  }
  if (/^\/domain\/[^/]+$/.test(identity) && indexes.domainsById?.has(identity.slice('/domain/'.length))) {
    // Domain.tsx only serves cybersecurity, networking and infrastructure.
    return ['cybersecurity', 'networking', 'infrastructure'].includes(identity.slice('/domain/'.length));
  }
  if (indexes.eligibleDiscoveryRoutes.has(identity) || indexes.reviewedContentRoutes.has(identity)) {
    return true;
  }
  const item = contentItemForIdentity(identity, indexes);
  if (!item) return false;
  if (item.translationStatus === 'reviewed') return true;
  return indexes.publishUnreviewedTranslations === true && item.translationStatus !== 'invalid';
}

export function buildHreflangAlternates(identity, eligible) {
  if (!eligible) return [];
  const arHref = identity === '/' ? `${SITE.url}/ar/` : `${SITE.url}/ar${identity}`;
  const enHref = identity === '/' ? `${SITE.url}/en/` : `${SITE.url}/en${identity}`;
  return [
    { hreflang: 'ar', href: arHref },
    { hreflang: 'en', href: enHref },
    { hreflang: 'x-default', href: arHref },
  ];
}


/**
 * dateModified for schema and article:modified_time.
 * Uses an explicit updated field when present, otherwise the git commit that
 * last changed that slug — never the build clock, and never the whole-file
 * date as a stand-in for an item the git map does not know.
 */
export function contentItemDateModified(item, relativeFromApp) {
  if (!item || typeof item !== 'object') return '';
  const explicit = parseIsoDate(item.dateModified || item.updatedAt || item.lastReviewed);
  const gitMap = gitItemLastmodMap(relativeFromApp);
  const git = item.slug ? gitMap.get(item.slug) : null;
  return maxDate(explicit, git) || '';
}

export function taxonomySeoText(indexes, kind, field, lang, label) {
  const template = indexes?.taxonomySeo?.[kind]?.[field]?.[lang];
  return template ? template.replaceAll('{label}', label) : '';
}

export function resolveRouteSeo(pathname, indexes) {
  const lang = detectLocale(pathname);
  const identity = routeIdentityFromPathname(pathname);
  let canonical = `${SITE.url}${pathname.startsWith('/') ? pathname : `/${pathname}`}`;
  if (pathname === '/ar' || pathname === '/ar/') canonical = `${SITE.url}/ar/`;
  if (pathname === '/en' || pathname === '/en/') canonical = `${SITE.url}/en/`;
  if (!/^https:\/\/netsecatlas\.com\/(ar|en)\/$/.test(canonical)) {
    canonical = canonical.replace(/\/$/, '');
  }

  const eligible = isHreflangEligibleForRoute(identity, indexes);
  const alternates = buildHreflangAlternates(identity, eligible);
  const base = {
    lang,
    dir: lang === 'ar' ? 'rtl' : 'ltr',
    canonical,
    alternates,
    type: 'website',
    title: '',
    description: '',
    image: '',
    datePublished: '',
    dateModified: '',
    authorName: '',
    source: 'fallback',
    robots: identity === '/search' ? 'noindex, follow' : 'index, follow',
  };

  let m;
  if ((m = identity.match(/^\/article\/([^/]+)$/))) {
    const article = indexes.articlesBySlug.get(m[1]);
    if (article) {
      return {
        ...base,
        type: 'article',
        title: pickLocalized(article.title, lang),
        description: pickLocalized(article.excerpt, lang),
        image: typeof article.heroImage === 'string' ? article.heroImage : '',
        datePublished: article.date || '',
        dateModified: contentItemDateModified(article, 'src/content/articles.json'),
        authorName:
          pickLocalized(article.author?.name, lang) ||
          (lang === 'ar' ? SITE.defaultAuthorAr : SITE.defaultAuthorEn),
        source: 'article',
      };
    }
  }
  if ((m = identity.match(/^\/comparison\/([^/]+)$/))) {
    const item = indexes.comparisonsBySlug.get(m[1]);
    if (item) {
      return {
        ...base,
        type: 'article',
        title: pickLocalized(item.title, lang),
        description: pickLocalized(item.excerpt, lang),
        image: typeof item.heroImage === 'string' ? item.heroImage : '',
        datePublished: item.date || '',
        dateModified: contentItemDateModified(item, 'src/content/comparisons.json'),
        authorName: lang === 'ar' ? SITE.defaultAuthorAr : SITE.defaultAuthorEn,
        source: 'comparison',
      };
    }
  }
  if ((m = identity.match(/^\/page\/([^/]+)$/))) {
    const item = indexes.pagesBySlug.get(m[1]);
    if (item) {
      return {
        ...base,
        title: pickLocalized(item.title, lang),
        description:
          pickLocalized(item.description, lang) ||
          (lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn),
        source: 'page',
      };
    }
  }
  if ((m = identity.match(/^\/alternatives\/([^/]+)$/))) {
    const item = indexes.alternativesBySlug?.get(m[1]);
    if (item) {
      return {
        ...base,
        title: pickLocalized(item.title, lang),
        description: pickLocalized(item.excerpt, lang) || (lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn),
        datePublished: item.date || '',
        source: 'alternative',
      };
    }
  }
  if ((m = identity.match(/^\/tools\/([^/]+)$/))) {
    const tool = indexes.toolsBySlug?.get(m[1]);
    if (tool) {
      return {
        ...base,
        title: pickLocalized(tool.metaTitle || tool.title, lang),
        description: pickLocalized(tool.metaDescription, lang),
        source: 'tool',
      };
    }
  }
  if ((m = identity.match(/^\/videos\/([^/]+)$/))) {
    const playlist = indexes.playlistsBySlug?.get(m[1]);
    if (playlist) {
      return {
        ...base,
        title: `${pickLocalized(playlist.title, lang)} — ${lang === 'ar' ? 'قائمة تشغيل' : 'Playlist'}`,
        description: pickLocalized(playlist.description, lang),
        source: 'playlist',
      };
    }
  }
  if ((m = identity.match(/^\/video\/([^/]+)$/))) {
    const video = indexes.videosBySlug?.get(m[1]);
    if (video) {
      return {
        ...base,
        title: pickLocalized(video.title, lang),
        description: pickLocalized(video.description, lang),
        image: `https://i.ytimg.com/vi/${video.youtubeId}/hqdefault.jpg`,
        source: 'video',
      };
    }
  }
  if ((m = identity.match(/^\/vendors\/([^/]+)$/))) {
    const vendor = indexes.vendorsById.get(m[1]);
    if (vendor) {
      const label = pickLocalized(vendor.label, lang);
      return {
        ...base,
        title: taxonomySeoText(indexes, 'vendor', 'title', lang, label) || label,
        description:
          pickLocalized(vendor.description, lang) ||
          taxonomySeoText(indexes, 'vendor', 'description', lang, label) ||
          (lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn),
        source: 'vendor',
      };
    }
  }
  if ((m = identity.match(/^\/topic\/([^/]+)$/))) {
    const topic = indexes.topicsById?.get(m[1]);
    if (topic) {
      const label = pickLocalized(topic.label, lang);
      return {
        ...base,
        title: taxonomySeoText(indexes, 'topic', 'title', lang, label) || label,
        description:
          taxonomySeoText(indexes, 'topic', 'description', lang, label) ||
          (lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn),
        source: 'topic',
      };
    }
  }
  if ((m = identity.match(/^\/domain\/([^/]+)$/))) {
    const domain = indexes.domainsById.get(m[1]);
    if (domain) {
      return {
        ...base,
        title: pickLocalized(domain.label, lang),
        description:
          pickLocalized(domain.description, lang) ||
          (lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn),
        source: 'domain',
      };
    }
  }

  const section = SECTION_META[identity];
  if (section) {
    return {
      ...base,
      title: pickLocalized(section.title, lang),
      description: pickLocalized(section.description, lang),
      source: identity === '/' ? 'home' : 'section',
    };
  }

  return {
    ...base,
    title: SITE.name,
    description: lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn,
    source: 'fallback',
  };
}

export function fullDocumentTitle(seo) {
  if (!seo.title || seo.title === SITE.name) {
    return `${SITE.name} - ${seo.lang === 'ar' ? SITE.taglineAr : SITE.taglineEn}`;
  }
  return `${seo.title} | ${SITE.name}`;
}
