<template>
  <input type="number" ref="numInput" :placeholder="placeholder" v-model.number="inputModel" />
</template>

<script setup>
import { ref, watch, onMounted } from 'vue'

let keyDownDel = false

const inputModel = ref(null)

const setParentModeVal = (value) => {
  emit('update:value', Number(value))
}

const handleKeyDown = (event) => {
  const e = event || window.event || arguments.callee.caller.arguments[0]
  keyDownDel = e.keyCode === 8 || e.keyCode === 46
}

onMounted(() => {
  window.document.onkeydown = handleKeyDown
})

watch(inputModel, (newValue, oldValue) => {
  let elval = $refs.numInput.value
  let len = elval.length

  if (len === 2 && elval.charAt(0) === '0' && elval.charAt(1) !== '.') {
    $refs.numInput.value = elval.charAt(1)
    setParentModeVal($refs.numInput.value)
    return
  }

  if (Math.abs(newValue) > 0 && elval === '' && newValue === '') {
    if (keyDownDel) {
      $refs.numInput.value = ''
    } else {
      $refs.numInput.value = oldValue
    }
    setParentModeVal($refs.numInput.value)
    return
  }

  if (newValue === '' && elval === '' && newValue === '') {
    $refs.numInput.value = ''
    setParentModeVal('')
    return
  }

  if (elval) {
    let pointIndex = elval.indexOf('.')

    if (point === 0 && elval.charAt(pointIndex) === '.') {
      $refs.numInput.value = elval.replace('.', '')
      setParentModeVal($refs.numInput.value)
      return
    }

    if (pointIndex > 0 && len - pointIndex > point + 1) {
      $refs.numInput.value = elval.substr(0, pointIndex + point + 1)
      setParentModeVal($refs.numInput.value)
      return
    }
  }

  if (max > 0 && elval > max) {
    $refs.numInput.value = elval.substr(0, len - 1)
    setParentModeVal($refs.numInput.value)
    return
  }

  setParentModeVal(elval)
})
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
