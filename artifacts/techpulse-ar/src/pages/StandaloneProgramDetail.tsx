import { Link, useParams } from 'wouter';
import { Download } from 'lucide-react';
import { useLanguage } from '@/context/LanguageContext';
import { useSEO } from '@/hooks/useSEO';
import { PageBreadcrumbs } from '@/components/PageBreadcrumbs';
import { breadcrumbTrailFor } from '@/lib/breadcrumbs';
import { standaloneProgramById, type StandaloneProgram } from '@/lib/standalonePrograms';
import { formatFileSize } from '@/lib/fileSize';
import NotFound from '@/pages/not-found';

// Link only apps that solve the next likely task, not the full catalogue.
const RELATED_PROGRAMS: Record<string, readonly string[]> = {
  'atlas-capture': ['atlas-screen-recorder', 'atlas-clip', 'atlas-sound-recorder'],
  'atlas-screen-recorder': ['atlas-capture', 'atlas-sound-recorder', 'atlas-clip'],
  'atlas-sound-recorder': ['atlas-screen-recorder'],
  'atlas-clip': ['atlas-capture'],
  'atlas-pdf': ['waraq-pdf'],
  'waraq-pdf': ['atlas-pdf'],
  'atlas-bg-remover': ['atlas-pdf'],
};

