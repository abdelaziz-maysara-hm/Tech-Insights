import assert from 'node:assert/strict';
import {
  existsSync,
  mkdtempSync,
  mkdirSync,
  readFileSync,
  rmSync,
  writeFileSync,
} from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import {
  assertSeoQuality,
  buildHreflangAlternates,
  detectLocale,
  escapeAttr,
  escapeHtml,
  injectSeoIntoShell,
  isHreflangEligibleForRoute,
  pickLocalized,
  prerenderSeoRoutes,
  splitSsrMarkup,
  resolveRouteSeo,
  routeIdentityFromPathname,
  safeJsonLd,
} from './seo-prerender.mjs';

const shell = `<!doctype html>
<html lang="en">
<head>
  <meta charset="UTF-8" />
  <title>NetSec Atlas</title>
  <script type="module" crossorigin src="/assets/index-TEST.js"></script>
  <link rel="stylesheet" crossorigin href="/assets/index-TEST.css">
</head>
<body><div id="root"></div></body>
</html>`;

function makeIndexes(overrides = {}) {
  return {
    articlesBySlug: new Map([
      [
        'sample-article',
        {
          slug: 'sample-article',
          title: { ar: 'عنوان عربي', en: 'English Title' },
          excerpt: { ar: 'وصف عربي', en: 'English description' },
          heroImage: 'https://cdn.example/img.jpg',
          date: '2024-01-15',
          author: { name: { ar: 'كاتب', en: 'Author' } },
        },
      ],
      [
        'evil-article',
        {
          slug: 'evil-article',
          title: { ar: '</title><script>alert(1)</script>', en: 'Evil "Title"' },
          excerpt: { ar: 'desc "x" & y', en: 'desc "x" & y' },
          heroImage: '',
          date: '2024-01-01',
          author: { name: { ar: 'A', en: 'A' } },
        },
      ],
    ]),
    comparisonsBySlug: new Map(),
    pagesBySlug: new Map(),
    vendorsById: new Map([
      [
        'fortinet',
        {
          id: 'fortinet',
          label: { ar: 'Fortinet', en: 'Fortinet' },
          description: { ar: 'جدران نارية', en: 'Firewalls' },
        },
      ],
    ]),
    domainsById: new Map([
      [
        'cybersecurity',
        {
          id: 'cybersecurity',
          label: { ar: 'الأمن السيبراني', en: 'Cybersecurity' },
          description: { ar: 'وصف أمن', en: 'Security desc' },
        },
      ],
    ]),
    reviewedContentRoutes: new Set(),
    eligibleDiscoveryRoutes: new Set(['/', '/articles', '/troubleshooting', '/guides']),
    ...overrides,
  };
}

test('locale and identity helpers', () => {
  assert.equal(detectLocale('/ar/article/x'), 'ar');
  assert.equal(detectLocale('/en/articles'), 'en');
  assert.equal(routeIdentityFromPathname('/ar/article/sample-article'), '/article/sample-article');
  assert.equal(routeIdentityFromPathname('/en/'), '/');
  assert.equal(routeIdentityFromPathname('/ar/articles'), '/articles');
});

test('hreflang eligibility is conservative', () => {
  const indexes = makeIndexes();
  assert.equal(isHreflangEligibleForRoute('/articles', indexes), true);
  assert.equal(isHreflangEligibleForRoute('/article/sample-article', indexes), false);
  assert.equal(buildHreflangAlternates('/article/sample-article', false).length, 0);
  assert.equal(buildHreflangAlternates('/', true).length, 3);
});

test('Arabic home SEO', () => {
  const seo = resolveRouteSeo('/ar/', makeIndexes());
  assert.equal(seo.lang, 'ar');
  assert.equal(seo.dir, 'rtl');
  assert.equal(seo.canonical, 'https://netsecatlas.com/ar/');
  assert.ok(seo.alternates.length === 3);
  assert.equal(assertSeoQuality(seo, '/ar/').length, 0);
});

test('English home SEO', () => {
  const seo = resolveRouteSeo('/en/', makeIndexes());
  assert.equal(seo.lang, 'en');
  assert.equal(seo.dir, 'ltr');
  assert.equal(seo.canonical, 'https://netsecatlas.com/en/');
});

