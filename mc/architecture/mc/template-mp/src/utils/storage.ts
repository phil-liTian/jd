const isBrowser = typeof window !== 'undefined' && typeof window.localStorage !== 'undefined';

export const storage = {
  get<T = unknown>(key: string): T | null {
    if (!isBrowser) return null;
    const raw = window.localStorage.getItem(key);
    if (raw === null) return null;
    try {
      return JSON.parse(raw) as T;
    } catch {
      return raw as unknown as T;
    }
  },
  set(key: string, value: unknown): void {
    if (!isBrowser) return;
    const raw = typeof value === 'string' ? value : JSON.stringify(value);
    window.localStorage.setItem(key, raw);
  },
  remove(key: string): void {
    if (!isBrowser) return;
    window.localStorage.removeItem(key);
  },
  clear(): void {
    if (!isBrowser) return;
    window.localStorage.clear();
  },
};
