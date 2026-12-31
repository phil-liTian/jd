<template>
  <el-card  >
    <template #header>
      <span>{{ isReturnOrder ? '退单快递信息' : '订单快递信息' }}</span>
    </template>

    <el-card shadow="never" style="margin-bottom: 16px">
      <el-form label-width="120px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item :label="isReturnOrder ? '退单编号：' : '订单编号：'">
              <span>{{ expressInfo.OrderNo || expressInfo.RefundNo || '-' }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间：">
              <span>{{ formatTime(expressInfo.CreateTime) }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="12">
            <el-form-item label="物流公司：">
              <el-select
                v-model="selectedExpressId"
                placeholder="请选择物流公司"
                style="width: 220px"
                @change="handleExpressChange"
              >
                <el-option
                  v-for="item in expressList"
                  :key="item.Express.ID"
                  :label="item.Express.CompanyName"
                  :value="item.Express.ID"
                />
              </el-select>
              <el-button
                v-if="canSend"
                plain
                size="small"
                type="primary"
                style="margin-left: 8px"
                @click="handleAddExpress"
              >
                添加物流
              </el-button>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="运单号码：">
              <span>{{ expressInfo.ExpressNumber || '-' }}</span>
              <el-button
                v-if="canSend"
                plain
                size="small"
                type="primary"
                style="margin-left: 8px"
                @click="handleUpdateExpress"
              >
                变更
              </el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </el-card>

    <el-card shadow="never">
      <template #header>
        <span>物流跟踪</span>
      </template>
      <el-timeline v-if="expressFollows.length > 0">
        <el-timeline-item
          v-for="(item, index) in expressFollows"
          :key="index"
          :timestamp="formatTime(item.FollowTime)"
          placement="top"
        >
          {{ item.ExpressContext }}
        </el-timeline-item>
      </el-timeline>
      <el-empty v-else description="暂无物流跟踪信息" />
    </el-card>

    <!-- 添加物流弹窗（自行发货：OrderSend 接口） -->
    <el-dialog v-model="addExpressVisible" title="快递发货" width="600px" :close-on-click-modal="false">
      <el-table :data="addExpressForm.list" border style="width: 100%">
        <el-table-column label="物流公司" width="260">
          <template #default="{ row }">
            <el-select v-model="row.ExpressCompanyID" placeholder="请选择物流公司" style="width: 100%" filterable>
              <el-option :value="0" label="请选择" />
              <el-option
                v-for="company in expressCompanies"
                :key="company.ID"
                :label="company.CompanyName"
                :value="company.ID"
              />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="快递单号">
          <template #default="{ row }">
            <el-input v-model="row.ExpressNo" placeholder="请输入快递单号" />
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <el-button @click="addExpressVisible = false">关闭</el-button>
        <el-button type="primary" :loading="submitting" @click="submitAddExpress">确定</el-button>
      </template>
    </el-dialog>

    <!-- 变更物流弹窗（UpdateExpress 接口） -->
    <el-dialog v-model="updateExpressVisible" title="变更物流信息" width="500px" :close-on-click-modal="false">
      <el-form :model="updateExpressForm" label-width="100px">
        <el-form-item label="物流公司" required>
          <el-select
            v-model="updateExpressForm.ExpressCompanyID"
            placeholder="请选择物流公司"
            style="width: 100%"
            filterable
          >
            <el-option :value="0" label="请选择" />
            <el-option
              v-for="company in expressCompanies"
              :key="company.ID"
              :label="company.CompanyName"
              :value="company.ID"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="快递单号" required>
          <el-input v-model="updateExpressForm.ExpressNo" placeholder="请输入快递单号" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="updateExpressVisible = false">关闭</el-button>
        <el-button type="primary" :loading="submitting" @click="submitUpdateExpress">确定</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import * as api from '../api'
import type { ExpressInfo, ExpressFollow } from '../etypes'

defineOptions({ name: 'OrderExpress' })

const route = useRoute()

const orderId = computed(() => Number(route.query.orderID || route.query.orderId || 0))
const mallId = computed(() => Number(route.query.mallId || route.query.mallID || 0))
const shopId = computed(() => Number(route.query.shopID || route.query.shopId || 0))
const returnOrderId = computed(() => Number(route.query.returnOrderId || route.query.returnOrderID || 0))
const isReturnOrder = computed(() => returnOrderId.value > 0)

const expressInfo = ref<ExpressInfo>({
  ID: 0,
  OrderID: 0,
  ReturnOrderID: 0,
  OrderNo: '',
  RefundNo: '',
  CompanyName: '',
  ExpressNumber: '',
  CreateTime: ''
})

const expressFollows = ref<ExpressFollow[]>([])
const expressList = ref<any[]>([])
const expressCompanies = ref<any[]>([])
const selectedExpressId = ref(0)
const orderInfo = ref<any>(null)

const addExpressVisible = ref(false)
const updateExpressVisible = ref(false)
const submitting = ref(false)

const addExpressForm = ref({
  list: Array.from({ length: 5 }, () => ({ ExpressCompanyID: 0, ExpressNo: '' }))
})

const updateExpressForm = ref({
  ExpressCompanyID: 0,
  ExpressNo: '',
  OldExpressID: 0
})

// 对应原始条件：OrderStatus==Send(4) && !isReturnOrder && ProductSource3TP 不是 JD/JDCPT/JDWorldwide
const canSend = computed(() => {
  if (isReturnOrder.value) return false
  if (!orderInfo.value) return false
  const status = orderInfo.value.OrderStatus
  if (status !== 4) return false
  const src = orderInfo.value.ProductSource3TP
  if ([3, 5, 9].includes(src)) return false  // JD=3, JDCPT=5, JDWorldwide=9
  return true
})

const formatTime = (time: string) => {
  if (!time) return '-'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const handleExpressChange = async (expressId: number) => {
  await fetchExpressInfo(expressId)
}

const handleAddExpress = () => {
  addExpressForm.value.list = Array.from({ length: 5 }, () => ({ ExpressCompanyID: 0, ExpressNo: '' }))
  addExpressVisible.value = true
}

const handleUpdateExpress = () => {
  const currentCompany = expressCompanies.value.find(
    (c: any) => c.CompanyName === expressInfo.value.CompanyName
  )
  updateExpressForm.value = {
    ExpressCompanyID: currentCompany?.ID || 0,
    ExpressNo: expressInfo.value.ExpressNumber || '',
    OldExpressID: expressInfo.value.ID
  }
  updateExpressVisible.value = true
}

// 添加物流 → 走 OrderSend 接口（OrderUpdate 结构）
const submitAddExpress = async () => {
  const hasIncomplete = addExpressForm.value.list.some(
    (item) =>
      (item.ExpressCompanyID !== 0 && !item.ExpressNo.trim()) ||
      (item.ExpressCompanyID === 0 && !!item.ExpressNo.trim())
  )
  if (hasIncomplete) {
    ElMessage.warning('请完善物流信息，快递公司和快递单号需成对填写')
    return
  }
  const validList = addExpressForm.value.list.filter(
    (item) => item.ExpressCompanyID !== 0 && !!item.ExpressNo.trim()
  )
  if (validList.length === 0) {
    ElMessage.warning('请至少填写一个快递单号信息')
    return
  }
  try {
    submitting.value = true
    const res: any = await api.OrderSendAPI({
      OrderID: orderId.value,
      MallID: mallId.value,
      OrderSend: validList.map((item) => ({
        ExpressCompanyID: item.ExpressCompanyID,
        ExpressNo: item.ExpressNo.trim()
      }))
    })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      addExpressVisible.value = false
      fetchExpressInfo()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch {
    ElMessage.error('保存失败，请重试')
  } finally {
    submitting.value = false
  }
}

// 变更物流 → 走 OrderUpdateExpress 接口
const submitUpdateExpress = async () => {
  if (!updateExpressForm.value.ExpressNo.trim()) {
    ElMessage.warning('请填写快递单号')
    return
  }
  if (updateExpressForm.value.ExpressCompanyID === 0) {
    ElMessage.warning('请选择物流公司')
    return
  }
  try {
    submitting.value = true
    const res: any = await api.OrderUpdateExpressAPI({
      OrderID: orderId.value,
      MallID: mallId.value,
      OldExpressID: updateExpressForm.value.OldExpressID,
      NewOrderSend: {
        ExpressCompanyID: updateExpressForm.value.ExpressCompanyID,
        ExpressNo: updateExpressForm.value.ExpressNo.trim()
      }
    })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      updateExpressVisible.value = false
      fetchExpressInfo()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch {
    ElMessage.error('保存失败，请重试')
  } finally {
    submitting.value = false
  }
}

// 获取物流信息，GET 接口：mallID, orderID, returnOrderID
const fetchExpressInfo = async (expressId?: number) => {
  try {
    const params: any = {
      mallID: mallId.value,
      orderID: orderId.value,
      returnOrderID: returnOrderId.value
    }
    if (expressId) params.expressID = expressId

    const res: any = await api.OrderGetOrderExpressAPI(params)
    if (res.Code === 1 && res.Data) {
      const data = res.Data
      // 默认显示第一条，或指定 expressId 的那条
      let target = data.OrderExpressModelList?.[0]
      if (expressId && data.OrderExpressModelList) {
        const found = data.OrderExpressModelList.find((m: any) => m.Express.ID === expressId)
        if (found) target = found
      }
      if (target) {
        expressInfo.value = target.Express
        expressFollows.value = target.ExpressFollows || []
      }
      expressList.value = data.OrderExpressModelList || []
      selectedExpressId.value = expressInfo.value.ID || 0
      if (data.Order) orderInfo.value = data.Order
    } else {
      ElMessage.error(res.Message || '获取物流信息失败')
    }
  } catch {
    ElMessage.error('获取物流信息失败')
  }
}

// 获取快递公司列表
const fetchExpressCompanies = async () => {
  try {
    const res: any = await api.OrderGetExpressCompanysAPI()
    if (res.Code === 1) {
      expressCompanies.value = res.Data || []
    }
  } catch {
    console.error('获取快递公司失败')
  }
}

onMounted(() => {
  if (orderId.value) {
    fetchExpressInfo()
    fetchExpressCompanies()
  }
})
</script>
