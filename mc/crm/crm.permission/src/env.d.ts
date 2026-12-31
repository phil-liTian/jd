/*
 * @Author: phil
 * @Date: 2025-11-13 13:59:05
 */
/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_APP_CDN_MANIFEST_URL?: string;
  readonly VITE_APP_LAYOUT_SCRIPT?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}

declare module '*.vue' {
  import type { DefineComponent } from 'vue';
  const component: DefineComponent<{}, {}, any>;
  export default component;
}

declare module '*.png';
declare module '*.jpg';
declare module '*.jpeg';
declare module '*.gif';
declare module '*.svg';
declare module '*.ico';
declare module '*.webp';
