/**
 * Phase 10 (December 2026): owner-approved articles from Search Console demand and
 * current topics. Arabic and English are written independently; every article
 * carries a real date, stable id, FAQ (-> FAQPage JSON-LD), primary-source
 * references and internal links that resolve.
 */
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import test from 'node:test';
import { extractArticleFaq } from '../src/lib/articleFaq.ts';

const readJson = (rel) => JSON.parse(readFileSync(new URL(rel, import.meta.url), 'utf8'));
const articles = readJson('../src/content/articles.json');
const index = readJson('../src/content/articles-index.json');
const comparisons = readJson('../src/content/comparisons.json');
const slugs = new Set(articles.map((a) => a.slug));
const comparisonSlugs = new Set(comparisons.map((c) => c.slug));
const dist = new URL('../dist/public/', import.meta.url).pathname;
const NEW = readdirSync(new URL('./phase10/content/', import.meta.url)).filter((f) => f.endsWith('.mjs')).map((f) => f.replace(/\.mjs$/, ''));
const records = NEW.map((slug) => articles.find((a) => a.slug === slug));

test('every phase 10 module is applied with a stable id and a real date', () => {
  assert.ok(NEW.length >= 5);
  const ids = new Set();
  for (const [i, a] of records.entries()) {
    assert.ok(a, NEW[i]);
    assert.match(a.id, /^art-p10-\d{3}$/);
    assert.ok(!ids.has(a.id), `duplicate id ${a.id}`);
    ids.add(a.id);
    assert.ok(a.date >= '2026-12-06', `${a.slug}: never backdate`);
    assert.equal(a.englishEdition, 'independent');
    assert.notEqual(a.translationStatus, 'reviewed');
    assert.equal(a.isFeatured, false);
    assert.ok(index.some((x) => x.slug === a.slug && !('body' in x)), `${a.slug} missing from index`);
  }
  for (const a of records) assert.equal(articles.filter((x) => x.id === a.id).length, 1, `${a.id} reused by another article`);
});

test('bodies have FAQ, references, length floors and independent outlines', () => {
  for (const a of records) {
    for (const lang of ['ar', 'en']) {
      const body = a.body[lang];
      assert.match(body, /^## (الأسئلة الشائعة|FAQ)$/m, `${a.slug} ${lang} FAQ`);
      assert.match(body, /^## (المراجع|References)$/m, `${a.slug} ${lang} references`);
      assert.ok(extractArticleFaq(body, lang).length >= 3, `${a.slug} ${lang}: at least 3 FAQ items`);
      const refs = body.split(/^## (?:المراجع|References)$/m)[1] || '';
      assert.ok((refs.match(/\]\(https:\/\//g) || []).length >= 3, `${a.slug} ${lang}: at least 3 source links`);
      assert.ok(body.split(/\s+/).length >= (lang === 'ar' ? 500 : 540), `${a.slug} ${lang} too short`);
      assert.ok(a.title[lang].length <= 90, `${a.slug} ${lang} title too long`);
      assert.ok(a.excerpt[lang].length >= 100 && a.excerpt[lang].length <= 170, `${a.slug} ${lang} excerpt length`);
      assert.doesNotMatch(body, /lorem|TODO|TBD/i, `${a.slug} ${lang} placeholder`);
    }
    assert.notEqual(a.body.en.match(/^## /gm).length * 1000 + a.body.en.length, a.body.ar.match(/^## /gm).length * 1000 + a.body.ar.length);
  }
});

test('titles and excerpts are unique across the whole site', () => {
  for (const lang of ['ar', 'en']) {
    const titles = articles.map((a) => a.title[lang]);
    const excerpts = articles.map((a) => a.excerpt[lang]);
    assert.equal(new Set(titles).size, titles.length, `duplicate ${lang} title`);
    assert.equal(new Set(excerpts).size, excerpts.length, `duplicate ${lang} excerpt`);
  }
});

test('internal links resolve and each edition links to at least two articles', () => {
  for (const a of records) {
    for (const lang of ['ar', 'en']) {
      const articleLinks = [...a.body[lang].matchAll(/\]\(\/article\/([a-z0-9-]+)\)/g)].map((m) => m[1]);
      assert.ok(articleLinks.length >= 2, `${a.slug} ${lang}: needs internal links`);
      for (const target of articleLinks) assert.ok(slugs.has(target), `${a.slug} ${lang} -> ${target}`);
      for (const [, target] of a.body[lang].matchAll(/\]\(\/comparison\/([a-z0-9-]+)\)/g)) assert.ok(comparisonSlugs.has(target), `${a.slug} ${lang} -> /comparison/${target}`);
    }
  }
});

test('dist: both editions are prerendered with Article and FAQPage JSON-LD', { skip: !existsSync(dist) }, () => {
  for (const slug of NEW) {
    for (const lang of ['ar', 'en']) {
      const file = `${dist}${lang}/article/${slug}.html`;
      assert.ok(existsSync(file), file);
      const html = readFileSync(file, 'utf8');
      assert.match(html, /"@type":"Article"/, `${lang}/${slug} Article`);
      assert.match(html, /"@type":"FAQPage"/, `${lang}/${slug} FAQPage`);
    }
    assert.ok(existsSync(`${dist}content/articles/${slug}.json`), `${slug} body file`);
  }
});
