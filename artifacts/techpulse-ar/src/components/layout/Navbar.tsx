import { Link, useLocation } from 'wouter';
import { Search, Menu, X, Moon, Sun, Globe } from 'lucide-react';
import { useState, useEffect, type FormEvent, type KeyboardEvent } from 'react';
import { useLanguage } from '@/context/LanguageContext';
import { useTheme } from '@/context/ThemeContext';
import { useAllArticles } from '@/hooks/useAllArticles';
import { navigate } from 'wouter/use-browser-location';
import { getEquivalentLocalizedPath } from '@/lib/localizedRouting';
import { sizedHero } from '@/lib/images';

export function Navbar() {
  const { language, setLanguage, t } = useLanguage();
  const { theme, setTheme } = useTheme();
  const { allArticles } = useAllArticles();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [isSearchFocused, setIsSearchFocused] = useState(false);
  const [pathname, navigateLocalized] = useLocation();
  const query = searchQuery.trim();
  const searchPath = '/search?' + new URLSearchParams({ q: query }).toString();
  const suggestionsOpen = isSearchFocused && Boolean(query);

  const submitSearch = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!query) return;
    setIsSearchFocused(false);
    setIsMenuOpen(false);
    navigateLocalized(searchPath);
  };

  // Keep real links and move actual focus so Enter, Tab and modified clicks stay native.
  const handleSearchKeys = (e: KeyboardEvent<HTMLFormElement>) => {
    if (e.nativeEvent.isComposing || !query) return;
    const input = e.currentTarget.querySelector('input');
    if (e.key === 'Escape' && suggestionsOpen) {
      e.preventDefault();
      input?.focus();
      setIsSearchFocused(false);
    } else if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
      e.preventDefault();
      if (!suggestionsOpen) {
        setIsSearchFocused(true);
        return;
      }
      const links = [...e.currentTarget.querySelectorAll<HTMLAnchorElement>('a')];
      const index = links.findIndex(link => link === e.target);
      const next = e.key === 'ArrowDown' ? index + 1 : index - 1;
      if (e.key === 'ArrowUp' && index === 0) input?.focus();
      else links[index === -1 && e.key === 'ArrowUp' ? links.length - 1 : Math.min(next, links.length - 1)]?.focus();
    }
  };
  
  const searchResults = query
    ? allArticles.filter(a => 
        a.title[language].toLowerCase().includes(query.toLowerCase()) ||
        (a.tags ?? []).some(tag => tag.toLowerCase().includes(query.toLowerCase()))
      ).slice(0, 5)
    : [];

  // Close mobile menu when route changes or language changes
  useEffect(() => {
    setIsMenuOpen(false);
    setIsSearchFocused(false);
  }, [language, pathname]);

  const toggleLanguage = () => {
    const nextLanguage = language === 'ar' ? 'en' : 'ar';
    const currentUrl = `${window.location.pathname}${window.location.search}${window.location.hash}`;
    const basePath = import.meta.env.BASE_URL.replace(/\/$/, '');
    setLanguage(nextLanguage);
    navigate(getEquivalentLocalizedPath(currentUrl, nextLanguage, basePath));
  };

  const toggleTheme = () => {
    setTheme(theme === 'dark' ? 'light' : 'dark');
  };

  return (
    <header className="sticky top-0 z-50 w-full glass-panel border-b border-border">
      <div className="container mx-auto px-4 h-16 flex items-center justify-between">
        {/* Logo */}
        <div className="flex-shrink-0 flex items-center">
          <Link href="/" className="text-2xl font-bold text-gradient flex items-center gap-2">
            <span className="bg-primary text-primary-foreground p-1 rounded-md text-xl">NSA</span>
            NetSec Atlas
          </Link>
        </div>

        {/* Desktop Navigation */}
        <nav className="hidden md:flex items-center space-x-6 space-x-reverse font-medium text-sm">
          <Link href="/" className="hover:text-primary transition-colors px-2">{t('home')}</Link>
          <Link href="/articles" className="hover:text-primary transition-colors px-2">{t('articles')}</Link>
          <Link href="/troubleshooting" className="hover:text-primary transition-colors px-2">{language === 'ar' ? 'استكشاف الأعطال' : 'Troubleshooting'}</Link>
          <Link href="/guides" className="hover:text-primary transition-colors px-2">{language === 'ar' ? 'أدلة' : 'Guides'}</Link>
          <Link href="/comparisons" className="hover:text-primary transition-colors px-2">{t('comparisons')}</Link>
          <Link href="/alternatives" className="hover:text-primary transition-colors px-2">{language === 'ar' ? 'بدائل' : 'Alternatives'}</Link>
          <Link href="/videos" className="hover:text-primary transition-colors px-2">{t('videos')}</Link>
          <Link href="/tools" className="hover:text-primary transition-colors px-2">{language === 'ar' ? 'تطبيقات' : 'Apps'}</Link>
        </nav>

        {/* Search Bar (Desktop) */}
        <div className="hidden md:flex flex-1 max-w-md mx-8 relative group">
          <form
            role="search"
            className="relative w-full"
            onSubmit={submitSearch}
            onKeyDown={handleSearchKeys}
            onBlur={(e) => {
              if (!e.currentTarget.contains(e.relatedTarget)) setIsSearchFocused(false);
            }}
          >
            <input
              type="search"
              aria-label={t('searchArticles')}
              placeholder={t('searchPlaceholder')}
              className="w-full bg-muted/50 border border-border rounded-full py-2 px-10 focus:outline-none focus:ring-2 focus:ring-primary/50 transition-all text-sm"
              value={searchQuery}
              onChange={(e) => {
                setSearchQuery(e.target.value);
                setIsSearchFocused(true);
              }}
              onFocus={() => setIsSearchFocused(true)}
            />
            <button type="submit" aria-label={t('searchArticles')} className="absolute end-2 top-1 rounded-full p-1.5 text-muted-foreground hover:text-primary focus-visible:outline-primary">
              <Search className="h-4 w-4" aria-hidden />
            </button>

            {suggestionsOpen && (
              <div className="absolute top-full left-0 right-0 mt-2 bg-card border border-border rounded-lg shadow-xl overflow-hidden z-50">
                <ul>
                  {searchResults.map(article => (
                    <li key={article.id}>
                      <Link href={`/article/${article.slug}`} className="flex items-center gap-3 p-3 hover:bg-muted focus-visible:bg-muted focus-visible:outline-none transition-colors">
                        <img src={sizedHero(article.heroImage, 96, 96)} alt="" className="w-12 h-12 object-cover rounded" width={48} height={48} loading="lazy" decoding="async" />
                        <div className="flex-1 min-w-0">
                          <p className="text-sm font-medium truncate">{article.title[language]}</p>
                          <p className="text-xs text-muted-foreground truncate">{t(article.categoryId)}</p>
                        </div>
                      </Link>
                    </li>
                  ))}
                  <li>
                    <Link href={searchPath} onClick={() => setIsSearchFocused(false)} className="block p-3 text-center text-sm text-primary hover:bg-muted focus-visible:bg-muted focus-visible:outline-none font-medium border-t border-border">
                      {language === 'ar' ? `عرض كل نتائج "${query}"` : `View all results for "${query}"`}
                    </Link>
                  </li>
                </ul>
              </div>
            )}
          </form>
        </div>

        {/* Actions */}
        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={toggleLanguage}
            className="p-2 rounded-full hover:bg-muted transition-colors flex items-center gap-1 font-semibold text-sm"
          >
            <Globe className="h-4 w-4" aria-hidden />
            <span>{language === 'ar' ? 'EN' : 'عربي'}</span>
          </button>
          
          <button 
            onClick={toggleTheme}
            className="p-2 rounded-full hover:bg-muted transition-colors"
            aria-label="Toggle theme"
          >
            {theme === 'dark' ? <Sun className="h-4 w-4" /> : <Moon className="h-4 w-4" />}
          </button>

          {/* Mobile menu button */}
          <button 
            className="md:hidden p-2 rounded-md hover:bg-muted"
            onClick={() => setIsMenuOpen(!isMenuOpen)}
            aria-label={isMenuOpen ? 'Close menu' : 'Open menu'}
            aria-expanded={isMenuOpen}
          >
            {isMenuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
          </button>
        </div>
      </div>

      {/* Mobile Menu */}
      {isMenuOpen && (
        <div className="md:hidden border-t border-border bg-background p-4 flex flex-col gap-4 animate-in slide-in-from-top-4">
          <form role="search" onSubmit={submitSearch} className="flex gap-2">
            <input
              type="search"
              aria-label={t('searchArticles')}
              placeholder={t('searchPlaceholder')}
              className="min-w-0 flex-1 bg-muted border border-border rounded-full py-2 px-4 focus:outline-none focus:ring-2 focus:ring-primary/50 text-sm"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
            />
            <button type="submit" disabled={!query} className="rounded-full bg-primary px-4 text-primary-foreground text-sm font-medium disabled:opacity-50">
              {t('search')}
            </button>
          </form>
          <nav className="flex flex-col gap-2">
            <Link href="/" className="px-4 py-2 rounded-md hover:bg-muted">{t('home')}</Link>
            <Link href="/articles" className="px-4 py-2 rounded-md hover:bg-muted">{t('articles')}</Link>
            <Link href="/troubleshooting" className="px-4 py-2 rounded-md hover:bg-muted">{language === 'ar' ? 'استكشاف الأعطال' : 'Troubleshooting'}</Link>
            <Link href="/guides" className="px-4 py-2 rounded-md hover:bg-muted">{language === 'ar' ? 'أدلة' : 'Guides'}</Link>
            <Link href="/comparisons" className="px-4 py-2 rounded-md hover:bg-muted">{t('comparisons')}</Link>
            <Link href="/alternatives" className="px-4 py-2 rounded-md hover:bg-muted">{language === 'ar' ? 'بدائل' : 'Alternatives'}</Link>
            <Link href="/videos" className="px-4 py-2 rounded-md hover:bg-muted">{t('videos')}</Link>
            <Link href="/tools" className="px-4 py-2 rounded-md hover:bg-muted">{language === 'ar' ? 'تطبيقات' : 'Apps'}</Link>
            <Link href="/vendors" className="px-4 py-2 rounded-md hover:bg-muted">{language === 'ar' ? 'الموردون' : 'Vendors'}</Link>
            <Link href="/categories" className="px-4 py-2 rounded-md hover:bg-muted">{t('categories')}</Link>
          </nav>
        </div>
      )}
    </header>
  );
}
