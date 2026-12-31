<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="orderType">
          <el-tab-pane :name="1" label="付费订单">
            <payOrder :dataList="dataList"></payOrder>
          </el-tab-pane>
          <el-tab-pane :name="2" label="免费订单">
            <freeOrder :dataList="dataList"></freeOrder>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import payOrder from './components/payOrder.vue'
import freeOrder from './components/freeOrder.vue'
import { getBasicData, getCmsUserList } from '@/api/service/index'
import { GetCustomerBirList } from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { ref, reactive, onBeforeMount, onActivated } from 'vue'
import { useRoute } from 'vue-router'
const router = useRoute()
const orderType = ref(1)
const dataList = reactive({
  optAreaList: [],
  productBirList: [],
  cmsUserList: [],
  cmbList: [],
})

// 获取区域数据
const getMultipleData = async () => {
  const res: any = await getBasicData({ code: '1' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.optAreaList = result.map((item: any) => {
      return {
        OptAreaID: item.code,
        Name: item.name,
      }
    })
  }
}

// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    deductionAttribute: 3,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.productBirList = result.map((item: any) => {
      return {
        id: item.id + '',
        prodCode: item.prodCode,
        prodName: item.prodName,
      }
    })
  }
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.cmsUserList = result.map((item: any) => {
      return {
        value: item.id + '',
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      }
    })
  }
}

// 获取客户下拉列表
const getCmbList = async () => {
  const res: any = await GetCustomerBirList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.cmbList = result.map((item: any) => {
      return {
        value: item.id + '',
        label: `[${item.id}]${item.customerName}`,
      }
    })
  }
}

onBeforeMount(() => {
  // 初始进入后加载数据
  getMultipleData()
  getProductBirData()
  getCmsList()
  getCmbList()
})
onActivated(() => {
  orderType.value = router.query.orderType ? Number(router.query.orderType) : 1
})
</script>
<style scoped lang="scss"></style>
