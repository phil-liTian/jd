<!--
 * @Author: phil
 * @Date: 2025-05-26 17:27:40
-->
<template>
  <div class="dialog-footer">
    <jt-button
      v-if="props.showCancelBtn"
      :type="props.cancelType"
      v-bind="props.cancelBtnProps"
      @click="cancelAction"
    >
      {{ props.cancelText }}
    </jt-button>
    <jt-button
      v-if="props.showOkBtn"
      :type="props.okType"
      v-bind="props.okBtnProps"
      @click="submitAction"
    >
      {{ props.okText }}
    </jt-button>
  </div>
</template>

<script setup>
import { dialogFooter } from '../props'
import { useDialogContext } from '../hooks/useDialogContext'
const props = defineProps(dialogFooter)
const { cancelAction, submitAction } = useDialogContext()
</script>

<style scoped lang="scss"></style>
