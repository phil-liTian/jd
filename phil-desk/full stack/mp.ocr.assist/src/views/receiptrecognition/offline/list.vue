<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="任务名称">
              <el-input v-model="formData.name" placeholder="请输入任务名称" clearable class="search-input" @keyup.enter="getOfflineIdentifyList" />
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getOfflineIdentifyList">查询</el-button>
          <el-button round @click="resetSearchForm">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button type="primary" :icon="Upload" @click="uploadState.dialogVisible = true"> 上传识别任务 </el-button>
        </div>
        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table :data="tableData" style="width: 100%" v-loading="loading" element-loading-text="正在加载识别单列表..." :row-style="rowStyle">
              <el-table-column prop="name" label="任务名称" show-overflow-tooltip />
              <el-table-column prop="totalCount" label="总数">
                <template #default="scope"> {{ scope.row.totalCount }} </template>
              </el-table-column>
              <el-table-column prop="successCount" label="成功数">
                <template #default="scope"> {{ scope.row.successCount }} </template>
              </el-table-column>
              <el-table-column prop="dealStatus" label="处理状态">
                <template #default="scope">
                    {{ getDealStatusText(scope.row.dealStatus) }}
                </template>
              </el-table-column>
              <el-table-column prop="createTime" label="创建时间">
                <template #default="scope">
                  {{ formatDate(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right">
                <template #default="scope">
                  <div class="table-btns">
                    <el-button
                      type="primary"
                      link
                      size="large"
                      @click="viewOfflineDetail(scope.row)"
                    >
                      查看
                    </el-button>
                    <el-button
                      v-if="scope.row.dealStatus === 2"
                      type="primary"
                      link
                      size="large"
                      @click="openUploadDialog(scope.row)"
                    >
                      导入标注平台
                    </el-button>
                  </div>
                </template>
              </el-table-column>
            </el-table>
          </div>

          <!-- 分页 -->
          <el-pagination
            v-model:current-page="pageing.page"
            v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes"
            :total="pageing.total"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            class="pagination"
          />
        </div>
      </div>

      <!-- 上传识别任务弹窗 -->
      <el-dialog v-model="uploadState.dialogVisible" title="上传识别任务" width="700px" @close="resetUploadForm">
        <el-form ref="uploadFormRef" :model="uploadState.form" :rules="uploadRules" label-width="140px" size="default">
          <el-form-item label="任务名称" prop="formName">
            <el-input v-model="uploadState.form.formName" placeholder="请输入任务名称" maxlength="50" show-word-limit />
          </el-form-item>

          <el-form-item label="上传文件" prop="file">
            <el-upload ref="uploadRef" :auto-upload="false" :on-change="handleFileChange" :on-remove="handleFileRemove" accept=".xlsx,.xls,.csv" :limit="1">
              <el-button type="primary" :icon="Upload">选择文件</el-button>
              <template #tip>
                <div class="el-upload__tip">支持.xlsx、.xls或.csv格式文件</div>
              </template>
            </el-upload>
          </el-form-item>
          <!-- 表头示例 -->
          <el-form-item label="表头示例">
            <div class="upload-example">
              <div><span style="color: red;">图片地址</span>、<span style="color: red;">商场ID</span>、<span style="color: red;">商场名称</span>、商户ID、商户名称<span style="color: red;"></span></div>
            </div>
          </el-form-item>
        </el-form>

        <template #footer>
          <span class="dialog-footer">
            <el-button @click="uploadState.dialogVisible = false">取消</el-button>
            <el-button type="primary" @click="handleUploadSubmit" :loading="uploadState.uploading"> 提交 </el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog v-model="uploadDatasetState.dialogVisible" title="导入标注平台" width="700px" @close="resetUploadDatasetForm">
        <el-form ref="uploadFormRef" :model="uploadDatasetState.form" :rules="uploadDatasetRules" label-width="140px" size="default">
          <el-form-item label="数据集名称" prop="datasetName">
            <el-input v-model="uploadDatasetState.form.datasetName" placeholder="请输入数据集名称" maxlength="50" show-word-limit />
          </el-form-item>

          <el-form-item label="描述" prop="description">
            <el-input v-model="uploadDatasetState.form.description" type="textarea" :rows="3" placeholder="请输入描述" maxlength="200" show-word-limit />
          </el-form-item>

          <el-form-item label="选择属性" prop="attributes">
            <el-checkbox-group v-model="uploadDatasetState.form.attributes">
              <el-checkbox v-for="attr in availableAttributes" :key="attr.value" :label="attr.value" :disabled="attr.value === '图片地址'">
                {{ attr.label }}
              </el-checkbox>
            </el-checkbox-group>
            <div class="attribute-tip">
              <span style="color: #f56c6c; font-size: 12px">请注意选择顺序！！！</span>
            </div>
          </el-form-item>
        </el-form>

        <template #footer>
          <span class="dialog-footer">
            <el-button @click="uploadDatasetState.dialogVisible = false">取消</el-button>
            <el-button type="primary" @click="handleUploadDatasetSubmit" :loading="uploadDatasetState.uploading"> 提交 </el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed, getCurrentInstance } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter } from 'vue-router'
import { Search, Upload } from '@element-plus/icons-vue'
import { getOfflineIdentifyList as getOfflineIdentifyListAPI, uploadOfflineIdentify, intoDataset } from '@/api/receiptrecognition'
import { ElMessage } from 'element-plus'
import type { UploadProps, UploadUserFile, UploadInstance } from 'element-plus'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

// 初始搜索表单数据
const initialFormData = {
  name: '',
}

// 搜索表单数据
const formData = reactive({ ...initialFormData })

// 分页配置
const pageing = reactive({
  page: 1,
  size: 20,
  sizes: [10, 20, 50, 100],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})

// 表格数据相关
const tableData = ref([])
const loading = ref(false)
const uploadFormRef = ref<any>(null)
const uploadRef = ref<UploadInstance>()
const fileList = ref<UploadUserFile[]>([])

// 上传状态管理
const uploadState = reactive({
  dialogVisible: false,
  uploading: false,
  form: {
    formName: '',
    file: null as File | null,
  },
})

// 上传数据集状态管理
const uploadDatasetState = reactive({
  dialogVisible: false,
  uploading: false,
  form: {
    datasetName: '',
    description: '',
    attributes: ['图片地址'] as string[],
  },
  currentFormId: null as number | null,
})

// 可用属性列表
const availableAttributes = ref([
  { label: '商户名称', value: '商户名称' },
  { label: '商场名称', value: '商场名称' },
  { label: '交易单号', value: '交易单号' },
  { label: '支付方式', value: '支付方式' },
  { label: '应付金额', value: '应付金额' },
  { label: '实付金额', value: '实付金额' },
  { label: '交易日期', value: '交易日期' },
  { label: '交易时间', value: '交易时间' },
  { label: '打印日期', value: '打印日期' },
  { label: '打印时间', value: '打印时间' },
  { label: '发票金额', value: '发票金额' },
  { label: '图片地址', value: '图片地址' },
])

// 上传表单校验规则
const uploadRules = reactive({
  formName: [
    { required: true, message: '请输入识别单名称', trigger: 'blur' },
    { min: 2, max: 50, message: '长度在 2 到 50 个字符', trigger: 'blur' },
  ],
  file: [{ required: true, message: '请选择Excel或CSV文件', trigger: 'change' }],
})

// 上传数据集表单校验规则
const uploadDatasetRules = reactive({
  datasetName: [
    { required: true, message: '请输入数据集名称', trigger: 'blur' },
    { min: 2, max: 50, message: '长度在 2 到 50 个字符', trigger: 'blur' },
  ],
  description: [
    { min: 2, max: 200, message: '长度在 2 到 200 个字符', trigger: 'blur' },
  ],
  attributes: [{ type: 'array', required: true, message: '请至少选择一个属性', trigger: 'change', min: 1 }],
})

// 表格动态高度计算
let maxHeight = ref()
const getMaxHeight = () => {
  const height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

// 页面挂载时初始化
onMounted(() => {
  getMaxHeight()
  getOfflineIdentifyList()
})

// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  getOfflineIdentifyList()
}

// 获取离线识别单列表
const getOfflineIdentifyList = async () => {
  // 构造请求参数
  const requestParams = {
    pageIndex: pageing.page,
    pageSize: pageing.size,
    lastId: 0,
    prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
    name: formData.name || undefined,
    dealStatus: formData.dealStatus ?? undefined,
  }

  try {
    loading.value = true
    const res: any = await getOfflineIdentifyListAPI(requestParams)

    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list
    pageing.total = total
  } catch (error) {
    console.error('获取离线识别单列表失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

// 表格行样式
const rowStyle = () => {
  return {
    height: '60px',
    lineHeight: '40px',
  }
}

// 获取处理状态文本
const getDealStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '待处理',
    1: '处理中',
    2: '处理完成',
    3: '处理失败',
  }
  return statusMap[status] || '未知'
}

// 文件上传前校验
const beforeUpload: UploadProps['beforeUpload'] = (file) => {
  const isExcel =
    file.type === 'application/vnd.ms-excel' ||
    file.type === 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' ||
    file.name.endsWith('.xlsx') ||
    file.name.endsWith('.xls') ||
    file.name.endsWith('.csv')

  if (!isExcel) {
    ElMessage.error('只能上传 Excel 或 CSV 文件 (.xlsx、.xls 或 .csv)')
    return false
  }
  return true
}

// 处理文件选择变化
const handleFileChange = (file: any) => {
  uploadState.form.file = file.raw
  fileList.value = [file] // 更新文件列表
}

// 移除已选文件
const handleFileRemove = () => {
  uploadState.form.file = null
  fileList.value = []
}

// 重置上传表单
const resetUploadForm = () => {
  uploadState.uploading = false
  uploadState.form = {
    formName: '',
    file: null,
  }
  uploadFormRef.value?.resetFields()
  uploadRef.value?.clearFiles()
  fileList.value = []
}

// 动态表单验证
const validateUploadForm = async () => {
  if (!uploadFormRef.value) return false

  try {
    // 基础验证
    await uploadFormRef.value.validate()

    // 文件验证
    if (!uploadState.form.file) {
      ElMessage.error('请选择要上传的Excel或CSV文件')
      return false
    }

    return true
  } catch (error) {
    return false
  }
}

// 提交上传
const handleUploadSubmit = async () => {
  const isValid = await validateUploadForm()
  if (!isValid) return

  uploadState.uploading = true
  try {
    // 上传识别任务
    const uploadData = {
      file: uploadState.form.file as File,
      request: {
        formName: uploadState.form.formName,
      },
    }

    const result: any = await uploadOfflineIdentify(uploadData)
    ElMessage.success('识别任务上传成功!')
    uploadState.dialogVisible = false
    resetUploadForm()
    await getOfflineIdentifyList()
  } catch (error) {
    console.error('上传失败:', error)
    ElMessage.error('上传失败，请重试')
  } finally {
    uploadState.uploading = false
  }
}

// 日期格式化
const formatDate = (dateString: string) => {
  if (!dateString) return '-'
  const date = new Date(dateString)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

// 查看离线识别详情
const viewOfflineDetail = (row: any) => {
  router.push({
    name: 'offlineDetail',
    query: {
      formId: row.id,
    },
  })
}

// 打开上传数据集对话框
const openUploadDialog = (row: any) => {
  uploadDatasetState.currentFormId = row.id
  uploadDatasetState.dialogVisible = true
}

// 重置上传数据集表单
const resetUploadDatasetForm = () => {
  uploadDatasetState.uploading = false
  uploadDatasetState.form = {
    datasetName: '',
    description: '',
    attributes: ['图片地址'],
  }
  uploadDatasetState.currentFormId = null
}

// 验证上传数据集表单
const validateUploadDatasetForm = async () => {
  if (!uploadFormRef.value) return false

  try {
    await uploadFormRef.value.validate()
    return true
  } catch (error) {
    return false
  }
}

// 提交上传数据集
const handleUploadDatasetSubmit = async () => {
  const isValid = await validateUploadDatasetForm()
  if (!isValid) return

  if (!uploadDatasetState.currentFormId) {
    ElMessage.error('无效的表单ID')
    return
  }

  uploadDatasetState.uploading = true
  try {
    const requestData = {
      formId: uploadDatasetState.currentFormId,
      datasetName: uploadDatasetState.form.datasetName,
      description: uploadDatasetState.form.description,
      attributes: uploadDatasetState.form.attributes,
    }

    const result: any = await intoDataset(requestData)
    ElMessage.success('数据集上传成功!')
    uploadDatasetState.dialogVisible = false
    resetUploadDatasetForm()
    await getOfflineIdentifyList()
  } catch (error) {
    console.error('上传数据集失败:', error)
    ElMessage.error('上传数据集失败，请重试')
  } finally {
    uploadDatasetState.uploading = false
  }
}

// 分页大小变化
const handleSizeChange = (size: number) => {
  pageing.size = size
  getOfflineIdentifyList()
}

// 页码变化
const handleCurrentChange = (page: number) => {
  pageing.page = page
  getOfflineIdentifyList()
}
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}

.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
  }
}
</style>