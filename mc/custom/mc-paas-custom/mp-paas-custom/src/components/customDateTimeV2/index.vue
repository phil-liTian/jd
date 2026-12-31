<template>
  <div>
    <el-date-picker
      v-if="useTime"
      :value-format="cFormat"
      v-model="datebeginend"
      @change="datetimeChange"
      :type="cType"
      range-separator="至"
      start-placeholder="开始日期"
      end-placeholder="结束日期"
      style="width:100%"
      :disabled="disabled"
      :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]">
    </el-date-picker>

    <el-date-picker
      v-else
      v-model="datebeginend"
      value-format="YYYY-MM-DD"
      @change="datetimeChange"
      type="daterange"
      range-separator="至"
      start-placeholder="开始日期"
      end-placeholder="结束日期"
      style="width:100%"
      :disabled="disabled">
    </el-date-picker>
  </div>
</template>

<script setup>
import { ref, computed, watch, defineProps, defineExpose, defineEmits, defineOptions } from 'vue'

// 定义组件选项
defineOptions({
  name: 'CustomDateTime'
})

// 定义 emits
const emit = defineEmits(['update:modelValue'])

// 定义 props
const props = defineProps({
  modelValue: {
    type: Object,
    default: () => ({})
  },
  beginKey: {
    type: String,
    default: 'beginTime'
  },
  endKey: {
    type: String,
    default: 'endTime'
  },
  width: {
    type: Number,
    default: 400
  },
  disabled: {
    type: Boolean,
    default: false
  },
  cType: {
    type: String,
    default: "datetimerange"
  },
  cFormat: {
    type: String,
    default: "YYYY-MM-DD HH:mm:ss"
  },
  useTime: {
    type: Boolean,
    default: true
  }
})

// 响应式数据
const datebeginend = ref(null)

// 计算属性 - 移除副作用
const datebeginendv2 = computed(() => {
  return [props.modelValue[props.beginKey], props.modelValue[props.endKey]]
})

// 监听器 - 更新本地状态
watch(
  () => datebeginendv2.value,
  (newval) => {
    if (props.modelValue[props.beginKey]) {
      datebeginend.value = [props.modelValue[props.beginKey], props.modelValue[props.endKey]]
    } else {
      datebeginend.value = []
    }
  },
  { deep: true, immediate: true }
)

// 更新父组件数据的辅助函数
const updateModelValue = (updates) => {
  const newValue = { ...props.modelValue, ...updates }
  emit('update:modelValue', newValue)
}

// 方法
const datetimeChange = (val) => {
  if (val) {
    if (Array.isArray(val)) {
      if (!props.useTime) {
        updateModelValue({
          [props.beginKey]: val[0] + " 00:00:00",
          [props.endKey]: val[1] + " 23:59:59"
        })
      } else {
        updateModelValue({
          [props.beginKey]: val[0],
          [props.endKey]: val[1]
        })
      }
    } else {
      // val 不是数组的情况，应该清空值
      updateModelValue({
        [props.beginKey]: "",
        [props.endKey]: ""
      })
    }
  } else {
    updateModelValue({
      [props.beginKey]: "",
      [props.endKey]: ""
    })
  }
}

const setVal = (val) => {
  datebeginend.value = val
}

// 暴露方法给父组件
defineExpose({
  setVal
})
</script>

<style scoped lang="scss">
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: auto !important;
}

:deep(.el-date-editor) {
  .el-range-input {
    font-size: 13px;
  }

  .el-range-separator {
    font-size: 13px !important;
    width: 4%;
  }
}
</style>