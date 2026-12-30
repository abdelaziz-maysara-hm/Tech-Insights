/**
 * Post-build checks on dist/public (run after `pnpm run build`).
 * Verifies what GitHub Pages will actually serve.
 */
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';

const dist = fileURLToPath(new URL('../dist/public/', import.meta.url));
const read = (rel) => readFileSync(join(dist, rel), 'utf8');
const textOf = (html) => {
  const m = html.match(/<div id="root"[^>]*>/);
  const start = m ? html.indexOf(m[0]) : -1;
  return html.slice(start).replace(/<script[\s\S]*?<\/script>/g, ' ').replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim();
};

/** File GitHub Pages serves for an extensionless URL path. */
function servedFile(pathname) {
  const clean = pathname.replace(/^\/+/, '');
  if (clean === '' ) return 'index.html';
  if (clean.endsWith('/')) return `${clean}index.html`;
  if (/\.[a-z0-9]+$/i.test(clean)) return clean;
  return existsSync(join(dist, `${clean}.html`)) ? `${clean}.html` : `${clean}/index.html`;
}

test('dist exists (run `pnpm run build` first)', () => {
  assert.ok(existsSync(join(dist, 'index.html')));
});

test('every sitemap URL resolves to a prerendered file with real body content', () => {
  const xml = read('sitemap.xml');
  const urls = [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => m[1]);
  assert.ok(urls.length > 400, `only ${urls.length} URLs`);
  for (const url of urls) {
    const { pathname } = new URL(url);
    const file = servedFile(pathname);
    if (!pathname.endsWith('/')) {
      assert.ok(existsSync(join(dist, `${pathname.slice(1)}.html`)), `missing 200 twin for ${pathname}`);
    }
    const html = read(file);
    assert.match(html, new RegExp(`<link rel="canonical" href="${url.replace(/[.?]/g, '\\$&')}" />`), url);
    assert.ok(textOf(html).length > 150, `thin static body for ${url}`);
    assert.match(html, /id="root" data-hydrate="app"/, `missing data-hydrate for ${url}`);
  }
});

test('localized program catalogue links to six distinct app pages with correct metadata and downloads', () => {
  const { programs } = JSON.parse(readFileSync(new URL('../src/content/standalone-programs.json', import.meta.url), 'utf8'));
  const appIds = ['netsec-atlas-tools', ...programs.filter((p) => p.legacyAnchor).map((p) => p.id)];
  assert.equal(appIds.length, 6);
  for (const lang of ['ar', 'en']) {
    const hub = read(`${lang}/tools.html`);
    for (const category of ['pdf', 'media', 'images', 'clipboard']) assert.ok(hub.includes(`id="programs-${category}"`), category);
    for (const id of appIds) {
      const pathname = `/${lang}/tools/${id}`;
      assert.ok(hub.includes(`href="${pathname}"`), pathname);
      const html = read(`${pathname.slice(1)}.html`);
      assert.match(html, new RegExp(`<link rel="canonical" href="https://netsecatlas.com${pathname}"`));
      for (const alternate of ['ar', 'en']) {
        assert.ok(html.includes(`hreflang="${alternate}" href="https://netsecatlas.com/${alternate}/tools/${id}"`), pathname);
      }
      assert.match(html, /"@type":"SoftwareApplication"/);
      const app = programs.find((p) => p.id === id);
      if (app) {
        assert.ok(html.includes(`href="${app.download}" download`), pathname);
        assert.ok(html.includes(app.sha256), pathname);
        assert.ok(hub.includes(`id="${app.legacyAnchor}"`), pathname);
      } else {
        for (const file of ['NetSecAtlasTools.exe', 'NetSecAtlasTools-arm64.exe', 'SHA256SUMS.txt']) {
          assert.ok(html.includes(`href="/downloads/${file}" download`), pathname);
        }
        assert.match(html, lang === 'ar' ? /نوع النظام/ : /System type/);
      }
    }
    assert.match(hub, lang === 'ar' ? /ابحث في الأدوات/ : /Search tools/);
    assert.match(hub, lang === 'ar' ? /الشروحات المنشورة فقط/ : /Published guides only/);
    const { toolCount, categories } = JSON.parse(readFileSync(new URL('../src/content/desktop-program.json', import.meta.url), 'utf8'));
    const guides = categories.reduce((sum, category) => sum + category.tools.length, 0);
    const catalogue = hub.match(/<section id="all-tools"[^>]*>[\s\S]*?<\/section>/)?.[0] ?? '';
    assert.ok(catalogue, `${lang} catalogue must be prerendered`);
    assert.ok(catalogue.includes(lang === 'ar' ? `فهرس الأدوات (${toolCount})` : `Tool catalogue (${toolCount})`));
    assert.ok(catalogue.includes(lang === 'ar' ? `منها ${guides} أداة لها شرح منشور` : `${guides} have published web guides`));
    const guideLinks = [...catalogue.matchAll(new RegExp(`href="/${lang}/tools/[^"]+"`, 'g'))];
    assert.equal(guideLinks.length, guides, `${lang} rendered guide links`);
    const marker = lang === 'ar' ? 'لا يوجد شرح منشور بعد' : 'no web guide yet';
    assert.equal(catalogue.split(marker).length - 1, toolCount - guides, `${lang} distinctly labelled app-only tool cards`);
  }
});

