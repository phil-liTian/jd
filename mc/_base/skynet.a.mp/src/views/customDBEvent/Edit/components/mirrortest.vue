<template>
  <div class="mirrortest">
    <Codemirror ref="codemirrorref" :value="sqlvalue" :options="cmOptions" border @focus="onFocus" />
  </div>
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import Codemirror from 'codemirror-editor-vue3'
// language
import 'codemirror/mode/javascript/javascript.js'
// theme
// import 'codemirror/theme/dracula.css's
import 'codemirror/theme/base16-light.css'

const props = defineProps<{
  mirrorval: string
}>()

let codemirrorref = ref(null)
let sqlvalue = ref(props.mirrorval)
let isfocus = ref(false)
const cmOptions = {
  mode: 'text/javascript', // Language mode
  theme: 'base16-light', // Theme
  lineNumbers: false, // Show line number
  smartIndent: true, // Smart indent
  indentUnit: 2, // The smart indent unit is 2 spaces in length
  foldGutter: true, // Code folding
  styleActiveLine: true, // Display the style of the selected row
  readOnly: false,
  cursorHeight: 1,
  indentWithTabs: true,
  matchBrackets: true,
}
const onFocus = () => {
  isfocus.value = true
}
const changeMirrorVal = (item: any, type: string) => {
  console.log(item)
  // 选择函数或者字段后 如有光标 获取当前光标位置 在光标位置插入内容
  // 如果是函数 设置光标位置在函数内部，如果是字段设置光标字段在插入字段后面

  const cminstance = codemirrorref.value.cminstance
  const cursor = cminstance.getCursor()
  const val = cminstance.getValue()
  if (isfocus.value || !val) {
    if (type === 'func') {
      cminstance.replaceRange(item.temp, { line: cursor.line, ch: cursor.ch }, { line: cursor.line, ch: cursor.ch })

      cminstance.focus()
      setTimeout(() => {
        cminstance.setCursor({ line: cursor.line, ch: cursor.ch + item.temp.length - 1 })
      }, 0)
    } else if (type === 'alias') {
      const field = `[[${item.name}]]`
      cminstance.replaceRange(field, { line: cursor.line, ch: cursor.ch }, { line: cursor.line, ch: cursor.ch })

      cminstance.focus()
      setTimeout(() => {
        cminstance.setCursor({ line: cursor.line, ch: cursor.ch + field.length })
      }, 0)
    } else if (type === 'init') {
      cminstance.setValue(item.expr)
    }
  }
}
const isMirrorFocus = () => {
  return isfocus.value
}
const exportParam = () => {
  const paramvalue = codemirrorref.value.cminstance.getValue()
  if (paramvalue.includes('[[') && paramvalue.includes(']]')) {
  }
  return paramvalue
}
defineExpose({ isMirrorFocus, changeMirrorVal, exportParam })
// defineExpose({ exportParam })
</script>

<style lang="scss" scoped>
.dustbinlist {
  width: 100%;
  margin-bottom: 10px;
  overflow: auto;
  border-bottom: 1px solid #e8ecf6;
  > .el-button {
    margin-left: 10px;
  }
  .sqlbox {
    border: 1px solid #e8ecf6;
    min-height: 150px;
    height: 100%;
    > textarea {
      width: 100%;
      height: 100%;
    }
  }
}
</style>
<style lang="scss" scoped>
.mirrortest {
  min-height: 150px;
}
:deep(.codemirror-container) {
  height: 150px !important;
}
</style>
<style lang="scss">
.mirrortest {
  line-height: 16px;
  .CodeMirror-cursor {
    height: 16px !important;
  }
}
</style>
