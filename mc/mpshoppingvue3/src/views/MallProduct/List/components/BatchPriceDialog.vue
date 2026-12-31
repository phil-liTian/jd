<template>
  <el-dialog v-model="visible" title="批量按比率调整公共库商品销售价（仅限猫酷公共商品库商品）" width="500px" :close-on-click-modal="false" @close="handleClose">
    <el-form :model="formData" label-width="140px">
      <el-form-item label="选择需调价渠道：">
        <el-select v-model="formData.channelID" placeholder="请选择" style="width: 100%" @change="handleChannelChange">
          <el-option label="全部" :value="-2" />
          <el-option v-for="item in channelList" :key="item.ID" :label="item.Name" :value="item.ID" />
        </el-select>
      </el-form-item>
      <el-form-item label="调整方式：">
        <el-radio-group v-model="formData.adjustType">
          <el-radio :value="1">上调</el-radio>
          <el-radio :value="-1">下调</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="调整比例：">
        <el-input-number v-model="formData.scaleValue" :min="0" :max="1000" :step="1" style="width: 200px" />
        <span style="margin-left: 8px">%</span>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="submitting">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { batchChangePriceAPI, getPriceScaleAPI } from '../api'
import type { ProductChannelModel } from '../etypes'

defineProps<{
  channelList: ProductChannelModel[]
}>()

const emit = defineEmits(['success'])

const visible = ref(false)
const submitting = ref(false)
const formData = ref({
  channelID: -2 as number,
  adjustType: 1 as 1 | -1,
  scaleValue: 0
})

const open = async () => {
  visible.value = true
  // 加载上次设置的比例默认值
  await loadDefaultScale(formData.value.channelID)
}

// 加载指定渠道的默认比例
const loadDefaultScale = async (channelID: number) => {
  try {
    const res: any = await getPriceScaleAPI({
      mallID: store.getters.mallId,
      channelID,
      scaleType: 2 // SumPrice类型
    })
    if (res?.scale !== undefined) {
      const scaleVal = res.scale
      formData.value.scaleValue = Math.abs(scaleVal)
      formData.value.adjustType = scaleVal < 0 ? -1 : 1
    }
  } catch {
    // 忽略加载失败
  }
}

// 渠道变更时重新加载默认比例
const handleChannelChange = (val: number) => {
  loadDefaultScale(val)
}

const handleConfirm = async () => {
  // 计算实际scale = 输入值 * 调整方向
  const scale = formData.value.scaleValue * formData.value.adjustType

  // 验证逻辑与原始JS一致
  if (scale <= -100) {
    ElMessage.warning('下调不能设置为100%及以上')
    return
  }
  if (scale > 1000) {
    ElMessage.warning('上调不能超过1000%')
    return
  }

  submitting.value = true
  try {
    const res: any = await batchChangePriceAPI({
      mallID: store.getters.mallId,
      channelID: formData.value.channelID,
      scale,
      scaleType: 2 // 2表示价格比例
    })
    if (res?.Code === 1) {
      ElMessage.success(`批量改价完成，共修改了公共商品"${res.Data}"个，规格共"${res.Data2}"个`)
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch {
    ElMessage.error('操作失败')
  } finally {
    submitting.value = false
  }
}

const handleClose = () => {
  visible.value = false
  formData.value = { channelID: -2, adjustType: 1, scaleValue: 0 }
}

defineExpose({ open })
</script>

<style scoped lang="scss">
</style>