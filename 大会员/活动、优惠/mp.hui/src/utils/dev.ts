/**
 * Vite 开发工具
 * 提供开发环境的辅助函数
 */

export const isDev = process.env.NODE_ENV === 'development';
export const isProd = process.env.NODE_ENV === 'production';

export const API_BASE = '/api';
export const UPLOAD_BASE = '/uploads';
export const IMAGE_BASE = '/images';

export function getAssetPath(path: string): string {
  return `/assets/${path.replace(/^\/+/, '')}`;
}

export function getImagePath(path: string): string {
  return `${IMAGE_BASE}/${path.replace(/^\/+/, '')}`;
}

export function getUploadPath(path: string): string {
  return `${UPLOAD_BASE}/${path.replace(/^\/+/, '')}`;
}

export function getCssPath(path: string): string {
  return getAssetPath(`css/${path.replace(/^\/+/, '')}`);
}

export function getPluginPath(path: string): string {
  return getAssetPath(`plugins/${path.replace(/^\/+/, '')}`);
}

export function getScriptPath(path: string): string {
  return getAssetPath(`scripts/${path.replace(/^\/+/, '')}`);
}
