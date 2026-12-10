import { useMemo, useState } from 'react';
import { Link } from 'wouter';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { ADAWATY_ORIGIN, ADAWATY_SECURITY } from '@/data/adawaty';
import {
  Download,
  ExternalLink,
  FileCheck2,
  History,
  Search,
  ShieldCheck,
  Sparkles,
} from 'lucide-react';
import program from '@/content/desktop-program.json';
import offline from '@/content/desktop-offline-catalogue.json';
import { desktopToolById, toolAnchor, toolsHref } from '@/lib/toolAnchors';
import { standalonePrograms } from '@/lib/standalonePrograms';
import { formatFileSize } from '@/lib/fileSize';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';

const APP_CATEGORIES = [
  { id: 'pdf', ar: 'ملفات PDF', en: 'PDF & documents' },
  { id: 'media', ar: 'تصوير الشاشة وتسجيل الصوت', en: 'Screen capture & audio' },
  { id: 'images', ar: 'الصور', en: 'Images' },
  { id: 'clipboard', ar: 'الحافظة والإنتاجية', en: 'Clipboard & productivity' },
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
const desktopCatalogue = [
  ...P.categories.filter((category) => !offline.some((item) => item.id === category.id)),
  ...offline,
];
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
  const [guidesOnly, setGuidesOnly] = useState(false);

  useSEO({
    title: ar ? 'برامج ويندوز مجانية حسب الفئة' : 'Free Windows Programs by Category',
    description: ar
      ? 'تصفّح برامج ويندوز حسب الاستخدام: الشبكات والأمان وملفات PDF وتسجيل الشاشة والصوت والصور وإدارة الحافظة. لكل برنامج صفحة تحميل وشرح.'
      : 'Browse Windows downloads by task: networking, PDF, screen and audio recording, images and clipboard. Every app has its own details and download page.',
    path: '/tools',
  });

  const keywords = normalizeToolQuery(query).split(/\s+/).filter(Boolean);
  const q = keywords.join(' ');
  const categories = useMemo(
    () =>
      desktopCatalogue
        .map((cat) => ({
          ...cat,
          tools: cat.tools.filter((t) => {
            const text = normalizeToolQuery([t.en, t.ar, t.den, t.dar, t.id ?? ''].join(' '));
            return (!guidesOnly || Boolean(desktopToolById(t.id))) && keywords.every((k) => text.includes(k));
          }),
        }))
        .filter((cat) => cat.tools.length > 0),
    // eslint-disable-next-line react-hooks/exhaustive-deps
    [q, guidesOnly],
  );
  const shown = categories.reduce((n, c) => n + c.tools.length, 0);
  const others = standalonePrograms();

  return (
    <div className="container mx-auto px-4 py-6 md:py-8 min-h-[60vh]">
      <PageBreadcrumbs items={breadcrumbTrailFor('/tools', { lang, title: ar ? 'أدوات' : 'Tools' })} />

      <header className="mt-4 max-w-3xl">
        <h1 className="text-3xl md:text-4xl font-bold leading-tight">
          {ar ? 'برامج ويندوز مجانية من NetSec Atlas' : 'Free Windows programs from NetSec Atlas'}
        </h1>
        <p className="mt-3 text-muted-foreground leading-relaxed">
          {ar
            ? 'برامج مجانية بدون حساب. حمّلها مباشرةً من الموقع وتحقق من بصمة الملف.'
            : 'Free programs, no account needed. Download directly from this site and verify the file hash.'}
        </p>
        <nav aria-label={ar ? 'أقسام الصفحة' : 'On this page'} className="mt-3">
          <ul className="flex flex-wrap gap-2 text-sm">
            {[
              ['#netsec-atlas-tools', ar ? 'الشبكات والأمان' : 'Networking & security'],
              ...APP_CATEGORIES.map((category) => [`#programs-${category.id}`, category[lang]]),
              ['#all-tools', ar ? `فهرس الأدوات (${P.toolCount})` : `Tool catalogue (${P.toolCount})`],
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
        className="mt-5 scroll-mt-24 overflow-hidden rounded-2xl border border-border bg-card"
      >
        <div className="p-4 sm:p-6 md:p-8">
          <div>
            <div className="flex items-center gap-3">
              <ShieldCheck className="h-8 w-8 shrink-0 text-primary" aria-hidden />
              <h2 id="nsa-title" className="text-2xl md:text-3xl font-bold">
                <Link href="/tools/netsec-atlas-tools" className="hover:underline">{P.name}</Link>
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
            <div
              className="mt-4 flex flex-wrap gap-2"
              role="group"
              aria-label={ar ? 'تنزيلات ويندوز' : 'Windows downloads'}
              aria-describedby="nsa-architecture"
            >
              <a href={P.downloads.x64} download className={primaryBtn}>
                <Download className="h-4 w-4 shrink-0" aria-hidden />
                <span>
                  {ar ? 'تنزيل لويندوز' : 'Download for Windows'} <bdi>x64</bdi>
                  <bdi className="ms-2 inline-block font-normal opacity-90">{formatFileSize(P.sizes.x64, lang)}</bdi>
                </span>
              </a>
              <a href={P.downloads.arm64} download className={secondaryBtn}>
                <Download className="h-4 w-4 shrink-0" aria-hidden />
                <span>
                  {ar ? 'تنزيل لويندوز' : 'Download for Windows'} <bdi>ARM64</bdi>
                  <bdi className="ms-2 inline-block text-muted-foreground">{formatFileSize(P.sizes.arm64, lang)}</bdi>
                </span>
              </a>
            </div>
            <p id="nsa-architecture" className="mt-2 text-sm leading-relaxed text-muted-foreground">
              {ar ? 'لتحديد النسخة المناسبة، افتح ' : 'Not sure which one? In Windows, open '}
              <strong>{ar ? 'الإعدادات ← النظام ← حول' : 'Settings → System → About'}</strong>
              {ar ? ' وراجع «نوع النظام». اختَر ' : ' and look for “System type.” Choose '}
              <bdi>x64</bdi>
              {ar ? ' إذا كان نوع المعالج يستند إلى x64، أو ' : ' for an x64-based processor, or '}
              <bdi>ARM64</bdi>
              {ar ? ' إذا كان يستند إلى ARM على ويندوز 64 بت.' : ' for an ARM-based processor on 64-bit Windows.'}
            </p>
            <p className="mt-1 text-xs text-muted-foreground">
              {ar ? 'ملف تشغيل مباشر (.exe)، بدون تثبيت.' : 'One portable .exe file, no installation.'}
            </p>

            <p className="mt-3 text-sm">
              <Link href="/tools/netsec-atlas-tools" className="font-semibold text-primary underline">
                {ar ? 'صفحة البرنامج والمميزات' : 'Program details and features'}
              </Link>
            </p>

            <details className="group mt-6 rounded-lg border border-border bg-muted/40 p-4 text-sm">
              <summary className="flex cursor-pointer list-none items-center gap-2 font-semibold">
                <FileCheck2 className="h-4 w-4 text-primary" aria-hidden />
                {ar ? 'التحقق من الملف (SHA-256)' : 'Verify the download (SHA-256)'}
              </summary>
              <div className="mt-3 space-y-3 text-xs leading-relaxed text-muted-foreground">
                <p>
                  {ar
                    ? 'البرنامج غير موقّع رقميًا بعد، وقد يظهر تحذير من ويندوز. تحقّق من مصدر التحميل وطابق بصمة SHA-256 قبل فتح الملف.'
                    : 'The program is not code-signed yet, so Windows may show a warning. Verify the source and compare the SHA-256 hash before opening the file.'}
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

        </div>
      </section>

      <div id="other-windows-programs" className="mt-10 scroll-mt-24">
        <div id="atlas-apps" className="scroll-mt-24">
          {APP_CATEGORIES.map((category) => {
            const apps = others.filter((app) => app.category === category.id);
            return (
              <section key={category.id} id={`programs-${category.id}`} className="mb-9 scroll-mt-24" aria-labelledby={`programs-${category.id}-title`}>
                <h2 id={`programs-${category.id}-title`} className="text-2xl font-bold">{category[lang]}</h2>
                <ul className="mt-3 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                  {apps.map((app) => (
                    <li key={app.id} id={app.legacyAnchor ?? app.id} className="scroll-mt-24">
                      <Link href={`/tools/${app.id}`} className="block h-full rounded-xl border border-border bg-card p-4 hover:border-primary/60 focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary">
                        <h3 className="font-semibold text-primary">
                          {app.title[lang]}
                          {ar && <bdi className="ms-1 text-xs font-normal text-muted-foreground">{app.title.en}</bdi>}
                        </h3>
                        <p className="mt-1 text-sm text-muted-foreground">{app.summary[lang]}</p>
                        <span className="mt-3 inline-block text-sm font-semibold">{ar ? 'التفاصيل والتنزيل' : 'Details and download'}</span>
                      </Link>
                    </li>
                  ))}
                </ul>
              </section>
            );
          })}
        </div>
      </div>

      {/* Tool browser */}
      <section id="all-tools" tabIndex={-1} aria-labelledby="all-tools-title" className="mt-12 scroll-mt-24">
        <div className="flex flex-wrap items-end justify-between gap-4">
          <div>
            <h2 id="all-tools-title" className="text-2xl font-bold">
              {ar ? `فهرس الأدوات (${P.toolCount})` : `Tool catalogue (${P.toolCount})`}
            </h2>
            <p className="mt-1 text-sm text-muted-foreground">
              {ar
                ? `كل الأدوات متاحة داخل البرنامج. منها ${GUIDE_COUNT} أداة لها شرح منشور على الموقع.`
                : `All tools are available in the Windows app. ${GUIDE_COUNT} have published web guides.`}
            </p>
            <a className="mt-1 inline-block text-sm text-primary underline" href={P.catalogUrl}>
              {ar ? `قائمة كل أدوات البرنامج (${P.toolCount})` : `Full app catalogue (${P.toolCount} tools)`}
            </a>
          </div>
          <div className="relative w-full sm:w-72">
            <label htmlFor="tool-search" className="sr-only">
              {ar ? 'ابحث في الأدوات' : 'Search tools'}
            </label>
            <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" aria-hidden />
            <input
              id="tool-search"
              type="search"
              dir="auto"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder={ar ? 'ابحث: DNS، IPv6، DHCP…' : 'Search: DNS, IPv6, DHCP…'}
              className="min-h-11 w-full rounded-md border border-border bg-background ps-9 pe-3 text-sm focus-visible:outline focus-visible:outline-2 focus-visible:outline-primary"
            />
          </div>
        </div>
        <div className="mt-3 flex flex-wrap items-center gap-3 text-sm text-muted-foreground">
          <label className="inline-flex min-h-9 cursor-pointer items-center gap-2">
            <input type="checkbox" checked={guidesOnly} onChange={e => setGuidesOnly(e.target.checked)} />
            {ar ? 'الشروحات المنشورة فقط' : 'Published guides only'}
          </label>
          <p role="status" aria-live="polite">
            {ar
              ? `النتائج: ${shown} من ${guidesOnly ? GUIDE_COUNT : P.toolCount}`
              : `Showing ${shown} of ${guidesOnly ? GUIDE_COUNT : P.toolCount} ${guidesOnly ? 'guides' : 'tools'}`}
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
            {ar ? 'لا توجد نتائج تطابق البحث الحالي. راجع ' : 'No matches in this view. You can still check the '}
            <a href={P.catalogUrl} className="text-primary underline">
              {ar ? 'القائمة الكاملة لأدوات البرنامج' : 'full app catalogue'}
            </a>
            {'.'}
          </p>
        )}

        {categories.map((cat) => (
          <div key={cat.id} id={`tools-${cat.id}`} className="mt-8 scroll-mt-24">
            <h3 className="text-sm font-bold uppercase tracking-wide text-muted-foreground">{cat.title[lang]}</h3>
            <ul className="mt-3 grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
              {cat.tools.map((tool) => {
                const guide = desktopToolById(tool.id);
                return (
                <li key={tool.en} id={toolAnchor(tool.en)} className="scroll-mt-24">
                  {guide ? <Link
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
                  </Link> : (
                    <div className="flex h-full flex-col rounded-xl border border-border bg-card p-4">
                      <span className="font-semibold">{ar ? tool.ar : tool.en}</span>
                      <span className="mt-1 text-sm text-muted-foreground">{ar ? tool.dar : tool.den}</span>
                      <span className="mt-2 text-xs text-muted-foreground">
                        {ar ? 'متاحة داخل برنامج ويندوز · لا يوجد شرح منشور بعد' : 'In the Windows app · no web guide yet'}
                      </span>
                    </div>
                  )}
                </li>
                );
              })}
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

      <section id="manual" tabIndex={-1} className="mt-16 max-w-3xl scroll-mt-24">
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
              ? 'لا تحتاج تطبيقات ZIP إلى Python أو ملف Setup.bat.'
              : 'The ZIP apps do not require Python or a Setup.bat file.'}
          </li>
        </ol>

        <h3 className="mt-8 text-lg font-semibold">{ar ? '٢. ويندوز SmartScreen' : '2. Windows SmartScreen'}</h3>
        <p className="mt-3 text-sm text-muted-foreground leading-relaxed">
          {ar
            ? 'لو ظهر تحذير من SmartScreen، ما تتجاهلوش. راجع مصدر التحميل وطابق بصمة الملف المنشورة. لو الملف محظور أو المصدر غير واضح، ما تشغّلوش واستشر مسؤول التقنية على أجهزة العمل.'
            : 'Take SmartScreen warnings seriously. Check the download source and compare its published file hash. If Windows blocks the file or you cannot confirm its source, do not run it. On a managed device, ask your IT administrator.'}
        </p>

        <a className="mt-2 inline-block text-sm text-primary underline" href="https://learn.microsoft.com/windows/security/operating-system-security/virus-and-threat-protection/microsoft-defender-smartscreen/">
          {ar ? 'شرح Microsoft لتحذيرات SmartScreen' : 'Microsoft’s guide to SmartScreen warnings'}
        </a>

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
              ? 'لو ملف EXE ما اشتغلش، فك الضغط كامل وسيب مجلد _internal جنبه. لو ويندوز حظر الملف، ما تتجاوزش الحظر.'
              : 'If the EXE will not start, extract the full folder and keep _internal next to it. If Windows blocks the file, do not bypass the block.'}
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