export default function StandaloneProgramDetail() {
  const { id } = useParams<{ id: string }>();
  const { language } = useLanguage();
  const lang = language === 'ar' ? 'ar' : 'en';
  const ar = lang === 'ar';
  const program = standaloneProgramById(id);
  const isZip = program?.filename.endsWith('.zip');

  useSEO({
    title: program
      ? ar
        ? `${program.title.ar}${isZip ? ` (${program.title.en})` : ''} — تحميل لويندوز`
        : `${program.title.en} — Windows download`
      : ar
        ? 'برنامج غير موجود'
        : 'Program not found',
    description: program ? program.summary[lang] : undefined,
    path: program ? `/tools/${program.id}` : '/tools',
    indexable: Boolean(program),
  });

  if (!program) return <NotFound />;

  const crumbs = breadcrumbTrailFor(`/tools/${program.id}`, { lang, title: program.title[lang] });

  const related = (RELATED_PROGRAMS[program.id] ?? [])
    .map(standaloneProgramById)
    .filter((item): item is StandaloneProgram => item !== undefined);

  return (
    <div className="container mx-auto px-4 py-12 min-h-[60vh] max-w-3xl">
      <PageBreadcrumbs items={crumbs} />

      <p className="mt-4 text-sm text-muted-foreground">
        <Link href="/tools" className="text-primary underline">
          {ar ? 'الأدوات' : 'Tools'}
        </Link>
        {' · '}
        {ar ? 'الإصدار' : 'Version'} {program.version}
        {program.license ? ` · ${program.license}` : null}
      </p>

      <h1 className="mt-2 text-3xl md:text-4xl font-bold">{program.title[lang]}</h1>
      {ar && isZip && <p className="mt-1 text-sm text-muted-foreground"><bdi>{program.title.en}</bdi></p>}
      <p className="mt-3 text-muted-foreground">{program.summary[lang]}</p>
      <section className="mt-8">
        <h2 className="text-xl font-bold">{ar ? 'تحميل البرنامج' : 'Download the program'}</h2>
        <p className="mt-2 text-sm text-muted-foreground">
          {ar
            ? 'هذا برنامج ويندوز مستقل، وليس جزءًا من NetSec Atlas Tools. التحميل مباشر من هذا الموقع، وليس من GitHub.'
            : 'This is a standalone Windows program, not part of NetSec Atlas Tools. Download it from this site, not from GitHub.'}
        </p>
        <div className="mt-4 flex flex-wrap gap-3">
          <a
            href={program.download}
            download
            className="inline-flex min-h-11 items-center gap-2 rounded-md bg-primary px-5 text-sm font-semibold text-primary-foreground"
          >
            <Download className="h-4 w-4" aria-hidden />
            {isZip
              ? ar ? 'تحميل ZIP لويندوز' : 'Download Windows ZIP'
              : ar ? 'تحميل لويندوز (x64)' : 'Download for Windows (x64)'}
            {program.size && <bdi className="font-normal">{formatFileSize(program.size, lang)}</bdi>}
          </a>
          <a
            href={program.sums}
            download
            className="inline-flex min-h-11 items-center px-2 text-sm text-primary hover:underline"
          >
            {program.sums.split('/').pop()}
          </a>
        </div>
        {program.sha256 && program.sha256 !== 'PENDING' && (
          <div className="mt-4 rounded-lg bg-muted/50 p-4 text-xs leading-relaxed font-mono break-all">
            <p>
              <span className="font-sans font-semibold not-italic">{program.filename}</span>
              <br />
              SHA-256: {program.sha256}
            </p>
          </div>
        )}
        <p className="mt-3 text-xs text-muted-foreground">{program.requirements[lang]}</p>
      </section>

      {program.about[lang].split('\n\n').map((para) => (
        <p key={para.slice(0, 48)} className="mt-4 leading-relaxed">
          {para}
        </p>
      ))}

      {program.features[lang].length > 0 && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'ماذا يفعل البرنامج' : 'What the program does'}</h2>
          <ul className="mt-3 list-disc ps-5 space-y-2 text-sm leading-relaxed">
            {program.features[lang].map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ul>
        </section>
      )}

      {program.howto[lang].length > 0 && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'كيف تبدأ' : 'Getting started'}</h2>
          <ol className="mt-3 list-decimal ps-5 space-y-2 text-sm leading-relaxed">
            {program.howto[lang].map((step) => (
              <li key={step}>{step}</li>
            ))}
          </ol>
        </section>
      )}

      {program.screenshots.map((shot) => {
        const src = ar ? shot.ar : shot.en;
        const isFallback = Boolean((ar && shot.arIsFallback) || (!ar && shot.enIsFallback));
        return (
          <figure key={src + shot.alt[lang]} className="mt-8">
            <img
              src={src}
              alt={shot.alt[lang]}
              width={shot.width}
              height={shot.height}
              loading="lazy"
              decoding="async"
              className="w-full h-auto rounded-xl border border-border bg-card"
            />
            <figcaption className="mt-2 text-xs text-muted-foreground">
              {isFallback
                ? shot.alt[lang]
                : ar
                  ? 'لقطة من اختبارات الواجهة على ويندوز.'
                  : 'Captured during the Windows UI tests.'}
            </figcaption>
          </figure>
        );
      })}

      {program.limitations[lang].length > 0 && (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'حدود يجب أن تعرفها' : 'Limits you should know'}</h2>
          <ul className="mt-3 list-disc ps-5 space-y-2 text-sm leading-relaxed">
            {program.limitations[lang].map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ul>
        </section>
      )}

      {program.faq?.[lang]?.length ? (
        <section className="mt-8">
          <h2 className="text-xl font-bold">{ar ? 'أسئلة شائعة' : 'FAQ'}</h2>
          <dl className="mt-3 space-y-4 text-sm leading-relaxed">
            {program.faq[lang].map((item) => (
              <div key={item.q}>
                <dt className="font-semibold">{item.q}</dt>
                <dd className="mt-1">{item.a}</dd>
              </div>
            ))}
          </dl>
        </section>
      ) : null}

      {related.length > 0 && (
        <section className="mt-8" aria-labelledby="related-programs">
          <h2 id="related-programs" className="text-xl font-bold">{ar ? 'برامج مرتبطة' : 'Related programs'}</h2>
          <ul className="mt-3 space-y-3">
            {related.map((item) => (
              <li key={item.id}>
                <Link href={`/tools/${item.id}`} className="font-semibold text-primary underline">{item.title[lang]}</Link>
                <p className="mt-1 text-sm text-muted-foreground">{item.summary[lang]}</p>
              </li>
            ))}
          </ul>
        </section>
      )}

      <p className="mt-10 text-sm text-muted-foreground">
        <Link href="/tools" className="text-primary underline">
          {ar ? 'كل البرامج والأدوات' : 'All programs and tools'}
        </Link>
        {' · '}
        <Link href="/guides" className="text-primary underline">
          {ar ? 'الأدلة' : 'Guides'}
        </Link>
        {program.repo ? (
          <>
            {' · '}
            <a href={program.repo} target="_blank" rel="noopener noreferrer" className="text-primary underline">
              {ar ? 'الشيفرة المصدرية' : 'Source code'}
            </a>
          </>
        ) : null}
      </p>
    </div>
  );
}