test('article pages contain the full article text in static HTML (ar and en)', () => {
  for (const lang of ['ar', 'en']) {
    const html = read(`${lang}/article/2fa-practical-guide.html`);
    assert.match(html, new RegExp(`<html lang="${lang}"`));
    assert.ok(textOf(html).split(' ').length > 400);
    assert.match(html, /<h1[\s>]/);
    assert.match(html, /<h2[\s>]/);
  }
});

test('every RSS item link resolves to a built page', () => {
  for (const feed of ['rss.xml', 'ar/rss.xml', 'en/rss.xml']) {
    const xml = read(feed);
    const links = [...xml.matchAll(/<item>[\s\S]*?<link>([^<]+)<\/link>/g)].map((m) => m[1]);
    assert.equal(links.length, 50, feed);
    for (const link of links) {
      const file = servedFile(new URL(link).pathname);
      assert.ok(existsSync(join(dist, file)), `${feed}: ${link} → ${file}`);
    }
  }
});

test('legacy un-prefixed URLs forward to /ar/ canonicals', () => {
  const html = read('article/2fa-practical-guide.html');
  assert.match(html, /url=\/ar\/article\/2fa-practical-guide/);
  assert.ok(existsSync(join(dist, 'articles.html')));
});

test('root page is crawlable and 404 page is noindex', () => {
  const root = read('index.html');
  assert.match(root, /<link rel="canonical" href="https:\/\/netsecatlas.com\/ar\/" \/>/);
  assert.ok(textOf(root).length > 500);
  assert.match(read('404.html'), /<meta name="robots" content="noindex, follow" \/>/);
});


function walkHtml(dir, rel = '') {
  const out = [];
  for (const ent of readdirSync(dir, { withFileTypes: true })) {
    if (ent.name === 'downloads' || ent.name === 'assets' || ent.name === 'icons' || ent.name.startsWith('.')) continue;
    const next = rel ? `${rel}/${ent.name}` : ent.name;
    if (ent.isDirectory()) out.push(...walkHtml(join(dir, ent.name), next));
    else if (ent.name.endsWith('.html')) out.push(next);
  }
  return out;
}

