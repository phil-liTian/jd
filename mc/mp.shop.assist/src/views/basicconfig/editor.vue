<template>
  <div class="editor-temp">
    <!-- 工具栏 -->
    <Toolbar :editor="editorRef" :defaultConfig="toolbarConfig" style="border-bottom: 1px solid #e9ecef" :mode="mode" />
    <!-- 编辑器 -->
    <Editor class="editor-main" :defaultConfig="editorConfig" v-model="defaultHtml" @onChange="handleChange" :mode="mode" @onCreated="handleCreated" />
  </div>
  <LinkContent ref="linkcontent" @getContent="getContent" />
</template>

<script setup lang="ts">
import { onMounted, onBeforeUnmount, shallowRef, reactive, toRefs, computed, h, nextTick, createApp } from 'vue'
import { Editor, Toolbar } from '@wangeditor/editor-for-vue'
import { SlateNode, Boot, SlateEditor, SlateElement, DomEditor, SlateTransforms } from '@wangeditor/editor'
import { uploadImg } from '@/utils/img'
import LinkContent from './linkcontent.vue'

const props = defineProps({
  propcontent: {
    type: String,
    default: '',
  },
})

const linkcontent = ref('')
const linkcontentEditor = ref('')

class SysLink {
  // TS 语法
  // class MyModalMenu {                       // JS 语法

  constructor() {
    this.title = '链接'
    // this.iconSvg = '<svg >...</svg>'
    this.tag = 'button'
  }

  // 菜单是否需要激活（如选中加粗文本，“加粗”菜单会激活），用不到则返回 false
  isActive(editor: any): boolean {
    // TS 语法
    // isActive(editor) {                      // JS 语法
    return false
  }

  // 获取菜单执行时的 value ，用不到则返回空 字符串或 false
  getValue(editor: any): string | boolean {
    // TS 语法
    // getValue(editor) {                               // JS 语法
    return ''
  }

  // 菜单是否需要禁用（如选中 H1 ，“引用”菜单被禁用），用不到则返回 false
  isDisabled(editor: any): boolean {
    // TS 语法
    // isDisabled(editor) {                     // JS 语法
    return false
  }

  // 点击菜单时触发的函数
  exec(editor: any, value: string | boolean) {
    if (this.isDisabled(editor)) return
    const selectNode = getNode(editor)
    linkcontent.value.openHandle(selectNode)
    // editor.insertText(value)
  }
}
const getContent = (val: any) => {
  const { sysFunctionResId, type, children, text } = val
  
  if(type === 'link') {
    SlateTransforms.setNodes(editorRef.value, {
      url: `sysFuncId=${sysFunctionResId}` 
    }, {
      match: n => DomEditor.checkNodeType(n, 'link'),
    })
  }else {
    let vnode = { 
      type: 'link', 
      children: children?.length ? children : [{text}], 
      url: `sysFuncId=${sysFunctionResId}` 
    }
    editorRef.value?.focus()
    editorRef.value?.deleteFragment()
    editorRef.value?.insertNode(vnode)
  }
  
  
  // editorRef.value?.dangerouslyInsertHtml(`<a href='https://mp.mallcoo.cn/a/console/assistant/basicapplication?sysFuncId=${sysFunctionResId}'>${vnode}</a>`)
}
const getNode = (editor: any) => {

  let textContent = ''
  if(editor.getSelectionText()) textContent = editor.getSelectionText() //选中文本

  const nodeEntries = SlateEditor.nodes(editor, {
    match: (node: SlateNode) => {
      if (SlateElement.isElement(node)) {
        return true
        // if (node.type === 'paragraph') {
        //   return true // 匹配 paragraph
        // }
      }
      return false
    },
    universal: true,
  })
  if(!nodeEntries) return {
    type: 'text',
    value: ''
  }
  for (let nodeEntry of nodeEntries) {
    const [node, path] = nodeEntry
    if(node?.children?.length) {
      const item = node.children
      console.log(item, textContent)
      if(!item || !item.length) {
        return {
          type: 'text',
          value: ''
        }
      }else if(textContent) {
        const i = item.find(f => f.text === textContent)
        if(i) {
          return {
            type: 'text',
            value: textContent,
            children: [i]
          }
        }else {
          return {
            type: 'text',
            value: textContent,
          }
        }
      }else if(item[1] && item[1].type === 'image') {
        return {
          type: 'image',
          src: item[1].src,
          children: item[1].children
        }
      }else if(item[1] && item[1].type === 'link') {
        return {
          type: 'link',
          value: item[1].children[0].text,
          src: item[1].url,
          children: item[1].children
        }
      }else {
        return {
          type: 'text',
          value: ''
        }
      }
    }
  }
}

const menuConf: any = {
  key: 'syslink',
  factory() {
    return new SysLink()
  },
}

Boot.registerMenu(menuConf)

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
    insertKeys: {
      keys: ['syslink'],
    },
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
          const res: any = await uploadImg({ file }, {})
          if (res) {
            insertFn(res.fullPath, '', res.filePath)
          }
        },
      },
    },
    hoverbarKeys: {
      link: {
        menuKeys: ['syslink'],
      },
      text: {
        menuKeys: ['headerSelect', 'syslink', 'bulletedList', '|', 'bold', 'through', 'color', 'bgColor', 'clearStyle'],
      },
      image: {
        menuKeys: ['imageWidth30', 'imageWidth50', 'imageWidth100', 'deleteImage'],
      },
    },
  },
  mode: 'default',
})
const { toolbarConfig, editorConfig, mode } = toRefs(state)

const handleCreated = (editor: any) => {
  editorRef.value = editor // 记录 editor 实例，重要！
}
const handleChange = (editor: any) => {
  // console.log(editor.getHtml())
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
