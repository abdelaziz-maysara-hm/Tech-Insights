import { Download, FileCheck2 } from 'lucide-react';
import { Link } from 'wouter';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';
import { formatFileSize } from '@/lib/fileSize';
import program from '@/content/desktop-program.json';

import { desktopToolById, offlineGuideIds, toolsHref } from '@/lib/toolAnchors';

const path = '/tools/netsec-atlas-tools';
const architectures = ['x64', 'arm64'] as const;

export default function NetSecProgramDetail() {
  const { language } = useLanguage();
  const lang = language === 'ar' ? 'ar' : 'en';
  const ar = lang === 'ar';
  const shot = program.screenshot;

  useSEO({
    title: ar
      ? `${program.name} — تنزيل لويندوز (${program.toolCount} أداة)`
      : `${program.name} — Windows download (${program.toolCount} tools)`,
    description: ar
      ? `نزّل ${program.name} ${program.version} مجانًا: ${program.toolCount} أداة للشبكات والأمان لويندوز x64 وARM64، بدون تثبيت.`
      : `Download ${program.name} ${program.version} free: ${program.toolCount} network and security tools for Windows x64 and ARM64, no installation.`,
    path,
  });

  return (
    <div className="container mx-auto max-w-4xl px-4 py-6 md:py-8">
      <PageBreadcrumbs items={breadcrumbTrailFor(path, { lang, title: program.name })} />
      <header className="mt-4">
        <h1 className="text-3xl font-bold leading-tight md:text-4xl">{program.name}</h1>
        <p className="mt-2 flex flex-wrap items-center gap-x-3 gap-y-1 text-sm text-muted-foreground">
          <span className="rounded-full bg-primary/10 px-2.5 py-0.5 font-semibold text-primary">
            {ar ? 'الإصدار' : 'Version'} <bdi>{program.version}</bdi>
          </span>
          <span>{ar ? `${program.toolCount} أداة` : `${program.toolCount} tools`}</span>
          <span>{ar ? 'مجاني ومفتوح المصدر (MIT)' : 'Free and open source (MIT)'}</span>
        </p>
      </header>

      <section id="download" className="mt-5 scroll-mt-24 rounded-2xl border border-border bg-card p-5 sm:p-6" aria-labelledby="download-heading">
        <h2 id="download-heading" className="text-xl font-bold">
          {ar ? 'تنزيل البرنامج لويندوز' : 'Download for Windows'}
        </h2>
        <div className="mt-3 flex flex-wrap gap-2">
          {architectures.map((arch, i) => (
            <a
              key={arch}
              href={program.downloads[arch]}
              download
              className={`inline-flex min-h-11 items-center gap-2 rounded-md px-4 text-sm font-semibold focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary ${i === 0 ? 'bg-primary text-primary-foreground hover:opacity-90' : 'border border-border bg-background hover:bg-muted'}`}
            >
              <Download className="h-4 w-4 shrink-0" aria-hidden />
              <span>
                {ar ? 'تنزيل' : 'Download'} <bdi>{arch === 'x64' ? 'x64' : 'ARM64'}</bdi>
                <bdi className="ms-2 inline-block font-normal opacity-90">
                  {formatFileSize(program.sizes[arch], lang)}
                </bdi>
              </span>
            </a>
          ))}
        </div>
        <p id="nsa-architecture" className="mt-3 text-sm leading-relaxed text-muted-foreground">
          {ar ? (
            <>
              لمعرفة النسخة المناسبة، افتح <strong>الإعدادات ← النظام ← حول</strong> وراجع «نوع النظام».
              اختر <bdi>x64</bdi> إذا كان المعالج يستند إلى <bdi>x64</bdi>، أو <bdi>ARM64</bdi> إذا كان يستند إلى <bdi>ARM</bdi> على ويندوز 64 بت.
            </>
          ) : (
            <>
              In Windows, open <strong>Settings → System → About</strong> and check “System type.”
              Choose x64 for an x64-based processor, or ARM64 for an ARM-based processor on 64-bit Windows.
            </>
          )}
        </p>
        <p className="mt-2 text-sm text-muted-foreground">{program.requirements[lang]}</p>
        <details className="mt-4 rounded-lg border border-border bg-muted/40 p-3 text-sm">
          <summary className="cursor-pointer font-semibold">
            <FileCheck2 className="me-2 inline h-4 w-4 text-primary" aria-hidden />
            {ar ? 'التحقق من الملف (SHA-256)' : 'Verify the download (SHA-256)'}
          </summary>
          <div className="mt-3 space-y-3">
            <p className="text-muted-foreground">
              {ar
                ? 'الملفات غير موقّعة رقميًا حاليًا. قارن بصمة الملف الذي نزّلته بالبصمة المنشورة قبل تشغيله، ولا تشغّله إذا لم تتطابق.'
                : 'These files are not currently code-signed. Compare the downloaded file’s hash with the published value before opening it, and do not run it if they differ.'}
            </p>
            {architectures.map((arch) => {
              const filename = program.downloads[arch].split('/').pop();
              return (
                <div key={arch} dir="ltr" className="break-all font-mono text-xs">
                  <p className="font-semibold">{filename}</p>
                  <p>{program.hashes[arch]}</p>
                  <p className="text-muted-foreground">Get-FileHash .\{filename} -Algorithm SHA256</p>
                </div>
              );
            })}
            <a href={program.downloads.sums} download className="text-primary underline">SHA256SUMS.txt</a>
          </div>
        </details>
      </section>

      <section className="mt-8" aria-labelledby="program-about">
        <h2 id="program-about" className="text-2xl font-bold">
          {ar ? 'ماذا يقدم البرنامج؟' : 'What the app does'}
        </h2>
        <p className="mt-3 leading-relaxed">{program.summary[lang]}</p>
        <ul className="mt-4 list-disc space-y-2 ps-5 text-sm leading-relaxed">
          {program.highlights[lang].map((text) => <li key={text}>{text}</li>)}
        </ul>
        <p className="mt-4 flex flex-wrap gap-x-4 gap-y-2 text-sm">
          <Link href="/tools#all-tools" className="text-primary underline">
            {ar ? `فهرس الأدوات والشرح (${program.toolCount} أداة)` : `Tools and guides catalogue (${program.toolCount} tools)`}
          </Link>
        </p>
        <img
          className="mt-6 h-auto w-full rounded-xl border border-border"
          src={shot[lang]}
          width={shot.width}
          height={shot.height}
          loading="lazy"
          decoding="async"
          alt={ar ? 'واجهة NetSec Atlas Tools وقائمة البحث عن الأدوات' : 'The NetSec Atlas Tools interface and its searchable tool list'}
        />
      </section>

      <section className="mt-8">
        <h2 className="text-2xl font-bold">{ar ? 'شروحات جديدة لأدوات 2.5' : 'New version 2.5 tool guides'}</h2>
        <ul className="mt-3 list-disc space-y-2 ps-5 text-sm">
          {offlineGuideIds.map(desktopToolById).map(tool => tool && (
            <li key={tool.id}><Link href={toolsHref(tool.id)} className="text-primary underline">{tool.title[lang]}</Link></li>
          ))}
        </ul>
      </section>

      <section id="faq" className="mt-8 scroll-mt-24" aria-labelledby="program-faq">
        <h2 id="program-faq" className="text-2xl font-bold">
          {ar ? 'أسئلة شائعة' : 'Frequently asked questions'}
        </h2>
        <dl className="mt-3 space-y-4 text-sm leading-relaxed">
          {program.faq[lang].map(({ q, a }) => (
            <div key={q}>
              <dt className="font-semibold">{q}</dt>
              <dd className="mt-1 text-muted-foreground">{a}</dd>
            </div>
          ))}
        </dl>
      </section>

      <section id="changelog" className="mt-8 scroll-mt-24" aria-labelledby="program-changelog">
        <h2 id="program-changelog" className="text-2xl font-bold">
          {ar ? 'سجل الإصدارات' : 'Release notes'}
        </h2>
        <ul className="mt-3 space-y-3 text-sm leading-relaxed">
          {program.changelog.map((release) => (
            <li key={release.version}>
              <strong><bdi>{release.version}</bdi></strong> · <time dateTime={release.date}>{release.date}</time>
              <p className="text-muted-foreground">{release[lang]}</p>
            </li>
          ))}
        </ul>
      </section>

      <nav className="mt-8 flex flex-wrap gap-x-4 gap-y-2 text-sm" aria-label={ar ? 'المزيد عن البرنامج' : 'More about the program'}>
        <Link href="/tools" className="text-primary underline">{ar ? 'كل البرامج' : 'All programs'}</Link>
        <a href={program.repo} className="text-primary underline">{ar ? 'الشيفرة المصدرية' : 'Source code'}</a>
        <a href={program.releasesUrl} className="text-primary underline">{ar ? 'سجل الإصدارات' : 'Release history'}</a>
      </nav>
    </div>
  );
}
