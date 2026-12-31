<template>
  <el-form ref="formElRef" class="jt-form" v-bind="getBindValues.formConfig" :model="formModel">
    <el-row v-bind="getRow">
      <template v-for="formItem in getBindValues.formItems" :key="formItem.key">
        <el-col v-bind="formItem.colProps || getBindValues.colProps" :span="formItem.span || getBindValues.colProps.span || 24">
          <el-form-item
            v-bind="{ ...formItem, labelWidth: formItem.labelWidth || getBindValues.formConfig.labelWidth }"
            :label="`${formItem.label || ''}${formItem.label && getBindValues.colon ? ':' : ''}`"
          >
            <template v-if="!formItem.label" #label>
              <slot :name="`slot-${formItem.prop}-label`"></slot>
            </template>
            <!-- select 简单处理 -->
            <template v-if="formItem.type === 'select'">
              <el-select :value-on-clear="null" :empty-values="[null, undefined]" v-bind="formItem.componentProps || {}" v-model="formModel[formItem.prop]" @change="handleChange(formItem, $event)">
                <el-option v-for="item in formItem.options || []" :key="item.value" v-bind="item" />
              </el-select>
            </template>

            <template v-else-if="formItem.type === 'radio'">
              <el-radio-group v-model="formModel[formItem.prop]" v-bind="formItem.componentProps || {}">
                <el-radio v-for="item in formItem.options || []" :key="item.value" v-bind="item" />
              </el-radio-group>
            </template>

            <template v-else-if="formItem.type === 'upload'">
              <!-- <mc-upload v-bind="formItem.componentProps || {}" /> -->
              <mc-cropper
                :key="formModel[formItem.prop]"
                :options="
                  Object.assign(formItem.componentProps || {}, {
                    initImgUrl: formModel[formItem.prop],
                    uploadUrl: uploadImgUrl,
                  })
                "
                @submit="cropimageSubmit(formItem, $event)"
              />
            </template>

            <!-- 增加title -->
            <template v-else-if="formItem.type === 'title'">
              <jt-title> {{ formItem.title }} </jt-title>
            </template>

            <!-- slot -->
            <template v-else-if="formItem.type === 'slot'">
              <slot :name="`slot-${formItem.prop}`" :item="formItem" />
            </template>
            <component
              v-bind="formItem.componentProps || {}"
              :is="`el-${formItem.type || 'input'}`"
              v-else
              v-model="formModel[formItem.prop]"
              :start-placeholder="'开始日期'"
              :end-placeholder="'结束日期'"
              :placeholder="createPlaceholder(formItem, formItem.componentProps || {})"
            />
          </el-form-item>
        </el-col>
      </template>

      <form-action v-bind="getBindValues">
        <template v-for="item in ['resetBefore', 'submitBefore', 'submitAfter']" #[item]="data">
          <slot :name="item" v-bind="data || {}" />
        </template>
      </form-action>
    </el-row>
  </el-form>
</template>

<script setup>
import { computed, onMounted, ref, unref } from 'vue'
import { basicProps } from './props'
import { createPlaceholder } from './helper'
import FormAction from './components/FormAction.vue'
import { createFormContext } from './hooks/useFormContext'
import { useFormEvent } from './hooks/useFormEvent'
import { useFormValue } from './hooks/useFormValue'
import { mcCropper } from 'mc_cropper_v3'
defineOptions({ name: 'JtForm' })

const props = defineProps(basicProps)
const emits = defineEmits(['update:value', 'submit', 'reset', 'register', 'uploadSuccess'])
const formElRef = ref(null)
const defaultValueRef = ref({})
const getBindValues = computed(() => {
  let propsData = {
    ...props,
  }

  return propsData
})
const uploadImgUrl = computed(() => import.meta.env.VITE_upload + '/UpLoad/UpLoadBase64')

const getRow = computed(() => {
  const { rowProps } = unref(getBindValues)

  return {
    ...rowProps,
  }
})

const formModel = computed({
  get: () => {
    return props.value
  },
  set(val) {
    emits('update:value', val)
  },
})

const { handleFormValues } = useFormValue({
  formModel: formModel.value,
  defaultValueRef,
  formItems: props.formItems,
})

// action
const { handleReset, handleSubmit, clearValidate, handleChange } = useFormEvent({
  formElRef,
  formItems: props.formItems,
  handleFormValues,
  emits,
  formModel: formModel.value,
  defaultValueRef,
})

createFormContext({
  submitAction: handleSubmit,
  resetAction: handleReset,
})

const formActionType = {
  submit: handleSubmit,
  reset: handleReset,
  clear: clearValidate,
}

const cropimageSubmit = (formItem, res) => {
  formModel.value[formItem.prop] = res.fullPath
  emits('uploadSuccess', res)
}

onMounted(() => {
  emits('register', formActionType)
})

defineExpose(formActionType)
</script>

<style lang="scss">
.jt-form {
  .el-form-item {
    &__content {
      .el-divider {
        margin: 0;
      }
    }
  }
}
</style>
