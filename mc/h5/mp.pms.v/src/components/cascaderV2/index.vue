<template>
  <el-cascader
    v-model="selectedValues"
    :options="localOptions"
    :props="cascaderProps"
    :placeholder="placeholder"
    :disabled="disabled"
    :style="{ width: width + '%' }"
    clearable
    filterable
    @change="handleChange"
  />
</template>

<script lang="ts" setup>
import { ref, computed, watchEffect, PropType, onMounted } from 'vue'
import { ElCascader } from 'element-plus'

interface OptionItem {
  label: string
  value: string | number
  children?: OptionItem[]
  checked?: boolean
  indeterminate?: boolean
  disabled?: boolean
}

const props = defineProps({
  options: {
    type: Array as PropType<OptionItem[]>,
    required: true,
  },
  modelValue: {
    type: Array as PropType<[string | number, string | number][]>,
    default: () => [],
  },
  placeholder: {
    type: String,
    default: '请选择',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  width: {
    type: [String, Number],
    default: 100,
  },
})

const emit = defineEmits<{
  (e: 'update:modelValue', value: [string | number, string | number][]): void
}>()

const selectedValues = ref<[string | number, string | number][]>([])
const localOptions = ref<OptionItem[]>([])

const cascaderProps = {
  multiple: true,
  checkStrictly: true,
  emitPath: false,
}

const cloneOptions = (options: OptionItem[]): OptionItem[] => {
  return options.map(option => ({
    ...option,
    checked: false,
    indeterminate: false,
    children: option.children ? cloneOptions(option.children) : undefined,
  }))
}

const updateParentState = (parent: OptionItem) => {
  if (parent.children) {
    const enabledChildren = parent.children.filter(child => !child.disabled)
    const checkedChildren = enabledChildren.filter(child => child.checked)
    parent.checked = checkedChildren.length === enabledChildren.length && enabledChildren.length > 0
    parent.indeterminate = checkedChildren.length > 0 && checkedChildren.length < enabledChildren.length
  }
}

const initializeOptions = () => {
  localOptions.value = cloneOptions(props.options)
  selectedValues.value = props.modelValue.filter(([groupValue, childValue]) => {
    const group = localOptions.value.find(g => g.value === groupValue)
    return group && group.children && group.children.some(child => child.value === childValue)
  })
}

const handleChange = (value: [string | number, string | number][]) => {
  const filteredValue = value.filter(([groupValue, childValue]) => {
    const group = localOptions.value.find(g => g.value === groupValue)
    return group && group.children && group.children.some(child => child.value === childValue)
  })
  selectedValues.value = filteredValue
  emit('update:modelValue', filteredValue)
}

watchEffect(() => {
  initializeOptions()
})

onMounted(() => {
  console.log('Cascader options:', localOptions.value)
  console.log('Selected values:', selectedValues.value)
})

defineExpose({
  selectedValues,
  localOptions,
})
</script>

<style scoped>
/* 如果需要自定义样式，可以在这里添加 */
</style>
