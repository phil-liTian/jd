<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="pageTitle" />
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules" :status-icon="false">
            <el-form-item label="模板标题" prop="data.title">
              <el-input v-model="form.data.title" placeholder="请输入模板标题" clearable class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="模板备注" prop="data.note">
              <el-input v-model="form.data.note" placeholder="请输入模板备注" clearable class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="模板内容" prop="data.content">
              <div class="wd-1000 live-snippet">
                <ckeditor
                  :editor="editor"
                  v-model="form.data.content"
                  :config="editorConfig"
                  @ready="onEditorReady"
                  @blur="onEditorBlur"
                ></ckeditor>
              </div>
              <!-- <el-input v-model="form.data.content" placeholder="请输入模板内容" clearable class="wd-400" show-password></el-input> -->
            </el-form-item>

            <el-form-item class="mg-t-30">
              <el-button type="primary" @click="saveHandle">保存</el-button>
              <el-button plain @click="router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter, LocationQueryValue } from 'vue-router'

import CKEditor from '@ckeditor/ckeditor5-vue'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import MyUploadAdapter from '@/components/InEditor/core/uploadadapter'

import { ElMessage } from 'element-plus'
import { getPublicTemplate, templateAdd } from '@/api/cdp/tpl'

import PageHead from '@/components/PageHead/index.vue'

export default defineComponent({
  name: 'CdpAddTpl',
  components: {
    PageHead,
    ckeditor: CKEditor.component,
  },
  setup() {
    const route = useRoute()
    const router = useRouter()

    const editor = ClassicEditor
    let refEditor = null

    let editorConfig = reactive({
      htmlSupport: {
        allow: [
          {
            name: /.*/,
            attributes: true,
            classes: true,
            styles: true,
          },
        ],
      },
      toolbar: {
        items: [
          'heading',
          '|',
          'bold',
          'italic',
          'underline',
          'strikethrough',

          'fontFamily',
          'fontsize',
          'fontColor',
          'fontBackgroundColor',
          'link',

          '|',
          //'indent',
          //'outdent',
          'bulletedList',
          'numberedList',
          'alignment',

          'uploadImage',
          'insertTable',

          'sourceEditing',
          'undo',
          'redo',

          'code',
          'subscript',
          'superscript',

          'specialCharacters',
          //"imageUpload",
          //'insertImage',
        ],
        removeItems: ['blockQuote', 'mediaEmbed'],
      },
      link: {
        addTargetToExternalLinks: true,
      },
      list: {
        properties: {
          styles: true,
          startIndex: true,
          reversed: true,
        },
      },
      shouldNotGroupWhenFull: true,

      placeholder: '请输入模板内容',
      language: 'zh-cn',
      fontSize: {
        options: ['9px', '10px', '11px', '12px', '13px', '14px', '15px'],
      },
      fontColor: {
        // Display 6 columns in the color grid.
        columns: 6,
        // And 12 document colors (2 rows of them).
        documentColors: 12,
      },
    })

    let id: LocationQueryValue | LocationQueryValue[] = route.query.id
    let pageTitle = id ? '编辑模板' : '新增模板'
    let isEdit: boolean = id ? true : false

    let form = reactive({
      data: {
        id: '',
        content: '',
        note: '',
        revision: '',
        title: '',
      },
    })

    let rules = reactive({
      'data.title': [{ required: true, message: '请输入模板标题', trigger: 'blur' }],
      'data.note': [{ required: true, message: '请输入备注', trigger: 'blur' }],
      'data.content': [{ required: true, message: '请输入模板内容', trigger: 'blur' }],
    })

    let rform = ref()

    let getDetail = async () => {
      if (!id) {
        return
      }
      let data = { id }
      let res: any = await getPublicTemplate(data)

      if (res.m == 1 && res.d) {
        //res.d.content = res.d.content.replace('\\', '')
        form.data = res.d
      }
    }
    onMounted(() => {
      getDetail()
    })

    let onEditorReady = (editor: any) => {
      // refEditor = editor

      //editor.ui.getEditableElement().parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement())
      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }

    /**
     * 使用须知富文本编辑器失去焦点
     */
     const onEditorBlur = () => {
      rform.value.validateField(['data.content'])
    }

    let saveHandle = () => {
      // ;(refEditor as any).plugins.get('SourceEditing').isSourceEditingMode = false
      ;(rform as any).value.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }

        let res: any = await templateAdd(form.data)
        if (res.m == 1 && res.d) {
          ElMessage.success({
            message: '保存成功',
            offset: 250,
            duration: 1200,
            onClose: () => {
              router.push({
                name: 'CdpTplList',
              })
            },
          })
        }
      })
    }

    return {
      editor,
      editorConfig,
      onEditorReady,
      onEditorBlur,
      router,
      rform,
      id,
      isEdit,
      pageTitle,
      form,
      rules,
      saveHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.live-snippet) {
  .ck-source-editing-area {
    max-height: 500px;
    height: 500px;
    textarea {
      width: 100%;
      overflow: auto;
    }
  }
}
// :deep(.ck.ck-editor__editable_inline) {
//   border: 1px solid var(--ck-color-base-border);
//   border-top: 1px solid transparent;
// }
:deep(.ck-content) {
  // padding: calc(2 * var(--ck-spacing-large));
  // background: var(--ck-color-base-foreground);
  // border: 1px solid var(--ck-color-base-border);
  // border-top: 1px solid transparent;
  min-height: 500px;
  max-height: 500px;
  overflow-y: auto;
  // box-shadow: var(--ck-inner-shadow), 0 0;
}
</style>
