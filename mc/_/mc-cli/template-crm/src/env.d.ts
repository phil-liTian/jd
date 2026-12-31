/*
 * @Author: phil
 * @Date: 2025-11-13 13:59:05
 */
/// <reference types="vite/client" />
/// <reference types="unplugin-vue-router/client" />
import type { RouteMeta } from 'vue-router';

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

// 扩展 vue-router RouteMeta，支持 layout: false 禁用布局
declare module 'vue-router' {
  interface RouteMeta1 extends RouteMeta {
    /** 页面标题 */
    title?: string;
    /** 设为 false 时不使用 mp-layout 包裹 */
    layout?: false;
  }
}

declare module '*.png';
declare module '*.jpg';
declare module '*.jpeg';
declare module '*.gif';
declare module '*.svg';
declare module '*.ico';
declare module '*.webp';
