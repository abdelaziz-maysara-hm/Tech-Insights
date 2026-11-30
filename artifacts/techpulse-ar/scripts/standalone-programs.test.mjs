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
  assert.ok(toolsSrc.includes('app.download'));
});

test('Waraq is not registered as a NetSec Atlas Tools desktop tool', () => {
  const desktopPages = JSON.parse(readFileSync(join(root, 'src/content/desktop-tool-pages.json'), 'utf8')).tools;
  const desktopProgram = JSON.parse(readFileSync(join(root, 'src/content/desktop-program.json'), 'utf8'));
  const ids = (desktopProgram.categories || []).flatMap((c) => (c.tools || []).map((t) => t.id)).filter(Boolean);
  assert.equal(ids.includes('waraq-pdf'), false);
  assert.equal(Object.prototype.hasOwnProperty.call(desktopPages, 'waraq-pdf'), false);
  assert.equal(new Set(ids).size, 29);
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
