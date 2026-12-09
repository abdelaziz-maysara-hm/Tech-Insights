import program from '@/content/desktop-program.json';
import pages from '@/content/desktop-tool-pages.json';

/** Stable #anchor on /tools from the English tool name. Kept so existing /tools#anchor links still work. */
export function toolAnchor(englishName: string): string {
  return englishName
    .toLowerCase()
    .replace(/&/g, 'and')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '');
}

export type ToolScreenshot = {
  en: string;
  ar: string;
  arIsFallback: boolean;
  width: number;
  height: number;
};

export type DesktopToolRef = {
  id: string;
  slug: string;
  anchor: string;
  categoryId: string;
  categoryTitle: { ar: string; en: string };
  title: { ar: string; en: string };
  summary: { ar: string; en: string };
  about: { ar: string; en: string };
  howto: { ar: string[]; en: string[] };
  topicIds: string[];
  example?: { input: string; explanation: { ar: string; en: string } };
  screenshot?: ToolScreenshot;
  seo?: { title: { ar: string; en: string }; description: { ar: string; en: string } };
};

type ProgramTool = { id?: string; ar: string; en: string; dar: string; den: string };
type ProgramCategory = { id: string; title: { ar: string; en: string }; tools: ProgramTool[] };
type PageEntry = {
  topics?: string[];
  about?: { ar: string; en: string };
  howto?: { ar: string[]; en: string[] };
  example?: { input: string; explanation: { ar: string; en: string } };
  screenshot?: ToolScreenshot;
  seo?: { title: { ar: string; en: string }; description: { ar: string; en: string } };
};

const PAGE_COPY = (pages as { tools: Record<string, PageEntry> }).tools;

const TOOLS: DesktopToolRef[] = (program.categories as ProgramCategory[]).flatMap((cat) =>
  cat.tools
    .filter((tool) => Boolean(tool.id))
    .map((tool) => {
      const id = String(tool.id);
      const copy = PAGE_COPY[id] ?? {};
      return {
        id,
        slug: id,
        anchor: toolAnchor(tool.en),
        categoryId: cat.id,
        categoryTitle: cat.title,
        title: { ar: tool.ar, en: tool.en },
        summary: { ar: tool.dar, en: tool.den },
        about: copy.about ?? { ar: tool.dar, en: tool.den },
        howto: copy.howto ?? { ar: [], en: [] },
        topicIds: copy.topics ?? [],
        example: copy.example,
        screenshot: copy.screenshot,
        seo: copy.seo,
      };
    }),
);

const BY_ID = new Map(TOOLS.map((t) => [t.id, t]));
const BY_ANCHOR = new Map(TOOLS.map((t) => [t.anchor, t]));

export function desktopToolById(id: string): DesktopToolRef | undefined {
  return BY_ID.get(id);
}

export function desktopToolByAnchor(anchor: string): DesktopToolRef | undefined {
  return BY_ANCHOR.get(anchor);
}

/** Canonical path of a tool landing page. Accepts a --tool id or the historical /tools#anchor. */
export function toolsHref(idOrAnchor?: string): string {
  if (!idOrAnchor) return '/tools';
  const tool = BY_ID.get(idOrAnchor) || BY_ANCHOR.get(idOrAnchor);
  return tool ? `/tools/${tool.id}` : `/tools#${idOrAnchor}`;
}

/** Hub URL with the historical #anchor, for bookmarks that still use it. */
export function toolsHubAnchorHref(anchor: string): string {
  return `/tools#${anchor}`;
}

export function allDesktopTools(): DesktopToolRef[] {
  return TOOLS;
}

export function adjacentDesktopTools(id: string): {
  previous: DesktopToolRef | null;
  next: DesktopToolRef | null;
  siblings: DesktopToolRef[];
} {
  const current = BY_ID.get(id);
  if (!current) return { previous: null, next: null, siblings: [] };
  const siblings = TOOLS.filter((t) => t.categoryId === current.categoryId);
  if (siblings.length < 2) return { previous: null, next: null, siblings };
  const index = siblings.findIndex((t) => t.id === id);
  const previous = siblings[(index - 1 + siblings.length) % siblings.length];
  const next = siblings[(index + 1) % siblings.length];
  return { previous, next, siblings: siblings.filter((t) => t.id !== id) };
}

export const desktopProgramMeta = {
  name: program.name as string,
  version: program.version as string,
  repo: program.repo as string,
  releasesUrl: program.releasesUrl as string,
  downloads: program.downloads as { x64: string; arm64: string; sums: string },
  hashes: (program as { hashes?: { x64: string; arm64: string } }).hashes,
  sizes: (program as { sizes?: { x64: number; arm64: number } }).sizes,
  toolCount: (program as { toolCount?: number }).toolCount,
  requirements: program.requirements as { ar: string; en: string },
};

export const offlineGuideIds = TOOLS.filter((tool) => tool.categoryId.startsWith('local-')).map((tool) => tool.id);
