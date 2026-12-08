/**
 * Phase 6A SEO prerender orchestration.
 */
import { readFileSync, writeFileSync, existsSync, mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import {
  extractLocUrls,
  pathnameFromProductionUrl,
  routeDirFromPathname,
  resolveRouteIndexPath,
  PRODUCTION_ORIGIN,
} from './generate-static-route-fallbacks.mjs';
import {
  SITE,
  escapeHtml,
  escapeAttr,
  safeJsonLd,
  pickLocalized,
  loadContentIndexes,
  routeIdentityFromPathname,
  detectLocale,
  isHreflangEligibleForRoute,
  buildHreflangAlternates,
  resolveRouteSeo,
  fullDocumentTitle,
} from './seo-prerender-core.mjs';
import { renderStaticBody, breadcrumbTrail, localizedHref, toolFaqJsonLd } from './seo-static-content.mjs';
import { extractArticleFaq, articleFaqJsonLd } from '../src/lib/articleFaq.ts';
import { countWords } from '../src/lib/markdown.ts';
import { videoObjectJsonLd, playlistItemListJsonLd, videosForPlaylist } from '../src/lib/videoLibrary.ts';
import { HERO_SIZES_ARTICLE, HERO_SIZES_FEATURED, heroPreload } from '../src/lib/images.ts';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');

// Re-exports for tests
export {
  SITE,
  escapeHtml,
  escapeAttr,
  safeJsonLd,
  pickLocalized,
  loadContentIndexes,
  routeIdentityFromPathname,
  detectLocale,
  isHreflangEligibleForRoute,
  buildHreflangAlternates,
  resolveRouteSeo,
  fullDocumentTitle,
  contentItemDateModified,
} from './seo-prerender-core.mjs';


function featuredArticle(indexes) {
  const list = indexes.articles || [...(indexes.articlesBySlug?.values() || [])];
  return list.find((a) => a.isFeatured) || list[0] || null;
}

function lcpImagePreloadTag(url, sizes = HERO_SIZES_ARTICLE) {
  if (!url) return null;
  if (/ytimg\.com/.test(url) || !/unsplash\.com/.test(url)) {
    return `<link rel="preload" as="image" href="${escapeAttr(url)}" fetchpriority="high" />`;
  }
  const p = heroPreload(url, sizes);
  if (!p) return null;
  const srcset = p.srcSet ? ` imagesrcset="${escapeAttr(p.srcSet)}"` : '';
  const sizesAttr = p.srcSet ? ` imagesizes="${escapeAttr(p.sizes)}"` : '';
  return `<link rel="preload" as="image" href="${escapeAttr(p.href)}" fetchpriority="high"${srcset}${sizesAttr} />`;
}

function inlineStylesheets(html) {
  return html.replace(/<link\b[^>]*rel=["']stylesheet["'][^>]*>/gi, (tag) => {
    const href = tag.match(/href=["']([^"']+)["']/);
    if (!href) return tag;
    const urlPath = href[1].split('?')[0].replace(/^\//, '');
    if (urlPath.includes('://') || urlPath.includes('..')) return tag;
    const filePath = join(root, 'dist', 'public', urlPath);
    if (!existsSync(filePath)) return tag;
    const css = readFileSync(filePath, 'utf8').replace(/<\/style/gi, '<\\/style');
    return `<style data-critical="1">${css}</style>`;
  });
}

let manifestCache;
function loadViteManifest() {
  if (manifestCache !== undefined) return manifestCache;
  const candidates = [
    join(root, 'dist', 'public', '.vite', 'manifest.json'),
    join(root, 'dist', 'public', 'manifest.json'),
  ];
  const found = candidates.find((p) => existsSync(p));
  manifestCache = found ? JSON.parse(readFileSync(found, 'utf8')) : null;
  return manifestCache;
}

function modulePreloadTags(canonical, html = '') {
  const manifest = loadViteManifest();
  if (!manifest || !canonical) return [];
  let path = '';
  try {
    path = new URL(canonical).pathname;
  } catch {
    return [];
  }
  const srcKey = /\/(ar|en)\/?$/.test(path) || path === '/'
    ? 'src/pages/Home.tsx'
    : /\/article\//.test(path)
      ? 'src/pages/ArticleDetail.tsx'
      : null;
  if (!srcKey) return [];
  const entry = Object.values(manifest).find((e) => e && e.src && (e.src === srcKey || String(e.src).endsWith(srcKey)));
  if (!entry?.file) return [];

  const already = new Set();
  for (const tag of html.matchAll(/<link\b[^>]*rel=["']modulepreload["'][^>]*>/gi)) {
    const href = tag[0].match(/href=["']([^"']+)["']/);
    if (href) already.add(href[1].replace(/^\//, ''));
  }

  // Only the route chunk (plus the small ArticleCard used by the home LCP
  // image). Walking every static import would also preload 200KB+ data
  // chunks (comparisons, videoLibrary) that compete with the LCP image.
  const files = new Set([entry.file]);
  for (const id of entry.imports || []) {
    const item = manifest[id];
    if (!item?.file) continue;
    const src = String(item.src || item.name || id);
    if (src.endsWith('src/components/ArticleCard.tsx') || /ArticleCard/.test(src)) {
      files.add(item.file);
    }
  }

  return [...files]
    .filter((f) => {
      const rel = String(f).replace(/^\//, '');
      return !already.has(rel) && !already.has('/' + rel);
    })
    .map((f) => `<link rel="modulepreload" href="${escapeAttr('/' + String(f).replace(/^\//, ''))}" />`);
}

export function injectSeoIntoShell(shellHtml, seo, extras = {}) {
  let html = shellHtml;
  html = html.replace(
    /<html\b[^>]*>/i,
    // "dark" matches ThemeProvider's default theme so the static content is
    // readable before (or without) JavaScript.
    `<html lang="${escapeAttr(seo.lang)}" dir="${escapeAttr(seo.dir)}" class="dark">`,
  );
  const docTitle = fullDocumentTitle(seo);
  if (/<title\b[^>]*>[\s\S]*?<\/title>/i.test(html)) {
    html = html.replace(
      /<title\b[^>]*>[\s\S]*?<\/title>/i,
      `<title>${escapeHtml(docTitle)}</title>`,
    );
  } else {
    html = html.replace(/<\/head>/i, `  <title>${escapeHtml(docTitle)}</title>\n</head>`);
  }

  html = html.replace(/<meta\s+name=["']description["'][^>]*>\s*/gi, '');
  html = html.replace(/<meta\s+name=["']robots["'][^>]*>\s*/gi, '');
  html = html.replace(/<meta\s+property=["']og:[^"']+["'][^>]*>\s*/gi, '');
  html = html.replace(/<meta\s+name=["']twitter:[^"']+["'][^>]*>\s*/gi, '');
  html = html.replace(/<link\s+rel=["']canonical["'][^>]*>\s*/gi, '');
  html = html.replace(/<link\s+rel=["']alternate["'][^>]*hreflang[^>]*>\s*/gi, '');
  html = html.replace(
    /<script\s+type=["']application\/ld\+json["'][^>]*>[\s\S]*?<\/script>\s*/gi,
    '',
  );

  const desc = seo.description || (seo.lang === 'ar' ? SITE.descriptionAr : SITE.descriptionEn);
  const tags = [];
  tags.push(`<meta name="description" content="${escapeAttr(desc)}" />`);
  tags.push(`<meta name="robots" content="${escapeAttr(seo.robots || "index, follow")}" />`);
  tags.push(`<link rel="canonical" href="${escapeAttr(seo.canonical)}" />`);
  for (const alt of seo.alternates) {
    tags.push(
      `<link rel="alternate" hreflang="${escapeAttr(alt.hreflang)}" href="${escapeAttr(alt.href)}" data-netsecatlas-hreflang="1" />`,
    );
  }
  tags.push(`<meta property="og:title" content="${escapeAttr(docTitle)}" />`);
  tags.push(`<meta property="og:description" content="${escapeAttr(desc)}" />`);
  tags.push(`<meta property="og:url" content="${escapeAttr(seo.canonical)}" />`);
  tags.push(`<meta property="og:type" content="${escapeAttr(seo.type)}" />`);
  tags.push(`<meta property="og:site_name" content="${escapeAttr(SITE.name)}" />`);
  tags.push(`<meta property="og:locale" content="${seo.lang === 'ar' ? 'ar_AR' : 'en_US'}" />`);
  // Pages without their own image (hubs, lists, legal pages) share a branded
  // 1200x630 card so every shared link gets a preview.
  const ogImage = seo.image || `${SITE.url}/og-default.png`;
  tags.push(`<meta property="og:image" content="${escapeAttr(ogImage)}" />`);
  if (!seo.image) {
    tags.push('<meta property="og:image:width" content="1200" />');
    tags.push('<meta property="og:image:height" content="630" />');
  }
  tags.push(`<meta name="twitter:card" content="summary_large_image" />`);
  tags.push(`<meta name="twitter:title" content="${escapeAttr(docTitle)}" />`);
  tags.push(`<meta name="twitter:description" content="${escapeAttr(desc)}" />`);
  tags.push(`<meta name="twitter:image" content="${escapeAttr(ogImage)}" />`);

  if (seo.type === 'article' && seo.title) {
    const jsonLd = {
      '@context': 'https://schema.org',
      '@type': 'Article',
      headline: seo.title,
      description: desc,
      url: seo.canonical,
      inLanguage: seo.lang === 'ar' ? 'ar' : 'en',
      // Bylines are the editorial team, not an individual: describe them
      // honestly as an Organization with a real team page.
      author: {
        '@type': 'Organization',
        name: seo.authorName || (seo.lang === 'ar' ? SITE.defaultAuthorAr : SITE.defaultAuthorEn),
        url: `${SITE.url}/${seo.lang}/page/team`,
      },
      publisher: {
        '@type': 'Organization',
        name: SITE.organization.name,
        url: SITE.organization.url,
      },
    };
    jsonLd.mainEntityOfPage = { '@type': 'WebPage', '@id': seo.canonical };
    if (seo.image) jsonLd.image = seo.image;
    if (seo.datePublished) {
      jsonLd.datePublished = seo.datePublished;
      jsonLd.dateModified = seo.dateModified || seo.datePublished;
    }
    if (extras.article?.wordCount) jsonLd.wordCount = extras.article.wordCount;
    if (extras.article?.keywords?.length) jsonLd.keywords = extras.article.keywords.join(', ');
    if (extras.article?.section) jsonLd.articleSection = extras.article.section;
    tags.push(
      `<script type="application/ld+json" id="jsonld-article">${safeJsonLd(jsonLd)}</script>`,
    );
  } else if (seo.source === 'home' || seo.source === 'section') {
    const localizedRoot = `${SITE.url}/${seo.lang}/`;
    const searchUrl = `${SITE.url}/${seo.lang}/search`;
    const jsonLd = {
      '@context': 'https://schema.org',
      '@type': 'WebSite',
      name: SITE.name,
      url: localizedRoot,
      inLanguage: seo.lang,
      potentialAction: {
        '@type': 'SearchAction',
        target: `${searchUrl}?q={search_term_string}`,
        'query-input': 'required name=search_term_string',
      },
    };
    tags.push(
      `<script type="application/ld+json" id="jsonld-website">${safeJsonLd(jsonLd)}</script>`,
    );
  } else if (seo.source === 'tool' && seo.title) {
    const tool = extras.tool;
    const standalone = Boolean(tool?.standalone);
    const program = standalone ? null : extras.desktopProgram;
    const rawDownload = standalone
      ? (tool?.download || '')
      : (program?.downloads?.x64 || '/downloads/NetSecAtlasTools.exe');
    const downloadUrl = rawDownload.startsWith('http') ? rawDownload : `${SITE.url}${rawDownload}`;
    const shot = tool?.screenshot;
    const shotSrc = shot ? (seo.lang === 'ar' ? shot.ar || shot.en : shot.en) : '';
    const jsonLd = {
      '@context': 'https://schema.org',
      '@type': 'SoftwareApplication',
      name: tool?.title ? (seo.lang === 'ar' ? tool.title.ar : tool.title.en) : seo.title,
      description: desc,
      url: seo.canonical,
      inLanguage: seo.lang === 'ar' ? 'ar' : 'en',
      applicationCategory: 'UtilitiesApplication',
      operatingSystem: tool?.operatingSystem || 'Windows 10, Windows 11',
      processorRequirements: standalone ? (tool?.processorRequirements || 'x64') : 'x64, ARM64',
      isAccessibleForFree: true,
      offers: { '@type': 'Offer', price: '0', priceCurrency: 'USD' },
      downloadUrl,
      softwareVersion: standalone ? tool?.version : program?.version,
      isPartOf: program
        ? {
            '@type': 'SoftwareApplication',
            name: program.name,
            softwareVersion: program.version,
            url: `${SITE.url}/${seo.lang}/tools/netsec-atlas-tools`,
            downloadUrl: `${SITE.url}${program?.downloads?.x64 || '/downloads/NetSecAtlasTools.exe'}`,
          }
        : undefined,
      screenshot: shotSrc ? `${SITE.url}${shotSrc}` : undefined,
      publisher: {
        '@type': 'Organization',
        name: SITE.organization.name,
        url: SITE.organization.url,
      },
      mainEntityOfPage: { '@type': 'WebPage', '@id': seo.canonical },
    };
    for (const key of Object.keys(jsonLd)) {
      if (jsonLd[key] === undefined) delete jsonLd[key];
    }
    tags.push(
      `<script type="application/ld+json" id="jsonld-tool">${safeJsonLd(jsonLd)}</script>`,
    );
  }

  if (seo.alternates.length) {
    tags.push(`<meta property="og:locale:alternate" content="${seo.lang === 'ar' ? 'en_US' : 'ar_AR'}" />`);
  }
  if (seo.type === 'article' && seo.datePublished) {
    tags.push(`<meta property="article:published_time" content="${escapeAttr(seo.datePublished)}" />`);
    const modified = seo.dateModified || seo.datePublished;
    tags.push(`<meta property="article:modified_time" content="${escapeAttr(modified)}" />`);
  }
  if (Array.isArray(extras.breadcrumbs) && extras.breadcrumbs.length > 1) {
    const items = [];
    for (const [name, url] of extras.breadcrumbs) {
      const label = String(name || '').trim();
      if (!label) continue;
      const entry = { '@type': 'ListItem', position: items.length + 1, name: label };
      if (url) entry.item = { '@id': url, name: label };
      items.push(entry);
    }
    if (items.length > 1) {
      const jsonLd = {
        '@context': 'https://schema.org',
        '@type': 'BreadcrumbList',
        itemListElement: items,
      };
      tags.push(`<script type="application/ld+json" id="jsonld-breadcrumbs">${safeJsonLd(jsonLd)}</script>`);
    }
  }
  for (const [id, data] of extras.jsonLd || []) {
    if (data) tags.push(`<script type="application/ld+json" id="${escapeAttr(id)}">${safeJsonLd(data)}</script>`);
  }

  html = html.replace(/<link\b[^>]*rel=["']preload["'][^>]*as=["']font["'][^>]*>\s*/gi, '');
  html = html.replace(/<link\b[^>]*as=["']font["'][^>]*rel=["']preload["'][^>]*>\s*/gi, '');

  // Self-hosted fonts: preload the 400 weight for this language so
  // font-display: optional can use it on first paint.
  if (seo.lang === 'ar') {
    tags.push('<link rel="preload" href="/fonts/cairo-arabic-400-normal.woff2" as="font" type="font/woff2" crossorigin />');
    tags.push('<link rel="preload" href="/fonts/cairo-latin-400-normal.woff2" as="font" type="font/woff2" crossorigin />');
  } else {
    tags.push('<link rel="preload" href="/fonts/inter-latin-400-normal.woff2" as="font" type="font/woff2" crossorigin />');
  }
  if (!/images\.unsplash\.com/.test(html)) {
    tags.push('<link rel="preconnect" href="https://images.unsplash.com" crossorigin />');
  }
  const lcpUrl = extras.lcpImage || ((seo.type === 'article' || /\/(article|video)\//.test(seo.canonical || '')) ? seo.image : '');
  const lcpTag = lcpUrl ? lcpImagePreloadTag(lcpUrl, extras.lcpSizes || HERO_SIZES_ARTICLE) : null;
  if (lcpTag) tags.push(lcpTag);
  tags.push(...modulePreloadTags(seo.canonical, html));

  // Language-specific RSS feed discovery link.
  html = html.replace(
    /<link\s+rel=["']alternate["']\s+type=["']application\/rss\+xml["'][^>]*>/i,
    `<link rel="alternate" type="application/rss+xml" title="${escapeAttr(SITE.name)} RSS" href="/${seo.lang}/rss.xml" />`,
  );

  // Real <App /> HTML (hydrateRoot) or the crawlable static fallback used in unit tests.
  if (typeof extras.headHtml === 'string' && extras.headHtml.trim()) {
    tags.push(extras.headHtml.trim());
  }
  if (extras.bodyHtml) {
    const hydrateAttr = extras.hydrateApp ? ' data-hydrate="app"' : '';
    const dataScript = inlineSsrDataScript(extras.ssrData);
    html = html.replace(
      /<div id="root">\s*<\/div>/i,
      () => `${dataScript}<div id="root"${hydrateAttr}>${extras.bodyHtml}</div>`,
    );
  }

  html = html.replace(/<link[^>]+fonts\.googleapis\.com[^>]*>\s*/gi, '');
  html = html.replace(/<link[^>]+fonts\.gstatic\.com[^>]*>\s*/gi, '');
  html = html.replace(/<script[^>]+adsbygoogle\.js[^>]*>\s*<\/script>\s*/gi, '');
  const injection = tags.map((t) => `    ${t}`).join('\n') + '\n';
  if (/<\/head>/i.test(html)) html = html.replace(/<\/head>/i, `${injection}</head>`);
  else html = injection + html;
  html = inlineStylesheets(html);
  return html;
}


/** React 19 hoists image preloads to the start of the SSR stream. Move them to <head>. */
export function splitSsrMarkup(markup) {
  const links = [];
  let rest = String(markup || '');
  const re = /^\s*(<link\b[^>]*>)\s*/i;
  while (true) {
    const m = rest.match(re);
    if (!m) break;
    links.push(m[1]);
    rest = rest.slice(m[0].length);
  }
  return { headHtml: links.join('\n'), bodyHtml: rest };
}

export function inlineSsrDataScript(data) {
  if (!data) return '';
  return `<script>window.__NSS_DATA__=${JSON.stringify(data).replace(/</g, '\\u003c')}</script>`;
}

function ssrDataForPath(pathname, indexes) {
  const identity = routeIdentityFromPathname(pathname);
  const m = identity.match(/^\/article\/([^/]+)$/);
  if (!m) return undefined;
  const article = indexes.articlesBySlug?.get(m[1]);
  if (!article?.body) return undefined;
  return { article };
}

/**
 * Unit tests omit renderBody and keep the static crawlable body.
 * Production passes renderApp() so #root is the real <App /> tree.
 */
export async function buildPrerenderExtras(pathname, seo, indexes, renderBody) {
  const extras = buildRouteExtras(pathname, seo, indexes);
  if (typeof renderBody !== 'function') return extras;
  const data = ssrDataForPath(pathname, indexes);
  const markup = await renderBody(pathname, { data });
  if (typeof markup !== 'string' || !markup.trim()) {
    throw new Error(`[seo-prerender] empty SSR markup for ${pathname}`);
  }
  const split = splitSsrMarkup(markup);
  extras.bodyHtml = split.bodyHtml;
  extras.headHtml = split.headHtml;
  extras.hydrateApp = true;
  if (data) extras.ssrData = data;
  return extras;
}

export function assertSeoQuality(seo, pathname) {
  const errors = [];
  if (!seo.canonical.startsWith('https://netsecatlas.com')) {
    errors.push(`canonical host: ${seo.canonical}`);
  }
  for (const bad of ['localhost', 'github.io', 'vercel.app', '/Tech-Insights/']) {
    if (seo.canonical.includes(bad)) errors.push(`canonical contains ${bad}`);
  }
  if (seo.canonical.includes('?') || seo.canonical.includes('#')) {
    errors.push('canonical has query/hash');
  }
  if (/\/(ar|en)\/\1(\/|$)/.test(seo.canonical)) errors.push('duplicated locale prefix');
  if (pathname.startsWith('/ar') && seo.lang !== 'ar') errors.push('ar path with non-ar lang');
  if (pathname.startsWith('/en') && seo.lang !== 'en') errors.push('en path with non-en lang');
  return errors;
}

export function buildRouteExtras(pathname, seo, indexes) {
  const identity = routeIdentityFromPathname(pathname);
  const extras = {
    bodyHtml: renderStaticBody(identity, seo, indexes),
    breadcrumbs: breadcrumbTrail(identity, seo, indexes).map(([label, id]) => [
      label,
      id ? `${SITE.url}${localizedHref(id, seo.lang)}` : seo.canonical,
    ]),
    jsonLd: [],
  };
  let m;
  if (identity === '/' || seo.source === 'home') {
    const featured = featuredArticle(indexes);
    if (featured?.heroImage) {
      extras.lcpImage = featured.heroImage;
      extras.lcpSizes = HERO_SIZES_FEATURED;
    }
  }
  if ((m = identity.match(/^\/article\/([^/]+)$/))) {
    const article = indexes.articlesBySlug.get(m[1]);
    if (article) {
      extras.article = {
        wordCount: countWords(pickLocalized(article.body, seo.lang)),
        keywords: Array.isArray(article.tags) ? article.tags : [],
        section: article.categoryId || '',
      };
      if (article.heroImage) {
        extras.lcpImage = article.heroImage;
        extras.lcpSizes = HERO_SIZES_ARTICLE;
      }
      const faq = articleFaqJsonLd(extractArticleFaq(pickLocalized(article.body, seo.lang), seo.lang));
      if (faq) extras.jsonLd.push(['jsonld-faq', faq]);
    }
  }
  if ((m = identity.match(/^\/tools\/([^/]+)$/))) {
    const tool = indexes.toolsBySlug?.get(m[1]);
    extras.tool = tool;
    extras.desktopProgram = tool?.standalone ? undefined : indexes.desktopProgram;
    extras.jsonLd.push(['jsonld-faq', toolFaqJsonLd(tool, seo.lang)]);
  }
  if ((m = identity.match(/^\/video\/([^/]+)$/))) {
    const video = indexes.videosBySlug?.get(m[1]);
    if (video) extras.jsonLd.push(['jsonld-video', videoObjectJsonLd(video, seo.lang, seo.canonical)]);
  }
  if ((m = identity.match(/^\/videos\/([^/]+)$/))) {
    const playlist = indexes.playlistsBySlug?.get(m[1]);
    if (playlist) {
      extras.jsonLd.push([
        'jsonld-playlist',
        playlistItemListJsonLd(playlist, videosForPlaylist(playlist, indexes.videos || []), seo.lang, SITE.url),
      ]);
    }
  }
  if (identity === '/tools/netsec-atlas-tools' && indexes.desktopProgram) {
    const p = indexes.desktopProgram;
    extras.jsonLd.push([
      'jsonld-software',
      {
        '@context': 'https://schema.org',
        '@type': 'SoftwareApplication',
        name: p.name,
        softwareVersion: p.version,
        description: pickLocalized(p.summary, seo.lang),
        url: seo.canonical,
        downloadUrl: `${SITE.url}${p.downloads.x64}`,
        operatingSystem: 'Windows 10, Windows 11',
        processorRequirements: 'x64, ARM64',
        applicationCategory: 'UtilitiesApplication',
        inLanguage: ['ar', 'en'],
        isAccessibleForFree: true,
        license: 'https://opensource.org/licenses/MIT',
        offers: { '@type': 'Offer', price: '0', priceCurrency: 'USD' },
        featureList: p.categories.flatMap((c) => c.tools.map((t) => (seo.lang === 'ar' ? t.ar : t.en))),
        ...(p.sizes?.x64 ? { fileSize: `${(p.sizes.x64 / 1048576).toFixed(1)} MB` } : {}),
        ...(p.released ? { datePublished: p.released } : {}),
        ...(p.screenshot?.en ? { screenshot: `${SITE.url}${seo.lang === 'ar' ? p.screenshot.ar : p.screenshot.en}` } : {}),
        publisher: { '@type': 'Organization', name: SITE.organization.name, url: SITE.organization.url },
      },
    ]);
    const faq = toolFaqJsonLd(p, seo.lang);
    if (faq) extras.jsonLd.push(['jsonld-faq', faq]);
  }
  if (identity === '/videos') {
    extras.jsonLd.push([
      'jsonld-video-hub',
      {
        '@context': 'https://schema.org',
        '@type': 'ItemList',
        name: seo.title,
        itemListElement: (indexes.playlists || []).map((p, i) => ({
          '@type': 'ListItem',
          position: i + 1,
          url: `${SITE.url}/${seo.lang}/videos/${p.slug}`,
          name: pickLocalized(p.title, seo.lang),
        })),
      },
    ]);
  }
  return extras;
}

/**
 * GitHub Pages answers /x/y with a 301 to /x/y/ when only x/y/index.html
 * exists, but serves x/y.html directly with HTTP 200. Canonical and sitemap
 * URLs have no trailing slash (except language roots /ar/ and /en/). Write
 * the full page at <route>.html. Language roots keep trailing-slash
 * canonicals and are skipped here.
 */
export function writeExtensionlessTwin(distPublic, relativeDir, html) {
  if (!relativeDir || /^(ar|en)$/.test(relativeDir)) return false;
  const indexPath = resolveRouteIndexPath(distPublic, relativeDir);
  if (!indexPath) return false;
  const twin = `${dirname(indexPath)}.html`;
  const base = resolve(distPublic);
  if (!resolve(twin).startsWith(`${base}/`)) return false;
  mkdirSync(dirname(twin), { recursive: true });
  writeFileSync(twin, html, 'utf8');
  return true;
}

/**
 * Lightweight stub for the trailing-slash URL (/route/). GitHub Pages cannot
 * send a server 301, so this uses a meta refresh, a canonical to the
 * no-slash URL, noindex, and a JS location.replace — not a second full copy.
 */
export function slashVariantRedirectHtml(canonicalPath) {
  const target = escapeAttr(canonicalPath);
  const abs = escapeAttr(`${SITE.url}${canonicalPath}`);
  const lang = canonicalPath === '/en' || canonicalPath.startsWith('/en/') ? 'en' : 'ar';
  const dir = lang === 'ar' ? 'rtl' : 'ltr';
  return `<!DOCTYPE html>
<html lang="${lang}" dir="${dir}">
<head>
<meta charset="UTF-8" />
<title>NetSec Atlas</title>
<link rel="canonical" href="${abs}" />
<meta name="robots" content="noindex, follow" />
<meta http-equiv="refresh" content="0; url=${target}" />
<script>location.replace(${JSON.stringify(canonicalPath).replaceAll('<', '\u003c')} + location.search + location.hash);</script>
</head>
<body><p><a href="${target}">${abs}</a></p></body>
</html>
`;
}

export function writeSlashRedirectStub(distPublic, relativeDir) {
  if (!relativeDir || /^(ar|en)$/.test(relativeDir)) return false;
  const indexPath = resolveRouteIndexPath(distPublic, relativeDir);
  if (!indexPath) return false;
  const base = resolve(distPublic);
  if (!resolve(indexPath).startsWith(`${base}/`)) return false;
  mkdirSync(dirname(indexPath), { recursive: true });
  writeFileSync(indexPath, slashVariantRedirectHtml(`/${relativeDir}`), 'utf8');
  return true;
}

/** Full HTML at the canonical file, slash stub at index.html (roots unchanged). */
export function writeCanonicalPage(distPublic, relativeDir, html) {
  if (!relativeDir || /^(ar|en)$/.test(relativeDir)) {
    const outPath = relativeDir
      ? resolveRouteIndexPath(distPublic, relativeDir)
      : join(distPublic, 'index.html');
    if (!outPath) return false;
    mkdirSync(dirname(outPath), { recursive: true });
    writeFileSync(outPath, html, 'utf8');
    return true;
  }
  const twinOk = writeExtensionlessTwin(distPublic, relativeDir, html);
  const stubOk = writeSlashRedirectStub(distPublic, relativeDir);
  return twinOk && stubOk;
}

/** Tiny HTML page that forwards an un-prefixed legacy URL to its /ar/ canonical. */
export function legacyRedirectHtml(targetPath) {
  const target = escapeAttr(targetPath);
  const abs = escapeAttr(`${SITE.url}${targetPath}`);
  return `<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head>
<meta charset="UTF-8" />
<title>NetSec Atlas</title>
<link rel="canonical" href="${abs}" />
<meta http-equiv="refresh" content="0; url=${target}" />
<script>location.replace(${JSON.stringify(targetPath).replaceAll('<', '\\u003c')} + location.search + location.hash);</script>
</head>
<body><p><a href="${target}">${abs}</a></p></body>
</html>
`;
}

/**
 * Old feeds/backlinks used un-prefixed paths (/article/<slug>, /comparisons …).
 * GitHub Pages cannot send 301s, so write a meta-refresh + canonical stub at
 * each legacy path (Google treats an instant meta refresh as a permanent
 * redirect). Never overwrites an existing file.
 */
export function writeLegacyRedirects({ distPublic, routes }) {
  let written = 0;
  const seen = new Set();
  for (const route of routes) {
    const m = String(route.path).match(/^ar\/(.+)$/);
    if (!m || seen.has(m[1])) continue;
    seen.add(m[1]);
    const outPath = resolveRouteIndexPath(distPublic, m[1]);
    if (!outPath || existsSync(outPath)) continue;
    mkdirSync(dirname(outPath), { recursive: true });
    const stub = legacyRedirectHtml(`/ar/${m[1]}`);
    writeFileSync(outPath, stub, 'utf8');
    writeExtensionlessTwin(distPublic, m[1], stub);
    written += 1;
  }
  return written;
}

/**
 * Removed or merged content (src/config/content-redirects.json): write a
 * meta-refresh + canonical stub at /ar/<old>, /en/<old> and the legacy
 * un-prefixed /<old>, each pointing at the localized replacement. Never
 * overwrites a real page.
 */
export function writeContentRedirects({ distPublic, redirects }) {
  let written = 0;
  for (const [from, to] of Object.entries(redirects || {})) {
    const fromRel = from.replace(/^\/+|\/+$/g, '');
    if (!fromRel) continue;
    for (const [prefix, lang] of [['ar/', 'ar'], ['en/', 'en'], ['', 'ar']]) {
      const outPath = resolveRouteIndexPath(distPublic, `${prefix}${fromRel}`);
      if (!outPath || existsSync(outPath)) continue;
      mkdirSync(dirname(outPath), { recursive: true });
      const stub = legacyRedirectHtml(`/${lang}${to === '/' ? '/' : to}`);
      writeFileSync(outPath, stub, 'utf8');
      writeExtensionlessTwin(distPublic, `${prefix}${fromRel}`, stub);
      written += 1;
    }
  }
  return written;
}

export async function prerenderSeoRoutes({ distPublic, sitemapXml, shellHtml, indexes, renderBody }) {
  const urls = extractLocUrls(sitemapXml);
  const result = {
    sitemapUrls: urls.length,
    written: 0,
    withSpecificMeta: 0,
    withFallbackMeta: 0,
    rejected: [],
    skippedDuplicate: 0,
    qualityFailures: [],
    routes: [],
  };
  const seen = new Set();

  for (const url of urls) {
    const pathname = pathnameFromProductionUrl(url, PRODUCTION_ORIGIN);
    if (pathname == null) {
      result.rejected.push({ url, reason: 'foreign-or-invalid-url' });
      continue;
    }
    const dirResult = routeDirFromPathname(pathname);
    if (!dirResult.ok) {
      result.rejected.push({ url, reason: dirResult.reason });
      continue;
    }
    const relativeDir = dirResult.relativeDir;
    const key = relativeDir || '__root__';
    if (seen.has(key)) {
      result.skippedDuplicate += 1;
      continue;
    }
    seen.add(key);

    const seo = resolveRouteSeo(pathname, indexes);
    const quality = assertSeoQuality(seo, pathname);
    if (quality.length) {
      result.qualityFailures.push({ url, quality });
      continue;
    }

    const extras = await buildPrerenderExtras(pathname, seo, indexes, renderBody);
    const html = injectSeoIntoShell(shellHtml, seo, extras);
    if (result.written > 0 && result.written % 50 === 0) {
      console.log(`[seo-prerender] written ${result.written}/${urls.length}`);
    }
    const outPath =
      relativeDir === ''
        ? join(distPublic, 'index.html')
        : resolveRouteIndexPath(distPublic, relativeDir);
    if (!outPath) {
      result.rejected.push({ url, reason: 'path-escape' });
      continue;
    }
    mkdirSync(dirname(outPath), { recursive: true });
    writeCanonicalPage(distPublic, relativeDir, html);
    result.written += 1;
    result.routes.push({ path: relativeDir || '', source: seo.source, canonical: seo.canonical });
    if (seo.source === 'fallback') result.withFallbackMeta += 1;
    else result.withSpecificMeta += 1;
  }
  return result;
}

function isMainModule() {
  const entry = process.argv[1] && resolve(process.argv[1]);
  return entry === fileURLToPath(import.meta.url);
}

async function loadRenderBody() {
  const ssrPath = join(root, 'dist', 'ssr', 'entry-server.js');
  if (!existsSync(ssrPath)) {
    console.error('[seo-prerender] missing dist/ssr/entry-server.js — run build:ssr first');
    process.exit(1);
  }
  const { renderApp } = await import(pathToFileURL(ssrPath).href);
  if (typeof renderApp !== 'function') {
    console.error('[seo-prerender] dist/ssr/entry-server.js does not export renderApp');
    process.exit(1);
  }
  return (pathname, { data } = {}) => renderApp(pathname, { data });
}

async function writeNoindexPage({ distPublic, shellHtml, indexes, renderBody, pathname, relativeDir }) {
  const seo = { ...resolveRouteSeo(pathname, indexes), robots: 'noindex, follow' };
  const extras = await buildPrerenderExtras(pathname, seo, indexes, renderBody);
  let html = injectSeoIntoShell(shellHtml, seo, extras);
  html = html.replace(
    /<meta\s+name=["']robots["'][^>]*>/i,
    '<meta name="robots" content="noindex, follow" />',
  );
  writeCanonicalPage(distPublic, relativeDir, html);
  return html;
}

async function main() {
  const distPublic = join(root, 'dist', 'public');
  const shellPath = join(distPublic, 'index.html');
  if (!existsSync(shellPath)) {
    console.error('[seo-prerender] missing dist/public/index.html — run vite build first');
    process.exit(1);
  }
  const sitemapPath = [join(distPublic, 'sitemap.xml'), join(root, 'public', 'sitemap.xml')].find(
    (p) => existsSync(p),
  );
  if (!sitemapPath) {
    console.error('[seo-prerender] sitemap.xml not found');
    process.exit(1);
  }

  const renderBody = await loadRenderBody();
  const shellHtml = readFileSync(shellPath, 'utf8');
  const indexes = loadContentIndexes();
  const xml = readFileSync(sitemapPath, 'utf8');
  const started = Date.now();
  const result = await prerenderSeoRoutes({
    distPublic,
    sitemapXml: xml,
    shellHtml,
    indexes,
    renderBody,
  });

  if (!result.routes.some((r) => r.path === '')) {
    // Root "/" → crawlable Arabic home (canonical /ar/); the SPA then
    // client-redirects to /ar/ as before.
    const homeSeo = resolveRouteSeo('/ar/', indexes);
    const extras = await buildPrerenderExtras('/ar/', homeSeo, indexes, renderBody);
    writeFileSync(shellPath, injectSeoIntoShell(shellHtml, homeSeo, extras), 'utf8');
  }
  const legacyWritten = writeLegacyRedirects({ distPublic, routes: result.routes });
  const contentRedirects = writeContentRedirects({ distPublic, redirects: indexes.redirects });
  console.log(`[seo-prerender] content redirect stubs=${contentRedirects}`);

  // GitHub Pages serves a single 404.html for every missing path (AR or EN),
  // so it must not use hydrateRoot — the client path would not match the
  // prerendered language. createRoot can then render the right language.
  // Sample /ar/__404__ and /en/__404__ pages below are hydrated and noindex.
  const notFoundSeo = { ...resolveRouteSeo('/ar/__404__', indexes), robots: 'noindex, follow' };
  const notFoundExtras = await buildPrerenderExtras('/ar/__404__', notFoundSeo, indexes, renderBody);
  notFoundExtras.hydrateApp = false;
  let notFoundHtml = injectSeoIntoShell(shellHtml, notFoundSeo, notFoundExtras);
  notFoundHtml = notFoundHtml.replace(
    /<meta\s+name=["']robots["'][^>]*>/i,
    '<meta name="robots" content="noindex, follow" />',
  );
  writeFileSync(join(distPublic, '404.html'), notFoundHtml, 'utf8');

  let searchPages = 0;
  for (const lang of ['ar', 'en']) {
    await writeNoindexPage({
      distPublic,
      shellHtml,
      indexes,
      renderBody,
      pathname: `/${lang}/search`,
      relativeDir: `${lang}/search`,
    });
    searchPages += 1;
  }
  console.log(`[seo-prerender] search pages=${searchPages}`);

  for (const lang of ['ar', 'en']) {
    await writeNoindexPage({
      distPublic,
      shellHtml,
      indexes,
      renderBody,
      pathname: `/${lang}/__404__`,
      relativeDir: `${lang}/__404__`,
    });
  }
  console.log('[seo-prerender] hydrated 404 samples=/ar/__404__ /en/__404__');
  console.log(`[seo-prerender] legacy redirect stubs=${legacyWritten}`);

  const elapsed = ((Date.now() - started) / 1000).toFixed(1);
  console.log(
    `[seo-prerender] sitemap=${result.sitemapUrls} written=${result.written} specific=${result.withSpecificMeta} fallback=${result.withFallbackMeta} rejected=${result.rejected.length} qualityFails=${result.qualityFailures.length} ${elapsed}s`,
  );
  if (result.qualityFailures.length) {
    for (const item of result.qualityFailures.slice(0, 5)) {
      console.error('[seo-prerender] quality', item.url, item.quality.join('; '));
    }
    process.exit(1);
  }
}

if (isMainModule()) {
  main().catch((err) => {
    console.error('[seo-prerender]', err);
    process.exit(1);
  });
}
