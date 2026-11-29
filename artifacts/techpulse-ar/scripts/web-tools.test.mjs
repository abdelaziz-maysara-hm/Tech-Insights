/**
 * On-site browser tools were removed on 2026-11-21 (they live on adawaty.tools
 * and in the desktop app). This guard keeps the deleted files from coming back
 * unnoticed and breaking the build the way Search.tsx did after the removal.
 */
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import test from 'node:test';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('..', import.meta.url));
const read = (rel) => readFileSync(new URL(rel, import.meta.url), 'utf8');

test('on-site browser web tool catalog stays removed', () => {
  assert.equal(existsSync(new URL('../src/content/web-tools.json', import.meta.url)), false);
  assert.equal(existsSync(new URL('../src/data/webTools.ts', import.meta.url)), false);
  assert.equal(existsSync(new URL('../src/pages/ToolDetail.tsx', import.meta.url)), false);
  assert.doesNotMatch(read('../src/pages/Search.tsx'), /webTools/);
  // Desktop tool landing pages use /tools/:id; the old browser ToolDetail page must stay gone.
  assert.match(read('../src/App.tsx'), /path="\/tools\/:id"/);
});

test('legacy tool URLs point at the matching desktop tool page or stay redirected', () => {
  const { redirects } = JSON.parse(read('../src/config/content-redirects.json'));
  assert.equal(redirects['/tools/vlsm-subnet-calculator'], '/tools/vlsm');
  assert.equal(redirects['/tools/ip-range-to-cidr-wildcard'], '/tools/range');
  // SPF/DMARC stay on /tools until the desktop tools ship in a tested v2.2 release.
  assert.equal(redirects['/tools/spf-record-analyzer'], '/tools');
  assert.equal(redirects['/tools/dmarc-record-analyzer'], '/tools');
});
