<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="数据集名称">
              <el-input v-model="formData.datasetName" placeholder="请输入数据集名称" clearable class="search-input" @keyup.enter="getDatasetList" />
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getDatasetList">查询</el-button>
          <el-button round @click="resetSearchForm">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button v-if="hasImportPermission" type="primary" :icon="Upload" @click="uploadState.dialogVisible = true"> 上传数据集 </el-button>
          <el-button type="info" :icon="QuestionFilled" @click="showHelpDialog = true"> 常见问题 </el-button>
        </div>
        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table :data="tableData" style="width: 100%" v-loading="loading" element-loading-text="正在加载数据集列表..." :row-style="rowStyle">
              <el-table-column prop="datasetName" label="数据集名称" show-overflow-tooltip />
              <el-table-column prop="attributes" label="属性" show-overflow-tooltip>
                <template #default="scope">
                  <span v-for="(attr, index) in scope.row.attributes.filter((attr: string) => attr !== '图片地址')" :key="attr">
                    {{ attr }}<span v-if="index < scope.row.attributes.filter((attr: string) => attr !== '图片地址').length - 1">, </span>
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="receiptCount" label="总数" width="100">
                <template #default="scope"> {{ scope.row.receiptCount }} </template>
              </el-table-column>
              <el-table-column prop="needAnnotateCount" label="待标注" width="100">
                <template #default="scope"> {{ scope.row.needAnnotateCount }} </template>
              </el-table-column>
              <el-table-column prop="needReviewCount" label="待复核" width="100">
                <template #default="scope"> {{ scope.row.needReviewCount }} </template>
              </el-table-column>
              <el-table-column prop="description" label="描述" width="240" show-overflow-tooltip />
              <el-table-column prop="createTime" label="上传时间" width="140">
                <template #default="scope">
                  {{ formatDate(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="250" fixed="right">
                <template #default="scope">
                  <div class="table-btns">
                    <el-button
                      v-if="hasAnnotatePermission && scope.row.needAnnotateCount > 0 && !scope.row.locked "
                      type="primary"
                      link
                      size="large"
                      @click="startAnnotation(scope.row)"
                    >
                      标注
                    </el-button>
                    <el-button
                      v-if="hasReviewPermission && scope.row.needReviewCount > 0 && !scope.row.locked"
                      type="primary"
                      link
                      size="large"
                      @click="startReview(scope.row)"
                    >
                      复核
                    </el-button>
                    <el-button
                      v-if="hasDetailPermission"
                      type="primary"
                      link
                      size="large"
                      @click="viewDatasetDetail(scope.row)"
                    >
                      详情
                    </el-button>
                    <el-button
                      v-if="hasAnalysisPermission"
                      type="primary"
                      link
                      size="large"
                      @click="viewDatasetAnalysis(scope.row)"
                    >
                      分析
                    </el-button>
                    <el-button
                      v-if="hasLockPermission"
                      type="primary"
                      link
                      size="large"
                      @click="handleLockToggle(scope.row)"
                    >
                      {{ scope.row.locked ? '解锁' : '锁定' }}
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

      <!-- 常见问题弹窗 -->
      <el-dialog
        v-model="showHelpDialog"
        title="常见问题"
        width="700px"
        :modal="true"
        center
      >
        <div class="help-content">
          <div class="help-section">
            <h3 style="color: #f56c6c; margin-bottom: 16px">📋 标注规范（必看）</h3>
            <div style="background-color: #fef0f0; padding: 12px; border-radius: 4px; margin-bottom: 16px">
              <p style="margin: 8px 0; color: #f56c6c">❎ 标注/复核过程中，禁止点击浏览器刷新按钮，禁止直接关闭浏览器！</p>
              <p style="margin: 8px 0; color: #f56c6c">✅️ 需先点击浏览器【返回】回到主页面，再关闭浏览器。</p>
            </div>
          </div>

          <div class="help-section">
            <h3 style="color: #409eff; margin-bottom: 16px">❓ 常见问题</h3>
            <div style="background-color: #f0f9ff; padding: 12px; border-radius: 4px; margin-bottom: 12px">
              <p style="margin: 8px 0"><strong>Q：不小心标错了怎么修正？</strong></p>
              <p style="margin: 8px 0; padding-left: 16px">
                • <strong>标注阶段：</strong>详情页 → 按【更新时间】倒序排序 → 找到标错数据 → 点击【查看】→ 左上角【重置】→ 返回主页面继续标注。
              </p>
              <p style="margin: 8px 0; padding-left: 16px">• <strong>复核阶段：</strong>操作基本同上，但无需点击【重置】，直接在查看页面修改结果即可。</p>
            </div>
            <div style="background-color: #f0f9ff; padding: 12px; border-radius: 4px; margin-bottom: 12px">
              <p style="margin: 8px 0"><strong>Q：重置按钮的功能？</strong></p>
              <p style="margin: 8px 0"><strong>A：</strong>将该数据恢复到未处理的原始状态。</p>
            </div>
            <div style="background-color: #f0f9ff; padding: 12px; border-radius: 4px; margin-bottom: 12px">
              <p style="margin: 8px 0"><strong>Q：分析按钮的功能？</strong></p>
              <p style="margin: 8px 0"><strong>A：</strong>分析并统计标注结果，注意要手动点击刷新才会更新分析结果哦~</p>
            </div>
            <div style="background-color: #f0f9ff; padding: 12px; border-radius: 4px; margin-bottom: 12px">
              <p style="margin: 8px 0"><strong>Q：如何快速输入商户/商场名称？</strong></p>
              <p style="margin: 8px 0"><strong>A：</strong>系统会自动记忆您输入过的商户和商场名称。下次输入时只需键入关键字（支持拼音匹配）即可自动带出历史记录，助您快速完成标注。</p>
            </div>
            <div style="background-color: #f0f9ff; padding: 12px; border-radius: 4px">
              <p style="margin: 8px 0"><strong>Q：锁定按钮的功能？</strong></p>
              <p style="margin: 8px 0"><strong>A：</strong>锁定数据集后，将无法继续进行标注或修改数据。如需修改数据，可点击解锁按钮。</p>
            </div>
          </div>
        </div>

        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" @click="showHelpDialog = false">我知道了</el-button>
          </span>
        </template>
      </el-dialog>

      <!-- 上传数据集弹窗 -->
      <el-dialog v-model="uploadState.dialogVisible" title="上传数据集" width="700px" @close="resetUploadForm">
        <el-form ref="uploadFormRef" :model="uploadState.form" :rules="uploadRules" label-width="140px" size="default">
          <el-form-item label="数据集名称" prop="datasetName">
            <el-input v-model="uploadState.form.datasetName" placeholder="请输入数据集名称" maxlength="50" show-word-limit />
          </el-form-item>

          <el-form-item label="描述" prop="description">
            <el-input v-model="uploadState.form.description" type="textarea" :rows="3" placeholder="请输入描述" maxlength="200" show-word-limit />
          </el-form-item>

          <el-form-item label="选择属性" prop="attributes">
            <el-checkbox-group v-model="uploadState.form.attributes">
              <el-checkbox v-for="attr in availableAttributes" :key="attr.value" :label="attr.value" :disabled="attr.value === '图片地址'">
                {{ attr.label }}
              </el-checkbox>
            </el-checkbox-group>
            <div class="attribute-tip">
              <span style="color: #f56c6c; font-size: 12px">请注意选择顺序！！！</span>
            </div>
          </el-form-item>

          <el-form-item label="上传方式" prop="uploadType">
            <el-radio-group v-model="uploadState.form.uploadType">
              <el-radio label="offline">离线上传</el-radio>
              <el-radio label="online">在线上传</el-radio>
            </el-radio-group>
          </el-form-item>

          <!-- 离线上传文件选择 -->
          <el-form-item v-if="uploadState.form.uploadType === 'offline'" label="上传文件" prop="file">
            <el-upload ref="uploadRef" :auto-upload="false" :on-change="handleFileChange" :on-remove="handleFileRemove" accept=".xlsx,.xls,.csv" :limit="1">
              <el-button type="primary" :icon="Upload">选择文件</el-button>
              <template #tip>
                <div class="el-upload__tip">支持.xlsx、.xls或.csv格式文件</div>
              </template>
            </el-upload>
          </el-form-item>

          <!-- 在线上传筛选项 -->
          <template v-if="uploadState.form.uploadType === 'online'">
            <el-form-item label="单据创建时间" prop="dateRange">
              <el-date-picker
                v-model="uploadState.form.dateRange"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                format="YYYY-MM-DD HH:mm:ss"
                value-format="YYYY-MM-DD HH:mm:ss"
                style="width: 100%"
              />
            </el-form-item>

            <el-form-item label="主流程识别状态" prop="batchStatus">
              <el-select v-model="uploadState.form.batchStatus" placeholder="请选择" clearable>
                <el-option label="待识别" :value="0" />
                <el-option label="识别通过" :value="1" />
                <el-option label="识别中" :value="2" />
                <el-option label="识别驳回" :value="3" />
                <el-option label="未提交" :value="4" />
                <el-option label="待提交" :value="5" />
                <el-option label="已提交处理中" :value="6" />
                <el-option label="禁止提交" :value="7" />
                <el-option label="识别终止" :value="8" />
              </el-select>
            </el-form-item>

            <el-form-item label="最终识别角色" prop="manualIdentifyOwner">
              <el-select v-model="uploadState.form.manualIdentifyOwner" placeholder="请选择" clearable>
                <el-option label="AI" :value="1" />
                <el-option label="平台" :value="2" />
                <el-option label="商场" :value="3" />
              </el-select>
            </el-form-item>

            <el-form-item label="是否进入人工识别" prop="manualIdentify">
              <el-select v-model="uploadState.form.manualIdentify" placeholder="请选择" clearable>
                <el-option label="是" :value="true" />
                <el-option label="否" :value="false" />
              </el-select>
            </el-form-item>

            <el-form-item label="AI识别状态" prop="aiIdentifyStatus">
              <el-select v-model="uploadState.form.aiIdentifyStatus" placeholder="请选择" clearable>
                <el-option label="识别通过" :value="1" />
                <el-option label="识别驳回" :value="3" />
              </el-select>
            </el-form-item>

            <el-form-item label="消费积分状态" prop="consumeStatus">
              <el-select v-model="uploadState.form.consumeStatus" placeholder="请选择" clearable>
                <el-option label="积分审核中" :value="1" />
                <el-option label="积分成功" :value="2" />
                <el-option label="积分失败" :value="3" />
              </el-select>
            </el-form-item>

            <el-form-item label="项目" prop="mallIdList">
              <el-select v-model="uploadState.form.mallIdList" multiple placeholder="请选择项目" clearable filterable>
                <el-option v-for="mall in mallList" :key="mall.mallId" :label="`[${mall.mallId}]${mall.mallName}`" :value="mall.mallId" />
              </el-select>
            </el-form-item>

            <el-form-item>
              <el-button type="info" @click="previewOnlineDataset" :loading="previewLoading">预览</el-button>
              <span v-if="onlineCount !== null" style="margin-left: 10px; color: #409eff"> 预计数据条数：{{ onlineCount }} </span>
            </el-form-item>
          </template>
        </el-form>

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
import { onMounted, ref, reactive, computed, getCurrentInstance } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter } from 'vue-router'
import { Search, Upload, QuestionFilled } from '@element-plus/icons-vue'
import { uploadDataset, getDatasetList as getDatasetListApi, getOnlineDatasetCount, uploadOnlineDataset, getMallSimpleList, lockDataset, unlockDataset } from '@/api/receipt'
import { ElMessage } from 'element-plus'
import type { UploadProps, UploadUserFile, UploadInstance } from 'element-plus'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

// 权限检查
const hasImportPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_IMPORT'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_RECEIPT_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_REVIEW'))
const hasDetailPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_DETAIL_LIST'))
const hasAnalysisPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_ANALYSIS'))
const hasLockPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_LOCK'))

