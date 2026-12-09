import { createContext, useContext, useEffect, useState } from 'react';
import { detectLanguageFromPath } from '@/lib/localizedRouting';

export type Language = 'ar' | 'en';

type LanguageContextType = {
  language: Language;
  setLanguage: (lang: Language) => void;
  t: (key: string) => string;
};

const translations: Record<string, Record<Language, string>> = {
  // Navigation
  home: { ar: 'الرئيسية', en: 'Home' },
  articles: { ar: 'المقالات', en: 'Articles' },
  comparisons: { ar: 'مقارنات', en: 'Comparisons' },
  videos: { ar: 'فيديو', en: 'Videos' },
  categories: { ar: 'الأقسام', en: 'Categories' },
  search: { ar: 'بحث', en: 'Search' },
  
  // UI Elements
  readMore: { ar: 'اقرأ المزيد', en: 'Read More' },
  trending: { ar: 'شائع الآن', en: 'Trending Now' },
  latestArticles: { ar: 'أحدث المقالات', en: 'Latest Articles' },
  videoSpotlight: { ar: 'أحدث الفيديوهات', en: 'Video Spotlight' },
  searchPlaceholder: { ar: 'ابحث في المقالات: IPv6 أو جدران الحماية', en: 'Search articles: IPv6 or firewalls' },
  searchArticles: { ar: 'البحث في المقالات', en: 'Search articles' },
  noResults: { ar: 'لم يتم العثور على نتائج', en: 'No results found' },
  backToTop: { ar: 'العودة للأعلى', en: 'Back to top' },
  readTime: { ar: 'دقائق قراءة', en: 'min read' },
  by: { ar: 'بواسطة', en: 'By' },
  relatedArticles: { ar: 'مقالات ذات صلة', en: 'Related Articles' },
  tableOfContents: { ar: 'محتويات المقال', en: 'Table of Contents' },
  
  // Categories
  cybersecurity: { ar: 'أمن المعلومات', en: 'Cybersecurity' },
  mobile: { ar: 'الهواتف', en: 'Mobile' },
  laptops: { ar: 'اللابتوب', en: 'Laptops' },
  howto: { ar: 'حلول تقنية', en: 'How-To' },
  ai: { ar: 'الذكاء الاصطناعي', en: 'AI' },
  reviews: { ar: 'مراجعات', en: 'Reviews' },
  windows: { ar: 'ويندوز', en: 'Windows' },
  technology: { ar: 'تقنية', en: 'Technology' },
  
  // Comparisons
  vs: { ar: 'ضد', en: 'VS' },
  winner: { ar: 'الفائز', en: 'Winner' },
  verdict: { ar: 'الخلاصة', en: 'The Verdict' },
  display: { ar: 'الشاشة', en: 'Display' },
  performance: { ar: 'الأداء', en: 'Performance' },
  battery: { ar: 'البطارية', en: 'Battery' },
  camera: { ar: 'الكاميرا', en: 'Camera' },
  price: { ar: 'السعر', en: 'Price' },
  
  // Footer
  aboutUs: { ar: 'من نحن', en: 'About Us' },
  aboutText: { ar: 'معرفة عملية في الشبكات والأمن وتقنية المعلومات: استكشاف الأعطال، أدلة، مقارنات وأدوات للمحترفين.', en: 'Practical network, security and IT knowledge: troubleshooting, guides, comparisons and professional tools.' },
  followUs: { ar: 'تابعنا', en: 'Follow Us' },
  allRightsReserved: { ar: 'جميع الحقوق محفوظة.', en: 'All rights reserved.' }
};

const LanguageContext = createContext<LanguageContextType | undefined>(undefined);

export function LanguageProvider({
  children,
  initialLanguage,
}: {
  children: React.ReactNode;
  /** Used during SSR so English routes do not fall back to `ar`. */
  initialLanguage?: Language;
}) {
  const basePath = import.meta.env.BASE_URL.replace(/\/$/, '');
  const getUrlLanguage = (): Language | null => {
    if (typeof window === 'undefined') return initialLanguage ?? null;
    return detectLanguageFromPath(window.location.pathname, basePath);
  };
  const [language, setLanguageState] = useState<Language>(() => {
    const urlLanguage = getUrlLanguage();
    if (urlLanguage) return urlLanguage;
    if (initialLanguage) return initialLanguage;
    if (typeof localStorage === 'undefined') return 'ar';
    try {
      const saved = localStorage.getItem('techpulse_lang');
      return saved === 'ar' || saved === 'en' ? saved : 'ar';
    } catch {
      return 'ar';
    }
  });

  useEffect(() => {
    const syncLanguageFromUrl = () => {
      const urlLanguage = getUrlLanguage();
      if (urlLanguage) {
        setLanguageState(urlLanguage);
        localStorage.setItem('techpulse_lang', urlLanguage);
      }
    };

    window.addEventListener('popstate', syncLanguageFromUrl);
    window.addEventListener('pushState', syncLanguageFromUrl);
    window.addEventListener('replaceState', syncLanguageFromUrl);
    return () => {
      window.removeEventListener('popstate', syncLanguageFromUrl);
      window.removeEventListener('pushState', syncLanguageFromUrl);
      window.removeEventListener('replaceState', syncLanguageFromUrl);
    };
  }, [basePath]);

  useEffect(() => {
    document.documentElement.dir = language === 'ar' ? 'rtl' : 'ltr';
    document.documentElement.lang = language;
  }, [language]);

  const setLanguage = (lang: Language) => {
    setLanguageState(lang);
    localStorage.setItem('techpulse_lang', lang);
  };

  const t = (key: string): string => {
    if (translations[key]) {
      return translations[key][language];
    }
    return key;
  };

  return (
    <LanguageContext.Provider value={{ language, setLanguage, t }}>
      {children}
    </LanguageContext.Provider>
  );
}

export const useLanguage = () => {
  const context = useContext(LanguageContext);
  if (context === undefined) {
    throw new Error('useLanguage must be used within a LanguageProvider');
  }
  return context;
};
