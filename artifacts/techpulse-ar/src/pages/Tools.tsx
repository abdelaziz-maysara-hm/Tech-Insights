import { useMemo, useState } from 'react';
import { Link } from 'wouter';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { ADAWATY_ORIGIN, ADAWATY_SECURITY } from '@/data/adawaty';
import {
  CheckCircle2,
  Cpu,
  Download,
  ExternalLink,
  FileCheck2,
  HardDrive,
  History,
  Monitor,
  Search,
  ShieldCheck,
  Sparkles,
} from 'lucide-react';
import program from '@/content/desktop-program.json';
import { toolAnchor, toolsHref } from '@/lib/toolAnchors';
import { standalonePrograms } from '@/lib/standalonePrograms';
import { formatFileSize } from '@/lib/fileSize';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';

const APPS = [
  {
    id: 'capture',
    size: 32664360,
    title: 'Atlas Capture',
    body: {
      ar: 'سكرين شوت لمنطقة أو الشاشة كاملة، نسخ للحافظة، من غير إعلانات.',
      en: 'Region or full-screen screenshot, copy to clipboard, no ads.',
    },
    hotkey: 'Ctrl+Shift+S',
    save: 'Documents\\AtlasRecordings\\Capture',
    download:
      'https://netsecatlas.com/downloads/Atlas_Capture_Win.zip',
    sha256: '3b712cbcb793e953991db4ccd4c8f199eb99f906e0b3de3ca6859c21e3bccd35',
  },
  {
    id: 'clip',
    size: 31554570,
    title: 'Atlas Clip',
    body: {
      ar: 'سجل الحافظة على الجهاز. تثبيت وبحث.',
      en: 'Local clipboard history. Pin and search.',
    },
    hotkey: 'Ctrl+Shift+V',
    save: 'Documents\\AtlasRecordings\\clip_history.json',
    download:
      'https://netsecatlas.com/downloads/Atlas_Clip_Win.zip',
    sha256: 'f758a55c438c7c7a16ed8abcc1ce6945442b2b6b8d2eaccbe59b8504a5ea9aa7',
  },
  {
    id: 'pdf',
    size: 32752753,
    title: 'Atlas PDF',
    body: {
      ar: 'دمج وتقسيم وتدوير PDF وصور إلى PDF من غير رفع.',
      en: 'Merge, split, rotate PDFs and images to PDF. No upload.',
    },
    hotkey: '—',
    save: 'Documents\\AtlasRecordings\\PDF',
    download:
      'https://netsecatlas.com/downloads/Atlas_PDF_Win.zip',
    sha256: 'dd01271c8ec19686b1bbd27112011a390dfbadbb23aa0120c5c09df87ee129bf',
  },
  {
    id: 'screen',
    size: 89240995,
    title: 'Atlas Screen Recorder',
    body: {
      ar: 'سجّل الشاشة مع صوت النظام والمايك. بدون علامة مائية ولا حساب.',
      en: 'Record the screen with system audio and mic. No watermark, no account.',
    },
    hotkey: 'Ctrl+Shift+R',
    save: 'Documents\\AtlasRecordings\\Screen',
    download:
      'https://netsecatlas.com/downloads/Atlas_Screen_Recorder_Win.zip',
    sha256: 'd36ecdc69f3fd2c933b3a4ccbf735b157c7bd67972b7a360e80612f80102b633',
  },
  {
    id: 'sound',
    size: 40010844,
    title: 'Atlas Sound Recorder',
    body: {
      ar: 'سجّل الصوت WAV على جهازك. Python مضمّن.',
      en: 'Record WAV audio locally. Python is bundled.',
    },
    hotkey: 'Ctrl+Shift+R',
    save: 'Documents\\AtlasRecordings\\Sound',
    download:
      'https://netsecatlas.com/downloads/Atlas_Sound_Recorder_Win.zip',
    sha256: '97da41309689bf599c5cdff52831d4c08dcc803ba30de0a7d41e21241ed6bcc9',
  },
] as const;

type Faq = { q: string; a: string };
type ProgramJson = typeof program & {
  sizes: { x64: number; arm64: number };
  released: string;
  newIn: string[];
  toolCount: number;
  screenshot: { en: string; ar: string; width: number; height: number };
  highlights: { ar: string[]; en: string[] };
  changelog: { version: string; date: string; ar: string; en: string }[];
  faq: { ar: Faq[]; en: Faq[] };
  hashes: { x64: string; arm64: string };
};
const P = program as ProgramJson;
const NEW_IDS = new Set(P.newIn);
const GUIDE_COUNT = P.categories.reduce((sum, category) => sum + category.tools.length, 0);

