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
          <el-tab-pane :name="4" label="试用订单">
            <trialOrder :dataList="dataList"></trialOrder>
          </el-tab-pane>
          <el-tab-pane :name="5" label="赠送订单">
            <presentOrder :dataList="dataList"></presentOrder>
          </el-tab-pane>
          <el-tab-pane :name="2" label="补缴订单">
            <repairOrder :dataList="dataList"></repairOrder>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import payOrder from '../components/payOrder.vue'
import trialOrder from '../components/trialOrder.vue'
import presentOrder from '../components/presentOrder.vue'
import repairOrder from '../components/repairOrder.vue'
import { getMallList, getGroupList, getProjectList, getCmsUserList, getBriList, getBasicData } from '@/api/service/index'
import { ref, reactive, onBeforeMount, onActivated } from 'vue'
import { useRoute } from 'vue-router'
const router = useRoute()
const orderType = ref(1)
const dataList = reactive({
  mallList: [],
  signAreaList: [],
  optAreaList: [],
  partyFirstList: [],
  partySecondList: [],
  cmsUserList: [],
})

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.mallList = result.map((item: any) => {
      return {
        value: item.id,
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}
// 获取甲方数据
const getPartyFirstList = async () => {
  const res: any = await getBriList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.partyFirstList = result.map((item: any) => {
      return {
        PartyFirstID: item.id,
        Name: item.name,
      }
    })
  }
}

// 获取乙方数据
const getPartySecondList = async () => {
  const res: any = await getBasicData({ code: '29' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.partySecondList = result.map((item: any) => {
      return {
        PartySecondID: item.code,
        Name: item.name,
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
  getMultipleData()
  getPartyFirstList()
  getPartySecondList()
  getCmsList()
})

onActivated(() => {
  orderType.value = router.query.orderType ? Number(router.query.orderType) : 1
})
</script>
<style scoped lang="scss"></style>