test('Arabic article SEO with JSON-LD fields', () => {
  const seo = resolveRouteSeo('/ar/article/sample-article', makeIndexes());
  assert.equal(seo.source, 'article');
  assert.equal(seo.title, 'عنوان عربي');
  assert.equal(seo.description, 'وصف عربي');
  assert.equal(seo.canonical, 'https://netsecatlas.com/ar/article/sample-article');
  assert.equal(seo.type, 'article');
  assert.equal(seo.alternates.length, 0);
});

test('English article path still resolves English fields when present', () => {
  const seo = resolveRouteSeo('/en/article/sample-article', makeIndexes());
  assert.equal(seo.lang, 'en');
  assert.equal(seo.title, 'English Title');
  assert.equal(seo.description, 'English description');
});

test('section route metadata', () => {
  const seo = resolveRouteSeo('/ar/troubleshooting', makeIndexes());
  assert.equal(seo.source, 'section');
  assert.match(seo.title, /استكشاف|Troubleshooting/);
  assert.equal(seo.canonical, 'https://netsecatlas.com/ar/troubleshooting');
});

test('unreviewed content must not get hreflang alternates', () => {
  const seo = resolveRouteSeo('/ar/article/sample-article', makeIndexes());
  assert.equal(seo.alternates.length, 0);
});

test('escaping prevents HTML breakout', () => {
  const seo = resolveRouteSeo('/ar/article/evil-article', makeIndexes());
  const html = injectSeoIntoShell(shell, seo);
  assert.ok(html.includes('&lt;/title&gt;'));
  assert.ok(!html.includes('</title><script>alert'));
  assert.ok(html.includes('/assets/index-TEST.js'));
  assert.ok(html.includes('/assets/index-TEST.css'));
  const ld = html.match(/application\/ld\+json[^>]*>([\s\S]*?)<\/script>/);
  assert.ok(ld);
  assert.ok(!ld[1].includes('</script>'));
});

test('canonical equals og:url and quality gate', () => {
  const seo = resolveRouteSeo('/en/articles', makeIndexes());
  const html = injectSeoIntoShell(shell, seo);
  const canonical = html.match(/rel="canonical" href="([^"]+)"/)[1];
  const ogUrl = html.match(/property="og:url" content="([^"]+)"/)[1];
  assert.equal(canonical, ogUrl);
  assert.equal(canonical, 'https://netsecatlas.com/en/articles');
  assert.equal((html.match(/rel="canonical"/g) || []).length, 1);
  assert.ok(!canonical.includes('Tech-Insights'));
});

test('inject preserves vite assets and sets lang/dir', () => {
  const seo = resolveRouteSeo('/ar/', makeIndexes());
  const html = injectSeoIntoShell(shell, seo);
  assert.match(html, /<html lang="ar" dir="rtl"[^>]*>/);
  assert.ok(html.includes('src="/assets/index-TEST.js"'));
  assert.ok(html.includes('href="/assets/index-TEST.css"'));
});

