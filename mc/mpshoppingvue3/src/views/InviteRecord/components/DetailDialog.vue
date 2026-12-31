<template>
  <el-dialog
    v-model="showProxy"
    title="邀请好友详情"
    width="50%"
    :close-on-click-modal="false"
  >
    <el-form label-width="120px">
      <el-form-item label="邀请人ID">
        {{ detailInfo?.UID }}
      </el-form-item>
      <el-form-item label="邀请人手机号">
        {{ detailInfo?.Moblie }}
      </el-form-item>
      <el-form-item label="被邀请人ID">
        {{ detailInfo?.InviteeUID }}
      </el-form-item>
      <el-form-item label="被邀请人手机号">
        {{ detailInfo?.InviteeMoblie }}
      </el-form-item>
      <el-divider />
      <el-table :data="detailList.data" stripe style="width: 100%" v-loading="loading">
        <el-table-column prop="OrderNo" label="订单编号" width="180" />
        <el-table-column prop="OrderTime" label="下单时间" width="180">
          <template #default="scope">
            {{ formatTime(scope.row.OrderTime) }}
          </template>
        </el-table-column>
        <el-table-column prop="ProductName" label="商品名称" width="200" show-overflow-tooltip />
        <el-table-column prop="Quantity" label="商品数量" width="120" />
        <el-table-column prop="TotalAmount" label="交易总额（元）" width="150" />
        <el-table-column prop="IsRefund" label="是否退款" width="120">
          <template #default="scope">
            {{ scope.row.IsRefund ? '是' : '否' }}
          </template>
        </el-table-column>
        <el-table-column prop="RefundAmount" label="退款金额（元）" width="150" />
      </el-table>
      <el-empty v-if="!detailList.data || detailList.data.length === 0" description="暂无数据" />
    </el-form>
    <template #footer>
      <el-button @click="showProxy = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import { getInviteDetail } from '../api'
import type { InviteRecordItem, InviteDetailItem } from '../etypes'
import { useVModel } from '@/utils/common'
interface Props {
  show: boolean
  detailInfo: InviteRecordItem | null
  mallId: number
}

const props = defineProps<Props>()
const emit = defineEmits(['update:show'])

const showProxy = useVModel(props, 'show', emit)

const detailList = ref<any>({
  data: [],
})
const loading = ref(false)

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取详情列表
const getDetailList = async () => {
  if (!props.detailInfo?.ID) return

  loading.value = true
  try {
    const res: any = await getInviteDetail({
      MallID: props.mallId,
      ID: props.detailInfo.ID,
    })
    if (res?.Code === 1) {
      detailList.value.data = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取详情失败')
    }
  } catch (error) {
    ElMessage.error('获取详情失败')
  } finally {
    loading.value = false
  }
}

// 监听弹框显示
watch(showProxy, (newVal) => {
  if (newVal && props.detailInfo) {
    getDetailList()
  }
})
</script>

<style scoped lang="scss"></style>