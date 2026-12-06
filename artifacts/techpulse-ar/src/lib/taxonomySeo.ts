import taxonomySeo from '@/content/taxonomy-seo.json';

type Kind = 'topic' | 'vendor';
type Field = 'title' | 'description';

/** Same templates as scripts/seo-prerender-core.mjs (taxonomySeoText), so static HTML and the hydrated page match. */
export function taxonomySeoText(kind: Kind, field: Field, lang: 'ar' | 'en', label: string): string {
  const template = (taxonomySeo as Record<Kind, Record<Field, Record<'ar' | 'en', string>>>)[kind][field][lang];
  return template.replaceAll('{label}', label);
}
