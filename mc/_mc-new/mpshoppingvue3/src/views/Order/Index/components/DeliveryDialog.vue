<template>
  <el-dialog
    v-model="visibleProxy"
    title="常规物流发货"
    width="900px"
    :close-on-click-modal="false"
  >
    <el-tabs v-model="activeTab">
      <el-tab-pane label="线上发货" name="online">
        <el-form :model="onlineForm" label-width="150px">
          <el-form-item label="快递公司：" required>
            <el-select v-model="onlineForm.deliveryId" placeholder="请选择" style="width: 400px" @change="handleDeliveryChange">
              <el-option label="请选择" value="" />
              <el-option v-for="company in deliveryCompanyList" :key="company.DeliveryId" :label="company.DeliveryName" :value="company.DeliveryId" />
            </el-select>
          </el-form-item>
          <el-form-item label="服务类型：" required>
            <el-select v-model="onlineForm.serviceType" placeholder="请选择" style="width: 400px">
              <el-option label="请选择" :value="0" />
              <el-option v-for="item in serviceTypeList" :key="item.Type" :label="item.Name" :value="item.Type" />
            </el-select>
          </el-form-item>
          <el-form-item label="预约上门取件时间：" required>
            <el-date-picker
              v-model="onlineForm.preTime"
              type="datetime"
              placeholder="预约上门取件时间"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              style="width: 400px"
            />
          </el-form-item>
          <el-form-item label="预约上门取件地址：" required>
            <el-select v-model="onlineForm.preAddressId" placeholder="请选择" style="width: 400px" @change="handleAddressChange">
              <el-option label="请选择" :value="0" />
              <el-option v-for="addr in addressList" :key="addr.ID" :label="(addr.Province || '') + (addr.City || '') + (addr.District || '') + (addr.Address || '')" :value="addr.ID" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button icon="Setting" size="small" type="primary" :underline="false" @click="handleGoToAddress"> 去配置 </el-button>
            <el-button icon="RefreshLeft" size="small" type="primary" :underline="false" @click="handleRefreshAddress"> 刷新 </el-button>
          </el-form-item>
          <el-form-item label="发件人姓名：" required>
            <el-input v-model="onlineForm.fromUser" placeholder="发件人姓名" style="width: 400px" />
          </el-form-item>
          <el-form-item label="发件人手机号：" required>
            <el-input v-model="onlineForm.fromMobile" placeholder="发件人手机号" style="width: 400px" />
          </el-form-item>
          <el-form-item label="包裹数：" required>
            <el-input-number v-model="onlineForm.pakages" :min="1" placeholder="包裹数" style="width: 200px" />
            <span>件</span>
          </el-form-item>
          <el-form-item label="货物总重量：" required>
            <el-input-number v-model="onlineForm.weight" :min="0" placeholder="货物总重量" style="width: 200px" />
            <span>kg</span>
          </el-form-item>
          <el-form-item label="货物长度：" required>
            <el-input-number v-model="onlineForm.length" placeholder="货物长度" style="width: 150px" />
            <span>cm</span>
          </el-form-item>
          <el-form-item label="宽度：" required>
            <el-input-number v-model="onlineForm.width" placeholder="宽度" style="width: 150px" />
            <span>cm</span>
          </el-form-item>
          <el-form-item label="高度：" required>
            <el-input-number v-model="onlineForm.height" placeholder="高度" style="width: 150px" />
            <span>cm</span>
          </el-form-item>
          <el-form-item label="是否保价：">
            <el-radio-group v-model="onlineForm.insured">
              <el-radio :label="1">是</el-radio>
              <el-radio :label="2">否</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="保价金额：" v-if="onlineForm.insured === 1">
            <el-input-number v-model="onlineForm.insuredPrice" placeholder="保价金额" style="width: 200px" />
            <span>元</span>
          </el-form-item>
        </el-form>
      </el-tab-pane>
      <el-tab-pane label="自行发货" name="offline">
        <el-table :data="offlineForm.expressList" border style="width: 100%">
          <el-table-column label="物流公司" width="200">
            <template #default="{ row }">
              <el-select v-model="row.expressCompanyId" placeholder="请选择">
                <el-option label="请选择" :value="0" />
                <el-option v-for="company in expressCompanies" :key="company.ID" :label="company.CompanyName" :value="company.ID" />
              </el-select>
            </template>
          </el-table-column>
          <el-table-column label="快递单号">
            <template #default="{ row }">
              <el-input v-model="row.expressNumber" placeholder="请输入快运单号" />
            </template>
          </el-table-column>
        </el-table>
      </el-tab-pane>
    </el-tabs>
    <template #footer>
      <el-button type="primary" @click="handleSubmit">确定</el-button>
      <el-button @click="handleCancel">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as api from '../../api'

