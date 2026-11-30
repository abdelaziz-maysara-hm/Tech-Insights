import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { extractArticleFaq, articleFaqJsonLd } from '../src/lib/articleFaq.ts';

const articles = JSON.parse(
  readFileSync(new URL('../src/content/articles.json', import.meta.url), 'utf8'),
);

test('FAQ extractor supports ### and **question?** forms', () => {
  const h3 = extractArticleFaq(
    '## FAQ\n\n### Should I include the root certificate in the chain?\n\nNo. Clients already have trusted roots.\n',
    'en',
  );
  assert.equal(h3.length, 1);
  assert.match(h3[0].q, /root certificate/);
  assert.match(h3[0].a, /trusted roots/);

  const bold = extractArticleFaq(
    '## FAQ\n\n**Does ZTNA replace the firewall?**\nNo. The FortiGate *is* the ZTNA gateway.\n',
    'en',
  );
  assert.equal(bold.length, 1);
  assert.equal(bold[0].q, 'Does ZTNA replace the firewall?');
  assert.match(bold[0].a, /FortiGate is the ZTNA gateway/);

  const ar = extractArticleFaq(
    '## الأسئلة الشائعة\n\n**هل يكفي Wazuh وحده؟**\nيعمل، لكن السجلات الافتراضية لا تكفي للتحقيق.\n',
    'ar',
  );
  assert.equal(ar.length, 1);
  assert.match(ar[0].q, /Wazuh/);
});

test('FAQ extractor returns nothing without a real FAQ heading or answers', () => {
  assert.deepEqual(extractArticleFaq('## References\n\n- A document.\n', 'en'), []);
  assert.deepEqual(extractArticleFaq('## أخطاء شائعة\n\nلاتغفل السلسلة.\n', 'ar'), []);
  assert.deepEqual(extractArticleFaq('## FAQ\n\n### Hi?\n\nNo.\n', 'en'), []);
  assert.equal(articleFaqJsonLd([]), null);
});

test('every article yields real FAQ pairs in both English and Arabic', () => {
  const missingEn = [];
  const missingAr = [];
  for (const article of articles) {
    const en = extractArticleFaq(article.body.en, 'en');
    const ar = extractArticleFaq(article.body.ar, 'ar');
    if (en.length < 1) missingEn.push(`${article.slug} (${en.length})`);
    if (ar.length < 1) missingAr.push(`${article.slug} (${ar.length})`);
  }
  assert.deepEqual(missingEn, []);
  assert.deepEqual(missingAr, []);
});
