<template>
  <el-form-item
    class="form-item"
    :prop="prop"
    :label="label"
    :label-width="localLabelWidth"
    :rules="rules"
    :label-position="labelPosition"
  >
    <div
      class="form-value"
      :style="{
        width: localValueWidth
      }"
    >
      <template v-if="type === FormItemType.Select">
        <el-select
          v-model="localValue"
          :placeholder="placeholder"
          v-bind="selectProps"
        >
          <el-option
            v-for="option in options"
            :key="option.value"
            :label="option.label"
            :value="option.value"
          >
            {{ option.label }}
          </el-option>
        </el-select>
      </template>
      <template v-else-if="type === FormItemType.Radio">
        <el-radio-group
          v-bind="radioProps"
          v-model="localValue as string"
        >
          <el-radio
            v-for="option in options"
            :key="option.value"
            :value="option.value"
          >
            {{ option.label }}
          </el-radio>
        </el-radio-group>
      </template>
      <template v-else-if="type === FormItemType.DateTimePicker">
        <el-date-picker
          v-model="localValue as string | Date"
          :placeholder="placeholder"
          v-bind="datePickerProps"
        />
      </template>
      <template v-else-if="type === FormItemType.TextArea">
        <el-input
          v-model="(localValue as string)"
          type="textarea"
          :placeholder="placeholder"
          v-bind="inputProps"
        />
      </template>
      <template v-else>
        <el-input
          v-model="(localValue as string)"
          :type="type"
          :placeholder="placeholder"
          v-bind="inputProps"
        />
      </template>
    </div>
  </el-form-item>
</template>

<script lang="ts" setup>
import { computed, ref, watch, toRefs } from 'vue'
import { type FormItemRule, type DatePickerProps, type InputProps, type RadioGroupProps } from 'element-plus'
import type Select from 'element-plus/es/components/select'
import { FormItemType } from './types'


const props = withDefaults(defineProps<{
  labelWidth?: string | number
  valueWidth?: string | number
  label: string
  labelPosition?: string
  placeholder?: string
  type: FormItemType
  options?: { label: string; value: string | number }[]
  modelValue: string | number | (string | number)[]
  prop?: string
  rules?: FormItemRule | FormItemRule[]
  datePickerProps?: Partial<DatePickerProps>
  inputProps?: Partial<InputProps>
  selectProps?: InstanceType<typeof Select>['$props']
  radioProps?: Partial<RadioGroupProps>
}>(), {
  labelWidth: 170,
  valueWidth: '',
  labelPosition: 'right',
  placeholder: '请输入',
  type: FormItemType.Input,
  options: () => [],
  prop: '',
  rules: () => [],
  datePickerProps: () => ({ type: 'datetime' }),
  inputProps: () => ({}),
  selectProps: () => ({}),
  radioProps: () => ({})
})

const emit = defineEmits<{
  (e: 'update:modelValue', value: string | number | (string | number)[]): void
}>()

const {
  labelWidth,
  valueWidth,
  modelValue
} = toRefs(props)

const localLabelWidth = computed(() => {
  if (typeof labelWidth.value === 'number') {
    return `${labelWidth.value}px`
  }
  return labelWidth.value
})

const localValueWidth = computed(() => {
  if (Number(valueWidth.value)) {
    return `${valueWidth.value}px`
  }
  return valueWidth.value
})

const localValue = ref<string | number | (string | number)[]>(modelValue.value)

watch(localValue, (newValue) => {
  emit('update:modelValue', newValue)
})

watch(modelValue, (newValue) => {
  localValue.value = newValue
})
</script>

<style lang="scss" scoped src="./index.scss">
</style>
