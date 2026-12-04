/** Human file size from bytes, the way Windows Explorer shows it (1 MB = 1,048,576 bytes). Deterministic for SSR. */
export function formatFileSize(bytes: number | undefined, lang: 'ar' | 'en'): string {
  if (!bytes || bytes <= 0) return '';
  const mb = bytes / 1048576;
  const value = mb >= 100 ? mb.toFixed(0) : mb.toFixed(1);
  return lang === 'ar' ? `${value} ميجابايت` : `${value} MB`;
}
