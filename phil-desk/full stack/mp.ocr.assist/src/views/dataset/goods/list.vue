<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="数据集名称">
              <el-input v-model="formData.name" placeholder="请输入数据集名称" clearable @keyup.enter="getDatasetList" />
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button round type="primary" plain :icon="Search" @click="getDatasetList">查询</el-button>
          <el-button round @click="resetSearchForm">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button v-if="hasImportPermission" type="primary" :icon="Upload"
            @click="uploadState.dialogVisible = true"> 上传数据集 </el-button>
        </div>

        <div class="page-table">
          <div class="table-container">
            <el-table :data="tableData" style="width:100%" v-loading="loading"
              element-loading-text="正在加载数据集列表..." :row-style="rowStyle">
              <el-table-column prop="name" label="数据集名称" show-overflow-tooltip />
              <el-table-column prop="receiptCount" label="总数" width="100">
                <template #default="scope"> {{ scope.row.receiptCount }} </template>
              </el-table-column>
              <el-table-column prop="needAnnotate" label="待标注" width="100" />
              <el-table-column prop="needReview" label="待复核" width="100" />
              <el-table-column prop="description" label="描述" show-overflow-tooltip />
              <el-table-column prop="createTime" label="上传时间" width="160">
                <template #default="{ row }">
                  {{ formatDate(row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="200">
                <template #default="{ row }">
                  <el-button v-if="hasAnnotatePermission" size="large" type="primary" link @click="startAnnotation(row)"
                    :disabled="row.needAnnotate === 0">
                    标注
                  </el-button>
                  <el-button v-if="hasReviewPermission" size="large" type="primary" link @click="startReview(row)"
                    :disabled="row.needReview === 0">
                    复核
                  </el-button>
                  <el-button v-if="hasDetailPermission" size="large" type="primary" link
                    @click="viewDatasetDetail(row)">
                    详情
                  </el-button>
                  <!-- <el-button v-if="hasAnalysisPermission" size="large" type="primary" link @click="viewAnalysis(row)">
                    分析
                  </el-button> -->
                </template>
              </el-table-column>
            </el-table>
          </div>

          <el-pagination v-model:current-page="pageing.page" v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes" :total="pageing.total" layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange" @current-change="handleCurrentChange" />
        </div>
      </div>

      <el-dialog v-model="uploadState.dialogVisible" title="上传数据集" width="600px" @close="resetUploadForm">
        <el-form ref="uploadFormRef" :model="uploadState.form" :rules="uploadRules" label-width="120px">
          <el-form-item label="数据集名称" prop="name">
            <el-input v-model="uploadState.form.name" />
          </el-form-item>
          <el-form-item label="描述" prop="description">
            <el-input type="textarea" v-model="uploadState.form.description" />
          </el-form-item>
          <el-form-item label="上传文件" prop="file">
            <el-upload ref="uploadRef" :auto-upload="false" :on-change="handleFileChange" :on-remove="handleFileRemove"
              accept=".xlsx,.xls,.csv" :limit="1">
              <el-button type="primary" :icon="Upload">选择文件</el-button>
              <template #tip>
                <div class="el-upload__tip">支持.xlsx、.xls或.csv格式文件</div>
              </template>
            </el-upload>
          </el-form-item>
          <!-- 上传示例 -->
          <el-form-item label="表头示例">
            <div class="upload-example">
              <div>图片地址、商品名称、数量、单价、金额</div>
            </div>
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="uploadState.dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleUploadSubmit" :loading="uploadState.uploading">提交</el-button>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter } from 'vue-router'
import { getDatasetList as getDatasetListApi, uploadDataset } from '@/api/goods'
import { ElMessage } from 'element-plus'
import { Search, Upload } from '@element-plus/icons-vue'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

// 权限检查
const hasImportPermission = computed(() => globalStore.checkPermission('MC_GOODS_IMPORT'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_GOODS_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_GOODS_REVIEW'))
const hasDetailPermission = computed(() => globalStore.checkPermission('MC_GOODS_DETAIL_LIST'))
const hasAnalysisPermission = computed(() => globalStore.checkPermission('MC_GOODS_ANALYSIS'))

const formData = reactive({ name: '' })

const pageing = reactive({ page: 1, size: 20, sizes: [10, 20, 50], total: 0 })
const tableData = ref([])
const loading = ref(false)

const uploadState = reactive({ dialogVisible: false, uploading: false, form: { name: '', description: '', file: null as File | null } })
const uploadFormRef = ref<any>(null)

// 上传表单校验规则
const uploadRules = reactive({
  name: [
    { required: true, message: '请输入数据集名称', trigger: 'blur' },
    { min: 2, max: 50, message: '长度在 2 到 50 个字符', trigger: 'blur' },
  ],
  description: [
    { required: false, message: '请输入描述', trigger: 'blur' },
    { min: 2, max: 100, message: '长度在 2 到 100 个字符', trigger: 'blur' },
  ],
  file: [{ required: true, message: '请选择Excel或CSV文件', trigger: 'change' }],
})

onMounted(() => { getDatasetList() })

const resetSearchForm = () => { formData.name = ''; getDatasetList() }

const getDatasetList = async () => {
  try {
    loading.value = true
    const params = { pageIndex: pageing.page, pageSize: pageing.size, name: formData.name || undefined }
    const res: any = await getDatasetListApi(params)
    const responseData = res.data || {}
    tableData.value = responseData.data || []
    pageing.total = responseData.totalCount || 0
  } catch (e) {
    ElMessage.error('获取数据失败')
  } finally { loading.value = false }
}

const formatDate = (s: string) => { if (!s) return '-'; return new Date(s).toLocaleString('zh-CN') }

const rowStyle = () => {
  return {
    height: '60px',
    lineHeight: '40px',
  }
}

const handleSizeChange = (size: number) => { pageing.size = size; getDatasetList() }
const handleCurrentChange = (page: number) => { pageing.page = page; getDatasetList() }

const startAnnotation = (row: any) => { router.push({ name: 'datasetGoodsRecognize', query: { datasetId: row.id, type: 0 } }) }
const startReview = (row: any) => { router.push({ name: 'datasetGoodsRecognize', query: { datasetId: row.id, type: 2 } }) }
const viewDatasetDetail = (row: any) => { router.push({ name: 'datasetGoodsDetail', query: { datasetId: row.id } }) }
const viewAnalysis = (row: any) => { router.push({ name: 'datasetGoodsAnalysis', query: { datasetId: row.id } }) }

const handleFileChange = (file: any) => { uploadState.form.file = file.raw }
const handleFileRemove = () => { uploadState.form.file = null }
const resetUploadForm = () => { uploadState.uploading = false; uploadState.form = { name: '', description: '', file: null } }

const handleUploadSubmit = async () => {
  if (!uploadState.form.file || !uploadState.form.name) { ElMessage.error('请填写名称并选择文件'); return }
  uploadState.uploading = true
  try {
    const uploadData = { file: uploadState.form.file, name: uploadState.form.name, description: uploadState.form.description }
    const res: any = await uploadDataset(uploadData)
    if (res?.bizCode === 2) { ElMessage.error(res.msg) } else { ElMessage.success('上传成功'); uploadState.dialogVisible = false; resetUploadForm(); await getDatasetList() }
  } catch (e) { ElMessage.error('上传失败') } finally { uploadState.uploading = false }
}
</script>

<style scoped lang="scss">
.pageManage {
  padding-top: 60px
}

.page-table {
  margin-top: 20px
}

.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
  }
}
</style>
