<template>
  <el-dialog title="添加团购活动" v-model="showModel" width="1000px" style="max-width: 90%">
    <el-button link type="primary" @click="handleAdd" style="margin-bottom: 20px">+ 新增团购活动</el-button>
    <el-form inline :model="searchForm" label-width="auto">
      <el-form-item label="活动名称">
        <el-input v-model="searchForm.name" clearable style="width: 200px"></el-input>
      </el-form-item>
      <el-form-item><el-button round type="primary" @click="handleSearch">查询</el-button></el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleConfirm"> 保存 </el-button>
      </div>
    </template>
    <div style="color: #f00; margin-bottom: 10px">当前列表仅显示活动规则勾选了“按购买机会”的团购活动。</div>
    <el-radio-group v-model="selectId" style="max-width: 100%">
      <el-table :data="tableData.data" stripe border max-height="50vh" style="width: 100%;">
        <el-table-column label="选择" width="55">
          <template #default="scope">
            <el-radio :label="' '" :value="scope.row.id" />
          </template>
        </el-table-column>
        <el-table-column prop="id" label="营销活动ID" width="120" />
        <el-table-column prop="name" label="营销活动名称" width="230" />
        <el-table-column prop="typeName" label="营销活动规则" width="200" />
        <el-table-column prop="tagName" label="活动标签名称" width="160" />
        <el-table-column prop="goodsNumber" label="活动商品数" width="160" />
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

const showModel = ref(false)

const searchForm = reactive({
  name: '',
  mallID: mallID.value,
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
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
  const result = tableData.data.find((item) => item.id === selectId.value)
  emit('confirm', result)
  showModel.value = false
}

const getList = async () => {
  const res = await getTuanList({
    name: searchForm.name,
    mallID: searchForm.mallID,
    pageNum: tableData.pageIndex,
    pageSize: tableData.pageSize,
  })
  if (res?.bizCode === 1) {
    tableData.data = res.data?.activityList || []
    tableData.totalCount = res.data?.count || 0
  } else {
    tableData.data = []
    tableData.totalCount = 0
  }
}

const handleSearch = () => {
  getList()
}

const handleAdd = () => {
  window.open(`${config.local}/a/marketing/detail?mallID=${mallID.value}`, '_blank')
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
