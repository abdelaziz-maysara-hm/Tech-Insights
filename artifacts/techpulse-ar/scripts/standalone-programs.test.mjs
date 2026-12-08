import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import test from 'node:test';

const root = fileURLToPath(new URL('..', import.meta.url));
const toolsSrc = readFileSync(join(root, 'src/pages/Tools.tsx'), 'utf8');
const programs = JSON.parse(readFileSync(join(root, 'src/content/standalone-programs.json'), 'utf8'));
const sums = readFileSync(join(root, 'src/content/WARAQ_SHA256SUMS.txt'), 'utf8');
const waraq = (programs.programs || []).find((p) => p.id === 'waraq-pdf');

test('Waraq PDF is a standalone program with a site download, not GitHub', () => {
  assert.ok(waraq, 'waraq-pdf entry missing');
  assert.equal(waraq.download, 'https://netsecatlas.com/downloads/WaraqPDF.exe');
  assert.match(waraq.sha256, /^[0-9a-f]{64}$/);
  assert.equal(toolsSrc.includes('github.com/abdelaziz-maysara-hm/waraq-pdf/releases'), false);
  assert.ok(toolsSrc.includes('standalonePrograms'));
  assert.ok(toolsSrc.includes('/tools/${app.id}'));
});

test('Waraq is not registered as a NetSec Atlas Tools desktop tool', () => {
  const desktopPages = JSON.parse(readFileSync(join(root, 'src/content/desktop-tool-pages.json'), 'utf8')).tools;
  const desktopProgram = JSON.parse(readFileSync(join(root, 'src/content/desktop-program.json'), 'utf8'));
  const ids = (desktopProgram.categories || []).flatMap((c) => (c.tools || []).map((t) => t.id)).filter(Boolean);
  assert.equal(ids.includes('waraq-pdf'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(desktopPages, 'waraq-pdf'), false);
  assert.equal(new Set(ids).size, ids.length);
});

test('WARAQ_SHA256SUMS.txt lists WaraqPDF.exe and matches the landing-page hash', () => {
  const listed = [];
  let hash;
  for (const line of sums.split('\n')) {
    const m = line.match(/^([0-9a-f]{64})  (WaraqPDF\.exe)$/);
    if (m) {
      listed.push(m[2]);
      hash = m[1];
    }
  }
  assert.deepEqual(listed, ['WaraqPDF.exe']);
  assert.equal(hash, waraq.sha256);
});

test('Arabic and English Waraq copy are both present and not identical translations dumped into one field', () => {
  assert.ok(waraq.title.ar.includes('ورق'));
  assert.ok(waraq.title.en.includes('Waraq'));
  assert.notEqual(waraq.about.ar, waraq.about.en);
  assert.ok(waraq.about.ar.includes('لا يرفع'));
  assert.ok(waraq.about.en.toLowerCase().includes('does not upload'));
  assert.ok(waraq.limitations.ar.some((l) => l.includes('إخفاء نهائي')));
  assert.ok(waraq.limitations.en.some((l) => l.toLowerCase().includes('redaction')));
});

test('Waraq 0.7.1 lists only features that exist, and states the limits honestly', () => {
  assert.equal(waraq.version, '0.7.1');
  assert.ok(waraq.about.ar.includes('الجداول كجداول Word'));
  assert.ok(waraq.about.en.includes('real Word tables'));
  assert.ok(waraq.limitations.en.some((l) => l.includes('pdf2docx')));
  const arAbout = waraq.about.ar;
  const enAbout = waraq.about.en;
  assert.ok(arAbout.includes('علامة مائية'));
  assert.ok(enAbout.toLowerCase().includes('watermark'));
  assert.ok(arAbout.includes('ترويسة') || arAbout.includes('تذييل'));
  assert.ok(/header|footer|bates/i.test(enAbout));
  assert.ok(arAbout.includes('روابط'));
  assert.ok(enAbout.toLowerCase().includes('link'));
  assert.ok(arAbout.includes('حقول نماذج'));
  assert.ok(enAbout.toLowerCase().includes('form field'));
  assert.ok(arAbout.includes('فهرس'));
  assert.ok(enAbout.toLowerCase().includes('bookmark'));
  assert.ok(arAbout.includes('فقرة'));
  assert.ok(/rewrap|reflow/i.test(enAbout));
  const allLim = `${waraq.limitations.ar.join('\n')}\n${waraq.limitations.en.join('\n')}`;
  assert.equal(/لا يضيف هذا الإصدار: إنشاء حقول/.test(allLim), false);
  assert.equal(/does not add creating new form fields/i.test(allLim), false);
  assert.equal(/ليس إعادة تدفق للفقرة/.test(allLim), false);
  assert.equal(/line-based, not a reflowing paragraph/i.test(allLim), false);
  assert.ok(waraq.limitations.ar.some((l) => l.includes('المستطيل الأصلي') || l.includes('داخل مستطيل')));
  assert.ok(waraq.limitations.en.some((l) => /original rectangle|original box|original column/i.test(l)));
  assert.ok(waraq.limitations.ar.some((l) => l.includes('توقيعًا رقميًا')));
  assert.ok(waraq.limitations.en.some((l) => /cryptographic digital signature/i.test(l)));
  assert.ok(waraq.limitations.ar.some((l) => l.includes('«إخفاء نهائي»') || l.includes('الإخفاء النهائي')));
});

test('Waraq positions itself as a free alternative without affiliation, scare copy, or invented parity', () => {
  const blob = JSON.stringify(waraq);
  assert.ok(waraq.about.ar.includes('Adobe Acrobat') || waraq.faq.ar.some((f) => f.q.includes('Acrobat') || f.a.includes('Acrobat')));
  assert.ok(/Adobe Acrobat/.test(waraq.about.en) || waraq.faq.en.some((f) => /Adobe Acrobat/.test(f.q + f.a)));
  assert.ok(/ليس تابعًا/.test(waraq.about.ar) || waraq.faq.ar.some((f) => f.a.includes('ليس تابعًا')));
  assert.ok(/not affiliated/i.test(waraq.about.en) || waraq.faq.en.some((f) => /not affiliated/i.test(f.a)));
  assert.equal(/أفضل من Acrobat|better than Acrobat|official Adobe|شريك Adobe|Adobe partner/i.test(blob), false);
  assert.equal(/عرض ينتهي|آخر فرصة|limited time|act now|hurry/i.test(blob), false);
});

test('Waraq FAQ answers the Arabic Acrobat-alternative question with true limits', () => {
  assert.ok(Array.isArray(waraq.faq?.ar) && waraq.faq.ar.length >= 3);
  assert.ok(Array.isArray(waraq.faq?.en) && waraq.faq.en.length >= 3);
  const arQ = waraq.faq.ar.map((f) => f.q).join(' ');
  assert.ok(arQ.includes('Acrobat'));
  const arA = waraq.faq.ar.map((f) => f.a).join('\n');
  const enA = waraq.faq.en.map((f) => f.a).join('\n');
  assert.ok(arA.includes('توقيعًا رقميًا') || arA.includes('توقيع رقمي'));
  assert.ok(/cryptographic/i.test(enA));
  assert.ok(arA.includes('ليس تابعًا'));
  assert.ok(/not affiliated/i.test(enA));
  assert.ok(waraq.faq.ar.every((f) => f.q && f.a));
  assert.ok(waraq.faq.en.every((f) => f.q && f.a));
  assert.notEqual(waraq.faq.ar[0].a, waraq.faq.en[0].a);
});

const bgSums = readFileSync(join(root, 'src/content/ATLAS_BG_SHA256SUMS.txt'), 'utf8');
const bg = (programs.programs || []).find((p) => p.id === 'atlas-bg-remover');

test('Atlas BG Remover is a standalone program with a site zip download, not GitHub', () => {
  assert.ok(bg, 'atlas-bg-remover entry missing');
  assert.equal(bg.download, 'https://netsecatlas.com/downloads/Atlas_BG_Remover_Win.zip');
  assert.equal(bg.sums, 'https://netsecatlas.com/downloads/ATLAS_BG_SHA256SUMS.txt');
  assert.match(bg.sha256, /^[0-9a-f]{64}$/);
  assert.equal(toolsSrc.includes('github.com/abdelaziz-maysara-hm/atlas-bg-remover/releases'), false);
  assert.ok(toolsSrc.includes('/tools/${app.id}'));
});

test('Atlas BG Remover is not registered as a NetSec Atlas Tools desktop tool', () => {
  const desktopPages = JSON.parse(readFileSync(join(root, 'src/content/desktop-tool-pages.json'), 'utf8')).tools;
  const desktopProgram = JSON.parse(readFileSync(join(root, 'src/content/desktop-program.json'), 'utf8'));
  const ids = (desktopProgram.categories || []).flatMap((c) => (c.tools || []).map((t) => t.id)).filter(Boolean);
  assert.equal(ids.includes('atlas-bg-remover'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(desktopPages, 'atlas-bg-remover'), false);
  assert.equal(new Set(ids).size, ids.length);
});

test('ATLAS_BG_SHA256SUMS.txt lists Atlas_BG_Remover_Win.zip and matches the landing-page hash', () => {
  const listed = [];
  let hash;
  for (const line of bgSums.split('\n')) {
    const m = line.match(/^([0-9a-f]{64})  (Atlas_BG_Remover_Win\.zip)$/);
    if (m) {
      listed.push(m[2]);
      hash = m[1];
    }
  }
  assert.deepEqual(listed, ['Atlas_BG_Remover_Win.zip']);
  assert.equal(hash, bg.sha256);
});

test('ATLAS_BG sums file is separate from NetSec, Atlas recorder, and Waraq sums', () => {
  assert.notEqual(bg.sums, 'https://netsecatlas.com/downloads/SHA256SUMS.txt');
  assert.notEqual(bg.sums, 'https://netsecatlas.com/downloads/ATLAS_SHA256SUMS.txt');
  assert.notEqual(bg.sums, 'https://netsecatlas.com/downloads/WARAQ_SHA256SUMS.txt');
  assert.equal(bgSums.includes('NetSecAtlasTools'), false);
  assert.equal(bgSums.includes('WaraqPDF'), false);
  assert.equal(bgSums.includes('Atlas_PDF_Win.zip'), false);
});

test('Arabic and English Atlas BG Remover copy are independent and have no scare wording', () => {
  assert.ok(bg.title.ar.includes('إزالة الخلفية'));
  assert.ok(bg.title.en.includes('BG Remover'));
  assert.notEqual(bg.about.ar, bg.about.en);
  assert.ok(bg.about.ar.includes('لا يرفع'));
  assert.ok(bg.about.en.toLowerCase().includes('does not upload'));
  const allCopy = JSON.stringify(bg);
  assert.equal(/remove\.bg/i.test(allCopy), false);
  assert.equal(/closing/i.test(allCopy), false);
  assert.equal(/يغلق|هيقفل|إغلاق موقع/i.test(allCopy), false);
});

test('standalone landing pages list a site sums filename, not a hardcoded Waraq label only', () => {
  const detail = readFileSync(join(root, 'src/pages/StandaloneProgramDetail.tsx'), 'utf8');
  assert.ok(detail.includes("program.sums.split('/').pop()"));
  assert.equal(detail.includes('>WARAQ_SHA256SUMS.txt<') || detail.includes('            WARAQ_SHA256SUMS.txt'), false);
});
