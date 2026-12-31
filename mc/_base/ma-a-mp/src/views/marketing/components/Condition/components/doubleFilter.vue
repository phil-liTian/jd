<template>
  <el-form-item :prop="'conditions.' + props.index + '.operator'">
    <el-select class="auto-width" v-model="showrow.operator" placeholder="请选择" @change="handleChange">
      <el-option v-for="ope in props.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>
  </el-form-item>

  <el-form-item>
    <el-input style="width: 88px" v-model.trim="showrow.values[0]" v-input.int @blur="handleBlur1" clearable></el-input>
    <template v-if="['inrange'].includes(showrow.operator)">
      &nbsp;~&nbsp;
      <el-input style="width: 88px" v-model.trim="showrow.values[1]" v-input.int @blur="handleBlur2" clearable></el-input>
    </template>
    <slot name="operate"></slot>
  </el-form-item>
</template>

<script setup lang="ts">
const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  inBI: any
  operators: any
  modelValue: any
  index: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  inBI: false,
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

const handleChange = (e) => {
  if (e === 'inrange') {
    showrow.value.values = ['', '']
  } else {
    showrow.value.values = []
  }
}

const handleBlur1 = () => {
  if (showrow.value.values.length > 1 && showrow.value.values[1] !== '') {
    if (+showrow.value.values[0] > +showrow.value.values[1]) {
      showrow.value.values[0] = ''
    }
  }
}

const handleBlur2 = () => {
  if (showrow.value.values.length > 1) {
    if (+showrow.value.values[1] < +showrow.value.values[0] && showrow.value.values[0] !== '') {
      showrow.value.values[1] = ''
    }
  }
}
</script>
