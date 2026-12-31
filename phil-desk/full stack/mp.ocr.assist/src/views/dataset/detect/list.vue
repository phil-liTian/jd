<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <div class="page-search">
          <el-form :model="formData" inline class="search-form" label-width="130px">
            <el-form-item label="模型名称">
              <el-select v-model="formData.modelName" placeholder="请选择模型名称" clearable style="width: 200px">
                <el-option v-for="model in searchModels" :key="model.id" :label="model.modelName" :value="model.modelName" />
              </el-select>
            </el-form-item>
            <el-form-item label="模型版本">
              <el-input v-model="formData.version" placeholder="请输入模型版本" clearable />
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" round plain :icon="Search" @click="getDatasetList">搜索</el-button>
          <el-button round @click="resetSearchForm">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button v-if="hasImportPermission" type="primary" :icon="Upload" @click="openUploadDialog"> 上传数据集 </el-button>
        </div>

        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table
              :data="tableData"
              style="width: 100%"
              v-loading="loading"
              element-loading-text="正在加载数据集列表..."
              :row-style="{ height: '60px' }"
            >
              <el-table-column prop="modelName" label="模型名称" width="200" show-overflow-tooltip />
              <el-table-column prop="version" label="版本" width="210" />
              <el-table-column prop="receiptCount" label="总数" width="100">
                <template #default="scope"> {{ scope.row.receiptCount }} </template>
              </el-table-column>
              <el-table-column label="待标注" width="100">
                <template #default="scope">
                  {{ scope.row.needAnnotateCount }}
                </template>
              </el-table-column>
              <el-table-column label="待复核" width="100">
                <template #default="scope">
                  {{ scope.row.needReviewCount }}
                </template>
              </el-table-column>
              <el-table-column label="待重标" width="100">
                <template #default="scope">
                  {{ scope.row.needCheckCount }}
                </template>
              </el-table-column>
              <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip />
              <el-table-column prop="createTime" label="上传时间" width="160">
                <template #default="scope">
                  {{ formatDate(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="200" fixed="right">
                <template #default="scope">
                  <div class="table-btns">
                    <el-button
                      v-if="hasAnnotatePermission"
                      type="primary"
                      link
                      size="large"
                      :disabled="scope.row.needAnnotateCount === 0"
                      @click="handleAnnotate(scope.row)"
                    >
                      标注
                    </el-button>
                    <el-button
                      v-if="scope.row.needReview && hasReviewPermission"
                      type="primary"
                      link
                      size="large"
                      :disabled="scope.row.needReviewCount === 0"
                      @click="handleReview(scope.row)"
                    >
                      复核
                    </el-button>
                    <el-button
                      v-if="scope.row.needReview && hasCheckPermission"
                      type="primary"
                      link
                      size="large"
                      :disabled="scope.row.needCheckCount === 0"
                      @click="handleReannotate(scope.row)"
                    >
                      重标
                    </el-button>
                    <el-button
                      v-if="hasDetailPermission"
                      type="primary"
                      link
                      size="large"
                      @click="handleViewDetails(scope.row)"
                    >
                      详情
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

      <!-- 上传数据集弹窗 -->
      <el-dialog v-model="uploadState.dialogVisible" title="上传数据集" width="600px" class="upload-dialog" @close="resetUploadForm">
        <div class="dialog-content">
          <el-form ref="uploadFormRef" :model="uploadState.form" :rules="uploadRules" label-width="120px" size="default">
            <!-- 1. 选择模型 -->
            <el-form-item label="选择模型" prop="modelName">
              <el-select v-model="uploadState.form.modelName" placeholder="请选择模型" style="width: 100%" @change="handleModelChange">
                <el-option v-for="model in uploadState.models" :key="model.id" :label="model.modelName" :value="model.modelName" />
              </el-select>
            </el-form-item>
            <!-- 2. 映射关系 -->
            <el-form-item label="映射关系" prop="transitionList">
              <div class="transition-form">
                <div class="transition-list-container">
                  <div v-for="(item, index) in uploadState.form.transitionList" :key="index" class="transition-item" style="margin-top: 5px">
                    <el-input v-model="item.key" placeholder="键" style="width: 120px; margin-right: 10px" />
                    <el-input v-model="item.value" placeholder="值" style="width: 200px; margin-right: 10px" />
                    <el-button
                      type="danger"
                      size="small"
                      :icon="Delete"
                      @click="removeTransitionItem(index)"
                      :disabled="uploadState.form.transitionList.length <= 1"
                    />
                  </div>
                </div>
                <el-button type="primary" size="small" :icon="Plus" @click="addTransitionItem" class="add-mapping-btn"> 添加映射 </el-button>
              </div>
            </el-form-item>
            <!-- 3. 版本 -->
            <el-form-item label="版本" prop="version">
              <el-input v-model="uploadState.form.version" placeholder="请输入版本号" />
            </el-form-item>
            <el-form-item label="描述" prop="description">
              <el-input v-model="uploadState.form.description" placeholder="请输入描述" />
            </el-form-item>
            <!-- 4. 需要复核 -->
            <el-form-item label="需要复核" prop="needReview">
              <el-switch v-model="uploadState.form.needReview" />
            </el-form-item>
            <!-- 5. 上传文件 -->
            <el-form-item label="上传文件" prop="file">
              <el-upload
                ref="uploadRef"
                v-model:file-list="uploadState.form.fileList"
                :auto-upload="false"
                :limit="1"
                :on-exceed="handleExceed"
                :on-change="handleFileChange"
                accept=".xlsx, .xls, .csv"
              >
                <template #trigger>
                  <el-button type="primary">选择文件</el-button>
                </template>
                <template #tip>
                  <div class="el-upload__tip">支持.xlsx、.xls或.csv格式文件</div>
                </template>
              </el-upload>
            </el-form-item>
            <!-- 6. 上传示例 -->
            <el-form-item label="表头示例">
              <div class="upload-example">
                <div>图片地址、识别结果、预测分数<span style="color: red;">（必填，必须为数字）</span></div>
              </div>
            </el-form-item>
          </el-form>
        </div>

        <template #footer>
          <span class="dialog-footer">
            <el-button @click="uploadState.dialogVisible = false">取消</el-button>
            <el-button type="primary" @click="handleUploadSubmit" :loading="uploadState.uploading"> 提交 </el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter } from 'vue-router'
import { Search, Upload, Delete, Plus } from '@element-plus/icons-vue'
import { getDatasetList as getDatasetListApi, getAllModels, uploadDataset } from '@/api/detect'
import { ElMessage } from 'element-plus'
import type { UploadFile, UploadFiles, UploadRawFile, UploadInstance } from 'element-plus'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

// 权限检查
const hasImportPermission = computed(() => globalStore.checkPermission('MC_DETECT_IMPORT'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_DETECT_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_DETECT_REVIEW'))
const hasCheckPermission = computed(() => globalStore.checkPermission('MC_DETECT_CHECK'))
const hasDetailPermission = computed(() => globalStore.checkPermission('MC_DETECT_DETAIL_LIST'))

// 类型定义
interface DatasetItem {
  id: string | number
  modelName: string
  version: string
  description: string
  receiptCount: number
  annotatedCount: number
  reviewedCount: number
  checkCount: number
  checkedCount: number
  needReview: boolean
  createTime: string
}

interface ModelSelectItem {
  id: number
  modelName: string
  transition: Record<string, string>
}

interface TransitionItem {
  key: string
  value: string
}

// 初始搜索表单数据
const initialFormData = {
  modelName: '',
  version: '',
}

// 搜索表单数据
const formData = reactive({ ...initialFormData })

// 分页配置
const pageing = reactive({
  page: 1,
  size: 20,
  sizes: [10, 20, 50, 100],
  total: 0,
})

// 表格数据相关
const tableData = ref<DatasetItem[]>([])
const loading = ref(false)

// 搜索用模型列表
const searchModels = ref<ModelSelectItem[]>([])

// 上传状态管理
const uploadState = reactive({
  dialogVisible: false,
  uploading: false,
  models: [] as ModelSelectItem[],
  form: {
    modelName: '',
    version: '',
    description: '',
    needReview: true,
    file: null as File | null,
    fileList: [] as UploadFile[],
    transitionList: [{ key: '', value: '' }] as TransitionItem[],
  },
})

// 引用实例
const uploadFormRef = ref<any>(null)
const uploadRef = ref<UploadInstance>()

// 表单验证规则
const uploadRules = reactive({
  modelName: [{ required: true, message: '请选择一个模型', trigger: 'change' }],
  version: [{ required: true, message: '请输入版本号', trigger: 'blur' }],
  file: [{ required: true, message: '请上传一个文件', trigger: 'change' }],
  transitionList: [
    {
      validator: (rule: any, value: any, callback: any) => {
        for (const item of uploadState.form.transitionList) {
          if (item.key.trim() === '' || item.value.trim() === '') {
            callback(new Error('请完善所有映射关系的键值对'))
            return
          }
        }
        const keys = uploadState.form.transitionList.map((item) => item.key)
        if (new Set(keys).size !== keys.length) {
          callback(new Error('映射关系中的键不能重复'))
          return
        }
        callback()
      },
      trigger: 'change',
    },
  ],
})

// 页面挂载时初始化
onMounted(() => {
  getDatasetList()
  getSearchModelList()
})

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



// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  pageing.page = 1
  getDatasetList()
}

// 获取数据集列表
const getDatasetList = async () => {
  // 构造请求参数
  const requestParams = {
    pageIndex: pageing.page,
    pageSize: pageing.size,
    modelName: formData.modelName || undefined,
    version: formData.version || undefined,
  }

  try {
    loading.value = true
    const res: any = await getDatasetListApi(requestParams)

    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list

    pageing.total = total
  } catch (error) {
    console.error('获取数据集列表失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

// 分页大小变化
const handleSizeChange = (size: number) => {
  pageing.size = size
  getDatasetList()
}

// 页码变化
const handleCurrentChange = (page: number) => {
  pageing.page = page
  getDatasetList()
}

// 打开上传对话框
const openUploadDialog = async () => {
  uploadState.dialogVisible = true
  try {
    const response = (await getAllModels()) as any
    uploadState.models = response.data
  } catch (error) {
    ElMessage.error('发生异常，获取模型列表失败')
  }
}

// 模型选择变化处理
const handleModelChange = (modelName: string) => {
  const selectedModel = uploadState.models.find((m) => m.modelName === modelName)
  if (selectedModel && selectedModel.transition) {
    uploadState.form.transitionList = Object.entries(selectedModel.transition).map(([key, value]) => ({
      key: key,
      value,
    }))
  } else {
    uploadState.form.transitionList = [{ key: '', value: '' }]
  }
}

// 添加映射项
const addTransitionItem = () => {
  uploadState.form.transitionList.push({ key: '', value: '' })
}

// 移除映射项
const removeTransitionItem = (index: number) => {
  if (uploadState.form.transitionList.length > 1) {
    uploadState.form.transitionList.splice(index, 1)
  }
}

// 重置上传表单
const resetUploadForm = () => {
  uploadState.uploading = false
  uploadState.form = {
    modelName: '',
    version: '',
    needReview: true,
    file: null,
    fileList: [],
    transitionList: [{ key: '', value: '' }],
    description: '',
  }
  uploadFormRef.value?.resetFields()
  uploadRef.value?.clearFiles()
}

// 文件选择变化处理
const handleFileChange = (file: UploadFile, fileList: UploadFiles) => {
  uploadState.form.file = file.raw as File
  uploadState.form.fileList = fileList
  uploadFormRef.value?.validateField('file')
}

// 文件数量超出处理
const handleExceed = (files: File[]) => {
  uploadRef.value!.clearFiles()
  const file = files[0] as UploadRawFile
  uploadRef.value!.handleStart(file)
}

// 提交上传
const handleUploadSubmit = async () => {
  if (!uploadFormRef.value) return

  await uploadFormRef.value.validate()
  if (!uploadState.form.file) {
    ElMessage.error('请选择要上传的文件')
    return
  }

  uploadState.uploading = true

  const transition = Object.fromEntries(uploadState.form.transitionList.map((item) => [item.key, item.value]))

  if (!uploadState.form.modelName) {
    ElMessage.error('请选择有效的模型')
    return
  }

  const requestData = {
    modelName: uploadState.form.modelName,
    version: uploadState.form.version,
    needReview: uploadState.form.needReview,
    description: uploadState.form.description,
    transition,
  }

  const formData = new FormData()
  formData.append(
    'request',
    new Blob([JSON.stringify(requestData)], {
      type: 'application/json',
    })
  )
  formData.append('file', uploadState.form.file)

  const result = (await uploadDataset(formData)) as any
  if (result.bizCode == 2) {
    ElMessage.error(result.msg)
  } else {
    ElMessage.success('数据集上传成功!')
    uploadState.dialogVisible = false
    resetUploadForm()
    getDatasetList()
  }
  uploadState.uploading = false
}

// 按钮点击处理函数
const handleAnnotate = (row: DatasetItem) => {
  router.push({ name: 'datasetDetectRecognize', query: { datasetId: row.id, type: 0 } })
}

const handleReview = (row: DatasetItem) => {
  router.push({ name: 'datasetDetectRecognize', query: { datasetId: row.id, type: 2 } })
}

const handleReannotate = (row: DatasetItem) => {
  router.push({ name: 'datasetDetectRecognize', query: { datasetId: row.id, type: 4 } })
}

const handleViewDetails = (row: DatasetItem) => {
  router.push({ name: 'datasetDetectDetail', query: { datasetId: row.id } })
}

// 获取搜索用的模型列表
const getSearchModelList = async () => {
  const response = (await getAllModels()) as any
  searchModels.value = response.data || []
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
