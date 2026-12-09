import { Link, useParams } from 'wouter';
import { Download } from 'lucide-react';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { RelatedLinks } from '@/components/RelatedLinks';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';
import { getRelatedGraph } from '@/lib/relatedContent';
import { siteCatalogs } from '@/lib/siteCatalogs';
import {
  adjacentDesktopTools,
  desktopProgramMeta,
  desktopToolById,
  offlineGuideIds,
  toolsHref,
} from '@/lib/toolAnchors';
import { standaloneProgramById } from '@/lib/standalonePrograms';
import { formatFileSize } from '@/lib/fileSize';
import StandaloneProgramDetail from '@/pages/StandaloneProgramDetail';
import NotFound from '@/pages/not-found';

export default function DesktopToolDetail() {
  const { id } = useParams<{ id: string }>();
  if (id && standaloneProgramById(id)) {
    return <StandaloneProgramDetail />;
  }
  const { language } = useLanguage();
  const lang = language === 'ar' ? 'ar' : 'en';
  const ar = lang === 'ar';
  const tool = id ? desktopToolById(id) : undefined;

  useSEO({
    title: tool
      ? tool.seo
        ? tool.seo.title[lang]
        : ar
          ? `${tool.title.ar} — ${desktopProgramMeta.name}`
          : `${tool.title.en} — ${desktopProgramMeta.name}`
      : ar
        ? 'أداة غير موجودة'
        : 'Tool not found',
    description: tool ? tool.seo?.description[lang] || tool.about[lang] || tool.summary[lang] : undefined,
    path: tool ? `/tools/${tool.id}` : '/tools',
    indexable: Boolean(tool),
  });

  if (!tool) return <NotFound />;

  const { previous, next, siblings } = adjacentDesktopTools(tool.id);
  const related = getRelatedGraph(
    { slug: tool.id, topicIds: tool.topicIds, title: tool.title },
    siteCatalogs(),
    4,
  );
  const crumbs = breadcrumbTrailFor(`/tools/${tool.id}`, { lang, title: tool.title[lang] });
  const shot = tool.screenshot;
  const shotSrc = shot ? (ar ? shot.ar : shot.en) : undefined;
  const shotIsFallback = Boolean(shot && ar && shot.arIsFallback);
  const hashes = desktopProgramMeta.hashes;

  return (
    <div className="container mx-auto px-4 py-12 min-h-[60vh] max-w-3xl">
      <PageBreadcrumbs items={crumbs} />

      <p className="mt-4 text-sm text-muted-foreground">
        <Link href="/tools/netsec-atlas-tools" className="text-primary underline">
          {desktopProgramMeta.name}
        </Link>
        {' · '}
        {ar ? 'الإصدار' : 'Version'} {desktopProgramMeta.version}
        {' · '}
        {tool.categoryTitle[lang]}
      </p>

      <h1 className="mt-2 text-3xl md:text-4xl font-bold">{tool.title[lang]}</h1>
      <p className="mt-3 text-muted-foreground">{tool.summary[lang]}</p>
      <p className="mt-4 leading-relaxed">{tool.about[lang]}</p>

      {tool.howto[lang].length > 0 && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'طريقة الاستخدام' : 'How to use the tool'}</h2>
          <ol className="mt-3 list-decimal ps-5 space-y-2 text-sm leading-relaxed">
            {tool.howto[lang].map((step) => (
              <li key={step}>{step}</li>
            ))}
          </ol>
        </section>
      )}

      {tool.example && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'مثال عملي وقراءة النتيجة' : 'Worked example and results'}</h2>
          <pre dir="auto" className="mt-3 whitespace-pre-wrap break-words rounded-lg bg-muted/50 p-4 text-sm">{tool.example.input}</pre>
          <p className="mt-3 leading-relaxed">{tool.example.explanation[lang]}</p>
        </section>
      )}

      <section className="mt-8">
        <h2 className="text-xl font-bold">{ar ? 'تحميل البرنامج' : 'Download the program'}</h2>
        <p className="mt-2 text-sm text-muted-foreground">
          {ar
            ? 'هذه الأداة جزء من برنامج NetSec Atlas Tools. التحميل مباشر من هذا الموقع، وليس من GitHub.'
            : 'This tool ships inside NetSec Atlas Tools. Download the program from this site, not from GitHub.'}
        </p>
        <div className="mt-4 flex flex-wrap gap-3">
          <a
            href={desktopProgramMeta.downloads.x64}
            download
            className="inline-flex min-h-11 items-center gap-2 rounded-md bg-primary px-5 text-sm font-semibold text-primary-foreground"
          >
            <Download className="h-4 w-4" aria-hidden />
            {ar ? 'تحميل لويندوز (x64)' : 'Download for Windows (x64)'}
            {desktopProgramMeta.sizes && (
              <span className="font-normal opacity-90">{formatFileSize(desktopProgramMeta.sizes.x64, lang)}</span>
            )}
          </a>
          <a
            href={desktopProgramMeta.downloads.arm64}
            download
            className="inline-flex min-h-11 items-center gap-2 rounded-md border border-border px-5 text-sm font-medium"
          >
            <Download className="h-4 w-4" aria-hidden />
            {ar ? 'ويندوز ARM64' : 'Windows ARM64'}
            {desktopProgramMeta.sizes && (
              <span className="text-muted-foreground">{formatFileSize(desktopProgramMeta.sizes.arm64, lang)}</span>
            )}
          </a>
          <a
            href={desktopProgramMeta.downloads.sums}
            download
            className="inline-flex min-h-11 items-center px-2 text-sm text-primary hover:underline"
          >
            SHA256SUMS.txt
          </a>
        </div>
        {hashes && (
          <div className="mt-4 rounded-lg bg-muted/50 p-4 text-xs leading-relaxed font-mono break-all">
            <p>
              <span className="font-sans font-semibold not-italic">NetSecAtlasTools.exe</span>
              <br />
              SHA-256: {hashes.x64}
            </p>
            <p className="mt-3">
              <span className="font-sans font-semibold not-italic">NetSecAtlasTools-arm64.exe</span>
              <br />
              SHA-256: {hashes.arm64}
            </p>
          </div>
        )}
        <p className="mt-3 text-xs text-muted-foreground">{desktopProgramMeta.requirements[lang]}</p>
      </section>

      {shot && shotSrc && (
        <figure className="mt-8">
          <img
            src={shotSrc}
            alt={
              shotIsFallback
                ? ar
                  ? `لقطة حقيقية لواجهة ${tool.title.ar} بالإنجليزية (لا تتوفر لقطة عربية بعد).`
                  : `Real screenshot of the ${tool.title.en} window.`
                : ar
                  ? `لقطة حقيقية لأداة ${tool.title.ar} من اختبارات الواجهة.`
                  : `Real screenshot of the ${tool.title.en} tool, taken during UI tests.`
            }
            width={shot.width}
            height={shot.height}
            loading="lazy"
            decoding="async"
            className="w-full h-auto rounded-xl border border-border bg-card"
          />
          <figcaption className="mt-2 text-xs text-muted-foreground">
            {shotIsFallback
              ? ar
                ? 'لقطة من اختبارات الواجهة على ويندوز. الواجهة الظاهرة بالإنجليزية لأن لقطة عربية لهذه الأداة غير متوفرة بعد.'
                : 'Screenshot from the Windows UI tests.'
              : ar
                ? 'لقطة من اختبارات الواجهة على ويندوز.'
                : 'Screenshot from the Windows UI tests.'}
          </figcaption>
        </figure>
      )}

      {['subnet', 'eventid', 'certdecode'].includes(tool.id) && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'أدلة مرتبطة بالإصدار 2.5' : 'Related guides in version 2.5'}</h2>
          <ul className="mt-3 space-y-2">
            {offlineGuideIds
              .map(desktopToolById)
              .filter(item => item && (tool.id === 'eventid' ? item.id === 'windows-event-xml-summary' :
                tool.id === 'certdecode' ? item.id === 'csr-certificate-match' : item.categoryId === 'local-network'))
              .map(item => item && (
                <li key={item.id}><Link href={toolsHref(item.id)} className="text-primary underline">{item.title[lang]}</Link></li>
              ))}
          </ul>
        </section>
      )}

      {siblings.length > 0 && (
        <section className="mt-10">
          <h2 className="text-xl font-bold">
            {ar ? `أدوات أخرى في ${tool.categoryTitle.ar}` : `Other tools in ${tool.categoryTitle.en}`}
          </h2>
          <ul className="mt-3 space-y-2 text-sm">
            {siblings.map((item) => (
              <li key={item.id}>
                <Link href={toolsHref(item.id)} className="text-primary hover:underline font-medium">
                  {item.title[lang]}
                </Link>
                <span className="text-muted-foreground"> — {item.summary[lang]}</span>
              </li>
            ))}
          </ul>
        </section>
      )}

      {(previous || next) && (
        <nav className="mt-8 flex flex-wrap justify-between gap-3 text-sm" aria-label={ar ? 'أدوات مجاورة' : 'Adjacent tools'}>
          {previous ? (
            <Link href={toolsHref(previous.id)} className="text-primary hover:underline">
              {ar ? `→ ${previous.title.ar}` : `← ${previous.title.en}`}
            </Link>
          ) : (
            <span />
          )}
          {next ? (
            <Link href={toolsHref(next.id)} className="text-primary hover:underline">
              {ar ? `${next.title.ar} ←` : `${next.title.en} →`}
            </Link>
          ) : null}
        </nav>
      )}

      <div className="mt-10">
        <RelatedLinks groups={related} language={lang} exclude={['tools']} />
      </div>
    </div>
  );
}
