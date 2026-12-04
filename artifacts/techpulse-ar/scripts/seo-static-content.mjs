/**
 * Build-time static body HTML for prerendered routes.
 *
 * GitHub Pages serves a Vite SPA whose <div id="root"> is empty until
 * JavaScript runs. Crawlers that do not execute JS (Bing, social/link-preview
 * bots, AI crawlers) and Google's first indexing wave therefore saw no
 * content. This module renders real, semantic, crawlable HTML (headings,
 * article body, breadcrumbs, related-article links, site navigation) for every
 * sitemap route. React's createRoot() replaces it on mount, so the live UI is
 * unchanged for visitors with JavaScript.
 */
import { localizeInternalLinks, markdownToHtml } from '../src/lib/markdown.ts';
import { getRelatedArticles, getAdjacentArticles } from '../src/lib/relatedContent.ts';
import { breadcrumbTrailFor } from '../src/lib/breadcrumbs.ts';
import { SITE, escapeHtml, escapeAttr, pickLocalized } from './seo-prerender-core.mjs';
import { heroSrcSet, sizedHero } from '../src/lib/images.ts';
import {
  playlistForArticle,
  videosForPlaylist,
  youtubeThumb,
  youtubeWatchUrl,
  youtubePlaylistUrl,
  totalDurationSeconds,
  formatTotal,
} from '../src/lib/videoLibrary.ts';

const UI = {
  home: { ar: 'الرئيسية', en: 'Home' },
  articles: { ar: 'المقالات', en: 'Articles' },
  comparisons: { ar: 'مقارنات', en: 'Comparisons' },
  troubleshooting: { ar: 'استكشاف الأعطال', en: 'Troubleshooting' },
  guides: { ar: 'أدلة', en: 'Guides' },
  tools: { ar: 'أدوات', en: 'Tools' },
  alternatives: { ar: 'بدائل', en: 'Alternatives' },
  pros: { ar: 'المزايا', en: 'Pros' },
  cons: { ar: 'العيوب', en: 'Cons' },
  vendors: { ar: 'الموردون', en: 'Vendors' },
  videos: { ar: 'مكتبة الفيديو', en: 'Video library' },
  playlist: { ar: 'قائمة التشغيل', en: 'Playlist' },
  watchPlaylist: { ar: 'شاهد قائمة التشغيل المرتبطة', en: 'Watch the related playlist' },
  summary: { ar: 'ملخص', en: 'Summary' },
  notes: { ar: 'ملاحظات NetSec Atlas حول الموضوع', en: 'NetSec Atlas notes on the topic' },
  howTo: { ar: 'كيف تستخدم هذه القائمة', en: 'How to use this playlist' },
  contents: { ar: 'محتوى القائمة', en: 'Playlist contents' },
  readAlong: { ar: 'اقرأ مع القائمة', en: 'Read alongside' },
  fullCourses: { ar: 'دورات كاملة على يوتيوب', en: 'Full courses on YouTube' },
  watchOnYoutube: { ar: 'شاهد على يوتيوب', en: 'Watch on YouTube' },
  channel: { ar: 'القناة', en: 'Channel' },
  prevLesson: { ar: 'الدرس السابق', en: 'Previous lesson' },
  nextLesson: { ar: 'الدرس التالي', en: 'Next lesson' },
  relatedArticles: { ar: 'مقالات مرتبطة', en: 'Related articles' },
  relatedTools: { ar: 'أداة مرتبطة', en: 'Related tool' },
  watchNext: { ar: 'شاهد التالي', en: 'Watch next' },
  onThisSite: { ar: 'على الموقع', en: 'On this site' },
  originalTitle: { ar: 'العنوان الأصلي', en: 'Original title' },
  categories: { ar: 'الأقسام', en: 'Categories' },
  related: { ar: 'مقالات ذات صلة', en: 'Related articles' },
  latest: { ar: 'أحدث المقالات', en: 'Latest articles' },
  latestComparisons: { ar: 'أحدث المقارنات', en: 'Latest comparisons' },
  previous: { ar: 'المقال السابق', en: 'Previous article' },
  next: { ar: 'المقال التالي', en: 'Next article' },
  readTime: { ar: 'دقائق قراءة', en: 'min read' },
  verdict: { ar: 'الخلاصة', en: 'Verdict' },
  otherLanguage: { ar: 'English', en: 'العربية' },
  sitePages: { ar: 'عن الموقع', en: 'About the site' },
  rss: { ar: 'خلاصة RSS', en: 'RSS feed' },
  feature: { ar: 'المعيار', en: 'Criterion' },
};

const CATEGORY = {
  cybersecurity: { ar: 'أمن المعلومات', en: 'Cybersecurity' },
  mobile: { ar: 'الهواتف', en: 'Mobile' },
  laptops: { ar: 'اللابتوب', en: 'Laptops' },
  howto: { ar: 'حلول تقنية', en: 'How-To' },
  ai: { ar: 'الذكاء الاصطناعي', en: 'AI' },
  reviews: { ar: 'مراجعات', en: 'Reviews' },
  windows: { ar: 'ويندوز', en: 'Windows' },
  technology: { ar: 'تقنية', en: 'Technology' },
  comparisons: { ar: 'مقارنات', en: 'Comparisons' },
};

