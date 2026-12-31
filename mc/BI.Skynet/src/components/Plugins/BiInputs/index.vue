<template>
  <input type="number" ref="numInput" :placeholder="placeholder" v-model.number="inputModel" />
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'

// point: 小数位数
// max: 最大长度
const props = defineProps<{
  point: number
  max: number
  placeholder: string
  modelValue: string
}>()
let point = props.point || 0
let max = props.max || 0
let placeholder = props.placeholder || '请输入内容'
let value = props.modelValue || ''
const emit = defineEmits(['input'])

let numInput: any = ref(null)
const inputModel = computed({
  get() {
    // 父组件==>子组件 发消息
    return props.modelValue
  },
  set(v: any) {
    let elval = numInput.value.value
    let len = elval.length

    // 解决首位直接输入 '0开头的数字'问题
    if (len === 2 && elval.charAt(0) === '0' && elval.charAt(1) !== '.') {
      numInput.value = elval.charAt(1)
      setParentModeVal(numInput.value)
      return
    }

    // 解决数字键盘可以输入输入多个小数点问题
    if (Math.abs(v) > 0 && elval === '' && v === '') {
      if (keyDownDel.value) {
        numInput.value = '' // 正常删除
      } else {
        numInput.value = value // 多次输入小数点时
      }
      setParentModeVal(numInput.value)
      return
    }

    // 解决开始就输入点问题
    if (value === '' && elval === '' && v === '') {
      numInput.value = ''
      setParentModeVal('')
      return
    }

    // 解决保留两位小数问题
    if (elval) {
      let pointIndex = elval.indexOf('.')

      if (point === 0 && elval.charAt(pointIndex) === '.') {
        numInput.value = elval.replace('.', '')
        setParentModeVal(numInput.value)
        return
      }
      if (pointIndex > 0 && len - pointIndex > point + 1) {
        numInput.value = elval.substr(0, pointIndex + point + 1)
        setParentModeVal(numInput.value)
        return
      }
    }

    // 解决输入最大值问题
    if (max > 0 && elval > max) {
      numInput.value = elval.substr(0, len - 1)
      setParentModeVal(numInput.value)
      return
    }

    setParentModeVal(elval)
  },
})

let keyDownDel = ref(false)

const setParentModeVal = (item: any) => {
  emit('input', Number(item))
}

// 判断键盘是否是删除动作
window.document.onkeydown = function (event) {
  let e = event || window.event || arguments.callee.caller.arguments[0]
  if (e.keyCode === 8 || e.keyCode === 46) {
    keyDownDel.value = true
  } else {
    keyDownDel.value = false
  }
}
</script>

<style lang="scss" scoped>
input {
  height: 32px;
  line-height: 32px;
  box-sizing: border-box;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  display: inline-block;
  font-size: inherit;
  outline: 0;
  width: 100%;
  transition: border-color 0.2s cubic-bezier(0.645, 0.045, 0.355, 1);
  color: #333 !important;
  padding: 0 7px;
}

input::-webkit-input-placeholder {
  color: #c0c4cc;
}
input::-moz-placeholder {
  /* Mozilla Firefox 19+ */
  color: #c0c4cc;
}
input:-moz-placeholder {
  /* Mozilla Firefox 4 to 18 */
  color: #c0c4cc;
}
input:-ms-input-placeholder {
  /* Internet Explorer 10-11 */
  color: #c0c4cc;
}
</style>
