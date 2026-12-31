<template>
  <jt-page class="lost-register" title="清算主体管理">
    <jt-form
      v-model:value="formData"
      cancelText="重置"
      :action-col-options="{
        span: 4,
      }"
      :row-props="{
        gutter: 30,
      }"
      :col-props="{
        span: 8,
      }"
      :form-items="searchFormItems"
      @submit="onSearch"
    />
    <jt-table ref="tableRef" :transform-data-source="onDataSourceTransform" :transform-params="getParams" :columns="columns" :api="http.requestGetTlementUnitList" @btn-click="tableClick">
      <template #slot-shops="{ row }">
        <span :style="{ color: row?.shops?.length > 0 ? '#409eff' : '', cursor: 'pointer' }" @click="shopDialog(row)">{{ row?.shops?.length || '/' }}</span>
      </template>
      <template #toolbar>
        <jt-button authCode="SettlementUnitAdd" type="primary" plain round @click="add"> 新增清算主体 </jt-button>
      </template>
    </jt-table>
  </jt-page>
  <add-data v-model="show" :currentData="currentData" @onSubmitAfter="onSubmitAfter"></add-data>
  <shop-info v-model="shopShow" :itemInfo="itemInfo"></shop-info>
</template>
<script setup lang="ts">
import http from '@/api/liquidation'
import shopInfo from '../components/shopInfo/index.vue'
import { useSearchFormItems, initColumns, type DataType } from './options'
import addData from '../components/addData/index.vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import JtTable from '@/components/hbjt-base/jt-table/src/index.vue'
import type { TlementUnitListResp } from '@/api/types/liquidation'
import { resetGenerate } from '../../liquidationData/components/utils'
const $route = useRoute()
const searchFormItems = ref()
const show = ref(false)
const formData = ref({})
const shopShow = ref(false)
const itemInfo = ref<Partial<TlementUnitListResp>>({})
const tableRef = ref<InstanceType<typeof JtTable> | null>(null)
const raw = {
  shopIds: [],
  unitName: '',
  settlementDay: '',
  bonusCommission: '',
  zipPwd: '',
  id: '',
  unitType: 2,
}
const {projectId } = $route.query
const currentData = ref<DataType>({ ...raw })
const onSearch = () => {
  tableRef.value?.fetchData()
}
const getParams = () => {
  return {
    ...formData.value,
    projectId,
  }
}
const add = (type: string, item?: DataType | TlementUnitListResp) => {
  if (!type) {
    currentData.value = { ...raw }
  } else {
    currentData.value = { ...item } as DataType
  }
  show.value = true
}
// 删除
const delData = (id: string | number) => {
  resetGenerate('确认删除？', async () => {
    await http.requestDelSettlementUnit({ id })
    ElMessage.success('删除成功')
    tableRef.value?.fetchData()
  })
}
const columns = computed(() => {
  return initColumns()
})

const onSubmitAfter = (text) => {
  tableRef.value?.fetchData()
  ElMessage.success(text + '成功')
}
const onDataSourceTransform = (data) => {
  return data.map((item) => {
    return {
      ...item,
      showBtns: ['update', item.unitType === 2 ? 'del' : ''],
    }
  })
}
const tableClick = ({ item, row }) => {
  if (item.code === 'update') {
    // 查看详情
    add('update', row)
  } else {
    // 删除
    delData(row.id)
  }
}
// 获取商户列表下拉
const getShopListSelect = async () => {
  let res = await http.requestGetShopSelectList({
    projectId: $route.query.projectId as string,
  })
  let shopOptions = res.map((item) => {
    return {
      label: item.name,
      value: item.id,
    }
  })
  shopOptions.unshift({
    label: '全部',
    value: '',
  })
  const options = await getliquidationList()
  searchFormItems.value = useSearchFormItems(shopOptions,options)
}
const shopDialog = (item) => {
  if (item.shopIds.length === 0) return
  shopShow.value = true
  itemInfo.value = item
}
// 清算主体下拉
const getliquidationList = async () => {
  const list = await http.requestGetTlementUnitSelect({ projectId: projectId as string })
  const data  = list.map((item) => {
    return {
      label: item.unitName,
      value: item.unitName,
    }
  })
  data.unshift({
    label: '全部',
    value: '',
  })
  return data
}
onMounted(() => {
  getShopListSelect()
})
</script>
