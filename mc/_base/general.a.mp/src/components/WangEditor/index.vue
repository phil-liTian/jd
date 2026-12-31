<template>
  <div>
    <div style="border: 1px solid #ccc; margin-top: 10px; position: relative" v-loading="loading">
      <Toolbar :editor="editorRef" :defaultConfig="toolbarConfig" :mode="mode" style="border-bottom: 1px solid #ccc" />
      <Editor :defaultConfig="editorConfig" :mode="mode" v-model="valueHtml" :style="'height:' + props.height" @onCreated="handleCreated" @onChange="handleChange" />
    </div>
  </div>
</template>

<script setup lang="ts">
import '@wangeditor/editor/dist/css/style.css'
import { Editor, Toolbar } from '@wangeditor/editor-for-vue'
// import { DomEditor } from '@wangeditor/editor'
import { ElMessage } from 'element-plus'

const emit = defineEmits<{
  (e: 'update:modelValue', content: string): void
}>()

const props = withDefaults(
  defineProps<{
    modelValue: string
    toolConfig: any
    height: string
    mode: string
    readOnly: boolean
  }>(),
  {
    modelValue: '',
    toolConfig: [],
    height: '400px',
    mode: 'default',
    readOnly:false,
  }
)

const loading = ref(false)
const mode = ref('default') //

// 编辑器实例，必须用 shallowRef，重要！
const editorRef = shallowRef()

// 内容 HTML
const valueHtml = ref('')
const toolbarConfig = ref<any>({})
// 模拟 ajax 异步获取内容
// onMounted(() => {
//   valueHtml.value = props.modelValue
// })

watch(
  () => props.toolConfig,
  () => {
    if (props.toolConfig?.length > 0) {
      toolbarConfig.value.toolbarKeys = props.toolConfig
    } else {
      toolbarConfig.value.toolbarKeys = [
        'bold',
        'underline',
        'bulletedList',
        'numberedList',
        {
          key: 'group-indent',
          title: '缩进',
          iconSvg: '<svg viewBox="0 0 1024 1024"><path d="M0 64h1024v128H0z m384 192h640v128H384z m0 192h640v128H384z m0 192h640v128H384zM0 832h1024v128H0z m0-128V320l256 192z"></path></svg>',
          menuKeys: ['indent', 'delIndent'],
        },
        'fontSize',
        'fontFamily',
        'color',
        'bgColor',
        {
          key: 'group-justify',
          title: '对齐',
          iconSvg: '<svg viewBox="0 0 1024 1024"><path d="M768 793.6v102.4H51.2v-102.4h716.8z m204.8-230.4v102.4H51.2v-102.4h921.6z m-204.8-230.4v102.4H51.2v-102.4h716.8zM972.8 102.4v102.4H51.2V102.4h921.6z"></path></svg>',
          menuKeys: ['justifyLeft', 'justifyRight', 'justifyCenter', 'justifyJustify'],
        },
        'insertLink',
        {
          key: 'group-image',
          title: '图片',
          iconSvg:
            '<svg viewBox="0 0 1024 1024"><path d="M959.877 128l0.123 0.123v767.775l-0.123 0.122H64.102l-0.122-0.122V128.123l0.122-0.123h895.775zM960 64H64C28.795 64 0 92.795 0 128v768c0 35.205 28.795 64 64 64h896c35.205 0 64-28.795 64-64V128c0-35.205-28.795-64-64-64zM832 288.01c0 53.023-42.988 96.01-96.01 96.01s-96.01-42.987-96.01-96.01S682.967 192 735.99 192 832 234.988 832 288.01zM896 832H128V704l224.01-384 256 320h64l224.01-192z"></path></svg>',
          menuKeys: ['insertImage', 'uploadImage'],
        },
      ]
    }
  },
  {
    immediate: true,
    deep: true,
  }
)
watch(
  () => props.modelValue,
  () => {
    if (props.modelValue !== '') {
      valueHtml.value = props.modelValue
    }
  },
  {
    immediate: true,
    deep: true,
  }
)
watch(
  () => props.mode,
  () => {
    if (props.mode !== '') {
      mode.value = props.mode
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

// https://www.wangeditor.com/v5/toolbar-config.html

const editorConfig = {
  placeholder: '您想说点什么？',
  MENU_CONF: {
    uploadImage: {
      // 自定义上传
      async customUpload(file: File, insertFn: InsertFnType) {
        try {
          loading.value = true
          let res = await uploadSuccess({ file: file })
          loading.value = false
          insertFn(res.prev)
        } catch (e) {
          ElMessage.error('图出入失败')
        }
      },
    },
  },
  readOnly: props.readOnly,
}

// 组件销毁时，也及时销毁编辑器，重要！
onBeforeUnmount(() => {
  const editor = editorRef.value
  if (editor == null) return
  editor.destroy()
})

// 编辑器回调函数
const handleCreated = (editor) => {
  nextTick(() => {
    editorRef.value = editor
  })
  // 获取编辑器配置项
  // nextTick(() => {
  //   const toolbar = DomEditor.getToolbar(editorRef.value)
  //   console.log('config:', toolbar.getConfig().toolbarKeys)
  // })
}
const handleChange = (editor) => {
  emit('update:modelValue', editor.getHtml() === '<p><br></p>' ? '' : editor.getHtml())
}
onMounted(()=>{

})
</script>
