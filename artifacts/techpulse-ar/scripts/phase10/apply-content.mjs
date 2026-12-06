#!/usr/bin/env node
/**
 * Phase 10 content (December 2026).
 *
 * Run on its own: `node scripts/phase10/apply-content.mjs`. Do NOT re-run the phase 7/8
 * apply scripts first: articles.json has later SEO edits (titles/excerpts) that those older
 * scripts would silently revert.
 *
 * New articles approved by the owner on 6 December 2026, picked from
 * docs/ARTICLE-PROPOSALS-2026-12.md (Search Console) plus current topics with
 * verified search demand. Arabic and English are written independently.
 *
 * Unlike phase 8, each module carries its own stable `id` and real `date`
 * (the day it was added), so adding a module never renumbers or re-dates others.
 * englishEdition 'independent' is NOT a human review: translationStatus stays 'unreviewed'.
 * Idempotent: re-running only overwrites these records.
 */
import { readFileSync, writeFileSync, readdirSync } from 'node:fs';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { dirname, join } from 'node:path';

const here = dirname(fileURLToPath(import.meta.url));
const root = join(here, '..', '..');
const p = (rel) => join(root, rel);
const readJson = (rel) => JSON.parse(readFileSync(p(rel), 'utf8'));
const writeJson = (rel, data) => writeFileSync(p(rel), `${JSON.stringify(data, null, 2)}\n`, 'utf8');

const TEAM_AUTHOR = { name: { ar: 'فريق NetSec Atlas', en: 'NetSec Atlas Team' }, avatar: '' };
const KNOWN_VENDORS = new Set(['fortinet', 'palo-alto', 'cisco', 'microsoft', 'vmware', 'kaspersky', 'forcepoint', 'f5', 'beyondtrust', 'splunk', 'broadcom', 'trellix', 'rapid7', 'infoblox', 'sophos']);
const KNOWN_PRODUCTS = new Set(['fortigate', 'fortimanager', 'forticlient-ems', 'active-directory', 'windows-server', 'ksc', 'kes', 'pan-os', 'globalprotect', 'microsoft-sentinel', 'panorama', 'fortianalyzer']);
const words = (text) => String(text || '').split(/\s+/).filter(Boolean).length;
const readTime = (body) => Math.max(3, Math.round(Math.max(words(body.ar), words(body.en)) / 200));

const articles = readJson('src/content/articles.json');
const bySlug = new Map(articles.map((a) => [a.slug, a]));
const ids = new Set(articles.map((a) => a.id));

let added = 0;
let updated = 0;
for (const file of readdirSync(join(here, 'content')).filter((f) => f.endsWith('.mjs')).sort()) {
  const src = (await import(pathToFileURL(join(here, 'content', file)).href)).default;
  if (!/^art-p10-\d{3}$/.test(src.id)) throw new Error(`${file}: id must look like art-p10-001`);
  if (!/^2026-12-\d{2}$/.test(src.date)) throw new Error(`${file}: date must be the real day it was added`);
  const existing = bySlug.get(src.slug);
  if (!existing && ids.has(src.id)) throw new Error(`${file}: id ${src.id} already used`);
  const hero = existing?.heroImage || bySlug.get(src.heroFrom)?.heroImage;
  if (!hero) throw new Error(`${file}: heroFrom ${src.heroFrom} not found`);
  const record = {
    id: src.id,
    slug: src.slug,
    title: src.title,
    excerpt: src.excerpt,
    body: src.body,
    categoryId: src.categoryId,
    subcategoryId: src.subcategoryId,
    author: TEAM_AUTHOR,
    date: src.date,
    readTime: readTime(src.body),
    heroImage: hero,
    tags: src.tags,
    isFeatured: false,
    isTrending: false,
    domainIds: src.domainIds,
    topicIds: src.topicIds,
    contentType: src.contentType || 'guide',
    vendorIds: (src.vendorIds || []).filter((v) => KNOWN_VENDORS.has(v)),
    productIds: (src.productIds || []).filter((x) => KNOWN_PRODUCTS.has(x)),
    technicalStatus: 'needs-review',
    translationStatus: 'unreviewed',
    englishEdition: 'independent',
  };
  if (existing) { Object.assign(existing, record); updated += 1; }
  else { articles.unshift(record); bySlug.set(src.slug, record); ids.add(src.id); added += 1; }
}

writeJson('src/content/articles.json', articles);
writeJson('src/content/articles-index.json', articles.map(({ body, ...rest }) => rest));
console.log(`[phase10] added=${added} updated=${updated} articles=${articles.length}`);
