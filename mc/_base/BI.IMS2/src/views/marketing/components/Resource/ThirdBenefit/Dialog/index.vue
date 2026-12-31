<template>
  <el-dialog title="添加第三方权益" v-model="showModel" width="600px" style="max-width: 90%">
    <el-form inline :model="searchForm" label-width="0px" @submit.prevent>
      <el-form-item>
        <el-input v-model="searchForm.benefitName" placeholder="清输入关键字" clearable style="width: 200px" @clear="handleSearch"></el-input>
        <el-button style="margin-left: 10px" plain type="primary" round @click="handleSearch">查询</el-button>
      </el-form-item>
    </el-form>

    <el-radio-group v-model="selectId" style="max-width: 100%">
      <el-table :data="tableData.data" stripe border max-height="50vh" style="width: 100%">
        <el-table-column label="选择" width="55">
          <template #default="scope">
            <el-radio :label="' '" :value="scope.row.benefitCode" />
          </template>
        </el-table-column>
        <el-table-column prop="benefitCode" label="权益Code" min-width="150" />
        <el-table-column prop="benefitName" label="权益名称" min-width="320" />
      </el-table>
    </el-radio-group>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleConfirm"> 保存 </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import Pagination from '@/components/Pagination/index.vue'

interface Props {
  selectData: any
}

const props = withDefaults(defineProps<Props>(), {
  selectData: [],
})

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

const route = useRoute()

const showModel = ref(false)

const projectID = ref(route.query.projectID || 0)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const searchForm = reactive({
  benefitName: '',
  status: 1,
  projectID: projectID.value,
  marketingTypes: [eventType.value],
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const selectId = ref('')

const doPagination = (e: any) => {
  // 切换分页，清空已选中的数据
  selectId.value = ''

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
    ElMessage.error('当前权益已选择!')
    return
  }
  const result: any = tableData.data.find((item: any) => item.benefitCode === selectId.value)
  if (result) {
    emit('confirm', {
      id: result?.benefitCode,
      name: result?.benefitName,
      customParams: result?.customParams,
      requestMap: result?.requestMap,
    })
    showModel.value = false
  }
}

const getList = async () => {
  const res = await getBenefitList({
    ...searchForm,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
  })
  if (res?.bizCode === 1) {
    tableData.data = res.data?.data || []
    tableData.totalCount = res.data?.totalCount || 0
  } else {
    tableData.data = []
    tableData.totalCount = 0
  }
}

const handleSearch = () => {
  getList()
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
