<template>
  <div>
    <el-date-picker v-model="datebeginend" value-format="YYYY-MM-DD" @change="datetimeChange"> </el-date-picker>
    <el-input v-model="time" @input="timeInput" @focus="timeFocus" ref="inputElement"></el-input>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { useAttrs } from 'vue'

const props = defineProps({
  modelValue: {
    type: String,
    default: null,
  },
})

const attrs = useAttrs()

const emit = defineEmits(['update:modelValue'])

const datebeginend = ref([])
let time = ref('')

const timeInput = (val) => {
  if (!val) {
    time.value = ':mm:ss'
  }
}

const timeFocus = (val) => {
  if (!time.value) {
    time.value = 'hh:mm:ss'
  }
}
const datetimeChange = (val) => {
  console.log(props, 'props')
  if (val) {
    if (Array.isArray(val)) {
      if (props.cFormat == 'YYYY-MM-DD') {
        if (val[0]) {
          props.modelValue[props.beginKey] = val[0] + ' 00:00:00'
        }
        if (val[1]) {
          props.modelValue[props.endKey] = val[1] + ' 00:00:00'
        }
      }
    } else {
      props.modelValue[props.beginKey] = val
      props.modelValue[props.endKey] = val
    }
  } else {
    props.modelValue[props.beginKey] = null
    props.modelValue[props.endKey] = null
  }
  emit('update:modelValue', props.modelValue)
}

onMounted(() => {
  if (props.modelValue && props.beginKey && props.endKey) {
    datetimeChange([props.modelValue[props.beginKey], props.modelValue[props.endKey]])
  }
})
</script>

<style scoped lang="scss">
::v-deep .el-picker_custom {
  .el-picker-panel__body {
    height: 150px;
  }

  .el-range-separator {
    font-size: 13px !important;
    width: 4%;
  }
}
</style>
