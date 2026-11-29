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
  'mac', 'rdap', 'publicip', 'traceroute', 'lockouttracer', 'certexpiry', 'headeranalyzer',
  'certdecode', 'spf-record-analyzer', 'dmarc-record-analyzer', 'encoding', 'timestamp', 'jwt', 'regex',
];

test('desktop program lists each stable tool id once', () => {
  const ids = program.categories.flatMap((c) => c.tools.map((t) => t.id));
  assert.deepEqual(ids, EXPECTED);
  assert.equal(new Set(ids).size, 29);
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
