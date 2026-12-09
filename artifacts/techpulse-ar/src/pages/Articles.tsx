import { ArticleTopicLinks } from '@/components/ArticleTopicLinks';
import { useLanguage } from '@/context/LanguageContext';
import { ArticleCard } from '@/components/ArticleCard';
import { useState, useEffect } from 'react';
import { Search as SearchIcon } from 'lucide-react';
import { useAllArticles } from '@/hooks/useAllArticles';
import { getSubcategories } from '@/data/subcategories';
import { Category } from '@/data/mockData';
import { ACTIVE_CATEGORIES } from '@/lib/activeCategories';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';

const FIRST_ARTICLE_BATCH = 24;

export default function Articles() {
  const { language, t } = useLanguage();
  const { allArticles } = useAllArticles();
  const [activeTab, setActiveTab] = useState<string>('all');
  const [activeSubTab, setActiveSubTab] = useState<string>('all');
  const [search, setSearch] = useState('');

  const categories: string[] = ['all', ...ACTIVE_CATEGORIES];
  const subcategories = activeTab !== 'all' ? getSubcategories(activeTab as Category) : [];

  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const c = params.get('c');
    if (c && categories.includes(c)) {
      setActiveTab(c);
    }
  }, []);

  useEffect(() => {
    // Reset the subcategory filter whenever the main category changes
    setActiveSubTab('all');
  }, [activeTab]);

  const query = search.trim().toLowerCase();
  const filteredArticles = allArticles.filter(article => {
    const matchesCat = activeTab === 'all' || article.categoryId === activeTab;
    const matchesSubCat = activeSubTab === 'all' || article.subcategoryId === activeSubTab;
    const matchesSearch = article.title[language].toLowerCase().includes(query) ||
                          (article.tags ?? []).some(tag => tag.toLowerCase().includes(query));
    return matchesCat && matchesSubCat && matchesSearch;
  });

  const primaryResults = filteredArticles.slice(0, FIRST_ARTICLE_BATCH);
  const moreResults = filteredArticles.slice(FIRST_ARTICLE_BATCH);
  const grid = 'grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-8';
  const number = new Intl.NumberFormat(language);

  return (
    <div className="container mx-auto px-4 py-12">
      <PageBreadcrumbs items={breadcrumbTrailFor('/articles', { lang: language === 'ar' ? 'ar' : 'en', title: t('articles') })} />
      <div className="max-w-4xl mx-auto mb-12">
        <h1 className="text-4xl font-bold mb-6 text-center">{t('articles')}</h1>
        
        {/* Search */}
        <div className="relative max-w-xl mx-auto mb-8">
          <input 
            type="search"
            aria-label={language === 'ar' ? 'البحث في دليل المقالات' : 'Search the article directory'}
            placeholder={t('searchPlaceholder')}
            className="w-full bg-card border border-border rounded-full py-3 px-6 pl-12 pr-12 focus:outline-none focus:ring-2 focus:ring-primary shadow-sm"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <SearchIcon className={`absolute ${language === 'ar' ? 'right-4' : 'left-4'} top-3.5 h-5 w-5 text-muted-foreground`} />
        </div>

        {/* Tabs */}
        <div className="flex flex-wrap justify-center gap-2 mb-4">
          {categories.map(cat => (
            <button
              key={cat}
              aria-pressed={activeTab === cat}
              onClick={() => setActiveTab(cat)}
              className={`px-4 py-2 rounded-full text-sm font-medium transition-colors ${
                activeTab === cat 
                  ? 'bg-primary text-primary-foreground shadow-md' 
                  : 'bg-muted text-muted-foreground hover:bg-muted/80'
              }`}
            >
              {cat === 'all' ? (language === 'ar' ? 'الكل' : 'All') : t(cat)}
            </button>
          ))}
        </div>

        {/* Subcategory tabs - only shown once a specific category is active */}
        {subcategories.length > 0 && (
          <div className="flex flex-wrap justify-center gap-2 mb-10">
            <button
              aria-pressed={activeSubTab === 'all'}
              onClick={() => setActiveSubTab('all')}
              className={`px-3 py-1.5 rounded-full text-xs font-medium border transition-colors ${
                activeSubTab === 'all'
                  ? 'bg-secondary text-secondary-foreground border-secondary'
                  : 'bg-transparent text-muted-foreground border-border hover:bg-muted/50'
              }`}
            >
              {language === 'ar' ? 'كل الأقسام' : 'All Sections'}
            </button>
            {subcategories.map(sub => (
              <button
                key={sub.id}
                aria-pressed={activeSubTab === sub.id}
                onClick={() => setActiveSubTab(sub.id)}
                className={`px-3 py-1.5 rounded-full text-xs font-medium border transition-colors ${
                  activeSubTab === sub.id
                    ? 'bg-secondary text-secondary-foreground border-secondary'
                    : 'bg-transparent text-muted-foreground border-border hover:bg-muted/50'
                }`}
              >
                {language === 'ar' ? sub.ar : sub.en}
              </button>
            ))}
          </div>
        )}
      </div>

      <ArticleTopicLinks articles={allArticles} lang={language === 'ar' ? 'ar' : 'en'} />

      <section aria-labelledby="article-results">
        <h2 id="article-results" className="text-xl font-bold mb-2">
          {language === 'ar' ? 'نتائج دليل المقالات' : 'Article directory results'}
        </h2>
        <p aria-live="polite" className="mb-6 text-sm text-muted-foreground">
          {language === 'ar' ? `عدد المقالات: ${number.format(filteredArticles.length)}` : `Articles: ${number.format(filteredArticles.length)}`}
        </p>
        <div className={grid}>
          {primaryResults.length ? primaryResults.map(article => (
            <ArticleCard key={article.id} article={article} />
          )) : (
            <div className="col-span-full py-20 text-center text-muted-foreground">
              <p className="text-xl mb-2">{t('noResults')}</p>
            </div>
          )}
        </div>
        {moreResults.length > 0 && (
          <details key={JSON.stringify([activeTab, activeSubTab, query])} className="mt-8">
            <summary className="cursor-pointer w-fit rounded-xl border border-border bg-card px-5 py-3 font-medium text-primary hover:bg-muted">
              {language === 'ar'
                ? `المقالات الإضافية (${number.format(moreResults.length)})`
                : `More articles (${number.format(moreResults.length)})`}
            </summary>
            <div className={`mt-6 ${grid}`}>
              {moreResults.map(article => (
                <ArticleCard key={article.id} article={article} />
              ))}
            </div>
          </details>
        )}
      </section>
    </div>
  );
}
