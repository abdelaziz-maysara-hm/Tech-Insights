import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';

const read = (rel) => readFileSync(new URL(rel, import.meta.url), 'utf8');
const { programs } = JSON.parse(read('../src/content/standalone-programs.json'));
const sums = read('../src/content/ATLAS_SHA256SUMS.txt');
const FILES = {
  'atlas-capture': 'Atlas_Capture_Win.zip',
  'atlas-clip': 'Atlas_Clip_Win.zip',
  'atlas-pdf': 'Atlas_PDF_Win.zip',
  'atlas-screen-recorder': 'Atlas_Screen_Recorder_Win.zip',
  'atlas-sound-recorder': 'Atlas_Sound_Recorder_Win.zip',
};

test('each Atlas app has localized catalogue copy and the original v2.3 download and SHA-256', () => {
  const hashes = new Map([...sums.matchAll(/^([0-9a-f]{64})  (Atlas_.+_Win\.zip)$/gm)].map((m) => [m[2], m[1]]));
  assert.equal(hashes.size, Object.keys(FILES).length);
  for (const [id, filename] of Object.entries(FILES)) {
    const app = programs.find((p) => p.id === id);
    assert.ok(app, id);
    assert.equal(app.version, '2.3');
    assert.equal(app.filename, filename);
    assert.equal(app.download, `https://netsecatlas.com/downloads/${filename}`);
    assert.equal(app.sums, 'https://netsecatlas.com/downloads/ATLAS_SHA256SUMS.txt');
    assert.ok(hashes.has(filename));
    assert.equal(app.sha256, hashes.get(filename));
    assert.ok(app.legacyAnchor && app.category && app.size > 0);
    assert.ok(app.about.ar && app.about.en && app.about.ar !== app.about.en);
  }
});
