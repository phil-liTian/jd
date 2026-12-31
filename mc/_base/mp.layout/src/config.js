/**
 * 全局配置模块
 * 统一从环境变量读取域名，路径等业务配置继续在代码中维护。
 *
 * 注意：这里直接使用 `import.meta.env.VITE_*`,
 * Vite 在构建期会把整条字面量引用替换成实际值(在 IIFE 产物里不会出现 typeof import.meta 兜底)。
 */

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL
  ? `https://${import.meta.env.VITE_API_BASE_URL}`
  : "https://bmp-mp.gxyylp.com";

export const IMAGE_BASE_URL = import.meta.env.VITE_IMAGE_BASE_URL
  ? `https://${import.meta.env.VITE_IMAGE_BASE_URL}`
  : "https://bmp-i1.gxyylp.com";

export const STATUS_SCRIPT_BASE_URL = import.meta.env.VITE_STATUS_SCRIPT_BASE_URL
  ? `https://${import.meta.env.VITE_STATUS_SCRIPT_BASE_URL}`
  : "https://bmp-mpres.gxyylp.com";

export const JQUERY_CDN_BASE_URL = import.meta.env.VITE_JQUERY_CDN_BASE_URL
  ? `https://${import.meta.env.VITE_JQUERY_CDN_BASE_URL}`
  : "//i0.mallcoo.net";

export const APP_BASE_URL = import.meta.env.VITE_APP_BASE_URL
  ? `https://${import.meta.env.VITE_APP_BASE_URL}`
  : "https://bmp-mp.gxyylp.com";

export const AUTH_FAIL_CODE = 1002;

export function buildLoginUrl(callbackUrl) {
  const url = callbackUrl || (typeof window !== "undefined" ? window.location.href : "");
  return `${APP_BASE_URL}/a/passport/login?callbackUrl=${encodeURIComponent(url)}`;
}

export function buildLogoutUrl(callbackUrl) {
  const cb = callbackUrl || APP_BASE_URL;
  return `${APP_BASE_URL}/a/passport/LoginOut?callbackUrl=${encodeURIComponent(cb)}`;
}

export default {
  API_BASE_URL,
  IMAGE_BASE_URL,
  APP_BASE_URL,
  AUTH_FAIL_CODE,
  buildLoginUrl,
  buildLogoutUrl,
};