const NAV = ['/articles', '/comparisons', '/troubleshooting', '/guides', '/tools', '/alternatives', '/vendors', '/videos'];
const NAV_KEY = {
  '/articles': 'articles',
  '/comparisons': 'comparisons',
  '/troubleshooting': 'troubleshooting',
  '/guides': 'guides',
  '/tools': 'tools',
  '/alternatives': 'alternatives',
  '/vendors': 'vendors',
  '/videos': 'videos',
  '/categories': 'categories',
};

const t = (key, lang) => UI[key]?.[lang] ?? key;

export function localizedHref(identity, lang) {
  return identity === '/' ? `/${lang}/` : `/${lang}${identity}`;
}

function byDateDesc(a, b) {
  return String(b.date || '').localeCompare(String(a.date || ''));
}

function articleText(a) {
  return [a.title?.en, a.title?.ar, a.excerpt?.en, a.excerpt?.ar, ...(a.tags || []), a.slug]
    .filter(Boolean)
    .join(' ')
    .toLowerCase();
}

const TROUBLESHOOT_RE = /troubleshoot|fix|error|failed|not working|issue|problem|استكشاف|خطأ|فشل|مشكلة/;
const GUIDE_RE = /how to|how-to|step by step|تكوين|دليل|guide|setup|deploy/;
const NETWORK_RE = /network|vlan|dns|dhcp|bgp|ospf|subnet|router|switch|wi-?fi|vpn|firewall|tcp|ip\b|شبك|راوتر/;
const INFRA_RE = /windows|server|active directory|vmware|backup|linux|cloud|virtual|ويندوز|سيرفر/;

export function articlesForIdentity(identity, articles, indexes) {
  const sorted = articles.slice().sort(byDateDesc);
  if (identity === '/troubleshooting') return sorted.filter((a) => TROUBLESHOOT_RE.test(articleText(a)));
  if (identity === '/guides') {
    return sorted.filter((a) => a.categoryId === 'howto' || GUIDE_RE.test(articleText(a)));
  }
  const domain = identity.match(/^\/domain\/([^/]+)$/)?.[1];
  if (domain === 'cybersecurity') return sorted.filter((a) => a.categoryId === 'cybersecurity');
  if (domain === 'networking') return sorted.filter((a) => NETWORK_RE.test(articleText(a)));
  if (domain === 'infrastructure') {
    return sorted.filter(
      (a) => a.categoryId === 'windows' || a.categoryId === 'technology' || INFRA_RE.test(articleText(a)),
    );
  }
  const vendorId = identity.match(/^\/vendors\/([^/]+)$/)?.[1];
  if (vendorId) {
    const vendor = indexes.vendorsById?.get(vendorId);
    const names = [vendorId.replace(/-/g, ' '), vendor?.label?.en, vendor?.label?.ar]
      .filter(Boolean)
      .map((n) => n.toLowerCase());
    return sorted.filter((a) => names.some((n) => articleText(a).includes(n)));
  }
  return sorted;
}

function articleList(items, lang, { withExcerpt = true } = {}) {
  if (!items.length) return '';
  return `<ul>${items
    .map((a) => {
      const title = pickLocalized(a.title, lang);
      const excerpt = withExcerpt ? pickLocalized(a.excerpt, lang) : '';
      return `<li><a href="${escapeAttr(localizedHref(`/article/${a.slug}`, lang))}">${escapeHtml(title)}</a>${
        excerpt ? ` — <span>${escapeHtml(excerpt)}</span>` : ''
      }</li>`;
    })
    .join('')}</ul>`;
}

function comparisonList(items, lang) {
  if (!items.length) return '';
  return `<ul>${items
    .map(
      (c) =>
        `<li><a href="${escapeAttr(localizedHref(`/comparison/${c.slug}`, lang))}">${escapeHtml(
          pickLocalized(c.title, lang),
        )}</a></li>`,
    )
    .join('')}</ul>`;
}

function breadcrumbs(trail, lang) {
  return `<nav aria-label="breadcrumb"><ol>${trail
    .map(
      ([label, identity]) =>
        `<li>${identity ? `<a href="${escapeAttr(localizedHref(identity, lang))}">${escapeHtml(label)}</a>` : escapeHtml(label)}</li>`,
    )
    .join('')}</ol></nav>`;
}

/** BreadcrumbList JSON-LD items for a route (absolute URLs). */
export function breadcrumbTrail(identity, seo, indexes) {
  const lang = seo.lang === 'en' ? 'en' : 'ar';
  const ctx = { lang, title: seo.title };
  let m;
  if ((m = identity.match(/^\/article\/([^/]+)$/))) {
    ctx.article = indexes.articlesBySlug?.get(m[1]);
  } else if ((m = identity.match(/^\/video\/([^/]+)$/))) {
    const video = indexes.videosBySlug?.get(m[1]);
    const playlist = video && indexes.playlistsBySlug?.get(video.playlist);
    if (playlist) ctx.playlist = playlist;
  }
  return breadcrumbTrailFor(identity, ctx).map((item) => [item.label, item.href]);
}

