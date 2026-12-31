<template>
  <jt-page class="lost-register" title="积分清算单">
    <jt-form v-model:value="formData" cancelText="重置" :action-col-options="{ span: 4, push: 0 }" :row-props="{ gutter: 30 }" :col-props="{ span: 8 }" :form-items="searchFormItems" @submit="onSearch">
      <template #slot-time1>
        <el-date-picker
          v-model="searchTime1"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          :default-time="defaultTime"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </template>
      <template #slot-time2>
        <el-date-picker
          v-model="searchTime2"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
          :default-time="defaultTime"
        />
      </template>
    </jt-form>
    <jt-table ref="tableRef" :transform-params="getParams" :transform-data-source="onDataSourceTransform" :columns="columns" :api="http.requestGetSettlementList" @btn-click="tableClick">
      <template #slot-exportType="{ row }">
        <span :style="{ color: statusMap[row.exportType]?.color }">{{ statusMap[row.exportType]?.text }}</span>
      </template>
    </jt-table>
    <unload v-model="show" :unloadList="unloadList" :currentData="currentData" mergeFileName="积分"></unload>
  </jt-page>
</template>
<script setup lang="ts">
import http from '@/api/liquidation'
import { useSearchFormItems, columns } from './options'
import type { SettlementListResp, SettlementListSearch } from '@/api/types/liquidation.ts'
import JtTable from '@/components/hbjt-base/jt-table/src/index.vue'
import unload from '../components/unload/index.vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import { resetGenerate } from '../components/utils'
const $route = useRoute()
const searchFormItems = ref()
const show = ref(false)
const currentData = ref<SettlementListResp>({} as SettlementListResp)
const formData = ref<Partial<SettlementListSearch>>({})
const tlementUnitSelect = ref<{ label: string; value: string | number }[]>([])
const {projectId } = $route.query
const unloadList = ref<{ label: string; value: string }[]>([])
const defaultTime = ref<[Date, Date]>([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)])
const tableRef = ref<InstanceType<typeof JtTable> | null>(null)
const statusMap = {
  1: {
    text: '待生成',
    color: '',
  },
  2: {
    text: '生成中',
    color: '',
  },
  3: {
    text: '已生成',
    color: '#63a103',
  },
  4: {
    text: '生成失败',
    color: '#d9001b',
  },
}
const searchTime1 = computed({
  set(v: string[]) {
    if (!v) {
      formData.value.startTime = ''
      formData.value.endTime = ''
      return
    }
    const [s, e] = v
    formData.value.startTime = s
    formData.value.endTime = e
  },
  get() {
    return [formData.value.startTime || '', formData.value.endTime || '']
  },
})
const searchTime2 = computed({
  set(v: string[]) {
    if (!v) {
      formData.value.settlementStartTime = ''
      formData.value.settlementEndTime = ''
      return
    }
    const [s, e] = v
    formData.value.settlementStartTime = s
    formData.value.settlementEndTime = e
  },
  get() {
    return [formData.value.settlementStartTime || '', formData.value.settlementEndTime || '']
  },
})
const onSearch = () => {
  tableRef.value?.fetchData()
}
const getParams = () => {
  return {
    ...formData.value,
    // groupId,
    projectId,
  }
}
const onDataSourceTransform = (data) => {
  return data.map((item) => {
    return {
      ...item,
      startAndEnd: `${item.startTime} - ${item.endTime}`,
      showBtns: [item.exportType == 3 ? 'upload' : '', item.exportType == 4 || item.exportType == 3 ? 'reset' : ''],
    }
  })
}
const tableClick = ({ item, row }) => {
  if (item.code === 'upload') {
    // 下载
    const { settlementCommissionUrl, settlementDetailsUrl, settlementSingleUrl } = row
    unloadList.value = [
      { label: '积分清算单', value: settlementSingleUrl },
      { label: '积分清算明细表', value: settlementDetailsUrl },
      { label: '手续费明细表', value: settlementCommissionUrl },
    ]
    show.value = true
    currentData.value = row
  } else {
    // 重新生成
    open(row.id)
  }
}
// 重新生成
const open = (id: string | number) => {
  resetGenerate('是否重新生成清算单?', async () => {
    await http.requestResetExportType({ id })
    ElMessage({
      type: 'success',
      message: '操作成功',
    })
    tableRef.value?.fetchData()
  })
}
// 清算主体下拉
const getliquidationList = async () => {
  const list = await http.requestGetTlementUnitSelect({ projectId: projectId as string })
  tlementUnitSelect.value = list.map((item) => {
    return {
      label: item.unitName,
      value: item.id,
    }
  })
  tlementUnitSelect.value.unshift({
    label: '全部',
    value: '',
  })
}
onMounted(async () => {
  await getliquidationList()
  searchFormItems.value = useSearchFormItems(tlementUnitSelect.value)
})
</script>
