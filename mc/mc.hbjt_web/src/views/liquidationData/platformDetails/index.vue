<template>
  <jt-page class="lost-register" title="平台手续费明细">
    <jt-form
      v-model:value="formData"
      confirmText="拉取满足条件的手续费明细"
      checkPermission
      :showCancelBtn="false"
      :showConfirmBtn="checkPermission('CommissionExportAdd')"
      :action-col-options="{ span: 4, push: 0 }"
      :row-props="{ gutter: 30 }"
      :col-props="{ span: 8 }"
      :form-items="searchFormItems"
      @submit="onSearch"
    >
      <template #slot-time1>
        <el-date-picker
          v-model="searchTime1"
          type="datetimerange"
          :default-time="defaultTime"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </template>
      <template #slot-time1-label>
        <form-label title="手续费发生时间" :content="str"></form-label>
      </template>
    </jt-form>
    <jt-table ref="tableRef" :transform-params="getParams" :transform-data-source="onDataSourceTransform" :columns="columns" :api="http.requestcommissionExportList" @btn-click="tableClick">
      <template #slot-exportType="{ row }">
        <span :style="{ color: statusMap[row.exportType]?.color }">{{ statusMap[row.exportType]?.text }}</span>
      </template>
    </jt-table>
  </jt-page>
</template>
<script setup lang="ts">
import formLabel from '@/views/liquidationManagement/components/fromLabel/index.vue'
import http from '@/api/liquidation'
import { isWithinOneMonth } from '@/utils/date'
import { useSearchFormItems, columns } from './options'
import type { commissionExportAddParams } from '@/api/types/liquidation.ts'
import JtTable from '@/components/hbjt-base/jt-table/src/index.vue'
import { unloadFile } from '../components/utils'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
const str = '由于数据量较大，手续费发生时间的范围最长为 1 个月，不可搜索超过 1 个月范围的数据'
const $route = useRoute()
const searchFormItems = ref()
const defaultTime = ref<[Date, Date]>([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)])
const tlementUnitSelect = ref<{ label: string; value: string | number }[]>([])
const { projectId } = $route.query
const formData = ref<commissionExportAddParams>({
  exportTimeEnd: '',
  exportTimeStart: '',
  projectId: projectId as string,
  psuId: undefined,
})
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
      formData.value.exportTimeStart = ''
      formData.value.exportTimeEnd = ''
      return
    }
    const [s, e] = v
    formData.value.exportTimeStart = s
    formData.value.exportTimeEnd = e
  },
  get() {
    return [formData.value.exportTimeStart || '', formData.value.exportTimeEnd || '']
  },
})
// 新增查询记录
const addHistory = async () => {
  await http.requestcommissionExportAdd(formData.value)
}
const onSearch = async () => {
  const { exportTimeStart, exportTimeEnd } = formData.value
  if (!exportTimeStart || !exportTimeEnd) {
    ElMessage.error('请输入手续费发生时间')
    return
  }
  if (exportTimeStart && exportTimeEnd && !isWithinOneMonth(exportTimeStart as string, exportTimeEnd as string)) {
    ElMessage.error('清算期间范围最长为一个月')
    return
  }
  await addHistory()
  tableRef.value?.fetchData()
}
const getParams = () => {
  return { projectId: projectId }
}
const onDataSourceTransform = (data) => {
  return data.map((item) => {
    return {
      ...item,
      startAndEnd: `${item.exportTimeStart} - ${item.exportTimeEnd}`,
      showBtns: [item.exportType == 3 ? 'upload' : ''],
    }
  })
}
const tableClick = ({ item, row }) => {
  if (item.code === 'upload') {
    // 下载
    const { commissionOrder, settlementCommissionUrl } = row
    unloadFile({ fileName: commissionOrder, url: settlementCommissionUrl })
  }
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
}
onMounted(async () => {
  await getliquidationList()
  searchFormItems.value = useSearchFormItems(tlementUnitSelect.value)
})
</script>
