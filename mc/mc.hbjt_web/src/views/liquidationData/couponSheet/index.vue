<template>
  <jt-page class="lost-register" title="券清算单">
    <jt-form v-model:value="formData" cancelText="重置" :action-col-options="{ span: 4, push: 0 }" :row-props="{ gutter: 30 }" :col-props="{ span: 8 }" :form-items="searchFormItems" @submit="onSearch">
      <template #slot-Period>
        <el-date-picker
          v-model="searchTime1"
          :default-time="defaultTime"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </template>
      <template #slot-OrderTime>
        <el-date-picker
          v-model="searchTime2"
          :default-time="defaultTime"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </template>
    </jt-form>
    <jt-table ref="tableRef" :transform-params="getParams" :transform-data-source="onDataSourceTransform" :columns="columns" :api="http.requestGetPageList" @btn-click="tableClick">
      <template #slot-LdStatus="{ row }">
        <span :style="{ color: statusMap[row.LdStatus]?.color }">{{ statusMap[row.LdStatus]?.text }}</span>
      </template>
    </jt-table>
    <unload v-model="show" :unloadList="unloadList" :currentData="currentData" mergeFileName="券"></unload>
  </jt-page>
</template>
<script setup lang="ts">
import http from '@/api/liquidation'
import { useSearchFormItems, columns, fileTag } from './options'
import type { PageListResp, PageItemResp, PageListParams } from '@/api/types/liquidation.ts'
import JtTable from '@/components/hbjt-base/jt-table/src/index.vue'
import unload from '../components/unload/index.vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import { resetGenerate } from '../components/utils'
const $route = useRoute()
const searchFormItems = ref()
const show = ref(false)
const defaultTime = ref<[Date, Date]>([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)])
const currentData = ref<PageItemResp>({} as PageItemResp)
const formData = ref<Partial<Omit<PageListParams, 'pageIndex' | 'pageSize'>>>({})
const tlementUnitSelect = ref<{ label: string; value: string | number }[]>([])
const { projectId } = $route.query
const unloadList = ref<{ label: string; value: string }[]>([])
const tableRef = ref<InstanceType<typeof JtTable> | null>(null)
const statusMap = {
  1: {
    text: '生成中',
    color: '',
  },
  2: {
    text: '已生成',
    color: '#63a103',
  },
  3: {
    text: '生成失败',
    color: '#d9001b',
  },
}
const searchTime1 = computed({
  set(v: string[]) {
    if (!v) {
      formData.value.PeriodStart = ''
      formData.value.PeriodEnd = ''
      return
    }
    const [s, e] = v
    formData.value.PeriodStart = s
    formData.value.PeriodEnd = e
  },
  get() {
    return [formData.value.PeriodStart || '', formData.value.PeriodEnd || '']
  },
})
const searchTime2 = computed({
  set(v: string[]) {
    if (!v) {
      formData.value.OrderTimeStart = ''
      formData.value.OrderTimeEnd = ''
      return
    }
    const [s, e] = v
    formData.value.OrderTimeStart = s
    formData.value.OrderTimeEnd = e
  },
  get() {
    return [formData.value.OrderTimeStart || '', formData.value.OrderTimeEnd || '']
  },
})
const onSearch = () => {
  tableRef.value?.fetchData()
}
const getParams = () => {
  return {
    ...formData.value,
    // MallID,
  }
}
const onDataSourceTransform = (data: PageListResp) => {
  return data?.LdOrderList?.map((item: PageItemResp) => {
    return {
      ...item,
      startAndEnd: `${item.PeriodStart} - ${item.PeriodEnd}`,
      showBtns: [item.LdStatus == 2 ? 'upload' : '', item.LdStatus == 3 || item.LdStatus == 2 ? 'reset' : ''],
    }
  })
}
const tableClick = ({ item, row }) => {
  if (item.code === 'upload') {
    // 下载
    const { FileInfoList } = row
    unloadList.value = FileInfoList.map((item: { FileTag: number | string; DownLoadUrl: string }) => ({
      label: fileTag[item.FileTag],
      value: item.DownLoadUrl,
    }))
    currentData.value.settlementOrder = row.No
    show.value = true
  } else {
    // 重新生成
    open(row.ID)
  }
}
// 重新生成
const open = (LdOrderID: string | number) => {
  resetGenerate('是否重新生成清算单?', async () => {
    await http.requestRebuildStatistics({LdOrderID })
    ElMessage({
      type: 'success',
      message: '操作成功',
    })
    tableRef.value?.fetchData()
  })
}
// 清算主体下拉
const getliquidationList = async () => {
  const list = await http.requestGetTlementUnitSelect({projectId: projectId as string })
  tlementUnitSelect.value = list?.map((item) => {
    return {
      label: item.unitName,
      value: item.id,
    }
  })
  tlementUnitSelect.value?.unshift({
    label: '全部',
    value: '',
  })
}
onMounted(async () => {
  await getliquidationList()
  searchFormItems.value = useSearchFormItems(tlementUnitSelect.value)
})
</script>