function isRedirectStub(html) {
  return /http-equiv=["']refresh["']/i.test(html) || /<script>location\.replace\(/.test(html);
}

function robotsContent(html) {
  const m = html.match(/<meta\s+name=["']robots["']\s+content=["']([^"']+)["']/i);
  return m ? m[1].toLowerCase() : '';
}

function canonicalHref(html) {
  const m = html.match(/<link\s+rel=["']canonical["']\s+href=["']([^"']+)["']/i);
  return m ? m[1] : '';
}

test('search pages exist in both languages and are noindex', () => {
  for (const lang of ['ar', 'en']) {
    const html = read(`${lang}/search.html`);
    assert.match(robotsContent(html), /noindex/);
    assert.ok(!isRedirectStub(html));
    const stub = read(`${lang}/search/index.html`);
    assert.ok(isRedirectStub(stub));
    assert.match(robotsContent(stub), /noindex/);
    assert.equal(canonicalHref(stub), `https://netsecatlas.com/${lang}/search`);
  }
});

test('IndexNow key file is deployed at the site root', () => {
  const key = '13a10f8dd925f0cae8bb47017b2b8ba2';
  assert.equal(read(`${key}.txt`).trim(), key);
});

test('prerendered indexable pages are all listed in the sitemap', () => {
  const xml = read('sitemap.xml');
  const sitemap = new Set([...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => m[1]));
  const indexable = new Set();
  for (const rel of walkHtml(dist)) {
    if (rel === '404.html') continue;
    const html = read(rel);
    if (isRedirectStub(html)) continue;
    if (/\bnoindex\b/.test(robotsContent(html))) continue;
    const canonical = canonicalHref(html);
    if (!/^https:\/\/netsecatlas\.com\/(ar|en)\//.test(canonical)) continue;
    indexable.add(canonical);
  }
  const missing = [...indexable].filter((url) => !sitemap.has(url)).sort();
  assert.equal(missing.length, 0, `indexable pages missing from sitemap: ${missing.slice(0, 20).join(', ')}`);
});

test('every sitemap URL is a 200 indexable prerendered page, not a redirect or noindex', () => {
  const xml = read('sitemap.xml');
  const urls = [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => m[1]);
  assert.ok(!urls.some((u) => u.includes('/search')));
  for (const url of urls) {
    const { pathname } = new URL(url);
    const file = servedFile(pathname);
    assert.ok(existsSync(join(dist, file)), `sitemap URL has no built file (would not be 200): ${url}`);
    const html = read(file);
    assert.ok(!isRedirectStub(html), `sitemap lists a redirect-only URL: ${url}`);
    assert.ok(!/\bnoindex\b/.test(robotsContent(html)), `sitemap lists a noindex URL: ${url}`);
    assert.match(html, /<meta name="robots" content="index, follow" \/>/);
  }
});

test('trailing-slash variants are lightweight redirect stubs to the canonical URL', () => {
  const xml = read('sitemap.xml');
  const urls = [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((m) => m[1]);
  for (const url of urls) {
    const { pathname } = new URL(url);
    if (pathname === '/ar/' || pathname === '/en/') {
      const html = read(`${pathname.slice(1)}index.html`);
      assert.ok(!isRedirectStub(html), `${pathname} should stay a full page`);
      assert.ok(textOf(html).length > 150, pathname);
      continue;
    }
    const slashFile = `${pathname.slice(1)}/index.html`;
    assert.ok(existsSync(join(dist, slashFile)), `missing slash stub for ${url}`);
    const html = read(slashFile);
    assert.ok(isRedirectStub(html), slashFile);
    assert.match(robotsContent(html), /noindex/);
    assert.equal(canonicalHref(html), url);
    assert.ok(!/data-hydrate="app"/.test(html), slashFile);
    assert.match(html, new RegExp(`url=${pathname.replace(/[.?]/g, '\\$&')}`));
  }
});

test('indexable pages emit BreadcrumbList items with names and @id objects', () => {
  const html = read('en/article/2fa-practical-guide.html');
  const m = html.match(/<script type="application\/ld\+json" id="jsonld-breadcrumbs">([\s\S]*?)<\/script>/);
  assert.ok(m);
  const data = JSON.parse(m[1]);
  assert.ok(data.itemListElement.length > 1);
  for (const item of data.itemListElement) {
    assert.ok(String(item.name || '').trim(), `empty breadcrumb name in ${item.position}`);
    assert.equal(typeof item.item, 'object');
    assert.ok(item.item['@id']);
    assert.equal(item.item.name, item.name);
  }
});

test('bilingual article indexes link to canonical topic hubs with grouped content', () => {
  for (const lang of ['ar', 'en']) {
    const sitemap = read('sitemap.xml');
    let first;
    for (const listing of ['articles', 'guides', 'troubleshooting']) {
      const html = read(`${lang}/${listing}.html`);
      const nav = html.match(/<nav aria-labelledby="browse-article-topics"[\s\S]*?<\/nav>/)?.[0];
      assert.ok(nav, `${lang}/${listing}: topic links missing from initial HTML`);
      const topics = [...nav.matchAll(/href="(\/(?:ar|en)\/topic\/[a-z0-9-]+)"/g)].map((m) => m[1]);
      assert.ok(topics.length > 0 && topics.length <= 8);
      assert.equal(new Set(topics).size, topics.length);
      assert.ok(nav.includes(`href="/${lang}/categories"`));
      for (const path of topics) {
        assert.ok(path.startsWith(`/${lang}/`), path);
        assert.ok(sitemap.includes(`<loc>https://netsecatlas.com${path}</loc>`), path);
      }
      first ??= topics[0];
    }
    const topic = read(servedFile(first));
    const groups = [...topic.matchAll(/<section id="(?:guides|troubleshooting|articles)" aria-labelledby="topic-[^"]+"[\s\S]*?<\/section>/g)];
    assert.ok(groups.length >= 2, first);
    const destinations = groups.flatMap(([group]) =>
      [...group.matchAll(/href="(\/(?:ar|en)\/article\/[a-z0-9-]+)"/g)].map((m) => m[1]));
    assert.ok(destinations.length >= 2, first);
    assert.equal(new Set(destinations).size, destinations.length, first);
  }
});

test('localized Postman/Insomnia comparison focuses on REST testing and collection migration', () => {
  for (const lang of ['ar', 'en']) {
    const html = read(`${lang}/comparison/postman-vs-insomnia.html`);
    assert.ok(html.includes(`rel="canonical" href="https://netsecatlas.com/${lang}/comparison/postman-vs-insomnia"`));
    assert.match(html, lang === 'ar' ? /اختبار واجهات REST/ : /Which API Client Should You Use/);
    assert.match(textOf(html), /Inso CLI/);
    if (lang === "en") assert.match(textOf(html), /Keep Postman for shared workspaces and scheduled REST API checks/);
    assert.doesNotMatch(textOf(html), /Noticeably lighter and quicker/);
  }
});

test('article directory keeps all canonical links in static HTML behind a native disclosure', () => {
  for (const lang of ['ar', 'en']) {
    const html = read(`${lang}/articles.html`);
    const results = html.match(/<section aria-labelledby="article-results"[\s\S]*?<\/section>/)?.[0];
    assert.ok(results, `${lang}: article results are missing`);
    const links = (source) => [...source.matchAll(new RegExp(`href="(/${lang}/article/[a-z0-9-]+)"`, 'g'))].map(([, path]) => path);
    const disclosure = results.match(/<details(?![^>]*\bopen\b)[^>]*><summary\b[\s\S]*?<\/details>/)?.[0];
    assert.ok(disclosure, `${lang}: remaining articles should initially be collapsed`);
    assert.equal(links(results.slice(0, results.indexOf(disclosure))).length, 24);
    const articleUrls = [...read('sitemap.xml').matchAll(new RegExp(`<loc>https://netsecatlas.com(/${lang}/article/[a-z0-9-]+)</loc>`, 'g'))].map(([, path]) => path);
    assert.deepEqual(links(results).sort(), articleUrls.sort(), `${lang}: every canonical article must remain linked exactly once`);
  }
});

test('English curl/wget/Insomnia guide leads with the tool choice and preserves its canonical', () => {
  const html = read('en/article/curl-wget-vs-insomnia-api-testing.html');
  assert.match(html, /curl vs wget vs Insomnia: API Requests or Downloads/);
  assert.match(html, /rel="canonical" href="https:\/\/netsecatlas\.com\/en\/article\/curl-wget-vs-insomnia-api-testing"/);
  assert.match(textOf(html), /Use curl for a one-off HTTP request.*Use Insomnia.*Use wget to download or resume a file/);
  assert.match(html, /insomnia\/import-export\//);
});

test('English Kiwi CatTools article distinguishes free backups from SolarWinds NCM', () => {
  const html = read('en/article/kiwi-cattools-alternatives.html');
  assert.match(html, /Kiwi CatTools Alternatives: Free Config Backups vs NCM/);
  assert.match(textOf(html), /Start with Oxidized.*Shortlisting SolarWinds Network Configuration Manager/);
  assert.ok(html.includes('href="https://www.solarwinds.com/network-configuration-manager"'));
  assert.ok(html.includes('rel="canonical" href="https://netsecatlas.com/en/article/kiwi-cattools-alternatives"'));
});

test('vendor pages previously classified as soft 404 publish useful bilingual guidance in raw HTML', () => {
  const checks = {
    splunk: ['/article/how-siem-actually-works', '/article/log-retention-siem-basics'],
    trellix: ['/article/endpoint-vulnerability-management-guide', '/article/how-edr-actually-works'],
    broadcom: ['/article/data-loss-prevention-dlp-guide', '/comparison/microsoft-purview-vs-traditional-dlp-tools'],
  };
  const sitemap = read('sitemap.xml');
  for (const [vendor, paths] of Object.entries(checks)) {
    for (const lang of ['ar', 'en']) {
      const path = `/${lang}/vendors/${vendor}`;
      const html = read(`${path.slice(1)}.html`);
      const main = html.match(/<main\b[^>]*>([\s\S]*?)<\/main>/i)?.[1] || '';
      assert.match(main, lang === 'ar' ? /خطوات التقييم العملي/ : /Practical evaluation checklist/);
      assert.ok(main.replace(/<[^>]+>/g, ' ').trim().split(/\s+/).length >= 150, path);
      assert.match(html, /<meta name="robots" content="index, follow"/);
      assert.ok(html.includes(`rel="canonical" href="https://netsecatlas.com${path}"`), path);
      assert.ok(sitemap.includes(`<loc>https://netsecatlas.com${path}</loc>`));
      for (const target of paths) {
        const localized = `/${lang}${target}`;
        assert.ok(main.includes(`href="${localized}"`), localized);
        assert.ok(sitemap.includes(`<loc>https://netsecatlas.com${localized}</loc>`), localized);
      }
    }
  }
});
