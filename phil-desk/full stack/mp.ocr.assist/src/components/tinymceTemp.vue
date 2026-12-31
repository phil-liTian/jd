<template>
  <div class="editor-temp">
    <!-- 工具栏 -->
    <Toolbar :editor="editorRef" :defaultConfig="toolbarConfig" style="border-bottom: 1px solid #e9ecef" :mode="mode" />
    <!-- 编辑器 -->
    <Editor class="editor-main" :defaultConfig="editorConfig" v-model="defaultHtml" @onChange="handleChange" :mode="mode" @onCreated="handleCreated" />
  </div>
</template>

<script setup lang="ts">
import { onMounted, onBeforeUnmount, shallowRef, reactive, toRefs, computed, nextTick } from 'vue'
import { Editor, Toolbar } from '@wangeditor/editor-for-vue'
import { DomEditor } from '@wangeditor/editor'
import { uploadImg } from '@/utils/img'

const props = defineProps({
  propcontent: {
    type: String,
    default: '',
  },
})

const emit = defineEmits(['update:modelValue'])
// 编辑器实例，必须用 shallowRef
const editorRef = shallowRef()

// 父子组件数据双向绑定
const defaultHtml = computed<string | undefined>({
  get() {
    return props.propcontent
  },
  set(val) {
    // imgUrl改变时触发修改父组件绑定的v-model的值
    emit('update:modelValue', val)
  },
})

const state = reactive({
  toolbarConfig: {
    excludeKeys: [
      'headerSelect', // 标题
      'blockquote', // 引用
      // 'bold', // 加粗
      // 'underline', // 下划线
      // 'italic', // 斜体
      // 'group-more-style', // 删除线、清除格式等
      'group-more-style',
      // 'color', // 文字颜色
      'bgColor', // 背景色
      // 'fontSize', // 字号
      'fontFamily', // 字体
      // 'lineHeight', // 行高
      // 'bulletedList', // 无序列表
      // 'numberedList', // 有序列表
      'todo', // 代办
      // 对齐
      // 'group-justify',
      // 缩进
      'group-indent',
      'emotion', // 表情
      'insertLink', // 插入链接
      // 'group-image', // 上传图片
      'insertImage',
      'group-video', // 上传视频
      'insertTable', // 插入表格
      'codeBlock', // 代码块
      'divider', // 分割线
      'undo', // 撤销
      'redo', // 重做
      'fullScreen', // 全屏
    ],
  },
  editorConfig: {
    placeholder: '请输入内容...',
    MENU_CONF: {
      uploadImage: {
        async customUpload(file: File, insertFn: InsertFnType) {
          const res: any = await uploadImg(file)
          if(res) {
            insertFn(res.fullPath, '', res.filePath)
          }
        }
      }
    },
  },
  mode: 'default',
})
const { toolbarConfig, editorConfig, mode } = toRefs(state)

const handleCreated = (editor: any) => {
  editorRef.value = editor // 记录 editor 实例，重要！
}
const handleChange = (editor: any) => {
  emit('update:modelValue', editor.getHtml())
}

const exportParam = () => {
  return editorRef.value.getHtml()
}

onMounted(() => {})

defineExpose({ exportParam })

// 组件销毁时，也及时销毁编辑器
onBeforeUnmount(() => {
  const editor = editorRef.value
  if (editor == null) return
  editor.destroy()
})
</script>

<style src="@wangeditor/editor/dist/css/style.css"></style>
<style lang="scss" scoped>
.editor-temp {
  width: 100%;
  height: 400px;
  border: 1px solid #e9ecef;
  .editor-main {
    height: calc(100% - 42px) !important;
  }
}
</style>
