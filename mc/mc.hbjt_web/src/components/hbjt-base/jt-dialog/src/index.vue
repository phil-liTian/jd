<!--
 * @Author: phil
 * @Date: 2025-05-26 17:20:19
-->
<template>
  <el-dialog
    v-bind="getBindValue"
    v-model="show"
    class="jt-dialog"
  >
    <slot />

    <template #footer>
      <DialogFooter v-bind="getBindValue" />
    </template>
  </el-dialog>
</template>

<script setup>
import { dialogProps } from './props'
import DialogFooter from './components/DialogFooter.vue'
import { createDialogContext } from './hooks/useDialogContext'
defineOptions({ name: 'JtDialog' })

const emits = defineEmits(['ok', 'cancel'])
const props = defineProps(dialogProps)
const show = defineModel('show', { type: Boolean, default: true })

const getBindValue = computed(() => {
  return {
    ...props,
  }
})

const handleCancel = () => {
  emits('cancel')
  show.value = false
}

const handleOk = () => {
  emits('ok')
}

createDialogContext({
  submitAction: handleOk,
  cancelAction: handleCancel,
})
</script>

<style scoped lang="scss"></style>
