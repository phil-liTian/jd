<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <Ordermsg :formData="formData" pageType="affirm" :listType="listType" />
        <Constractmsg :formData="formData" />
        <Groupconstractmsg :formData="formData" :groupContractProducts="groupContractProducts" :contractList="formData.contractList" :listType="listType" v-if="formData.id" />
        <Affirmtable :formData="formData" :groupContractProducts="groupContractProducts" :listType="listType" v-if="showList" />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { useRoute } from "vue-router";
import { reactive, onMounted, ref } from "vue";
import Ordermsg from "./components/ordermsg.vue"
import Constractmsg from "./components/constractmsg.vue"
import Groupconstractmsg from "./components/groupconstractmsg.vue"
import Affirmtable from './components/affirmtable.vue'
import { GetDetail, GetByOrder, GetByOrderId } from "@/api/applys"

const route = useRoute();
const listType = route.query.d || 'affirm'

const formData = reactive({
  id: '',
  orderType: '',
  signType: 1,
  orderNo: '',
  applyTime: '',
  applyName: '',
  signTime: '',
  contractStart: '',
  contractEnd: '',
  remark: '',
  contractType: 1,
  noContractDesc: '',
  groupids: '',
  orderRelate: 0,
  contractList: []
})

const getDetail = async () => {
  if (!route.query.id) return
  const res: any = await GetDetail({ id: route.query.id })
  if (res.m === 1 && res.d) {
    Object.assign(formData, res.d.data)
    if (formData.id) {
      getByOrder(formData.id)
      getByOrderId(formData.id)
    }
  }
}

let groupContractProducts = reactive({
  data: [],
  totalCount: 0
})
let showList = ref(false)
const getByOrder = async (orderId: any) => {
  const o: any = await GetByOrder({ orderId, pageSize: 9999 })
  if (o.m === 1 && o.d) {
    groupContractProducts.data = o.d?.data?.data || []
    groupContractProducts.totalCount = o.d?.data?.totalCount || 0
  }
  showList.value = true
}
const getByOrderId = async (orderId: string) => {
  const res: any = await GetByOrderId({ orderId })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data || []
    formData.contractList = _list
  }
}

onMounted(() => {
  getDetail()
})
</script>