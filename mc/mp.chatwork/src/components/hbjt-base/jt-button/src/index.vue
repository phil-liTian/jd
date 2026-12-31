<!--
 * @Author: phil
 * @Date: 2025-05-28 10:17:10
-->
<template>
  <el-button v-if="!props.authCode || checkPermission(props.authCode)" class="jt-button" v-bind="getBindValues" @click="handleClick">
    <slot />
  </el-button>
</template>

<script setup>
import { useAttrs, computed } from 'vue'
import { omit } from 'lodash'
import { basicProps } from './props'
defineOptions({ name: 'JtButton' })
const emits = defineEmits(['click'])
const attrs = useAttrs()
const props = defineProps(basicProps)
const getBindValues = computed(() => {
  let propsData = {
    ...omit(attrs, ['onClick']),
    ...props,
  }

  return propsData
})

const handleClick = () => {
  // TODO 处理权限
  emits('click')
}
</script>

<style scoped lang="scss"></style>
