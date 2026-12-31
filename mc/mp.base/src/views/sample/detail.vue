<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <span v-if="checkPermission('SendRecordList')">detail</span>
        <div class="wd-1000 live-snippet">
          <ckeditor
            :editor="editor"
            v-model="form.data.content"
            :config="editorConfig"
            @focus="onEditorFocus"
            @input="onEditorInput"
            @ready="onEditorReady"
          ></ckeditor>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useStore } from 'vuex'

import { formatImgUrl, editorconfig } from '@/utils/index'

import CKEditor from '@ckeditor/ckeditor5-vue'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import MyUploadAdapter from '@/components/InEditor/core/uploadadapter'

export default defineComponent({
  components: {
    ckeditor: CKEditor.component,
  },
  setup() {
    const router = useRouter()
    const store = useStore()

    const editor = ClassicEditor
    let refEditor = null

    let form = reactive({
      data: {
        id: '',
        content: '',
        note: '',
        revision: '',
        title: '',
      },
    })

    let editorConfig = reactive(editorconfig)

    let onEditorReady = (editor: any) => {
      refEditor = editor

      //editor.ui.getEditableElement().parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement())
      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }
    return { editor, editorConfig, onEditorReady, form }
  },
})
</script>
<style lang="scss">
</style>
