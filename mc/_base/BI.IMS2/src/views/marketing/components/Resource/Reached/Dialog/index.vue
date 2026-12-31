<template>
  <el-dialog title="添加满赠活动" v-model="showModel" width="1000px" style="max-width: 90%">
    <el-button link type="primary" @click="handleAdd" style="margin-bottom: 20px">+ 满赠活动</el-button>
    <el-form :model="searchForm" inline label-width="auto">
      <el-form-item label="活动名称">
        <el-input v-model="searchForm.name" clearable style="width: 200px"></el-input>
      </el-form-item>
      <el-form-item label="活动时间">
        <el-date-picker
          v-model="searchTime"
          type="daterange"
          range-separator="~"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          format="YYYY-MM-DD"
          value-format="YYYY-MM-DD"
          :prefix-icon="customPrefix"
          :editable="false"
          style="width: 270px"
        />
      </el-form-item>
      <el-form-item>
        <el-button plain type="primary" @click="handleSearch">查询</el-button>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleConfirm"> 保存 </el-button>
      </div>
    </template>
    <el-radio-group v-model="selectId" style="max-width: 100%">
      <el-table :data="tableData.data" stripe border max-height="50vh" style="width: 100%;">
        <el-table-column label="选择" width="55">
          <template #default="scope">
            <el-radio :label="' '" :value="scope.row.ibrid" />
          </template>
        </el-table-column>
        <el-table-column prop="ibrid" label="活动ID" width="80" />
        <el-table-column prop="ibrname" label="活动名称" width="120" />
        <el-table-column label="活动时间" width="200">
          <template #default="scope">
            {{ scope.row.enableBeginTime + '至' + scope.row.enableEndTime }}
          </template>
        </el-table-column>
        <el-table-column label="展示时间" width="200">
          <template #default="scope">
            {{ scope.row.showBeginTime + '至' + scope.row.showEndTime }}
          </template>
        </el-table-column>
        <el-table-column prop="calcuRuleDesc" label="计算规则" width="120" />
        <el-table-column prop="calcuWayDesc" label="计算方式" width="150" />
      </el-table>
    </el-radio-group>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import Pagination from '@/components/Pagination/index.vue'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'

const instance = getCurrentInstance()
const { $dayjs } = instance?.appContext.config.globalProperties

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)

interface Props {
  selectData: any
}

const props = withDefaults(defineProps<Props>(), {
  selectData: [],
})

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const customPrefix = shallowRef({
  render() {
    return ''
  },
})

const showModel = ref(false)

const searchForm = reactive({
  name: '',
  mallID: mallID.value,
  startDate: '',
  endDate: '',
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const searchTime: any = computed({
  get() {
    if (searchForm?.startDate && searchForm?.endDate) {
      return [searchForm.startDate, searchForm.endDate]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      searchForm.startDate = value[0]
      searchForm.endDate = value[1]
    } else {
      searchForm.startDate = ''
      searchForm.endDate = ''
    }
  },
})

const selectId = ref('')

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const handleCancel = () => {
  showModel.value = false
}

const handleConfirm = () => {
  if (!selectId.value) {
    ElMessage.error('请选择!')
    return
  }
  if (props.selectData.includes(selectId.value)) {
    ElMessage.error('当前活动已选择!')
    return
  }
  const result = tableData.data.find((item) => item.ibrid === selectId.value)
  emit('confirm', result)
  showModel.value = false
}

const getList = async () => {
  let timeObj = {}
  if (searchForm.startDate) {
    timeObj = {
      startDate: searchForm.startDate + ' 00:00:00',
      endDate: searchForm.endDate + ' 23:59:59',
    }
  }
  const res = await getIncentiveList({
    name: searchForm.name,
    mallID: searchForm.mallID,
    pageNum: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...timeObj,
  })
  if (res?.bizCode === 1) {
    const result = res.data?.getRuleInfoList || []
    result.forEach((item) => {
      item.enableBeginTime = item.enableBeginTime ? $dayjs(item.enableBeginTime).format('YYYY-MM-DD HH:mm:ss') : ''
      item.enableEndTime = item.enableEndTime ? $dayjs(item.enableEndTime).format('YYYY-MM-DD HH:mm:ss') : ''
      item.showBeginTime = item.showBeginTime ? $dayjs(item.showBeginTime).format('YYYY-MM-DD HH:mm:ss') : ''
      item.showEndTime = item.showBeginTime ? $dayjs(item.showEndTime).format('YYYY-MM-DD HH:mm:ss') : ''
    })
    tableData.data = result
    tableData.totalCount = res.data?.count || 0
  } else {
    tableData.data = []
    tableData.totalCount = []
  }
}

const handleSearch = () => {
  getList()
}

const handleAdd = () => {
  window.open(`${config.incentive}/Incentive/Edit?mallID=${mallID.value}&groupID=1`, '_blank')
}

onMounted(() => {
  getList()
})

const showData = () => {
  selectId.value = ''
  showModel.value = true
}

defineExpose({
  showData,
})
</script>

<style lang="scss" scoped></style>