const primaryBtn =
  'inline-flex min-h-11 items-center gap-2 rounded-md bg-primary px-5 text-sm font-semibold text-primary-foreground hover:opacity-90 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary';
const secondaryBtn =
  'inline-flex min-h-11 items-center gap-2 rounded-md border border-border bg-background px-5 text-sm font-medium hover:bg-muted focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary';

// Same search in both languages, tolerant of common Arabic spelling variants (أ/إ/آ, ى/ي, ة/ه) and diacritics.
function normalizeToolQuery(value: string) {
  return value
    .normalize('NFD')
    .toLowerCase()
    .replace(/\p{M}/gu, '')
    .replace(/[أإآٱ]/g, 'ا')
    .replace(/ى/g, 'ي')
    .replace(/ة/g, 'ه')
    .replace(/ـ/g, '')
    .trim();
}

export default function Tools() {
  const { language } = useLanguage();
  const ar = language === 'ar';
  const lang = ar ? 'ar' : 'en';
  const [query, setQuery] = useState('');

  useSEO({
    title: ar
      ? `برامج ويندوز مجانية: NetSec Atlas Tools (${P.toolCount} أداة) وورق PDF`
      : `Free Windows Programs: NetSec Atlas Tools (${P.toolCount} Tools), Waraq PDF`,
    description: ar
      ? `حمّل NetSec Atlas Tools ${P.version} مجانًا: ${P.toolCount} أداة شبكات وأمان لويندوز، منها استعلام DNS وفحص تعارض IP وDKIM وSPF وDMARC وحاسبة Subnet وفحص المنافذ. مع ورق PDF وبرامج Atlas.`
      : `Download NetSec Atlas Tools ${P.version} free: ${P.toolCount} network and security tools for Windows, including DNS lookup, IP conflict, DKIM/SPF/DMARC, subnet and port checks. Plus Waraq PDF and Atlas apps.`,
    path: '/tools',
  });

  const keywords = normalizeToolQuery(query).split(/\s+/).filter(Boolean);
  const q = keywords.join(' ');
  const categories = useMemo(
    () =>
      P.categories
        .map((cat) => ({
          ...cat,
          tools: cat.tools.filter((t) => {
            const text = normalizeToolQuery([t.en, t.ar, t.den, t.dar, t.id ?? ''].join(' '));
            return keywords.every((k) => text.includes(k));
          }),
        }))
        .filter((cat) => cat.tools.length > 0),
    // eslint-disable-next-line react-hooks/exhaustive-deps
    [q],
  );
  const shown = categories.reduce((n, c) => n + c.tools.length, 0);
  const others = standalonePrograms();
  const shot = P.screenshot;

  return (
    <div className="container mx-auto px-4 py-10 md:py-12 min-h-[60vh]">
      <PageBreadcrumbs items={breadcrumbTrailFor('/tools', { lang, title: ar ? 'أدوات' : 'Tools' })} />

      <header className="mt-4 max-w-3xl">
        <h1 className="text-3xl md:text-4xl font-bold leading-tight">
          {ar ? 'برامج ويندوز مجانية من NetSec Atlas' : 'Free Windows programs from NetSec Atlas'}
        </h1>
        <p className="mt-3 text-muted-foreground leading-relaxed">
          {ar
            ? 'كل البرامج هنا مجانية ومن غير إعلانات ولا حساب ولا تتبع. التحميل مباشر من هذا الموقع، ومع كل ملف بصمة SHA-256 للتأكد منه.'
            : 'Everything here is free, with no ads, no account and no tracking. Files download straight from this site, each with a SHA-256 hash you can check.'}
        </p>
        <nav aria-label={ar ? 'أقسام الصفحة' : 'On this page'} className="mt-5">
          <ul className="flex flex-wrap gap-2 text-sm">
            {[
              ['#netsec-atlas-tools', 'NetSec Atlas Tools'],
              ['#all-tools', ar ? `شروحات الأدوات (${GUIDE_COUNT})` : `${GUIDE_COUNT} tool guides`],
              ['#other-windows-programs', ar ? 'برامج أخرى' : 'Other programs'],
              ['#atlas-apps', ar ? 'تطبيقات Atlas' : 'Atlas apps'],
              ['#faq', ar ? 'أسئلة شائعة' : 'FAQ'],
            ].map(([href, label]) => (
              <li key={href}>
                <a href={href} className="inline-flex min-h-9 items-center rounded-full border border-border bg-card px-3 hover:bg-muted">
                  {label}
                </a>
              </li>
            ))}
          </ul>
        </nav>
      </header>

      {/* Featured program */}
      <section
        id="netsec-atlas-tools"
        aria-labelledby="nsa-title"
        className="mt-8 scroll-mt-24 overflow-hidden rounded-2xl border border-border bg-card"
      >
        <div className="grid gap-8 p-6 md:p-8 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.1fr)]">
          <div>
            <div className="flex items-center gap-3">
              <ShieldCheck className="h-8 w-8 shrink-0 text-primary" aria-hidden />
              <h2 id="nsa-title" className="text-2xl md:text-3xl font-bold">
                {P.name}
              </h2>
            </div>
            <p className="mt-2 flex flex-wrap items-center gap-2 text-sm text-muted-foreground">
              <span className="rounded-full bg-primary/10 px-2.5 py-0.5 font-semibold text-primary">
                {ar ? 'الإصدار' : 'Version'} {P.version}
              </span>
              <span>{ar ? `${P.toolCount} أداة` : `${P.toolCount} tools`}</span>
              <span aria-hidden>·</span>
              <span>{ar ? 'مجاني ومفتوح المصدر (MIT)' : 'Free and open source (MIT)'}</span>
              <span aria-hidden>·</span>
              <time dateTime={P.released}>{P.released}</time>
            </p>
            <p className="mt-4 leading-relaxed">{P.summary[lang]}</p>
            <ul className="mt-4 space-y-2 text-sm">
              {P.highlights[lang].map((h) => (
                <li key={h} className="flex gap-2">
                  <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden />
                  <span>{h}</span>
                </li>
              ))}
            </ul>

            <div className="mt-6 flex flex-wrap gap-3">
              <a href={P.downloads.x64} download className={primaryBtn}>
                <Download className="h-4 w-4" aria-hidden />
                <span>
                  {ar ? 'تحميل لويندوز (x64)' : 'Download for Windows (x64)'}
                  <bdi className="ms-2 inline-block font-normal opacity-90">{formatFileSize(P.sizes.x64, lang)}</bdi>
                </span>
              </a>
              <a href={P.downloads.arm64} download className={secondaryBtn}>
                <Download className="h-4 w-4" aria-hidden />
                <span>
                  <bdi>{ar ? 'ويندوز ARM64' : 'Windows ARM64'}</bdi>
                  <bdi className="ms-2 inline-block text-muted-foreground">{formatFileSize(P.sizes.arm64, lang)}</bdi>
                </span>
              </a>
            </div>
            <p className="mt-3 text-xs text-muted-foreground">
              {ar
                ? 'معظم الأجهزة x64. اختر ARM64 فقط لأجهزة Snapdragon. ملف exe واحد، من غير تثبيت.'
                : 'Most PCs are x64. Choose ARM64 only for Snapdragon laptops. One .exe file, no installer.'}
            </p>

            <dl className="mt-6 grid gap-3 text-sm sm:grid-cols-2">
              <div className="flex gap-2">
                <Monitor className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden />
                <div>
                  <dt className="font-semibold">{ar ? 'النظام' : 'System'}</dt>
                  <dd className="text-muted-foreground">{ar ? 'ويندوز 10 أو 11' : 'Windows 10 or 11'}</dd>
                </div>
              </div>
              <div className="flex gap-2">
                <Cpu className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden />
                <div>
                  <dt className="font-semibold">{ar ? 'المعالج' : 'Processor'}</dt>
                  <dd className="text-muted-foreground">x64 · ARM64</dd>
                </div>
              </div>
              <div className="flex gap-2">
                <HardDrive className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden />
                <div>
                  <dt className="font-semibold">{ar ? 'التثبيت' : 'Install'}</dt>
                  <dd className="text-muted-foreground">
                    {ar ? 'لا يحتاج تثبيتًا ولا .NET' : 'None, and no .NET needed'}
                  </dd>
                </div>
              </div>
              <div className="flex gap-2">
                <ShieldCheck className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden />
                <div>
                  <dt className="font-semibold">{ar ? 'الصلاحيات' : 'Permissions'}</dt>
                  <dd className="text-muted-foreground">
                    {ar ? 'يعمل كمستخدم عادي' : 'Runs as a normal user'}
                  </dd>
                </div>
              </div>
            </dl>

            <details className="group mt-6 rounded-lg border border-border bg-muted/40 p-4 text-sm">
              <summary className="flex cursor-pointer list-none items-center gap-2 font-semibold">
                <FileCheck2 className="h-4 w-4 text-primary" aria-hidden />
                {ar ? 'التحقق من الملف (SHA-256)' : 'Verify the download (SHA-256)'}
              </summary>
              <div className="mt-3 space-y-3 text-xs leading-relaxed text-muted-foreground">
                <p>
                  {ar
                    ? 'البرنامج غير موقّع رقميًا بعد، فقد يظهر تحذير "Windows protected your PC". قارن البصمة أولًا، ثم اضغط More info ثم Run anyway.'
                    : 'The program is not code-signed yet, so Windows may show "Windows protected your PC". Compare the hash first, then choose More info, then Run anyway.'}
                </p>
                <p className="font-mono break-all" dir="ltr">
                  {'Get-FileHash .\\NetSecAtlasTools.exe -Algorithm SHA256'}
                </p>
                <p className="font-mono break-all" dir="ltr">
                  <span className="font-sans font-semibold">NetSecAtlasTools.exe</span>
                  <br />
                  {P.hashes.x64}
                </p>
                <p className="font-mono break-all" dir="ltr">
                  <span className="font-sans font-semibold">NetSecAtlasTools-arm64.exe</span>
                  <br />
                  {P.hashes.arm64}
                </p>
                <p>
                  <a href={P.downloads.sums} download className="text-primary underline">
                    SHA256SUMS.txt
                  </a>
                  {' · '}
                  <a href={P.releasesUrl} target="_blank" rel="noopener noreferrer" className="text-primary underline">
                    {ar ? 'الإصدارات والكود المصدري' : 'Releases and source code'}
                  </a>
                </p>
              </div>
            </details>
          </div>

          <figure className="self-start">
            <img
              src={ar ? shot.ar : shot.en}
              width={shot.width}
              height={shot.height}
              alt={
                ar
                  ? 'لقطة حقيقية لنافذة NetSec Atlas Tools: القائمة الجانبية وخانة البحث.'
                  : 'Real screenshot of the NetSec Atlas Tools window: the searchable sidebar and tool cards.'
              }
              decoding="async"
              className="h-auto w-full rounded-xl border border-border bg-background shadow-sm"
            />
            <figcaption className="mt-2 text-xs text-muted-foreground">
              {ar
                ? `لقطة من اختبارات الواجهة الآلية على ويندوز للإصدار ${P.version}.`
                : `Screenshot from the automated Windows UI tests of version ${P.version}.`}
            </figcaption>
          </figure>
        </div>
      </section>

      {/* Tool browser */}
      <section id="all-tools" aria-labelledby="all-tools-title" className="mt-12 scroll-mt-24">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h2 id="all-tools-title" className="text-2xl font-bold">
              {ar ? `شروحات الأدوات (${GUIDE_COUNT})` : `Tool guides (${GUIDE_COUNT})`}
            </h2>
            <p className="mt-1 text-sm text-muted-foreground">
              {ar
                ? 'هنا الشروحات المنشورة على الموقع. كل الأدوات متاحة داخل البرنامج.'
                : 'Browse the guides published on this site. All tools are available in the Windows app.'}
            </p>
            <a className="mt-1 inline-block text-sm text-primary underline" href={P.catalogUrl}>
              {ar ? `قائمة كل أدوات البرنامج (${P.toolCount})` : `Full app catalogue (${P.toolCount} tools)`}
            </a>
          </div>
          <div className="relative w-full sm:w-72">
            <label htmlFor="tool-search" className="sr-only">
              {ar ? 'ابحث في الأدوات' : 'Search the tools'}
            </label>
            <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" aria-hidden />
            <input
              id="tool-search"
              type="search"
              dir="auto"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder={ar ? 'ابحث: DNS، Subnet، SSL…' : 'Search: DNS, subnet, SSL…'}
              className="min-h-11 w-full rounded-md border border-border bg-background ps-9 pe-3 text-sm focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary"
            />
          </div>
        </div>
        <div className="mt-3 flex flex-wrap items-center gap-3 text-sm text-muted-foreground">
          <p role="status" aria-live="polite">
            {q
              ? ar
                ? `النتائج: ${shown} من ${GUIDE_COUNT}`
                : `Showing ${shown} of ${GUIDE_COUNT} guides`
              : ar
                ? `${GUIDE_COUNT} شرحًا`
                : `${GUIDE_COUNT} guides`}
          </p>
          {q && (
            <button
              type="button"
              onClick={() => {
                setQuery('');
                document.getElementById('tool-search')?.focus();
              }}
              className="min-h-9 rounded-md border border-border px-3 hover:text-primary focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary"
            >
              {ar ? 'مسح البحث' : 'Clear search'}
            </button>
          )}
        </div>

        {categories.length === 0 && (
          <p className="mt-6 rounded-lg border border-dashed border-border p-6 text-center text-sm text-muted-foreground">
            {ar ? 'لا توجد أداة بهذا الاسم.' : 'No tool matches that search.'}
          </p>
        )}

        {categories.map((cat) => (
          <div key={cat.id} id={`tools-${cat.id}`} className="mt-8 scroll-mt-24">
            <h3 className="text-sm font-bold uppercase tracking-wide text-muted-foreground">{cat.title[lang]}</h3>
            <ul className="mt-3 grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
              {cat.tools.map((tool) => (
                <li key={tool.en} id={toolAnchor(tool.en)} className="scroll-mt-24">
                  <Link
                    href={toolsHref(tool.id)}
                    className="flex h-full flex-col rounded-xl border border-border bg-card p-4 transition-colors hover:border-primary/60 hover:bg-muted/40 focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary"
                  >
                    <span className="flex items-center gap-2 font-semibold text-primary">
                      {ar ? tool.ar : tool.en}
                      {tool.id && NEW_IDS.has(tool.id) && (
                        <span className="inline-flex items-center gap-1 rounded-full bg-primary/10 px-2 py-0.5 text-[11px] font-semibold text-primary">
                          <Sparkles className="h-3 w-3" aria-hidden />
                          {ar ? `جديد في ${P.version}` : `New in ${P.version}`}
                        </span>
                      )}
                    </span>
                    <span className="mt-1 text-sm text-muted-foreground">{ar ? tool.dar : tool.den}</span>
                  </Link>
                </li>
              ))}
            </ul>
          </div>
        ))}
      </section>

      {/* Changelog */}
      <section id="changelog" aria-labelledby="changelog-title" className="mt-12 scroll-mt-24 max-w-3xl">
        <h2 id="changelog-title" className="flex items-center gap-2 text-2xl font-bold">
          <History className="h-6 w-6 text-primary" aria-hidden />
          {ar ? 'سجل الإصدارات' : 'Release notes'}
        </h2>
        <ol className="mt-4 space-y-4 border-s border-border ps-5">
          {P.changelog.map((c) => (
            <li key={c.version}>
              <p className="text-sm">
                <span className="font-semibold">{c.version}</span>
                <span className="text-muted-foreground">
                  {' · '}
                  <time dateTime={c.date}>{c.date}</time>
                </span>
              </p>
              <p className="mt-1 text-sm text-muted-foreground leading-relaxed">{c[lang]}</p>
            </li>
          ))}
        </ol>
      </section>

      {/* Other standalone programs */}
      {others.length > 0 && (
        <section id="other-windows-programs" aria-labelledby="others-title" className="mt-14 scroll-mt-24">
          <h2 id="others-title" className="text-2xl font-bold">
            {ar ? 'برامج ويندوز أخرى' : 'Other Windows programs'}
          </h2>
          <p className="mt-1 max-w-3xl text-sm text-muted-foreground">
            {ar
              ? 'برامج مستقلة، ليست داخل NetSec Atlas Tools. التحميل من هذا الموقع مباشرة.'
              : 'Standalone programs, separate from NetSec Atlas Tools. Downloads come from this site.'}
          </p>
          <div className="mt-6 grid grid-cols-1 gap-6 lg:grid-cols-2">
            {others.map((app) => {
              const s = app.screenshots[0];
              return (
                <article key={app.id} id={app.id} className="scroll-mt-24 flex flex-col overflow-hidden rounded-2xl border border-border bg-card">
                  {s && (
                    <Link href={`/tools/${app.id}`} tabIndex={-1} aria-hidden>
                      <img
                        src={ar ? s.ar : s.en}
                        width={s.width}
                        height={s.height}
                        alt=""
                        loading="lazy"
                        decoding="async"
                        className="h-48 w-full object-cover object-top border-b border-border"
                      />
                    </Link>
                  )}
                  <div className="flex flex-1 flex-col p-6">
                    <h3 className="text-xl font-bold">
                      <Link href={`/tools/${app.id}`} className="text-primary hover:underline">
                        {app.title[lang]}
                      </Link>
                    </h3>
                    <p className="mt-1 text-xs text-muted-foreground">
                      {ar ? 'الإصدار' : 'Version'} {app.version}
                      {app.size ? ` · ${formatFileSize(app.size, lang)}` : ''} · {app.requirements[lang]}
                    </p>
                    <p className="mt-3 text-sm leading-relaxed">{app.summary[lang]}</p>
                    <ul className="mt-3 space-y-1.5 text-sm text-muted-foreground">
                      {app.features[lang].slice(0, 4).map((f) => (
                        <li key={f} className="flex gap-2">
                          <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden />
                          <span>{f}</span>
                        </li>
                      ))}
                    </ul>
                    <div className="mt-auto flex flex-wrap items-center gap-3 pt-5">
                      <a href={app.download} download className={primaryBtn}>
                        <Download className="h-4 w-4" aria-hidden />
                        {ar ? 'تحميل لويندوز' : 'Download for Windows'}
                      </a>
                      <Link href={`/tools/${app.id}`} className="text-sm font-medium text-primary hover:underline">
                        {ar ? 'كل المميزات والقيود' : 'All features and limits'}
                      </Link>
                    </div>
                    {app.sha256 && app.sha256 !== 'PENDING' && (
                      <p className="mt-3 break-all font-mono text-[11px] text-muted-foreground" dir="ltr">
                        SHA-256: {app.sha256}
                      </p>
                    )}
                  </div>
                </article>
              );
            })}
          </div>
        </section>
      )}

      {/* Atlas apps */}
      <section id="atlas-apps" aria-labelledby="atlas-apps-title" className="mt-14 scroll-mt-24">
        <h2 id="atlas-apps-title" className="text-2xl font-bold">
          {ar ? 'تطبيقات Atlas' : 'Atlas apps'}
        </h2>
        <p className="mt-1 max-w-3xl text-sm text-muted-foreground">
          {ar
            ? 'تطبيقات صغيرة للتصوير والتسجيل والحافظة وPDF. ملف ZIP: فك الضغط وشغّل الملف، من غير Python ولا Setup.'
            : 'Small apps for screenshots, recording, clipboard history and PDFs. A ZIP file: extract and run, no Python and no setup.'}{' '}
          <a href="#manual" className="font-medium text-primary hover:underline">
            {ar ? 'دليل الإعداد والاستخدام' : 'Setup and usage guide'}
          </a>
        </p>
        <div className="mt-6 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {APPS.map((app) => (
            <article key={app.id} id={app.id} className="scroll-mt-24 flex flex-col rounded-xl border border-border bg-card p-5">
              <h3 className="text-lg font-bold">{app.title}</h3>
              <p className="mt-1 text-xs text-muted-foreground">
                {formatFileSize(app.size, lang)}
                {app.hotkey !== '—' ? ` · ${ar ? 'اختصار' : 'Hotkey'} ${app.hotkey}` : ''}
              </p>
              <p className="mt-2 text-sm text-muted-foreground">{app.body[lang]}</p>
              <div className="mt-auto pt-4">
                <a href={app.download} download className={secondaryBtn}>
                  <Download className="h-4 w-4" aria-hidden />
                  {ar ? 'تحميل ZIP' : 'Download ZIP'}
                </a>
              </div>
              <p className="mt-3 break-all font-mono text-[11px] text-muted-foreground" dir="ltr">
                SHA-256: {app.sha256}
              </p>
            </article>
          ))}
        </div>
      </section>

      {/* FAQ */}
      <section id="faq" aria-labelledby="faq-title" className="mt-14 scroll-mt-24 max-w-3xl">
        <h2 id="faq-title" className="text-2xl font-bold">
          {ar ? 'أسئلة شائعة' : 'Frequently asked questions'}
        </h2>
        <div className="mt-4 divide-y divide-border rounded-xl border border-border bg-card">
          {P.faq[lang].map((item) => (
            <details key={item.q} className="group p-4">
              <summary className="cursor-pointer list-none font-semibold marker:hidden">
                <span className="flex items-start justify-between gap-3">
                  {item.q}
                  <span aria-hidden className="text-muted-foreground transition-transform group-open:rotate-45">
                    +
                  </span>
                </span>
              </summary>
              <p className="mt-2 text-sm leading-relaxed text-muted-foreground">{item.a}</p>
            </details>
          ))}
        </div>
      </section>

      <section id="manual" className="mt-16 max-w-3xl scroll-mt-24">
        <h2 className="text-2xl font-bold">{ar ? 'دليل الإعداد والاستخدام' : 'Setup and usage'}</h2>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '١. التثبيت (مرة واحدة)' : '1. Setup (once)'}</h3>
        <ol className="mt-3 list-decimal space-y-2 ps-5 text-sm text-muted-foreground leading-relaxed">
          <li>{ar ? 'حمّل ملف ZIP من الكرت فوق (نسخة EXE).' : 'Download the EXE zip from the card above.'}</li>
          <li>{ar ? 'فك الضغط في أي مجلد (مثال: Desktop).' : 'Extract it anywhere (e.g. Desktop).'}</li>
          <li>
            {ar
              ? 'شغّل Atlas_….exe من داخل المجلد. سيب ملفات _internal كما هي.'
              : 'Run Atlas_….exe from inside the folder. Keep the _internal files next to it.'}
          </li>
          <li>
            {ar
              ? 'مفيش Python ولا Setup.bat. SmartScreen: More info ثم Run anyway.'
              : 'No Python and no Setup.bat. SmartScreen: More info, then Run anyway.'}
          </li>
        </ol>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '٢. ويندوز SmartScreen' : '2. Windows SmartScreen'}</h3>
        <p className="mt-3 text-sm text-muted-foreground leading-relaxed">
          {ar
            ? 'ويندوز ممكن يقول \"Windows protected your PC\". اضغط More info ثم Run anyway. البرنامج Portable ومش محتاج صلاحيات أدمن.'
            : 'Windows may say “Windows protected your PC”. Click More info, then Run anyway. The app is portable and does not need admin rights.'}
        </p>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '٣. الاستخدام' : '3. How to use each app'}</h3>
        <div className="mt-4 space-y-4 text-sm leading-relaxed">
          <ManualApp
            title="NetSec Atlas Tools"
            body={
              ar
                ? `حمّل الملف وشغّله، مفيش تثبيت. ${P.toolCount} أداة في نافذة واحدة مقسمة لأقسام على الجنب. زر "جرّب مثالًا" يملأ مثال ويشغّل الأداة. بيفتكر اللغة.`
                : `Download and run, no install. ${P.toolCount} tools in one window, grouped on the left. "Try a sample" fills an example and runs the tool. It remembers your language.`
            }
          />
          <ManualApp
            title="Atlas Capture"
            body={
              ar
                ? 'اختَر منطقة أو الشاشة كاملة. Delay لو هتبدّل نافذة. التقاط ينسخ PNG للحافظة ويحفظ الملف. Ctrl+Shift+S.'
                : 'Pick region or full screen. Use Delay if you need to switch windows. Capture copies PNG to the clipboard and saves the file. Ctrl+Shift+S.'
            }
          />
          <ManualApp
            title="Atlas Clip"
            body={
              ar
                ? 'سيبه شغال في الخلفية. أي نص تنسخه يدخل السجل. تثبيت للعناصر المهمة. Ctrl+Shift+V يطلع النافذة.'
                : 'Leave it running. Copied text lands in history. Pin important items. Ctrl+Shift+V brings the window up.'
            }
          />
          <ManualApp
            title="Atlas PDF"
            body={
              ar
                ? 'Add files: PDF أو صور. Merge للدمج، Split لكل صفحة، Rotate 90°، Images to PDF. النتيجة في مجلد PDF.'
                : 'Add PDF or image files. Merge, Split pages, Rotate 90°, Images to PDF. Output goes to the PDF folder.'
            }
          />
          <ManualApp
            title="Atlas Screen Recorder"
            body={
              ar
                ? 'الجودة، FPS، الصوت (مايك / نظام / الاتنين). عدّ تنازلي، إيقاف تلقائي، NVENC لو الكرت يدعمه. Ctrl+Shift+R يبدأ/يوقف. MP4.'
                : 'Set quality, FPS, audio (mic / system / both). Countdown, auto-stop, NVENC if the GPU allows. Ctrl+Shift+R starts/stops. MP4.'
            }
          />
          <ManualApp
            title="Atlas Sound Recorder"
            body={
              ar
                ? 'اختَر المايك، Mono/Stereo، 48kHz. مقياس مستوى وتحذير قص. إيقاف مؤقت. Ctrl+Shift+R. WAV.'
                : 'Pick the mic, Mono/Stereo, 48 kHz. Level meter and clip warning. Pause. Ctrl+Shift+R. WAV.'
            }
          />
        </div>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '٤. مكان الملفات' : '4. Where files go'}</h3>
        <p className="mt-3 text-sm text-muted-foreground">
          {ar
            ? 'الافتراضي: مجلد المستخدم AtlasRecordings (مش Documents). من Screen اضغط Change folder أو Open Folder. بعد الإيقاف يسألك يفتح الملف.'
            : 'Default: %USERPROFILE%\\AtlasRecordings (not Documents). In Screen use Change folder or Open Folder. After Stop it offers to reveal the file.'}
        </p>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '٥. لو حاجة وقفت' : '5. If something fails'}</h3>
        <ul className="mt-3 list-disc space-y-2 ps-5 text-sm text-muted-foreground leading-relaxed">
          <li>
            {ar
              ? 'exe مش بيشتغل: فك الضغط كامل، وسيب مجلد _internal جنب الملف. SmartScreen: Run anyway.'
              : 'exe will not start: extract the whole folder and keep _internal next to the exe. SmartScreen: Run anyway.'}
          </li>
          <li>
            {ar
              ? 'الشاشة من غير صوت نظام: Audio = System أو Both. بعض السماعات الافتراضية بتحتاج WASAPI.'
              : 'Screen has no system audio: set Audio to System or Both. Some default devices need WASAPI.'}
          </li>
          <li>
            {ar
              ? 'الاختصار مش شغال: قفل برنامج تاني ماسك نفس المفاتيح، أو شغّل Atlas الأول.'
              : 'Hotkey does nothing: another app owns the shortcut, or start Atlas first.'}
          </li>
          <li>
            {ar
              ? 'اللغة: زر EN / عربي أعلى النافذة. بتتحفظ.'
              : 'Language: EN / عربي in the window. It is remembered.'}
          </li>
        </ul>
      </section>

      <aside className="mt-12 max-w-3xl rounded-xl border border-border bg-card p-6">
        <h2 className="text-lg font-bold">{ar ? 'أدوات الأمن على أدواتي' : 'Security tools on Adawaty'}</h2>
        <p className="mt-2 text-sm text-muted-foreground">
          {ar
            ? 'التجزئة، كلمات السر، الشبكات تشتغل في المتصفح على أدواتي. المقالات بتربطك بيها.'
            : 'Hashing, passwords, and networking run in the browser on Adawaty. Articles link out to them.'}
        </p>
        <div className="mt-4 flex flex-wrap gap-3">
          <a
            href={ADAWATY_SECURITY}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex min-h-10 items-center gap-2 rounded-md bg-primary px-4 text-sm font-semibold text-primary-foreground"
          >
            {ar ? 'قسم الأمن والشبكات' : 'Security & network'}
            <ExternalLink className="h-3.5 w-3.5" />
          </a>
          <a
            href={ADAWATY_ORIGIN}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-flex min-h-10 items-center gap-2 rounded-md border border-border px-4 text-sm"
          >
            adawaty.tools
            <ExternalLink className="h-3.5 w-3.5" />
          </a>
        </div>
      </aside>
    </div>
  );
}

function ManualApp({ title, body }: { title: string; body: string }) {
  return (
    <div className="rounded-lg border border-border bg-card p-4">
      <h4 className="font-semibold">{title}</h4>
      <p className="mt-1 text-muted-foreground">{body}</p>
    </div>
  );
}
