import { useRef, useState } from 'react';
import { Link } from 'wouter';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { ADAWATY_ORIGIN, ADAWATY_SECURITY } from '@/data/adawaty';
import { Download, ExternalLink, Search, ShieldCheck } from 'lucide-react';
import program from '@/content/desktop-program.json';
import { toolAnchor, toolsHref } from '@/lib/toolAnchors';
import { standalonePrograms } from '@/lib/standalonePrograms';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';

const APPS = [
  {
    id: 'capture',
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

// Use the same search across both locales, including common Arabic spelling variants.
function normalizeToolQuery(value: string) {
  return value.normalize('NFD').toLowerCase()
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
  const toolCount = program.categories.reduce((sum, category) => sum + category.tools.length, 0);
  const [query, setQuery] = useState('');
  const searchRef = useRef<HTMLInputElement>(null);
  const keywords = normalizeToolQuery(query).split(/\s+/).filter(Boolean);
  const toolGroups = keywords.length === 0 ? program.categories : program.categories.map((category) => ({
    ...category,
    tools: category.tools.filter((tool) => {
      const text = normalizeToolQuery([tool.ar, tool.en, tool.dar, tool.den].join(' '));
      return keywords.every((keyword) => text.includes(keyword));
    }),
  })).filter((category) => category.tools.length > 0);
  const shownCount = toolGroups.reduce((sum, category) => sum + category.tools.length, 0);
  const standalone = standalonePrograms();
  const shortcuts = [
    { href: '#netsec-atlas-tools', label: ar ? 'تحميل الأدوات' : 'Download suite' },
    { href: '#tool-catalogue', label: ar ? 'الأدوات المدمجة' : 'Included tools' },
    { href: '#atlas-apps', label: ar ? 'تطبيقات Atlas' : 'Atlas apps' },
    ...(standalone.length ? [{ href: '#other-windows-programs', label: ar ? 'برامج مستقلة' : 'Standalone apps' }] : []),
    { href: '#manual', label: ar ? 'دليل الاستخدام' : 'Setup guide' },
  ];


  useSEO({
    title: ar ? 'NetSec Atlas Tools وتطبيقات Atlas — تحميل مجاني لويندوز' : 'NetSec Atlas Tools and Atlas apps — free Windows downloads',
    description: ar
      ? `حمّل NetSec Atlas Tools: برنامج واحد فيه ${toolCount} أداة شبكات وأمان لويندوز (فحص الأمان، البصمة، سمعة الملفات، كلمات المرور، DNS، تتبع المسار، RDAP، JWT، الشبكات الفرعية، شهادات TLS، محلل SPF وDMARC). وتطبيقات Atlas للتصوير والتسجيل وPDF.`
      : `Download NetSec Atlas Tools: one Windows program with ${toolCount} network and security tools (security check, hashes, file reputation, passwords, DNS, traceroute, RDAP, JWT, subnets, TLS certificates, SPF and DMARC analyzers), plus Atlas capture, recording and PDF apps.`,
    path: '/tools',
  });

  return (
    <div className="container mx-auto px-4 py-12 min-h-[60vh]">
      <PageBreadcrumbs items={breadcrumbTrailFor('/tools', { lang: ar ? 'ar' : 'en', title: ar ? 'أدوات' : 'Tools' })} />
      <nav aria-label={ar ? 'أقسام صفحة التطبيقات' : 'Apps page sections'} className="mb-6 flex flex-wrap gap-2">
        {shortcuts.map(({ href, label }) => (
          <a key={href} href={href} className="inline-flex min-h-11 items-center rounded-full border border-border bg-card px-4 text-sm font-medium hover:border-primary hover:text-primary focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-ring">
            {label}
          </a>
        ))}
      </nav>
      <section id="netsec-atlas-tools" className="mb-14 scroll-mt-24 rounded-2xl border border-border bg-card p-4 sm:p-6 md:p-8">
        <div className="flex items-start gap-3">
          <ShieldCheck className="mt-1 h-7 w-7 shrink-0 text-primary" aria-hidden />
          <div>
            <h1 className="text-3xl md:text-4xl font-bold">{program.name}</h1>
            <p className="mt-1 text-sm text-muted-foreground">
              {ar ? 'الإصدار' : 'Version'} {program.version} · {ar ? 'مجاني ومفتوح المصدر' : 'Free and open source'}
            </p>
          </div>
        </div>
        <p className="mt-4 max-w-3xl text-muted-foreground">{program.summary[language]}</p>

        <div className="mt-6 flex flex-col items-stretch gap-3 sm:flex-row sm:flex-wrap sm:items-center">
          <a
            href={program.downloads.x64}
            download
            className="inline-flex min-h-11 items-center justify-center gap-2 rounded-md bg-primary px-5 text-sm font-semibold text-primary-foreground"
          >
            <Download className="h-4 w-4" aria-hidden />
            {ar ? 'تحميل Windows x64 (لمعظم الأجهزة)' : 'Download Windows x64 (most PCs)'}
          </a>
          <a
            href={program.downloads.arm64}
            download
            className="inline-flex min-h-11 items-center justify-center gap-2 rounded-md border border-border px-5 text-sm font-medium"
          >
            <Download className="h-4 w-4" aria-hidden />
            {ar ? 'تحميل Windows ARM64' : 'Download Windows ARM64'}
          </a>
          <a href={program.downloads.sums} download className="inline-flex min-h-11 items-center justify-center px-2 text-sm text-primary hover:underline">
            {ar ? 'ملف بصمات SHA-256' : 'SHA-256 checksums'}
          </a>
        </div>
        <p className="mt-3 text-xs text-muted-foreground">
          {program.requirements[language]}{' '}
          {ar
            ? 'اختار ARM64 لو ويندوز عندك بيشتغل على معالج ARM، زي Snapdragon.'
            : 'Choose ARM64 only if your PC runs Windows on an ARM processor, such as Snapdragon.'}
        </p>

        <section id="tool-catalogue" aria-labelledby="tool-catalogue-heading" className="mt-8 scroll-mt-24 border-t border-border pt-6">
          <h2 id="tool-catalogue-heading" className="text-xl font-bold">{ar ? 'الأدوات المدمجة' : 'Included tools'}</h2>
          <label htmlFor="apps-tool-search" className="mt-4 block text-sm font-medium">
            {ar ? 'ابحث في الأدوات' : 'Find a tool'}
          </label>
          <div className="mt-2 flex max-w-md items-center gap-2">
            <div className="relative min-w-0 flex-1">
              <Search className="pointer-events-none absolute start-3 top-3.5 h-4 w-4 text-muted-foreground" aria-hidden />
              <input
                ref={searchRef}
                id="apps-tool-search"
                type="search"
                dir="auto"
                value={query}
                onChange={(event) => setQuery(event.currentTarget.value)}
                placeholder={ar ? 'مثال: DNS أو شهادة TLS' : 'Try DNS or TLS certificate'}
                className="min-h-11 w-full rounded-md border border-input bg-background pe-3 ps-9 text-base focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-ring"
              />
            </div>
            {query && (
              <button type="button" className="min-h-11 rounded-md border border-border px-3 text-sm hover:text-primary focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-ring" onClick={() => {
                searchRef.current?.focus();
                setQuery('');
              }}>
                {ar ? 'مسح' : 'Clear'}
              </button>
            )}
          </div>
          <p role="status" className="mt-2 text-sm text-muted-foreground">
            {ar
              ? (keywords.length ? `النتائج: ${shownCount} من ${toolCount}` : `إجمالي الأدوات: ${toolCount}`)
              : (keywords.length ? `Showing ${shownCount} of ${toolCount} tools` : `${toolCount} tools`)}
          </p>
          {shownCount === 0 && (
            <p className="mt-3 text-sm text-muted-foreground">
              {ar ? 'ملقيناش أداة بالبحث ده. جرّب كلمة تانية.' : 'No matching tools. Try a different keyword.'}
            </p>
          )}
          <div className="mt-4 grid grid-cols-1 gap-6 md:grid-cols-2">
            {toolGroups.map((cat) => (
              <div key={cat.id} id={`tools-${cat.id}`} className="scroll-mt-24">
                <h3 className="text-base font-bold">{cat.title[language]}</h3>
                <ul className="mt-2 space-y-2 text-sm">
                  {cat.tools.map((tool) => (
                    <li key={tool.en} id={toolAnchor(tool.en)} className="scroll-mt-24">
                      {'id' in tool && tool.id ? (
                        <Link href={toolsHref(tool.id)} className="font-semibold text-primary hover:underline">
                          {ar ? tool.ar : tool.en}
                        </Link>
                      ) : (
                        <span className="font-semibold">{ar ? tool.ar : tool.en}</span>
                      )}
                      <span className="text-muted-foreground"> — {ar ? tool.dar : tool.den}</span>
                    </li>
                  ))}
                </ul>
              </div>
            ))}
          </div>
        </section>

        <div className="mt-8 rounded-lg bg-muted/50 p-4 text-sm text-muted-foreground leading-relaxed">
          <p>
            {ar
              ? 'البرنامج لسه مش موقّع رقميًا، فويندوز ممكن يقول "Windows protected your PC": اضغط More info ثم Run anyway. قبلها اتأكد من البصمة: في PowerShell اكتب Get-FileHash .\\NetSecAtlasTools.exe وقارنها بملف SHA256SUMS.txt.'
              : 'The program is not code-signed yet, so Windows may say "Windows protected your PC": click More info, then Run anyway. Check the hash first: in PowerShell run Get-FileHash .\\NetSecAtlasTools.exe and compare it with SHA256SUMS.txt.'}
          </p>
          <p className="mt-2">
            {ar ? 'كل إصدار بيعدّي اختبارات تلقائية على ويندوز (x64 وARM64) قبل النشر. ' : 'Every release passes automated tests on Windows (x64 and ARM64) before it is published. '}
            <a href={program.releasesUrl} target="_blank" rel="noopener noreferrer" className="text-primary underline">
              {ar ? 'الإصدارات والكود المصدري' : 'Releases and source code'}
            </a>
          </p>
        </div>
      </section>

      <div id="atlas-apps" className="max-w-3xl mb-8 scroll-mt-24">
        <h2 className="text-2xl font-bold mb-3">{ar ? 'تطبيقات Atlas' : 'Atlas Apps'}</h2>
        <p className="text-muted-foreground">
          {ar
            ? 'نسخة EXE لويندوز. فك الضغط، شغّل الملف. من غير Python ولا Setup.'
            : 'Windows EXE. Extract and run. No Python, no Setup.'}
        </p>
        <a href="#manual" className="inline-block mt-4 text-sm font-medium text-primary hover:underline">
          {ar ? 'دليل الإعداد والاستخدام ↓' : 'Setup and usage guide ↓'}
        </a>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {APPS.map((app) => (
          <article key={app.id} id={app.id} className="scroll-mt-24 rounded-xl border border-border bg-card p-6">
            <h3 className="text-lg font-bold">{app.title}</h3>
            <p className="text-sm text-muted-foreground mt-2">{app.body[language]}</p>
            {app.hotkey !== '—' && (
              <p className="mt-3 text-xs text-muted-foreground">
                {ar ? 'اختصار' : 'Hotkey'}: {app.hotkey}
              </p>
            )}
            <a
              href={app.download}
              download
              className="mt-5 inline-flex min-h-10 items-center rounded-md bg-primary px-4 text-sm font-semibold text-primary-foreground"
            >
              {ar ? 'تحميل ويندوز' : 'Download for Windows'}
            </a>
            {'sha256' in app && (
              <p className="mt-3 break-all font-mono text-xs text-muted-foreground">
                SHA-256: {app.sha256}
              </p>
            )}
          </article>
        ))}
      </div>

      {standalone.length > 0 && (
        <section id="other-windows-programs" className="mt-16 scroll-mt-24">
          <h2 className="text-2xl font-bold mb-3">{ar ? 'برامج ويندوز أخرى' : 'Other Windows programs'}</h2>
          <p className="text-muted-foreground max-w-3xl">
            {ar
              ? 'برامج مستقلة، ليست داخل NetSec Atlas Tools. التحميل من هذا الموقع مباشرة.'
              : 'Standalone programs, not inside NetSec Atlas Tools. Downloads come from this site.'}
          </p>
          <div className="mt-6 grid grid-cols-1 md:grid-cols-2 gap-6">
            {standalone.map((app) => (
              <article key={app.id} id={app.id} className="scroll-mt-24 rounded-xl border border-border bg-card p-6">
                <h3 className="text-lg font-bold">
                  <Link href={`/tools/${app.id}`} className="text-primary hover:underline">
                    {app.title[language]}
                  </Link>
                </h3>
                <p className="text-sm text-muted-foreground mt-2">{app.summary[language]}</p>
                <p className="mt-2 text-xs text-muted-foreground">
                  {ar ? 'الإصدار' : 'Version'} {app.version}
                </p>
                <a
                  href={app.download}
                  download
                  className="mt-5 inline-flex min-h-10 items-center rounded-md bg-primary px-4 text-sm font-semibold text-primary-foreground"
                >
                  {ar ? 'تحميل ويندوز' : 'Download for Windows'}
                </a>
                {app.sha256 && app.sha256 !== 'PENDING' && (
                  <p className="mt-3 break-all font-mono text-xs text-muted-foreground">
                    SHA-256: {app.sha256}
                  </p>
                )}
              </article>
            ))}
          </div>
        </section>
      )}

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
                ? `حمّل الملف وشغّله، مفيش تثبيت. ${toolCount} أداة في نافذة واحدة مقسمة لأقسام على الجنب. زر "جرّب مثالًا" يملأ مثال ويشغّل الأداة. بيفتكر اللغة.`
                : `Download and run, no install. ${toolCount} tools in one window, grouped on the left. "Try a sample" fills an example and runs the tool. It remembers your language.`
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
