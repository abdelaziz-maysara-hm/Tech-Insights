import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import test from 'node:test';

const root = fileURLToPath(new URL('..', import.meta.url));
const program = JSON.parse(readFileSync(join(root, 'src/content/desktop-program.json'), 'utf8'));
const pages = JSON.parse(readFileSync(join(root, 'src/content/desktop-tool-pages.json'), 'utf8')).tools;
const EXPECTED = [
  'healthcheck', 'hashchecker', 'passwordcheck', 'wificheck', 'reputation', 'startup', 'wifiqr',
  'netdoctor', 'pingmonitor', 'dnsbench', 'portcheck', 'subnet', 'vlsm', 'range', 'ipconvert',
  'mac', 'rdap', 'publicip', 'traceroute', 'dnslookup', 'ipconflict', 'tlscheck', 'syslogserver', 'lockouttracer', 'certexpiry', 'headeranalyzer',
  'certdecode', 'spf-record-analyzer', 'dmarc-record-analyzer', 'dkim-record-checker', 'eventid', 'encoding', 'timestamp', 'jwt', 'regex',
];

const ids = () => program.categories.flatMap((c) => c.tools.map((t) => t.id));

test('desktop program lists each stable tool id once', () => {
  const list = ids();
  assert.deepEqual(list, EXPECTED);
  assert.equal(new Set(list).size, 35);
  assert.ok(program.hashes?.x64 && program.hashes.x64.length === 64);
  assert.ok(program.hashes?.arm64 && program.hashes.arm64.length === 64);
});

test('each tool page has independent AR and EN product copy and a real screenshot file', () => {
  for (const id of EXPECTED) {
    const page = pages[id];
    assert.ok(page, id);
    assert.ok(page.about?.ar && page.about?.en, id);
    assert.notEqual(page.about.ar, page.about.en, `${id} copy should not be identical across languages`);
    assert.ok(page.howto?.ar?.length && page.howto?.en?.length, id);
    const shot = page.screenshot;
    assert.ok(shot?.en && existsSync(join(root, 'public', shot.en.replace(/^\//, ''))), `${id} en shot`);
    assert.ok(shot?.ar && existsSync(join(root, 'public', shot.ar.replace(/^\//, ''))), `${id} ar shot`);
  }
});

test('hub data: real sizes, versioned changelog, FAQ and per-tool SEO copy', () => {
  assert.equal(program.version, '2.5.0');
  assert.equal(program.releaseTag, 'desktop-v2.5');
  assert.equal(program.toolCount, 101);
  assert.equal(ids().length, 35);
  assert.match(program.catalogUrl, /desktop-v2\.5\/desktop\/docs\/TOOL-CATALOG-2\.5\.md$/);
  assert.ok(Number.isInteger(program.sizes?.x64) && program.sizes.x64 > 10_000_000, 'x64 size in bytes');
  assert.ok(Number.isInteger(program.sizes?.arm64) && program.sizes.arm64 > 10_000_000, 'arm64 size in bytes');
  assert.equal(program.changelog[0].version, program.version);
  assert.ok(program.faq.ar.length >= 5 && program.faq.en.length === program.faq.ar.length);
  for (const id of program.newIn) assert.ok(EXPECTED.includes(id), id);
  assert.ok(existsSync(join(root, 'public', program.screenshot.en.replace(/^\//, ''))));
  assert.ok(existsSync(join(root, 'public', program.screenshot.ar.replace(/^\//, ''))));
  for (const id of EXPECTED) {
    const seo = pages[id].seo;
    assert.ok(seo?.title?.en && seo?.title?.ar && seo?.description?.en && seo?.description?.ar, `${id} seo`);
    assert.ok(seo.title.en.length <= 55 && seo.title.ar.length <= 55, `${id} title length`);
    assert.ok(seo.description.en.length <= 170 && seo.description.ar.length <= 175, `${id} description length`);
    assert.notEqual(seo.description.en, seo.description.ar);
  }
});