test('prerenderSeoRoutes writes all sitemap paths and keeps unknown out', async () => {
  const dir = mkdtempSync(join(tmpdir(), 'nsa-seo-'));
  try {
    const distPublic = join(dir, 'public');
    mkdirSync(distPublic, { recursive: true });
    writeFileSync(join(distPublic, 'index.html'), shell, 'utf8');
    const xml = `<?xml version="1.0"?>
    <urlset>
      <url><loc>https://netsecatlas.com/ar/</loc></url>
      <url><loc>https://netsecatlas.com/en/</loc></url>
      <url><loc>https://netsecatlas.com/ar/articles</loc></url>
      <url><loc>https://netsecatlas.com/ar/article/sample-article</loc></url>
      <url><loc>https://netsecatlas.com/en/article/sample-article</loc></url>
      <url><loc>https://evil.example/ar/</loc></url>
    </urlset>`;
    const result = await prerenderSeoRoutes({
      distPublic,
      sitemapXml: xml,
      shellHtml: shell,
      indexes: makeIndexes(),
    });
    assert.equal(result.written, 5);
    assert.equal(result.rejected.length, 1);
    assert.ok(existsSync(join(distPublic, 'ar', 'index.html')));
    assert.ok(existsSync(join(distPublic, 'en', 'index.html')));
    assert.ok(existsSync(join(distPublic, 'ar', 'articles.html')));
    assert.ok(existsSync(join(distPublic, 'ar', 'articles', 'index.html')));
    assert.ok(existsSync(join(distPublic, 'ar', 'article', 'sample-article.html')));
    assert.ok(existsSync(join(distPublic, 'ar', 'article', 'sample-article', 'index.html')));
    const articleHtml = readFileSync(
      join(distPublic, 'ar', 'article', 'sample-article.html'),
      'utf8',
    );
    assert.ok(articleHtml.includes('عنوان عربي'));
    assert.ok(articleHtml.includes('application/ld+json'));
    assert.ok(!articleHtml.includes('data-hydrate="app"'), 'unit tests omit renderBody and must stay on the static body');
    assert.ok(!articleHtml.includes('__NSS_DATA__'));
    const slashStub = readFileSync(
      join(distPublic, 'ar', 'article', 'sample-article', 'index.html'),
      'utf8',
    );
    assert.match(slashStub, /http-equiv="refresh"/);
    assert.match(slashStub, /url=\/ar\/article\/sample-article/);
    assert.match(slashStub, /rel="canonical" href="https:\/\/netsecatlas\.com\/ar\/article\/sample-article"/);
    assert.match(slashStub, /name="robots" content="noindex, follow"/);
    assert.ok(!slashStub.includes('عنوان عربي'));
    assert.ok(!existsSync(join(distPublic, 'unknown', 'index.html')));
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test('escape helpers and json-ld safety', () => {
  assert.equal(escapeHtml('<x>'), '&lt;x&gt;');
  assert.equal(escapeAttr('"&"'), '&quot;&amp;&quot;');
  assert.ok(safeJsonLd({ a: '</script>' }).includes('\\u003c'));
  assert.equal(pickLocalized({ ar: 'أ', en: 'E' }, 'ar'), 'أ');
});

test('desktop tool routes resolve localized metadata, alternates and SoftwareApplication JSON-LD', () => {
  const indexes = makeIndexes({
    toolsBySlug: new Map([
      [
        'sample-tool',
        {
          slug: 'sample-tool',
          title: { ar: 'أداة تجريبية', en: 'Sample Tool' },
          metaDescription: { ar: 'وصف الأداة', en: 'Tool description' },
        },
      ],
    ]),
    eligibleDiscoveryRoutes: new Set(['/tools/sample-tool']),
  });
  const ar = resolveRouteSeo('/ar/tools/sample-tool', indexes);
  assert.equal(ar.source, 'tool');
  assert.equal(ar.title, 'أداة تجريبية');
  assert.equal(ar.alternates.length, 3);
  const en = resolveRouteSeo('/en/tools/sample-tool', indexes);
  assert.equal(en.title, 'Sample Tool');
  assert.equal(en.description, 'Tool description');
  const html = injectSeoIntoShell(shell, en);
  assert.match(html, /"@type":"SoftwareApplication"/);
  assert.equal(resolveRouteSeo('/ar/tools/missing', indexes).source, 'fallback');
});

test('splitSsrMarkup moves leading preload links out of the body', () => {
  const markup = '<link rel="preload" as="image" href="/a.jpg" /><link rel="preload" as="image" href="/b.jpg" /><div>app</div>';
  const split = splitSsrMarkup(markup);
  assert.ok(split.headHtml.includes('href="/a.jpg"'));
  assert.ok(split.headHtml.includes('href="/b.jpg"'));
  assert.equal(split.bodyHtml, '<div>app</div>');
});

test('injectSeoIntoShell marks #root for hydrateRoot and inlines SSR data', () => {
  const html = injectSeoIntoShell(shell, {
    lang: 'ar',
    dir: 'rtl',
    title: 'اختبار',
    description: 'وصف',
    canonical: 'https://netsecatlas.com/ar/article/sample-article',
    alternates: [],
    type: 'article',
    robots: 'index, follow',
    source: 'article',
  }, {
    bodyHtml: '<main><h1>مقال</h1></main>',
    hydrateApp: true,
    ssrData: { article: { slug: 'sample-article', body: { ar: '<em>x</em>' } } },
  });
  assert.ok(html.includes('id="root" data-hydrate="app"'));
  assert.ok(html.includes('window.__NSS_DATA__='));
  assert.ok(html.includes('\\u003cem>x\\u003c/em>'));
  assert.equal(html.includes('<em>x</em>'), false);
  assert.ok(html.includes('<main><h1>مقال</h1></main>'));
});

test('article dateModified comes from an explicit field, not the whole articles.json file date', () => {
  const indexes = makeIndexes();
  const seo = resolveRouteSeo('/en/article/sample-article', indexes);
  assert.equal(seo.datePublished, '2024-01-15');
  assert.equal(seo.dateModified, '');
  const withUpdated = makeIndexes();
  withUpdated.articlesBySlug.get('sample-article').dateModified = '2026-03-01';
  const updated = resolveRouteSeo('/en/article/sample-article', withUpdated);
  assert.equal(updated.dateModified, '2026-03-01');
});

test('injectSeoIntoShell writes article:modified_time and keeps dateModified in JSON-LD', () => {
  const html = injectSeoIntoShell(shell, {
    lang: 'en',
    dir: 'ltr',
    title: 'English Title',
    description: 'English description',
    canonical: 'https://netsecatlas.com/en/article/sample-article',
    alternates: [],
    type: 'article',
    robots: 'index, follow',
    source: 'article',
    datePublished: '2024-01-15',
    dateModified: '2026-05-20',
    authorName: 'Author',
  });
  assert.match(html, /property="article:published_time" content="2024-01-15"/);
  assert.match(html, /property="article:modified_time" content="2026-05-20"/);
  const ld = html.match(/id="jsonld-article">([\s\S]*?)<\/script>/);
  assert.ok(ld);
  const data = JSON.parse(ld[1]);
  assert.equal(data.datePublished, '2024-01-15');
  assert.equal(data.dateModified, '2026-05-20');
});


test('injectSeoIntoShell emits FAQPage JSON-LD when extras include it, and omits it otherwise', () => {
  const faq = {
    '@context': 'https://schema.org',
    '@type': 'FAQPage',
    mainEntity: [
      {
        '@type': 'Question',
        name: 'Why does this happen?',
        acceptedAnswer: { '@type': 'Answer', text: 'Because the chain is incomplete.' },
      },
    ],
  };
  const withFaq = injectSeoIntoShell(shell, {
    lang: 'en',
    dir: 'ltr',
    title: 'English Title',
    description: 'English description',
    canonical: 'https://netsecatlas.com/en/article/sample-article',
    alternates: [],
    type: 'article',
    robots: 'index, follow',
    source: 'article',
    datePublished: '2024-01-15',
  }, { jsonLd: [['jsonld-faq', faq]] });
  assert.match(withFaq, /id="jsonld-faq"/);
  assert.match(withFaq, /"@type":"FAQPage"/);
  assert.match(withFaq, /Why does this happen\?/);

  const without = injectSeoIntoShell(shell, {
    lang: 'en',
    dir: 'ltr',
    title: 'English Title',
    description: 'English description',
    canonical: 'https://netsecatlas.com/en/article/sample-article',
    alternates: [],
    type: 'article',
    robots: 'index, follow',
    source: 'article',
    datePublished: '2024-01-15',
  });
  assert.doesNotMatch(without, /id="jsonld-faq"/);
});

test('BreadcrumbList items use an object item with @id and name, and skip blank names', () => {
  const seo = {
    lang: 'en',
    dir: 'ltr',
    title: 'English Title',
    description: 'English description that is long enough for quality checks.',
    canonical: 'https://netsecatlas.com/en/article/sample-article',
    robots: 'index, follow',
    image: 'https://cdn.example/img.jpg',
    type: 'article',
    alternates: [],
    source: 'article',
  };
  const html = injectSeoIntoShell(shell, seo, {
    breadcrumbs: [
      ['Home', 'https://netsecatlas.com/en/'],
      ['  ', 'https://netsecatlas.com/en/articles'],
      ['English Title', 'https://netsecatlas.com/en/article/sample-article'],
    ],
  });
  const m = html.match(/<script type="application\/ld\+json" id="jsonld-breadcrumbs">([\s\S]*?)<\/script>/);
  assert.ok(m, 'missing breadcrumb JSON-LD');
  const data = JSON.parse(m[1]);
  assert.equal(data['@type'], 'BreadcrumbList');
  assert.equal(data.itemListElement.length, 2);
  assert.equal(data.itemListElement[0].position, 1);
  assert.equal(data.itemListElement[0].name, 'Home');
  assert.deepEqual(data.itemListElement[0].item, {
    '@id': 'https://netsecatlas.com/en/',
    name: 'Home',
  });
  assert.equal(data.itemListElement[1].position, 2);
  assert.equal(data.itemListElement[1].name, 'English Title');
  assert.equal(data.itemListElement[1].item['@id'], 'https://netsecatlas.com/en/article/sample-article');
  assert.ok(!JSON.stringify(data).includes('Unnamed'));
});