function siteHeader(identity, lang, otherLangAvailable) {
  const other = lang === 'ar' ? 'en' : 'ar';
  const links = NAV.map(
    (path) => `<a href="${escapeAttr(localizedHref(path, lang))}">${escapeHtml(t(NAV_KEY[path], lang))}</a>`,
  ).join(' · ');
  const switcher = otherLangAvailable
    ? ` · <a href="${escapeAttr(localizedHref(identity, other))}" hreflang="${other}" lang="${other}">${escapeHtml(t('otherLanguage', lang))}</a>`
    : '';
  return `<header class="container mx-auto px-4 py-4"><a href="${escapeAttr(localizedHref('/', lang))}"><strong>${escapeHtml(
    SITE.name,
  )}</strong></a><nav aria-label="primary">${links}${switcher}</nav></header>`;
}

function siteFooter(lang, indexes) {
  const pages = (indexes.pages || []).filter((p) => p.showInFooter !== false);
  const pageLinks = pages
    .map(
      (p) =>
        `<li><a href="${escapeAttr(localizedHref(`/page/${p.slug}`, lang))}">${escapeHtml(pickLocalized(p.title, lang))}</a></li>`,
    )
    .join('');
  return `<footer class="container mx-auto px-4 py-8"><h2>${escapeHtml(t('sitePages', lang))}</h2><ul>${pageLinks}<li><a href="/${lang}/rss.xml">${escapeHtml(
    t('rss', lang),
  )}</a></li></ul><p>© ${escapeHtml(SITE.name)}</p></footer>`;
}

function renderArticle(article, seo, indexes) {
  const lang = seo.lang;
  const body = localizeInternalLinks(markdownToHtml(pickLocalized(article.body, lang)), lang);
  const related = getRelatedArticles(article, indexes.articles || [], 6);
  const { previous, next } = getAdjacentArticles(article, indexes.articles || []);
  const author = pickLocalized(article.author?.name, lang) || SITE.name;
  const tags = (article.tags || []).map((tag) => `<li>#${escapeHtml(tag)}</li>`).join('');
  const heroSrc = sizedHero(article.heroImage, 800, 450);
  const srcset = heroSrcSet(article.heroImage);
  const hero = article.heroImage
    ? `<img src="${escapeAttr(heroSrc)}"${srcset ? ` srcset="${escapeAttr(srcset)}" sizes="100vw"` : ''} alt="${escapeAttr(seo.title)}" width="800" height="450" loading="eager" decoding="sync" fetchpriority="high" />`
    : '';
  const adjacent = [
    previous
      ? `<a rel="prev" href="${escapeAttr(localizedHref(`/article/${previous.slug}`, lang))}">${escapeHtml(
          t('previous', lang),
        )}: ${escapeHtml(pickLocalized(previous.title, lang))}</a>`
      : '',
    next
      ? `<a rel="next" href="${escapeAttr(localizedHref(`/article/${next.slug}`, lang))}">${escapeHtml(
          t('next', lang),
        )}: ${escapeHtml(pickLocalized(next.title, lang))}</a>`
      : '',
  ]
    .filter(Boolean)
    .join(' | ');
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(seo.title)}</h1><p><span>${escapeHtml(author)}</span> · <time datetime="${escapeAttr(
    article.date || '',
  )}">${escapeHtml(article.date || '')}</time>${article.readTime ? ` · ${escapeHtml(String(article.readTime))} ${escapeHtml(t('readTime', lang))}` : ''}</p>${hero}<p><strong>${escapeHtml(
    pickLocalized(article.excerpt, lang),
  )}</strong></p><div class="max-w-none">${body}</div>${tags ? `<ul>${tags}</ul>` : ''}${
    adjacent ? `<nav aria-label="article navigation">${adjacent}</nav>` : ''
  }${articlePlaylistBox(article, lang, indexes)}</article>${related.length ? `<section class="max-w-3xl mx-auto"><h2>${escapeHtml(t('related', lang))}</h2>${articleList(related, lang)}</section>` : ''}`;
}

function articlePlaylistBox(article, lang, indexes) {
  const playlist = playlistForArticle(article.slug, indexes.playlists || []);
  if (!playlist) return '';
  const items = videosForPlaylist(playlist, indexes.videos || []);
  if (!items.length) return '';
  return `<aside><h2>${escapeHtml(t('watchPlaylist', lang))}</h2><p><a href="${escapeAttr(
    localizedHref(`/videos/${playlist.slug}`, lang),
  )}">${escapeHtml(pickLocalized(playlist.title, lang))}</a></p><ol>${items
    .slice(0, 4)
    .map((v) => `<li><a href="${escapeAttr(localizedHref(`/video/${v.slug}`, lang))}">${escapeHtml(pickLocalized(v.title, lang))}</a></li>`)
    .join('')}</ol></aside>`;
}

function articleLinks(slugs, lang, indexes) {
  return slugs
    .map((slug) => indexes.articlesBySlug.get(slug))
    .filter(Boolean)
    .map((a) => `<li><a href="${escapeAttr(localizedHref(`/article/${a.slug}`, lang))}">${escapeHtml(pickLocalized(a.title, lang))}</a></li>`)
    .join('');
}

function desktopToolAnchor(englishName) {
  return englishName
    .toLowerCase()
    .replace(/&/g, 'and')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '');
}

function toolLinks(anchors, lang, indexes) {
  const titles = indexes.desktopToolsByAnchor || new Map();
  const byId = indexes.toolsBySlug || new Map();
  const tools = indexes.desktopTools || [...byId.values()];
  return (anchors || [])
    .filter(Boolean)
    .map((anchor) => {
      const tool =
        byId.get(anchor) ||
        tools.find((item) => item.id === anchor || item.slug === anchor || desktopToolAnchor(item.title?.en || item.en || '') === anchor);
      const byAnchor = titles.get(anchor);
      const label = tool ? pickLocalized(tool.title || tool, lang) : byAnchor ? pickLocalized(byAnchor, lang) : anchor;
      const href = tool?.id || tool?.slug
        ? localizedHref(`/tools/${tool.id || tool.slug}`, lang)
        : `${localizedHref('/tools', lang)}#${anchor}`;
      return `<li><a href="${escapeAttr(href)}">${escapeHtml(label)}</a></li>`;
    })
    .join('');
}

