<template>
  <div class="node-content">
    <div class="title">{{ getTypeName(props.modelValue.abTestGroup.mode) }}</div>
    <div class="desc" v-html="getData()"></div>
  </div>
</template>

<script setup lang="ts">
interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const typeList = reactive([{ label: '按百分比', value: 1 }])

const getTypeName = (value) => {
  return typeList.find((item) => item.value === value)?.label || ''
}

const getData = () => {
  let sHtml = ''
  if (props.modelValue.abTestGroup.mode === 1) {
    sHtml += ''
    props.modelValue.abTestGroup.digits.forEach((item, index) => {
      sHtml += `分支${index + 1}: ${item}%; `
    })
  }
  return sHtml
}
</script>

<style lang="scss" scoped></style>
