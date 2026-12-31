<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="orderType">
          <el-tab-pane :name="1" label="首签订单">
            <initialOrder :dataList="dataList"></initialOrder>
          </el-tab-pane>
          <el-tab-pane :name="2" label="维保订单">
            <maintenanceOrder :dataList="dataList"></maintenanceOrder>
          </el-tab-pane>
          <el-tab-pane :name="3" label="延期订单">
            <deferOrder :dataList="dataList"></deferOrder>
          </el-tab-pane>
          <el-tab-pane :name="4" label="试用订单">
            <trialOrder :dataList="dataList"></trialOrder>
          </el-tab-pane>
          <el-tab-pane :name="5" label="赠送订单">
            <presentOrder :dataList="dataList"></presentOrder>
          </el-tab-pane>
          <el-tab-pane :name="6" label="在线订单">
            <onlineOrder :dataList="dataList"></onlineOrder>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import initialOrder from './components/initialOrder.vue'
import maintenanceOrder from './components/maintenanceOrder.vue'
import deferOrder from './components/deferOrder.vue'
import trialOrder from './components/trialOrder.vue'
import presentOrder from './components/presentOrder.vue'
import onlineOrder from './components/onlineOrder.vue'
import { getMallList, getGroupList, getProjectList, getBasicData, getCmsUserList } from '@/api/service/index'
import { getProductBirList } from '@/api/order/product'
import { ref, reactive, onBeforeMount, onActivated } from 'vue'
import { useRoute } from 'vue-router'
const router = useRoute()
const orderType = ref(1)
const dataList = reactive({
  mallList: [],
  groupList: [],
  projectList: [],
  signAreaList: [],
  optAreaList: [],
  productBirList: [],
  cmsUserList: [],
})

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.mallList = result.map((item: any) => {
      return {
        value: item.id + '',
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

// 获取商场数据
const getGroupData = async () => {
  const res: any = await getGroupList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.groupList = result.map((item: any) => {
      return {
        value: item.id + '',
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

// 获取BI数据
const getProjectData = async () => {
  const res: any = await getProjectList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.projectList = result.map((item: any) => {
      return {
        value: item.id + '',
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

// 获取区域数据
const getMultipleData = async () => {
  const res: any = await getBasicData({ code: '1' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.signAreaList = result.map((item: any) => {
      return {
        SignAreaID: item.code,
        Name: item.name,
      }
    })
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
  const res: any = await getProductBirList({})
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

onBeforeMount(() => {
  // 初始进入后加载数据
  getMallData()
  getGroupData()
  getProjectData()
  getMultipleData()
  getProductBirData()
  getCmsList()
})
onActivated(() => {
  orderType.value = router.query.orderType ? Number(router.query.orderType) : 1
})
</script>
<style scoped lang="scss">
:deep(.timepicker .el-form-item__content){
  display:inline!important;
}
</style>
