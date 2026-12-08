import { Link } from 'wouter';
import { TOPICS } from '@/data/taxonomy';
import { inferTopicIds, type Topicable } from '@/lib/topicContent';

/** Every listed topic is backed by an article in this listing and an existing hub. */
export function ArticleTopicLinks({ articles, lang }: { articles: Topicable[]; lang: 'ar' | 'en' }) {
  const counts = new Map<string, number>();
  for (const article of articles) {
    for (const id of inferTopicIds(article)) counts.set(id, (counts.get(id) ?? 0) + 1);
  }
  const topics = TOPICS.filter(({ id }) => counts.has(id))
    .sort((a, b) => (counts.get(b.id) ?? 0) - (counts.get(a.id) ?? 0))
    .slice(0, 8);
  if (!topics.length) return null;

  return (
    <nav aria-labelledby="browse-article-topics" className="mb-8 rounded-xl border border-border bg-card p-4">
      <h2 id="browse-article-topics" className="mb-1 text-base font-semibold">
        {lang === 'ar' ? 'تصفّح حسب الموضوع' : 'Browse by topic'}
      </h2>
      <p className="mb-3 text-sm text-muted-foreground">
        {lang === 'ar'
          ? 'افتح صفحة الموضوع عشان تلاقي شروح وحلول وفيديوهات مرتبطة بيه.'
          : 'Open a topic to find its articles, practical guides, fixes, and videos.'}
      </p>
      <ul className="flex flex-wrap gap-2">
        {topics.map(({ id, label }) => (
          <li key={id}>
            <Link href={`/topic/${id}`} className="inline-flex min-h-10 items-center rounded-full border border-border px-3 text-sm font-medium text-primary hover:bg-muted">
              {label[lang]}
            </Link>
          </li>
        ))}
        <li>
          <Link href="/categories" className="inline-flex min-h-10 items-center px-3 text-sm font-medium text-primary underline underline-offset-4">
            {lang === 'ar' ? 'كل الأقسام والموضوعات' : 'All categories and topics'}
          </Link>
        </li>
      </ul>
    </nav>
  );
}
