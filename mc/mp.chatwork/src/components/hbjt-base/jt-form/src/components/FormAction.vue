<!--
 * @Author: phil
 * @Date: 2025-05-23 10:42:21
-->
<template>
  <el-col v-if="showActionButtonGroup" v-bind="actionColOpt">
    <el-form-item>
      <slot name="resetBefore" />

      <jt-button v-if="props.showCancelBtn" v-bind="getCancelBtnProps" @click="resetAction">
        {{ props.cancelText }}
      </jt-button>

      <slot name="submitBefore" />

      <jt-button v-if="props.showConfirmBtn" v-bind="getSubmitBtnProps" @click="submitAction">
        {{ props.confirmText }}
      </jt-button>

      <slot name="submitAfter" />
    </el-form-item>
  </el-col>
</template>

<script setup>
import { computed } from 'vue'
import { formActionProps } from '../props'
import { useFormContext } from '../hooks/useFormContext'

defineOptions({ name: 'FormAction' })
const props = defineProps(formActionProps)
const getSubmitBtnProps = computed(() => {
  return {
    round: true,
    plain: true,
    type: 'primary',
    icon: 'search',
    ...props.submitBtnOptions,
  }
})

const getCancelBtnProps = computed(() => {
  return {
    round: true,
    plain: true,
    ...props.cancelBtnOptions,
  }
})

const actionColOpt = computed(() => {
  const { actionColOptions } = props

  const actionColOpt = {
    ...actionColOptions,
  }

  return actionColOpt
})

const { submitAction, resetAction } = useFormContext()
</script>

<style scoped lang="scss"></style>
