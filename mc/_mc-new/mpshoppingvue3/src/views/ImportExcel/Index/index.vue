<template>
  <el-card class="cardStyle">
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="100px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="发货时间">
              <el-date-picker
                v-model="dateRange"
                type="daterange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD"
                style="width: 100%"
                :clearable="true"
                @change="handleDateChange"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="订单编号">
              <el-input v-model="formData.OrderNo" placeholder="请输入订单编号" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="批量发货状态">
              <el-select v-model="formData.DeliveryStatus" placeholder="全部" clearable filterable>
                <el-option :value="0" label="全部" />
                <el-option :value="1" label="发货中" />
                <el-option :value="2" label="发货成功" />
                <el-option :value="3" label="发货失败" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button type="primary" icon="Download" @click="downloadTemplate">下载模板</el-button>
        <el-button type="primary" icon="Upload" @click="showImportDialog">导入Excel表格</el-button>
        <el-button type="primary" icon="Refresh" @click="handleSearch">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData.data" stripe border style="width: 100%">
          <el-table-column prop="OrderNo" label="订单编号" align="center" width="180" />
          <el-table-column prop="ExpressCompany" label="快递公司" align="center" width="150" />
          <el-table-column prop="ExpressNum" label="物流单号" align="center" width="180" />
          <el-table-column prop="CreateTime" label="操作时间" align="center" width="180" />
          <el-table-column prop="DeliveryStatus" label="发货状态" align="center" width="120">
            <template #default="{ row }">
              <span :style="{ color: row.DeliveryStatus === 3 ? 'red' : '' }">
                {{ getStatusText(row.DeliveryStatus) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="Message" label="备注" align="center" width="200">
            <template #default="{ row }">
              <el-tooltip v-if="row.Message" :content="row.Message" placement="top" :show-after="200">
                <div class="text-ellipsis">{{ row.Message }}</div>
              </el-tooltip>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="Creator" label="操作人" align="center" width="120" />
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>

    <!-- 导入对话框 -->
    <el-dialog
      v-model="importDialogVisible"
      title="批量导入"
      width="500px"
      @close="handleImportDialogClose"
    >
      <el-upload
        ref="uploadRef"
        :auto-upload="false"
        :show-file-list="true"
        :limit="1"
        accept=".xlsx,.xls"
        :on-change="handleFileChange"
      >
        <el-button type="primary">选择文件</el-button>
        <template #tip>
          <div class="el-upload__tip">
            只能上传 .xlsx 或 .xls 格式的文件
          </div>
        </template>
      </el-upload>
      <template #footer>
        <el-button type="primary" :icon="Upload" @click="handleImport">导入Excel</el-button>
        <el-button @click="importDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Upload, Download, Refresh } from '@element-plus/icons-vue'
import { ImportExcelDeliveryViewAPI, ImportExcelImportExcelAPI, ImportExcelDeliveryViewPCLAPI, ImportExcelImportExcelPCLAPI } from '../api'
import store from '@/store'

defineOptions({
  name: 'ImportExcelIndex'
})

const formRef = ref()
const uploadRef = ref()
const loading = ref(false)
const fileList = ref<File[]>([])
const importDialogVisible = ref(false)

const formData = reactive({
  OrderNo: '',
  StartTime: '',
  EndTime: '',
  DeliveryStatus: 0,
  mallId: store.getters.mallId,
  shopId: store.getters.shopId,
  groupId: store.getters.groupId,
  pageIndex: 1,
  pageSize: 10
})

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: false
})

const isPCL = ref(store.getters.mallConfig?.IsPCL === 1)
const isGroup = ref(false)

const getStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '',
    1: '发货中',
    2: '发货成功',
    3: '发货失败'
  }
  return statusMap[status] || ''
}

const handleSearch = () => {
  tableData.value.pageIndex = 1
  getList()
}

const handleReset = () => {
  formData.OrderNo = ''
  formData.StartTime = ''
  formData.EndTime = ''
  formData.DeliveryStatus = 0
  handleSearch()
}

const doPagination = (e: any) => {
  formData.pageIndex = e.page
  formData.pageSize = e.limit
  getList()
}

const downloadTemplate = () => {
  window.location.href = '/Template/导入excel模板.xlsx'
}

const showImportDialog = () => {
  fileList.value = []
  importDialogVisible.value = true
}

const handleFileChange = (file: any) => {
  fileList.value = [file.raw]
}

const handleImport = async () => {
  if (fileList.value.length === 0) {
    ElMessage.warning('请选择要导入的文件')
    return
  }

  const formData = new FormData()
  formData.append('cusFile', fileList.value[0])

  loading.value = true
  try {
    const API = isGroup.value ? ImportExcelImportExcelPCLAPI : ImportExcelImportExcelAPI
    const res: any = await API(formData, {
      mallId: store.getters.mallId,
      posId: store.getters.shopId,
      mgroupId: store.getters.groupId
    })
    if (res.Code === 1) {
      ElMessage.success('批量发货操作成功，稍后可刷新页面查看发货结果')
      importDialogVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '导入失败')
    }
  } catch (error) {
    ElMessage.error('导入失败')
  } finally {
    loading.value = false
  }
}

const handleImportDialogClose = () => {
  fileList.value = []
}

const getList = async () => {
  loading.value = true
  try {
    const API = isGroup.value ? ImportExcelDeliveryViewPCLAPI : ImportExcelDeliveryViewAPI
    const res: any = await API(formData)
    if (res.Code === 1) {
      tableData.value.data = res.Data.tasks || []
      tableData.value.totalCount = res.Data.total || 0
    } else {
      ElMessage.error(res.Message || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss">
.text-ellipsis {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  max-width: 180px;
}

</style>