interface Props {
  visible: boolean
  orderId: number
  mallId: number
  shopId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()
const visibleProxy = useVModel(props, 'visible', emit)
const router = useRouter()

const activeTab = ref('online')

// 线上发货 - 快递公司列表（含服务类型）
const deliveryCompanyList = ref<any[]>([])
// 自行发货 - 普通快递公司列表
const expressCompanies = ref<any[]>([])
const addressList = ref<any[]>([])

// 根据选中的快递公司，动态计算服务类型列表
const serviceTypeList = computed(() => {
  if (!onlineForm.deliveryId) return []
  const company = deliveryCompanyList.value.find(
    (c: any) => c.DeliveryId === onlineForm.deliveryId
  )
  return company?.ServiceTypeList || []
})

const onlineForm = reactive({
  orderId: props.orderId,
  deliveryId: '' as string | number,
  expressCompanyId: 0,
  serviceType: 0,
  preTime: '',
  preAddressId: 0,
  fromUser: '',
  fromMobile: '',
  pakages: 1,
  weight: 0,
  length: 0,
  width: 0,
  height: 0,
  insured: 2,
  insuredPrice: 0
})

const offlineForm = reactive({
  orderId: props.orderId,
  expressList: Array.from({ length: 5 }, () => ({
    expressCompanyId: 0,
    expressNumber: ''
  }))
})

// 快递公司变更时，重置服务类型
const handleDeliveryChange = () => {
  onlineForm.serviceType = 0
}

// 地址变更时，自动填写联系人信息
const handleAddressChange = (addressId: number) => {
  const addr = addressList.value.find((a: any) => a.ID === addressId)
  if (addr) {
    onlineForm.fromUser = addr.Contact || ''
    onlineForm.fromMobile = addr.Mobile || ''
  }
}

// 获取线上发货信息（含快递公司及服务类型）
const getOrderOnlieDelivery = async () => {
  try {
    const res: any = await api.OrderGetOrderOnlieDeliveryAPI({
      MallID: props.mallId,
      ShopID: props.shopId,
      OrderID: props.orderId
    })
    if (res.Code === 1 && res.Data) {
      deliveryCompanyList.value = res.Data.WxDeliveryCompanyList || []
      // 如果有历史线上发货记录，回填表单
      const delivery = res.Data.OrderOnlieDelivery
      if (delivery) {
        onlineForm.deliveryId = delivery.DeliveryID || ''
        onlineForm.serviceType = delivery.ServiceType || 0
        onlineForm.preTime = delivery.PreTime || ''
        onlineForm.preAddressId = delivery.ShopAddressID || 0
        onlineForm.fromUser = delivery.FromUser || ''
        onlineForm.fromMobile = delivery.FromMobile || ''
        onlineForm.pakages = delivery.Pakages || 1
        onlineForm.weight = delivery.Weight || 0
        onlineForm.length = delivery.Length || 0
        onlineForm.width = delivery.Width || 0
        onlineForm.height = delivery.Height || 0
        onlineForm.insured = delivery.Insured ? 1 : 2
        onlineForm.insuredPrice = delivery.InsuredPrice || 0
      }
      // 如果不能线上发货，自动切到自行发货
      if (!res.Data.CanOnlineDelivery) {
        activeTab.value = 'offline'
      }
    }
  } catch (error) {
    console.error('获取线上发货信息失败:', error)
  }
}

const getExpressCompanies = async () => {
  try {
    const res: any = await api.OrderGetExpressCompanysAPI()
    if (res.Code === 1) {
      expressCompanies.value = res.Data || []
    }
  } catch (error) {
    console.error('获取物流公司失败:', error)
  }
}

const getShopAddress = async () => {
  if (!props.shopId) return
  try {
    const res: any = await api.OrderGetShopAddressAPI({ MallID: props.mallId, ShopID: props.shopId, PageSize: 100 })
    if (res.Code === 1) {
      addressList.value = res.Data?.ShopAddressList || []
    }
  } catch (error) {
    console.error('获取商户地址失败:', error)
  }
}

const handleGoToAddress = () => {
  const route = router.resolve({
    name: 'ShopAddress-Index',
    query: { mallId: props.mallId, shopId: props.shopId }
  })
  window.open(route.href, '_blank')
}

const handleRefreshAddress = () => {
  getShopAddress()
}

const handleSubmit = async () => {
  try {
    if (activeTab.value === 'online') {
      // 获取选中快递公司名称和服务类型名称
      const selectedCompany = deliveryCompanyList.value.find(
        (c: any) => c.DeliveryId === onlineForm.deliveryId
      )
      const selectedService = selectedCompany?.ServiceTypeList?.find(
        (s: any) => s.Type === onlineForm.serviceType
      )

      const res: any = await api.OrderShopDeliveryAPI({
        OrderID: props.orderId,
        MallID: props.mallId,
        ShopID: props.shopId,
        DeliveryID: onlineForm.deliveryId,
        DeliveryCompany: selectedCompany?.DeliveryName || '',
        ServiceType: onlineForm.serviceType,
        ServiceName: selectedService?.Name || '',
        PreTime: onlineForm.preTime,
        ShopAddressID: onlineForm.preAddressId,
        FromUser: onlineForm.fromUser,
        FromMobile: onlineForm.fromMobile,
        Pakages: onlineForm.pakages,
        Weight: onlineForm.weight,
        Length: onlineForm.length,
        Width: onlineForm.width,
        Height: onlineForm.height,
        Insured: onlineForm.insured,
        InsuredPrice: onlineForm.insuredPrice
      })

      if (res.Code === 1) {
        ElMessage.success('发货成功')
        emit('update:visible', false)
        emit('refresh')
      } else {
        ElMessage.error(res.Message || '发货失败')
      }
    } else if (activeTab.value === 'offline') {
      // 自行发货：过滤出已填写的快递信息
      const ExpressList = offlineForm.expressList
        .filter((item) => item.expressCompanyId !== 0 && item.expressNumber.trim() !== '')
        .map((item) => ({
          ExpressCompanyID: item.expressCompanyId,
          ExpressNumber: item.expressNumber.trim()
        }))

      // 校验：快递公司和单号必须成对填写
      const hasIncomplete = offlineForm.expressList.some(
        (item) =>
          (item.expressCompanyId !== 0 && item.expressNumber.trim() === '') ||
          (item.expressCompanyId === 0 && item.expressNumber.trim() !== '')
      )
      if (hasIncomplete) {
        ElMessage.warning('请完善物流信息，快递公司和快递单号需成对填写')
        return
      }

      if (ExpressList.length === 0) {
        ElMessage.warning('请至少填写一个快递单号信息')
        return
      }

      const res: any = await api.OrderSendAPI({
        OrderID: props.orderId,
        MallID: props.mallId,
        OrderSend: ExpressList.map((item: any) => ({
          ExpressCompanyID: item.ExpressCompanyID,
          ExpressNo: item.ExpressNumber
        }))
      })

      if (res.Code === 1) {
        ElMessage.success('发货成功')
        emit('update:visible', false)
        emit('refresh')
      } else {
        ElMessage.error(res.Message || '发货失败')
      }
    }
  } catch (error: any) {
    ElMessage.error(error.message || '发货失败')
  }
}

const handleCancel = () => {
  emit('update:visible', false)
}

watch(() => props.visible, (val) => {
  if (val) {
    getOrderOnlieDelivery()
    getExpressCompanies()
    getShopAddress()
  }
})
</script>

<style scoped lang="scss">
:deep(.el-dialog__body) {
  max-height: 70vh;
  overflow-y: auto;
}
</style>