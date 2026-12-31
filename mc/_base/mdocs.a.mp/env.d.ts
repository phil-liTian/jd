/// <reference types="vite/client" />

declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<{}, {}, any>
  export default component
}

declare module '@kangc/v-md-editor'
declare module '@kangc/v-md-editor/lib/preview-html'
declare module '@kangc/v-md-editor/lib/theme/vuepress.js'
declare module '@kangc/v-md-editor/lib/plugins/mermaid/cdn.js'
declare module '@kangc/v-md-editor/lib/theme/prism.js'
declare module 'prismjs'

declare module 'js-cookie'
declare module 'swiper/vue'
declare module 'swiper'
declare module 'pinyin'
declare module 'crypto-js'