// 初始搜索表单数据
const initialFormData = {
  datasetName: '',
  status: '',
  dateRange: [] as string[],
  attributes: [] as string[],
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

// 帮助对话框状态
const showHelpDialog = ref(false)

// 上传状态管理
const uploadState = reactive({
  dialogVisible: false,
  uploading: false,
  form: {
    datasetName: '',
    description: '',
    attributes: ['图片地址'] as string[],
    file: null as File | null,
    uploadType: 'offline' as 'offline' | 'online',
    dateRange: [] as string[],
    batchStatus: null as number | null,
    manualIdentifyOwner: null as number | null,
    manualIdentify: null as boolean | null,
    aiIdentifyStatus: null as number | null,
    consumeStatus: null as number | null,
    mallIdList: [] as number[],
  },
})

// 上传表单校验规则
const uploadRules = reactive({
  datasetName: [
    { required: true, message: '请输入数据集名称', trigger: 'blur' },
    { min: 2, max: 50, message: '长度在 2 到 50 个字符', trigger: 'blur' },
  ],
  description: [
    { min: 2, max: 200, message: '长度在 2 到 200 个字符', trigger: 'blur' },
  ],
  attributes: [{ type: 'array', required: true, message: '请至少选择一个属性', trigger: 'change', min: 1 }],
  uploadType: [{ required: true, message: '请选择上传方式', trigger: 'change' }],
  file: [{ required: true, message: '请选择Excel或CSV文件', trigger: 'change' }],
  dateRange: [{ required: true, message: '请选择单据创建时间范围', trigger: 'change' }],
})

// 表格数据相关
const tableData = ref([])
const loading = ref(false)
const uploadFormRef = ref<any>(null)
const uploadRef = ref<UploadInstance>()
const fileList = ref<UploadUserFile[]>([])

// 在线上传相关
const mallList = ref<any[]>([])
const onlineCount = ref<number | null>(null)
const previewLoading = ref(false)

// 表格动态高度计算
let maxHeight = ref()
const getMaxHeight = () => {
  const height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

// 页面挂载时初始化
onMounted(() => {
  getMaxHeight()
  getDatasetList()
  loadMallList()
})

// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  getDatasetList()
}

// 获取数据集列表
const getDatasetList = async () => {
  // 构造请求参数
  const requestParams = {
    pageIndex: pageing.page,
    pageSize: pageing.size,
    lastId: 0,
    prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
    datasetName: formData.datasetName || undefined,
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

// 表格行样式
const rowStyle = () => {
  return {
    height: '60px',
    lineHeight: '40px',
  }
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
  onlineCount.value = null
  uploadState.form = {
    datasetName: '',
    description: '',
    attributes: ['图片地址'],
    file: null,
    uploadType: 'offline',
    dateRange: [],
    batchStatus: null,
    manualIdentifyOwner: null,
    manualIdentify: null,
    aiIdentifyStatus: null,
    consumeStatus: null,
    mallIdList: [],
  }
  uploadFormRef.value?.resetFields()
  uploadRef.value?.clearFiles()
  fileList.value = []
}

// 加载商场列表
const loadMallList = async () => {
  try {
    const res: any = await getMallSimpleList()
    const responseData = res.data || {}
    mallList.value = responseData.data || res.data || []
  } catch (error) {
    console.error('获取商场列表失败:', error)
    ElMessage.error('获取商场列表失败')
  }
}

// 预览在线数据集
const previewOnlineDataset = async () => {
  if (!uploadState.form.dateRange || uploadState.form.dateRange.length !== 2) {
    ElMessage.error('请选择单据创建时间范围')
    return
  }

  previewLoading.value = true
  try {
    const requestData = {
      datasetName: uploadState.form.datasetName,
      description: uploadState.form.description,
      attributes: uploadState.form.attributes,
      createTimeStart: uploadState.form.dateRange[0],
      createTimeEnd: uploadState.form.dateRange[1],
      batchStatus: uploadState.form.batchStatus ?? undefined,
      manualIdentifyOwner: uploadState.form.manualIdentifyOwner ?? undefined,
      manualIdentify: uploadState.form.manualIdentify ?? undefined,
      aiIdentifyStatus: uploadState.form.aiIdentifyStatus ?? undefined,
      consumeStatus: uploadState.form.consumeStatus ?? undefined,
      mallIdList: uploadState.form.mallIdList.length > 0 ? uploadState.form.mallIdList : undefined,
    }

    const res: any = await getOnlineDatasetCount(requestData)
    onlineCount.value = res.data
  } catch (error) {
    console.error('预览在线数据集失败:', error)
    ElMessage.error('预览失败，请重试')
  } finally {
    previewLoading.value = false
  }
}

// 动态表单验证
const validateUploadForm = async () => {
  if (!uploadFormRef.value) return false

  try {
    // 基础验证
    await uploadFormRef.value.validate()

    // 根据上传类型进行特定验证
    if (uploadState.form.uploadType === 'offline') {
      if (!uploadState.form.file) {
        ElMessage.error('请选择要上传的Excel或CSV文件')
        return false
      }
    } else {
      // 在线上传验证
      if (!uploadState.form.dateRange || uploadState.form.dateRange.length !== 2) {
        ElMessage.error('请选择单据创建时间范围')
        return false
      }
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
    if (uploadState.form.uploadType === 'offline') {
      // 离线上传逻辑
      const uploadData = {
        file: uploadState.form.file as File,
        datasetName: uploadState.form.datasetName,
        description: uploadState.form.description,
        attributes: uploadState.form.attributes,
      }

      const result: any = await uploadDataset(uploadData)
      ElMessage.success('数据集上传成功!')
      uploadState.dialogVisible = false
      resetUploadForm()
      await getDatasetList()
    } else {
      // 在线上传逻辑
      const requestData = {
        datasetName: uploadState.form.datasetName,
        description: uploadState.form.description,
        attributes: uploadState.form.attributes,
        createTimeStart: uploadState.form.dateRange[0],
        createTimeEnd: uploadState.form.dateRange[1],
        batchStatus: uploadState.form.batchStatus ?? undefined,
        manualIdentifyOwner: uploadState.form.manualIdentifyOwner ?? undefined,
        manualIdentify: uploadState.form.manualIdentify ?? undefined,
        aiIdentifyStatus: uploadState.form.aiIdentifyStatus ?? undefined,
        consumeStatus: uploadState.form.consumeStatus ?? undefined,
        mallIdList: uploadState.form.mallIdList.length > 0 ? uploadState.form.mallIdList : undefined,
      }

      const result: any = await uploadOnlineDataset(requestData)

      ElMessage.success('在线数据集上传成功!')
      uploadState.dialogVisible = false
      resetUploadForm()
      await getDatasetList()
    }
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

// 开始标注
const startAnnotation = (row: any) => {
  router.push({
    name: 'datasetReceiptRecognize',
    query: {
      datasetId: row.id,
      type: 0,
    },
  })
}

// 开始复核
const startReview = (row: any) => {
  router.push({
    name: 'datasetReceiptRecognize',
    query: {
      datasetId: row.id,
      type: 2,
    },
  })
}

// 查看详情
const viewDatasetDetail = (row: any) => {
  router.push({
    name: 'datasetReceiptDetail',
    query: {
      datasetId: row.id,
    },
  })
}

// 查看分析
const viewDatasetAnalysis = (row: any) => {
  const analysisUrl = router.resolve({
    name: 'datasetReceiptAnalysis',
    query: {
      datasetId: row.id,
    },
  }).href
  window.open(analysisUrl, '_blank')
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

// 处理锁定/解锁
const handleLockToggle = async (row: any) => {
  try {
    if (row.locked) {
      // 解锁
      await unlockDataset(row.id)
      ElMessage.success('数据集解锁成功')
    } else {
      // 锁定
      await lockDataset(row.id)
      ElMessage.success('数据集锁定成功')
    }
    // 刷新列表
    getDatasetList()
  } catch (error) {
    console.error('锁定/解锁操作失败:', error)
    ElMessage.error('操作失败，请重试')
  }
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

.help-content {
  padding: 20px 0;
  max-height: 60vh;
  overflow-y: auto;

  .help-section {
    margin-bottom: 24px;

    &:last-child {
      margin-bottom: 0;
    }
  }
}
</style>
