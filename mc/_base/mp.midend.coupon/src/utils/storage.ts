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

// ==========================Cookie============================
/** 读取指定 cookie 值；不存在或非浏览器环境返回 null（与基座 SSO 写入的 mp_session 一致） */
export function getCookie(key: string): string | null {
  if (typeof document === 'undefined' || !document.cookie) return null;
  const matched = document.cookie.match(new RegExp('(^| )' + key + '=([^;]*)(;|$)'));
  const value = matched?.[2];
  return value != null ? decodeURIComponent(value) : null;
}

/**
 * 写入 cookie。
 * @param key     cookie 名
 * @param value   cookie 值
 * @param expDays 过期天数；省略或 0 表示会话级（浏览器关闭即失效）
 */
export function setCookie(key: string, value: string, expDays = 0): void {
  if (typeof document === 'undefined') return;
  const parts = [
    `${key}=${encodeURIComponent(value)}`,
    'path=/',
    `domain=${window.location.hostname}`,
  ];
  if (expDays && !Number.isNaN(expDays)) {
    const date = new Date();
    date.setTime(date.getTime() + expDays * 24 * 3600 * 1000);
    parts.push(`expires=${date.toUTCString()}`);
  }
  document.cookie = `${parts.join('; ')};`;
}

/** 移除指定 cookie（置过期） */
export function removeCookie(key: string): void {
  if (typeof document === 'undefined') return;
  document.cookie = `${key}=;path=/;domain=${window.location.hostname};expires=Thu, 01 Jan 1970 00:00:01 GMT;`;
}
