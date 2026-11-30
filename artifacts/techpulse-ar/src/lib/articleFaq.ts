/**
 * Extract real FAQ pairs from an article body for FAQPage JSON-LD.
 * Only headings that already exist in the markdown are used; nothing is invented.
 */

export type FaqItem = { q: string; a: string };

const FAQ_HEADING_EN = /^## FAQ\s*$/;
const FAQ_HEADING_AR = /^## (الأسئلة الشائعة|أسئلة شائعة)\s*$/;

/** Strip markdown marks so FAQ schema text is readable plain language. */
export function cleanFaqText(text: string): string {
  return String(text || '')
    .replace(/```[\s\S]*?```/g, ' ')
    .replace(/!\[[^\]]*\]\([^)]+\)/g, '')
    .replace(/\[([^\]]+)\]\([^)]+\)/g, '$1')
    .replace(/`([^`]+)`/g, '$1')
    .replace(/\*\*([^*]+)\*\*/g, '$1')
    .replace(/\*([^*]+)\*/g, '$1')
    .replace(/^#+\s+/gm, '')
    .replace(/[ \t]+\n/g, '\n')
    .replace(/\n{3,}/g, '\n\n')
    .replace(/[ \t]{2,}/g, ' ')
    .trim();
}

/**
 * Read Q&A pairs under the article's FAQ heading.
 * Supports `### Question` and `**Question?**` forms used in the corpus.
 */
export function extractArticleFaq(
  markdown: string | undefined | null,
  lang: string,
): FaqItem[] {
  if (!markdown) return [];
  const heading = lang === 'ar' ? FAQ_HEADING_AR : FAQ_HEADING_EN;
  const lines = markdown.split('\n');
  const start = lines.findIndex((line) => heading.test(line.trim()));
  if (start < 0) return [];

  const items: FaqItem[] = [];
  let question: string | null = null;
  let answer: string[] = [];

  const flush = () => {
    if (!question) return;
    const q = cleanFaqText(question);
    const a = cleanFaqText(answer.join('\n'));
    if (q.length >= 8 && a.length >= 12) items.push({ q, a });
    question = null;
    answer = [];
  };

  for (let i = start + 1; i < lines.length; i++) {
    const line = lines[i];
    if (/^##\s/.test(line)) break;
    const h3 = line.match(/^###\s+(.+)/);
    const bold = line.match(/^\*\*(.+?)\*\*\s*$/);
    if (h3 || bold) {
      flush();
      question = (h3 ? h3[1] : bold![1]).trim();
      answer = [];
    } else if (question) {
      answer.push(line);
    }
  }
  flush();
  return items;
}

export function articleFaqJsonLd(items: FaqItem[]): Record<string, unknown> | null {
  if (!items.length) return null;
  return {
    '@context': 'https://schema.org',
    '@type': 'FAQPage',
    mainEntity: items.map((item) => ({
      '@type': 'Question',
      name: item.q,
      acceptedAnswer: { '@type': 'Answer', text: item.a },
    })),
  };
}
