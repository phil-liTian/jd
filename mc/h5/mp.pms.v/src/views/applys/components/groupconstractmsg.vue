<template>
  <div class="mg_row_content" v-show="contractList.length">
    <div class="mg_row_head">关联集团合同信息</div>
    <template v-for="(item, index) in contractList" :key="index">
      <div class="mr_list">
        <div class="mr_item">关联集团合同订单编号：<el-button type="text" link @click="goDetail">{{ formData.orderNo }}</el-button>
        </div>
      </div>
      <div class="mr_list">
        <div class="mr_item">集团合同名称：{{ item.contractName }}</div>
        <div class="mr_item">甲方合同主体：{{ item.partyFirstList?.length ? item.partyFirstList.map(m => m.name).join(';') : '暂无' }}</div>
        <div class="mr_item">乙方合同主体：{{ item.partySecondName }}</div>
        <div class="mr_item" style="width: 50%">合同有效期：{{ item.contractStart + '-' + item.contractEnd }}</div>
      </div>
      <div class="mr_list">
        <div class="mr_item">合同包含产品：{{ groupContractProducts.data.map((m: any) => m.prodName).join(',') }}</div>
      </div>
    </template>
  </div>
</template>

<script lang="ts" setup>
import { defineProps, reactive, ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { GetByOrder, GetByOrderId } from "@/api/applys"
const props = defineProps(['formData', 'listType'])
const router = useRouter()
const goDetail = () => {
  let orderType = 1
  let name = 'OrderManage'
  switch (props.listType) {
    case 'maint':
      orderType = 2
      break;
    case 'trial':
      orderType = 4
      break;
    case 'given':
      orderType = 5
      break;
    default:
      orderType = 1
      break;
  }
  const query = { orderType, orderNo: props.formData.orderNo }
  router.push({ name, query })
}
let groupContractProducts = reactive({
  data: [],
  totalCount: 0
})
const getByOrder = async (orderId: any) => {
  if(!orderId) return
  const o: any = await GetByOrder({ orderId, pageSize: 999 })
  if (o.m === 1 && o.d) {
    groupContractProducts.data = o.d?.data?.data || []
    groupContractProducts.totalCount = o.d?.data?.totalCount || 0
  }
}
const contractList = ref([])
const getByOrderId = async (orderId: string) => {
  if(!orderId) return
  const res: any = await GetByOrderId({ orderId })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data || []
    contractList.value = _list
  }
}

onMounted(() => {
  getByOrder(props.formData.orderRelate)
  getByOrderId(props.formData.orderRelate)
})
</script>
