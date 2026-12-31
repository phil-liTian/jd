/// <reference types="vite/client" />

declare module "*.vue" {
  import type { DefineComponent } from "vue";
  const component: DefineComponent<{}, {}, any>;
  export default component;
}

interface ImportMetaEnv {
  readonly VITE_APP_PASSWORD_URL: string;
  readonly VITE_APP_LOGOUT_URL: string;
  readonly VITE_APP_IMG_URL: string;
  readonly VITE_APP_HOME_URL: string;
  /** jd-richText 图片/视频上传服务基址（统一一个，需带尾斜杠） */
  readonly VITE_APP_UPLOAD_URL: string;
  /** jd-richText 上传 iframe 依赖的外部插件 CDN 基址（jquery/uploadify/app.js 等） */
  readonly VITE_APP_CDN_URL: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
