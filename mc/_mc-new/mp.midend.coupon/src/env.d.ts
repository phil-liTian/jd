/*
 * @Author: phil
 * @Date: 2025-11-13 13:59:05
 */
/// <reference types="vite/client" />
/// <reference types="unplugin-vue-router/client" />

// 必须是 module：无顶层 import/export 时，下面的 declare module 会整包覆盖
// vue / vue-router 类型，导致 vue-tsc 报 has no exported member。
export {};

declare module '*.vue' {
  import type { DefineComponent } from 'vue';
  const component: DefineComponent<{}, {}, any>;
  export default component;
}

// mp-layout Web Components 类型声明（Vue 3 模板使用）
declare module '@vue/runtime-dom' {
  interface IntrinsicElementAttributes {
    'mp-layout': { 'app-id'?: string; 'menu-identify'?: string };
  }
}

// 扩展 vue-router RouteMeta，支持 layout/permission 等 meta 字段
declare module 'vue-router' {
  interface RouteMeta {
    /** 页面标题 */
    title?: string;
    /** 设为 false 时不使用 mp-layout 包裹 */
    layout?: false;
    /** 路由所需权限码（OR 语义，命中任一即放行）；缺省 = 不校验 */
    permission?: string[];
  }
}

declare module '*.png';
declare module '*.jpg';
declare module '*.jpeg';
declare module '*.gif';
declare module '*.svg';
declare module '*.ico';
declare module '*.webp';
