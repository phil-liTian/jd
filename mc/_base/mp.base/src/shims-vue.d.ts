/* eslint-disable */
declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<{}, {}, any>
  export default component
}

declare module '@ckeditor/ckeditor5-vue'
declare module '@ckeditor/ckeditor5-editor-classic/src/classiceditor'
declare module '@ckeditor/ckeditor5-source-editing/src/sourceediting'

declare module 'mc_cropper_v3'
declare module 'mc_editor_v3'
declare module 'element-plus'
declare module 'lodash'