function staticVideoFacade(video, lang) {
  const title = pickLocalized(video.title, lang);
  return `<p><a href="${escapeAttr(youtubeWatchUrl(video.youtubeId))}" rel="noopener noreferrer"><img src="${escapeAttr(
    youtubeThumb(video.youtubeId),
  )}" alt="${escapeAttr(title)}" width="480" height="360" loading="lazy" /></a></p>`;
}

function renderVideoHub(seo, indexes) {
  const lang = seo.lang;
  const items = (indexes.playlists || [])
    .map((p) => {
      const vids = videosForPlaylist(p, indexes.videos || []);
      return `<li><h2><a href="${escapeAttr(localizedHref(`/videos/${p.slug}`, lang))}">${escapeHtml(
        pickLocalized(p.title, lang),
      )}</a></h2><p>${escapeHtml(pickLocalized(p.description, lang))}</p><p>${vids.length} ${lang === 'ar' ? 'فيديو' : 'videos'}</p></li>`;
    })
    .join('');
  return `<section class="max-w-5xl mx-auto"><h1>${escapeHtml(seo.title)}</h1><p>${escapeHtml(seo.description)}</p><ul>${items}</ul></section>`;
}

function renderPlaylist(playlist, seo, indexes) {
  const lang = seo.lang;
  const vids = videosForPlaylist(playlist, indexes.videos || []);
  const list = vids
    .map(
      (v) =>
        `<li><a href="${escapeAttr(localizedHref(`/video/${v.slug}`, lang))}">${escapeHtml(pickLocalized(v.title, lang))}</a> — ${escapeHtml(
          v.channel.name,
        )}${v.durationText ? ` · ${escapeHtml(v.durationText)}` : ''}</li>`,
    )
    .join('');
  const pillar = indexes.articlesBySlug.get(playlist.pillarArticle);
  const external = (playlist.externalPlaylists || [])
    .map((p) => `<li><a href="${escapeAttr(youtubePlaylistUrl(p.youtubePlaylistId))}" rel="noopener noreferrer">${escapeHtml(p.title)} — ${escapeHtml(p.channel.name)}</a></li>`)
    .join('');
  const tools = toolLinks(playlist.tools || [], lang, indexes);
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(pickLocalized(playlist.title, lang))}</h1><p>${escapeHtml(
    pickLocalized(playlist.description, lang),
  )}</p><p>${vids.length} ${lang === 'ar' ? 'فيديو' : 'videos'} · ${escapeHtml(formatTotal(totalDurationSeconds(vids), lang))}+</p>${
    vids[0] ? staticVideoFacade(vids[0], lang) : ''
  }<h2>${escapeHtml(t('howTo', lang))}</h2><p>${escapeHtml(pickLocalized(playlist.intro, lang))}</p>${
    pillar ? `<p><a href="${escapeAttr(localizedHref(`/article/${pillar.slug}`, lang))}">${escapeHtml(pickLocalized(pillar.title, lang))}</a></p>` : ''
  }<h2>${escapeHtml(t('contents', lang))}</h2><ol>${list}</ol><h2>${escapeHtml(t('readAlong', lang))}</h2><ul>${articleLinks(
    playlist.relatedArticles || [],
    lang,
    indexes,
  )}${tools}</ul>${external ? `<h2>${escapeHtml(t('fullCourses', lang))}</h2><ul>${external}</ul>` : ''}</article>`;
}

function renderVideo(video, seo, indexes) {
  const lang = seo.lang;
  const playlist = indexes.playlistsBySlug?.get(video.playlist);
  const vids = playlist ? videosForPlaylist(playlist, indexes.videos || []) : [];
  const index = vids.findIndex((v) => v.slug === video.slug);
  const previous = index > 0 ? vids[index - 1] : null;
  const next = index >= 0 && index < vids.length - 1 ? vids[index + 1] : null;
  const notes = (video.notes?.[lang] || []).map((n) => `<li>${escapeHtml(n)}</li>`).join('');
  const related = video.relatedArticles?.length
    ? video.relatedArticles
    : playlist
      ? [playlist.pillarArticle, ...(playlist.relatedArticles || [])]
      : [];
  const toolsHtml = toolLinks([...(video.relatedTools || []), ...((playlist && playlist.tools) || [])], lang, indexes);
  const nav = [
    previous ? `<a rel="prev" href="${escapeAttr(localizedHref(`/video/${previous.slug}`, lang))}">${escapeHtml(t('prevLesson', lang))}: ${escapeHtml(pickLocalized(previous.title, lang))}</a>` : '',
    next ? `<a rel="next" href="${escapeAttr(localizedHref(`/video/${next.slug}`, lang))}">${escapeHtml(t('watchNext', lang))}: ${escapeHtml(pickLocalized(next.title, lang))}</a>` : '',
  ]
    .filter(Boolean)
    .join(' | ');
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(seo.title)}</h1><p>${escapeHtml(t('channel', lang))}: <a href="${escapeAttr(
    video.channel.url,
  )}" rel="noopener noreferrer">${escapeHtml(video.channel.name)}</a>${video.durationText ? ` · ${escapeHtml(video.durationText)}` : ''}</p>${staticVideoFacade(
    video,
    lang,
  )}${
    next
      ? `<p><a rel="next" href="${escapeAttr(localizedHref(`/video/${next.slug}`, lang))}">${escapeHtml(t('watchNext', lang))}: ${escapeHtml(pickLocalized(next.title, lang))}</a></p>`
      : ''
  }<p>${escapeHtml(t('originalTitle', lang))}: <span dir="auto">${escapeHtml(video.originalTitle)}</span> · <a href="${escapeAttr(
    youtubeWatchUrl(video.youtubeId),
  )}" rel="noopener noreferrer">${escapeHtml(t('watchOnYoutube', lang))}</a></p><h2>${escapeHtml(t('summary', lang))}</h2><p>${escapeHtml(
    pickLocalized(video.description, lang),
  )}</p>${notes ? `<h2>${escapeHtml(t('notes', lang))}</h2><ul>${notes}</ul>` : ''}${
    related.length || toolsHtml
      ? `<h2>${escapeHtml(t('onThisSite', lang))}</h2><ul>${articleLinks(related, lang, indexes)}${toolsHtml}</ul>`
      : ''
  }${playlist ? `<p><a href="${escapeAttr(localizedHref(`/videos/${playlist.slug}`, lang))}">${escapeHtml(t('playlist', lang))}: ${escapeHtml(pickLocalized(playlist.title, lang))}</a></p>` : ''}${
    nav ? `<nav aria-label="playlist navigation">${nav}</nav>` : ''
  }</article>`;
}

