<template>
  <el-dialog v-model="showProxy" title="批量修改商户补差比例" width="450px" :close-on-click-modal="false">
    <template #header>
      <span style="color: red; font-weight: bold">批量修改商户补差比例</span>
    </template>
    <el-form label-width="120px">
      <el-form-item label="比例调整为：">
        <el-input-number
          v-model="allRateValue"
          :min="0"
          :max="100"
          :precision="2"
          style="width: 200px"
          placeholder="请输入比例"
        />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
      <el-button @click="showProxy = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { useVModel } from '@vueuse/core'

interface Props {
  visible: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', rate: number): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)

const allRateValue = ref<number>(0)

// 弹框打开时重置
watch(
  () => props.visible,
  (val) => {
    if (val) {
      allRateValue.value = 0
    }
  },
)

const handleConfirm = () => {
  emit('confirm', allRateValue.value)
  showProxy.value = false
}
</script>