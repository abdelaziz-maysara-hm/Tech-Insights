import data from '@/content/standalone-programs.json';

export type Localized = { ar: string; en: string };
export type LocalizedList = { ar: string[]; en: string[] };
export type LocalizedFaq = { ar: { q: string; a: string }[]; en: { q: string; a: string }[] };

export type StandaloneScreenshot = {
  ar: string;
  en: string;
  width: number;
  height: number;
  alt: Localized;
  arIsFallback?: boolean;
  enIsFallback?: boolean;
};

export type StandaloneProgram = {
  id: string;
  category: 'pdf' | 'media' | 'images' | 'clipboard';
  legacyAnchor?: string;
  version: string;
  filename: string;
  download: string;
  sums: string;
  sha256: string;
  /** Exact byte count of the published download. */
  size?: number;
  license: string;
  repo: string;
  operatingSystem: string;
  processorRequirements: string;
  title: Localized;
  summary: Localized;
  about: Localized;
  howto: LocalizedList;
  features: LocalizedList;
  limitations: LocalizedList;
  faq?: LocalizedFaq;
  requirements: Localized;
  screenshots: StandaloneScreenshot[];
};

const programs = (data.programs || []) as StandaloneProgram[];

export function standalonePrograms(): StandaloneProgram[] {
  return programs;
}

export function standaloneProgramById(id: string | undefined): StandaloneProgram | undefined {
  if (!id) return undefined;
  return programs.find((p) => p.id === id);
}