function renderComparison(item, seo, indexes) {
  const lang = seo.lang;
  const specs = Object.values(item.specs || {});
  const rows = specs
    .map(
      (s) =>
        `<tr><th scope="row">${escapeHtml(pickLocalized(s.label, lang))}</th><td>${escapeHtml(
          pickLocalized(s.device1Value, lang),
        )}</td><td>${escapeHtml(pickLocalized(s.device2Value, lang))}</td></tr>`,
    )
    .join('');
  const verdict = item.verdict ? pickLocalized(item.verdict, lang) : '';
  const others = (indexes.comparisons || [])
    .filter((c) => c.slug !== item.slug && c.subcategoryId && c.subcategoryId === item.subcategoryId)
    .slice(0, 6);
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(seo.title)}</h1><p>${escapeHtml(
    pickLocalized(item.excerpt, lang),
  )}</p>${
    rows
      ? `<table><thead><tr><th>${escapeHtml(t('feature', lang))}</th><th>${escapeHtml(item.device1Name || '')}</th><th>${escapeHtml(
          item.device2Name || '',
        )}</th></tr></thead><tbody>${rows}</tbody></table>`
      : ''
  }${verdict ? `<h2>${escapeHtml(t('verdict', lang))}</h2><div>${markdownToHtml(verdict)}</div>` : ''}</article>${
    others.length ? `<section class="max-w-3xl mx-auto"><h2>${escapeHtml(t('comparisons', lang))}</h2>${comparisonList(others, lang)}</section>` : ''
  }`;
}

function renderPage(page, seo) {
  const lang = seo.lang;
  const content = pickLocalized(page.content, lang).replace(/^##\s+.+\n+/, ''); // drop duplicated title
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(seo.title)}</h1><div class="max-w-none">${markdownToHtml(
    content,
  )}</div></article>`;
}

function localizedList(field, lang) {
  const value = field && typeof field === 'object' && !Array.isArray(field) ? field[lang] ?? field.en ?? field.ar : field;
  return Array.isArray(value) ? value : [];
}

