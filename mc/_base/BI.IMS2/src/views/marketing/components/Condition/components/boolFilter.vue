<template>
  <el-form-item :prop="'conditions.' + props.index + '.operator'">
    <el-select class="auto-width" v-model="showrow.operator" placeholder="请选择">
      <el-option v-for="ope in props.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>
    <slot name="operate"></slot>
  </el-form-item>
</template>

<script setup lang="ts">
const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  operators: any
  modelValue: any
  index: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  operators: [],
  modelValue: {},
  index: 0,
  disabled: false,
})

const showrow = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})
</script>
