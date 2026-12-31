/*
 * @Author: phil
 * @Date: 2026-07-24
 */
/**
 * jd-richText 环境变量集中出口
 *
 * 将原本散落在 source/upload.html、upload2.html 中的 mallcoo 域名硬编码，
 * 统一抽取到 .env 文件，按环境（development/preview/production）区分。
 * 组件运行时读取 import.meta.env，并通过查询参数注入给上传 iframe 页。
 */

const env = import.meta.env;

/** 编辑器静态资源根路径（dev 与 prod 一致，受 vite base 影响） */
export const SOURCE_BASE: string = `${env.BASE_URL}jd-richText/source/`;

/** 图片展示/结果域名（原 upload.html 的 imgurl） */
export const IMG_URL: string = env.VITE_APP_IMG_URL || '';

/** 图片/视频上传服务基址（原 upload.html/upload2.html 的 uploadurl，需带尾斜杠） */
export const UPLOAD_URL: string = env.VITE_APP_UPLOAD_URL || '';

/**
 * 上传 iframe 依赖的外部插件 CDN 基址（jquery/uploadify/app.js 等，原 //i0.mallcoo.net）。
 * 由 jd-richText Vite 插件在服务/构建时替换进 upload.html/upload2.html 的静态 <script src> 标签，
 * 组件运行时不直接使用，这里导出仅作文档/参考。
 */
export const CDN_URL: string = env.VITE_APP_CDN_URL || '//i0.mallcoo.net';

/** none.html 跨域回调重定向目标（本地 0 字节占位文件，避免命中宿主 404） */
export function getNoneUrl(): string {
  return `${env.BASE_URL}jd-richText/source/none.html`;
}
