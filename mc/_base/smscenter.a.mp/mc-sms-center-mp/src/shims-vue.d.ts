/* eslint-disable */
declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<{}, {}, any>
  export default component
}

declare module '@ckeditor/ckeditor5-vue'
declare module '@ckeditor/ckeditor5-editor-classic/src/classiceditor'
declare module '@ckeditor/ckeditor5-source-editing/src/sourceediting'

declare module 'element-plus'
declare module 'lodash'
declare module 'vue3-hljs'