function renderTool(tool, seo) {
  const lang = seo.lang;
  const parts = [`<h1>${escapeHtml(seo.title)}</h1>`];
  const summary = pickLocalized(tool.summary, lang) || pickLocalized(tool.metaDescription, lang);
  if (summary) parts.push(`<p><strong>${escapeHtml(summary)}</strong></p>`);
  const about = pickLocalized(tool.about, lang);
  if (about && about !== summary) parts.push(`<p>${escapeHtml(about)}</p>`);
  for (const para of localizedList(tool.intro, lang)) {
    if (para && para !== about && para !== summary) parts.push(`<p>${escapeHtml(para)}</p>`);
  }
  const steps = Array.isArray(tool.howto?.[lang]) ? tool.howto[lang] : localizedList(tool.howTo, lang);
  if (steps.length) {
    const howTitle = tool.standalone
      ? (lang === 'ar' ? 'كيف تبدأ' : 'Getting started')
      : (lang === 'ar' ? 'كيف تفتح الأداة' : 'How to open this tool');
    parts.push(`<h2>${howTitle}</h2><ol>${steps.map((s) => `<li>${escapeHtml(s)}</li>`).join('')}</ol>`);
  }
  const features = localizedList(tool.features, lang);
  if (features.length) {
    parts.push(`<h2>${lang === 'ar' ? 'ماذا يفعل البرنامج' : 'What the program does'}</h2><ul>${features.map((s) => `<li>${escapeHtml(s)}</li>`).join('')}</ul>`);
  }
  if (tool.standalone && tool.download) {
    const sums = tool.sums
      ? ` · <a href="${escapeAttr(tool.sums)}" download>SHA256SUMS</a>`
      : '';
    parts.push(`<h2>${lang === 'ar' ? 'تحميل البرنامج' : 'Download the program'}</h2><p><a href="${escapeAttr(tool.download)}" download>${escapeHtml(lang === 'ar' ? 'تحميل لويندوز (x64)' : 'Download for Windows (x64)')}</a>${sums}</p>`);
  }
  const notes = localizedList(tool.notes, lang);
  if (notes.length) {
    parts.push(`<h2>${lang === 'ar' ? (tool.standalone ? 'حدود يجب أن تعرفها' : 'ملاحظات') : (tool.standalone ? 'Limits you should know' : 'Notes')}</h2><ul>${notes.map((s) => `<li>${escapeHtml(s)}</li>`).join('')}</ul>`);
  }
  const faq = localizedList(tool.faq, lang).filter((f) => f && f.q && f.a);
  if (faq.length) {
    parts.push(`<h2>${lang === 'ar' ? 'أسئلة شائعة' : 'FAQ'}</h2>${faq.map((f) => `<h3>${escapeHtml(f.q)}</h3><p>${escapeHtml(f.a)}</p>`).join('')}`);
  }
  const refs = Array.isArray(tool.references) ? tool.references.filter((r) => r && /^https:\/\//.test(r.url || '')) : [];
  if (refs.length) {
    parts.push(`<h2>${lang === 'ar' ? 'المراجع' : 'References'}</h2><ul>${refs.map((r) => `<li><a href="${escapeAttr(r.url)}" rel="noopener noreferrer">${escapeHtml(r.label || r.url)}</a></li>`).join('')}</ul>`);
  }
  const shot = tool.screenshot;
  if (shot) {
    const src = lang === 'ar' ? shot.ar || shot.en : shot.en;
    if (src) {
      parts.push(`<p><img src="${escapeAttr(src)}" alt="" width="${shot.width || 960}" height="${shot.height || 699}" loading="lazy" /></p>`);
    }
  }
  return `<article class="max-w-3xl mx-auto">${parts.join('')}</article>`;
}

/** FAQPage JSON-LD for tool pages (null when the tool has no FAQ). */
export function toolFaqJsonLd(tool, lang) {
  const faq = localizedList(tool?.faq, lang).filter((f) => f && f.q && f.a);
  if (!faq.length) return null;
  return {
    '@context': 'https://schema.org',
    '@type': 'FAQPage',
    mainEntity: faq.map((f) => ({
      '@type': 'Question',
      name: f.q,
      acceptedAnswer: { '@type': 'Answer', text: f.a },
    })),
  };
}

function renderListing(identity, seo, indexes) {
  const lang = seo.lang;
  const articles = indexes.articles || [];
  const comparisons = (indexes.comparisons || []).slice().sort(byDateDesc);
  const head = `<h1>${escapeHtml(seo.title === SITE.name ? `${SITE.name} — ${seo.description}` : seo.title)}</h1>${
    seo.title === SITE.name ? '' : `<p>${escapeHtml(seo.description)}</p>`
  }`;

  if (identity === '/') {
    const sections = NAV.map(
      (path) => `<li><a href="${escapeAttr(localizedHref(path, lang))}">${escapeHtml(t(NAV_KEY[path], lang))}</a></li>`,
    ).join('');
    const standaloneHome = (indexes.standalonePrograms || [])
      .filter((app) => app?.id)
      .map((app) => `<li><a href="${escapeAttr(localizedHref(`/tools/${app.id}`, lang))}">${escapeHtml(pickLocalized(app.title, lang))}</a> — ${escapeHtml(pickLocalized(app.summary, lang))}</li>`)
      .join('');
    const programs = standaloneHome
      ? `<h2>${escapeHtml(lang === 'ar' ? 'برامج ويندوز' : 'Windows programs')}</h2><ul>${standaloneHome}</ul>`
      : '';
    return `<section class="max-w-5xl mx-auto">${head}<ul>${sections}</ul>${programs}<h2>${escapeHtml(t('latest', lang))}</h2>${articleList(
      articles.slice().sort(byDateDesc).slice(0, 24),
      lang,
    )}<h2>${escapeHtml(t('latestComparisons', lang))}</h2>${comparisonList(comparisons.slice(0, 12), lang)}</section>`;
  }
  if (identity === '/comparisons') {
    return `<section class="max-w-5xl mx-auto">${head}${comparisonList(comparisons, lang)}</section>`;
  }
  if (identity === '/tools') {
    const p = indexes.desktopProgram;
    if (!p) return `<section class="max-w-5xl mx-auto">${head}</section>`;
    const ar = lang === 'ar';
    const cats = p.categories
      .map(
        (c) =>
          `<h2>${escapeHtml(pickLocalized(c.title, lang))}</h2><ul>${c.tools
            .map((tool) => {
              const name = escapeHtml(ar ? tool.ar : tool.en);
              const desc = escapeHtml(ar ? tool.dar : tool.den);
              const href = tool.id ? localizedHref(`/tools/${tool.id}`, lang) : '';
              const label = href ? `<a href="${escapeAttr(href)}">${name}</a>` : `<strong>${name}</strong>`;
              return `<li>${label} — ${desc}</li>`;
            })
            .join('')}</ul>`,
      )
      .join('');
    const mb = (n) => (n ? ` (${(n / 1048576).toFixed(1)} ${ar ? 'ميجابايت' : 'MB'})` : '');
    const downloads = `<p><a href="${escapeAttr(p.downloads.x64)}" download>${escapeHtml(
      (ar ? 'تحميل لويندوز (x64)' : 'Download for Windows (x64)') + mb(p.sizes?.x64),
    )}</a> · <a href="${escapeAttr(p.downloads.arm64)}" download>${escapeHtml((ar ? 'ويندوز ARM64' : 'Windows ARM64') + mb(p.sizes?.arm64))}</a> · <a href="${escapeAttr(
      p.downloads.sums,
    )}" download>SHA256SUMS.txt</a></p>`;
    const stand = (indexes.standalonePrograms || [])
      .filter((app) => app?.id)
      .map((app) => {
        const name = escapeHtml(pickLocalized(app.title, lang));
        const desc = escapeHtml(pickLocalized(app.summary, lang));
        const href = localizedHref(`/tools/${app.id}`, lang);
        return `<li><a href="${escapeAttr(href)}">${name}</a> — ${desc}</li>`;
      })
      .join('');
    const changelog = (p.changelog || []).length
      ? `<section id="changelog"><h2>${escapeHtml(ar ? 'سجل الإصدارات' : 'Release notes')}</h2><ul>${p.changelog
          .map((c) => `<li><strong>${escapeHtml(c.version)}</strong> (${escapeHtml(c.date)}): ${escapeHtml(pickLocalized(c, lang))}</li>`)
          .join('')}</ul></section>`
      : '';
    const faqItems = localizedList(p.faq, lang).filter((f) => f && f.q && f.a);
    const faq = faqItems.length
      ? `<section id="faq"><h2>${escapeHtml(ar ? 'أسئلة شائعة' : 'Frequently asked questions')}</h2>${faqItems
          .map((f) => `<h3>${escapeHtml(f.q)}</h3><p>${escapeHtml(f.a)}</p>`)
          .join('')}</section>`
      : '';
    const standSection = stand
      ? `<section id="other-windows-programs"><h2>${escapeHtml(ar ? 'برامج ويندوز أخرى' : 'Other Windows programs')}</h2><ul>${stand}</ul></section>`
      : '';
    return `<section class="max-w-5xl mx-auto">${head}<section id="netsec-atlas-tools"><h2>${escapeHtml(p.name)} ${escapeHtml(
      p.version,
    )}</h2><p>${escapeHtml(pickLocalized(p.summary, lang))}</p>${downloads}<p>${escapeHtml(pickLocalized(p.requirements, lang))}</p>${cats}</section>${standSection}${changelog}${faq}</section>`;
  }
  if (identity === '/alternatives') {
    const items = (indexes.alternatives || [])
      .map(
        (item) =>
          `<li><a href="${escapeAttr(localizedHref(`/alternatives/${item.slug}`, lang))}">${escapeHtml(
            pickLocalized(item.title, lang),
          )}</a> — ${escapeHtml(pickLocalized(item.excerpt, lang))}</li>`,
      )
      .join('');
    return `<section class="max-w-5xl mx-auto">${head}<ul>${items}</ul></section>`;
  }
  if (identity === '/vendors') {
    const vendors = [...(indexes.vendorsById?.values() || [])]
      .filter((v) => indexes.eligibleDiscoveryRoutes.has(`/vendors/${v.id}`))
      .map(
        (v) =>
          `<li><a href="${escapeAttr(localizedHref(`/vendors/${v.id}`, lang))}">${escapeHtml(pickLocalized(v.label, lang))}</a></li>`,
      )
      .join('');
    return `<section class="max-w-5xl mx-auto">${head}<ul>${vendors}</ul></section>`;
  }
  if (identity === '/categories') {
    const cats = Object.keys(CATEGORY)
      .filter((id) => articles.some((a) => a.categoryId === id))
      .map((id) => {
        const list = articles.filter((a) => a.categoryId === id).sort(byDateDesc).slice(0, 8);
        return `<h2>${escapeHtml(CATEGORY[id][lang])}</h2>${articleList(list, lang, { withExcerpt: false })}`;
      })
      .join('');
    return `<section class="max-w-5xl mx-auto">${head}${cats}</section>`;
  }
  const list = articlesForIdentity(identity, articles, indexes);
  const limit = identity === '/articles' ? list.length : 40;
  const guidesExtra = identity === '/guides'
    ? `<p><a href="${escapeAttr(localizedHref('/tools#manual', lang))}">${escapeHtml(lang === 'ar' ? 'دليل تطبيقات Atlas' : 'Atlas apps setup guide')}</a> · <a href="${escapeAttr(localizedHref('/tools/waraq-pdf', lang))}">${escapeHtml(lang === 'ar' ? 'ورق PDF' : 'Waraq PDF')}</a> · <a href="${escapeAttr(localizedHref('/tools/atlas-bg-remover', lang))}">${escapeHtml(lang === 'ar' ? 'أطلس إزالة الخلفية' : 'Atlas BG Remover')}</a></p>`
    : '';
  return `<section class="max-w-5xl mx-auto">${head}${guidesExtra}${articleList(list.slice(0, limit), lang)}</section>`;
}


function renderAlternative(item, seo) {
  const lang = seo.lang;
  const rows = (item.alternatives || [])
    .map((alt) => {
      const link = alt.comparisonSlug
        ? ` <a href="${escapeAttr(localizedHref(`/comparison/${alt.comparisonSlug}`, lang))}">${escapeHtml(
            lang === 'ar' ? 'المقارنة التفصيلية' : 'Detailed comparison',
          )}</a>`
        : '';
      const pros = (alt.pros?.[lang] || []).map((x) => `<li>${escapeHtml(x)}</li>`).join('');
      const cons = (alt.cons?.[lang] || []).map((x) => `<li>${escapeHtml(x)}</li>`).join('');
      return `<article><h2>${escapeHtml(alt.name)} — ${escapeHtml(alt.product || '')}</h2><p>${escapeHtml(
        pickLocalized(alt.summary, lang),
      )}</p><h3>${escapeHtml(t('pros', lang))}</h3><ul>${pros}</ul><h3>${escapeHtml(t('cons', lang))}</h3><ul>${cons}</ul>${link}</article>`;
    })
    .join('');
  return `<article class="max-w-3xl mx-auto"><h1>${escapeHtml(pickLocalized(item.title, lang))}</h1><p>${escapeHtml(
    pickLocalized(item.excerpt, lang),
  )}</p>${rows}</article>`;
}

/**
 * Returns the inner HTML for <div id="root"> for one route.
 * @param {string} identity language-less route, e.g. /article/foo
 * @param {object} seo resolveRouteSeo() result
 * @param {object} indexes loadContentIndexes() result
 */
export function renderStaticBody(identity, seo, indexes) {
  const lang = seo.lang;
  let main = '';
  let m;
  if ((m = identity.match(/^\/article\/([^/]+)$/)) && indexes.articlesBySlug.get(m[1])) {
    main = renderArticle(indexes.articlesBySlug.get(m[1]), seo, indexes);
  } else if ((m = identity.match(/^\/comparison\/([^/]+)$/)) && indexes.comparisonsBySlug.get(m[1])) {
    main = renderComparison(indexes.comparisonsBySlug.get(m[1]), seo, indexes);
  } else if ((m = identity.match(/^\/page\/([^/]+)$/)) && indexes.pagesBySlug.get(m[1])) {
    main = renderPage(indexes.pagesBySlug.get(m[1]), seo);
  } else if ((m = identity.match(/^\/alternatives\/([^/]+)$/)) && indexes.alternativesBySlug?.get(m[1])) {
    main = renderAlternative(indexes.alternativesBySlug.get(m[1]), seo);
  } else if ((m = identity.match(/^\/tools\/([^/]+)$/)) && indexes.toolsBySlug?.get(m[1])) {
    main = renderTool(indexes.toolsBySlug.get(m[1]), seo);
  } else if ((m = identity.match(/^\/videos\/([^/]+)$/)) && indexes.playlistsBySlug?.get(m[1])) {
    main = renderPlaylist(indexes.playlistsBySlug.get(m[1]), seo, indexes);
  } else if ((m = identity.match(/^\/video\/([^/]+)$/)) && indexes.videosBySlug?.get(m[1])) {
    main = renderVideo(indexes.videosBySlug.get(m[1]), seo, indexes);
  } else if (identity === '/videos') {
    main = renderVideoHub(seo, indexes);
  } else {
    main = renderListing(identity, seo, indexes);
  }
  const trail = breadcrumbTrail(identity, seo, indexes);
  const crumbs = identity === '/' ? '' : breadcrumbs(trail, lang);
  const otherLangAvailable = seo.alternates.length > 0;
  return `<div data-prerendered="true" lang="${lang}" dir="${seo.dir}">${siteHeader(identity, lang, otherLangAvailable)}<main class="container mx-auto px-4 py-8">${crumbs}${main}</main>${siteFooter(
    lang,
    indexes,
  )}</div>`;
}
