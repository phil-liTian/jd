<template>
  <el-dialog v-model="visible" title="批量调整积分抵扣比率，所有SKU商品实付价格和积分同步调整（仅限猫酷公共库商品）" width="500px" :close-on-click-modal="false" @close="handleClose">
    <el-form :model="formData" label-width="140px">
      <el-form-item label="选择需调价渠道：">
        <el-select v-model="formData.channelID" placeholder="请选择" style="width: 100%" @change="handleChannelChange">
          <el-option label="全部" :value="-2" />
          <el-option v-for="item in publicChannels" :key="item.ID" :label="item.Name" :value="item.ID" />
        </el-select>
      </el-form-item>
      <el-form-item label="积分抵扣比率：">
        <el-slider v-model="formData.scale" :min="0" :max="100" :step="1" show-input />
        <div class="tip">0%表示全金额支付，100%表示全积分支付</div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="submitting">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { batchChangePriceAPI, getPriceScaleAPI } from '../api'
import type { ProductChannelModel } from '../etypes'

const props = defineProps<{
  channelList: ProductChannelModel[]
}>()

const emit = defineEmits(['success'])

const visible = ref(false)
const submitting = ref(false)
const formData = ref({
  channelID: -2 as number,
  scale: 0
})

// 批量改积分的渠道列表只包含非集团的渠道
const publicChannels = computed(() =>
  props.channelList.filter(item => !item.GroupID || item.GroupID === 0)
)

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
      scaleType: 1 // Point类型
    })
    if (res?.scale !== undefined) {
      formData.value.scale = res.scale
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
  submitting.value = true
  try {
    const res: any = await batchChangePriceAPI({
      mallID: store.getters.mallId,
      channelID: formData.value.channelID,
      scale: formData.value.scale,
      scaleType: 1 // 1表示积分比例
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
  formData.value = { channelID: -2, scale: 0 }
}

defineExpose({ open })
</script>

<style scoped lang="scss">
.tip {
  text-align: center;
  margin-top: 10px;
  color: #909399;
  font-size: 12px;
}
</style>