<template>
  <el-dialog title="添加套餐大礼包" v-model="showModel" width="1000px" style="max-width: 90%">
    <el-button link type="primary" @click="handleAdd" style="margin-bottom: 20px">+ 新建套餐大礼包</el-button>
    <el-form inline :model="searchForm" label-width="auto">
      <el-form-item label="礼包名称">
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

    <el-radio-group v-model="selectId" style="max-width: 100%">
      <el-table :data="tableData.data" stripe border max-height="50vh" style="width: 100%">
        <el-table-column label="选择" width="55">
          <template #default="scope">
            <el-radio :label="' '" :value="scope.row.id" />
          </template>
        </el-table-column>
        <el-table-column prop="id" label="礼包ID" width="120" />
        <el-table-column prop="ruleNo" label="礼包编号" width="180" />
        <el-table-column prop="name" label="礼包名称" show-overflow-tooltip />
        <el-table-column label="领取有效期" min-width="260">
          <template #default="scope">
            <span v-if="scope.row.startTime && scope.row.endTime"> {{ scope.row.startTime }} 至 {{ scope.row.endTime }} </span>
            <span v-else>-</span>
          </template>
        </el-table-column>
      </el-table>
    </el-radio-group>

    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { storeToRefs } from 'pinia'
import Pagination from '@/components/Pagination/index.vue'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'
import { getGiftBagList } from '@/api/marketing'
import { ElMessage } from 'element-plus'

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
  data: [] as any[],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const selectId = ref<number | ''>('')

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
    ElMessage.error('当前礼包已选择!')
    return
  }
  const result = tableData.data.find((item) => item.id === selectId.value)
  emit('confirm', result)
  showModel.value = false
}

const getList = async () => {
  const res = await getGiftBagList({
    name: searchForm.name,
    mallID: searchForm.mallID,
    pageNum: tableData.pageIndex,
    pageSize: tableData.pageSize,
  })
  if (res?.bizCode === 1) {
    tableData.data = res.data?.dataList || []
    tableData.totalCount = res.data?.count || 0
  } else {
    tableData.data = []
    tableData.totalCount = 0
  }
}

const handleSearch = () => {
  tableData.pageIndex = 1
  getList()
}

const handleAdd = () => {
  // 进入礼包管理后台页面（根据现有配置host）
  window.open(`${config.giftbag}/CouponPackage/List?mallID=${mallID.value}`, '_blank')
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
