import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import test from 'node:test';

const root = fileURLToPath(new URL('..', import.meta.url));
const toolsSrc = readFileSync(join(root, 'src/pages/Tools.tsx'), 'utf8');
const sums = readFileSync(join(root, 'src/content/ATLAS_SHA256SUMS.txt'), 'utf8');

const FILES = [
  'Atlas_Capture_Win.zip',
  'Atlas_Clip_Win.zip',
  'Atlas_PDF_Win.zip',
  'Atlas_Screen_Recorder_Win.zip',
  'Atlas_Sound_Recorder_Win.zip',
];

test('Atlas app downloads are on netsecatlas.com/downloads, not GitHub', () => {
  assert.equal(toolsSrc.includes('github.com/abdelaziz-maysara-hm/atlas-recorders/releases'), false);
  for (const name of FILES) {
    assert.ok(
      toolsSrc.includes(`https://netsecatlas.com/downloads/${name}`),
      name,
    );
  }
});

test('ATLAS_SHA256SUMS.txt lists each published v2.3 zip with a 64-char hash', () => {
  const listed = [];
  for (const line of sums.split('\n')) {
    const m = line.match(/^([0-9a-f]{64})  (Atlas_.+_Win\.zip)$/);
    if (m) listed.push(m[2]);
  }
  assert.deepEqual(listed, FILES);
});
