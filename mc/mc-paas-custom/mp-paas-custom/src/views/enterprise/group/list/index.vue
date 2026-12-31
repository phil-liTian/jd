<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="110px" size="large">
          <el-row>
            <el-col :span="7">
              <el-form-item label="企业名称：" prop="enterpriseName">
                <el-input v-model="searchForm.enterpriseName" clearable placeholder="请输入企业名称" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="生效状态：" prop="archiveStatus">
                <el-select v-model="searchForm.archiveStatus" placeholder="不限" clearable size="large">
                  <el-option label="不限" :value="0" />
                  <el-option label="有效" :value="1" />
                  <el-option label="失效" :value="2" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="企业等级：" prop="enterpriseLevel">
                <el-select v-model="searchForm.enterpriseLevel" placeholder="不限" clearable size="large">
                  <el-option label="不限" :value="0" />
                  <el-option label="注册企业会员" :value="1" />
                  <el-option label="高级企业会员" :value="2" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="3" class="mg-btns">
              <el-button size="default" type="primary" @click="handleSearch">查询</el-button>
              <el-button size="default" plain @click="handleReset">重置</el-button>
            </el-col>
          </el-row>
        </el-form>
      </div>

      <div class="mg-toolbar">
        <el-button v-if="isGroup" type="primary" :icon="Plus" @click="handleAdd">新增企业</el-button>
        <el-button v-if="isGroup" type="primary" plain :icon="Upload" @click="handleBatchImport">批量导入</el-button>
        <el-button v-if="isGroup" type="primary" plain :icon="Document" @click="handleImportRecord">批量导入记录</el-button>
        <el-button type="success" plain :icon="Download" @click="handleExport">导出</el-button>
      </div>

      <el-table :data="tableData.data" stripe>
        <el-table-column label="企业名称" prop="enterpriseName" min-width="180">
          <template #default="{ row }">
            <el-button link type="primary" class="mg-name-link" @click="handleView(row)">{{ row.enterpriseName }}</el-button>
          </template>
        </el-table-column>
        <el-table-column label="统一社会信用代码" prop="creditCode" width="200" />
        <el-table-column label="行业类型" prop="industryType" width="140">
          <template #default="{ row }">{{ industryName(row.industryType) }}</template>
        </el-table-column>
        <el-table-column label="企业等级" width="130">
          <template #default="{ row }">
            <el-tag :type="levelTagType(row.enterpriseLevel)" effect="light">{{ levelDesc(row.enterpriseLevel) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="签约状态" width="100">
          <template #default="{ row }">
            <el-tag :type="signStatusTagType(row.signStatus)" effect="light">{{ signStatusDesc(row.signStatus) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="在职员工数" prop="activeEmployeeCount" width="100" />
        <el-table-column label="档案状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.archiveStatus === 1 ? 'success' : 'info'" effect="light">{{ archiveStatusDesc(row.archiveStatus) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="是否黑名单" width="100">
          <template #default="{ row }">
            <el-tag :type="row.blackFlag === 1 ? 'danger' : 'info'" effect="light">{{ blackFlagDesc(row.blackFlag) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="最后更新时间" prop="updateTime" width="170" />
        <el-table-column fixed="right" label="操作" min-width="220">
          <template #default="{ row }">
            <el-button link type="primary" @click="handleView(row)">查看</el-button>
            <el-button v-if="row.editable" link type="primary" @click="handleEdit(row)">编辑</el-button>
            <el-button v-if="row.editable && row.archiveStatus === 1" link type="danger" @click="handleDisable(row)">停用</el-button>
            <el-button v-if="row.editable && row.archiveStatus === 2" link type="success" @click="handleEnable(row)">启用</el-button>
            <el-button v-if="row.editable && row.blackFlag !== 1" link type="danger" @click="handleEditBlack(row, 1)">标记黑名单</el-button>
            <el-button v-if="row.editable && row.blackFlag === 1" link type="warning" @click="handleEditBlack(row, 0)">取消黑名单</el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="mg-pagination-box">
        <el-pagination
          v-model:current-page="searchForm.pageIndex"
          v-model:page-size="searchForm.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 30, 50]"
          layout="total, sizes, prev, pager, next, jumper"
          background
          @size-change="getList"
          @current-change="getList"
        />
      </div>
    </div>

    <el-dialog v-model="batchImportDialog.visible" title="批量导入企业" width="520">
      <el-form :model="batchImportDialog.form" label-width="100px">
        <el-form-item label="上传文件：">
          <div class="inner_content">
            <el-upload
              v-model:file-list="batchImportDialog.form.fileList"
              class="upload-demo"
              action="#"
              :before-upload="handleBeforeImportFile"
              :http-request="(opt) => handleImportUpload(opt)"
              :show-file-list="true"
              :limit="1"
            >
              <el-button :icon="Upload" size="default" :disabled="batchImportDialog.form.fileList.length">上传文件</el-button>
              <template #tip>
                <div class="el-upload__tip">仅支持上传 xlsx 格式文件</div>
              </template>
            </el-upload>
          </div>
        </el-form-item>
      </el-form>
      <div class="batch-import-tips">
        <div>注意：</div>
        <div>1.上传成功后，需点击"开始导入"后启动执行。</div>
        <div>2.需按照模版格式添加数据。<el-link type="primary" @click="downloadTemplate">点击下载模版</el-link></div>
        <div>3.统一社会信用代码集团内唯一，重复行将记为失败。</div>
        <div>4.关联项目列填项目名称，多个用分号分隔；仅集团层生效。</div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" :loading="batchImportDialog.submitting" :disabled="!batchImportDialog.form.fileUrl" @click="doBatchImport">开始导入</el-button>
          <el-button @click="cancelBatchImport">关闭</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { Plus, Download, Upload, Document } from '@element-plus/icons-vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import {
  enterpriseList,
  enterpriseDisablePreview,
  enterpriseDisable,
  enterpriseEnable,
  enterpriseEditBlack,
  enterpriseExportUrl,
  enterpriseBatchImport,
  enterpriseBatchImportTemplateUrl,
} from '@/api/enterprise'
import { uploadFile } from '@/utils/img'
import { useIndustryType } from '@/utils/useIndustryType'

const route = useRoute()
const router = useRouter()
import store from '@/stores'

const title = ref(route.meta.title)
// 集团层带 mgroupID；项目层带 mallId
const isGroup = computed(() => !!route.query.mgroupID)
const mallId = computed(() => Number(route.query.mallID || store.getters.mallId || 0))
const groupId = computed(() => Number(route.query.mgroupID || 0))

const searchForm = reactive({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  groupId: groupId.value,
  enterpriseName: '',
  archiveStatus: 1,
  enterpriseLevel: 0,
})

const tableData = reactive<any>({ data: [], total: 0 })

const { industryName, loadIndustryOptions } = useIndustryType()

const getList = async () => {
  searchForm.mallId = mallId.value
  searchForm.groupId = groupId.value
  const { d } = await enterpriseList(searchForm)
  // 返回结构:d = { bizCode, msg, data: { totalCount, data: [列表] } }
  tableData.data = d?.data?.data || []
  tableData.total = d?.data?.totalCount || 0
}

const handleSearch = () => {
  searchForm.pageIndex = 1
  getList()
}

const handleReset = () => {
  searchForm.enterpriseName = ''
  searchForm.archiveStatus = 1
  searchForm.enterpriseLevel = 0
  handleSearch()
}

const handleAdd = () => {
  router.push({ name: 'enterprise-group-edit', query: navCtx() })
}

const handleView = (row: any) => {
  router.push({ name: 'enterprise-group-detail', query: { ...navCtx(), id: row.id } })
}

const handleEdit = (row: any) => {
  router.push({ name: 'enterprise-group-edit', query: { ...navCtx(), id: row.id } })
}

const queryCtx = () => {
  const q: any = {}
  if (isGroup.value) q.groupID = groupId.value
  else q.mallID = mallId.value
  return q
}

// 页面跳转专用:集团层统一用 mgroupID(与各页面 route.query.mgroupID 约定一致),项目层用 mallID
const navCtx = () => {
  const q: any = {}
  if (isGroup.value) q.mgroupID = groupId.value
  else q.mallID = mallId.value
  return q
}

const handleDisable = async (row: any) => {
  const { d } = await enterpriseDisablePreview({ ...queryCtx(), id: row.id })
  const count = d?.data || 0
  const tip = count > 0
    ? `该企业下当前有 ${count} 条在职员工关系，停用后将自动联动失效。请确认是否停用？`
    : '确认停用该企业档案？'
  await ElMessageBox.confirm(tip, '停用确认', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseDisable({ ...queryCtx(), id: row.id })
  ElMessage.success('已停用')
  getList()
}

const handleEnable = async (row: any) => {
  await ElMessageBox.confirm('确认启用该企业档案？', '启用确认', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseEnable({ ...queryCtx(), id: row.id })
  ElMessage.success('已启用')
  getList()
}

// 编辑黑名单：blackFlag 1 标记 / 0 取消
const handleEditBlack = async (row: any, blackFlag: number) => {
  const tip = blackFlag === 1
    ? '确认将该企业标记为黑名单？'
    : '确认取消该企业黑名单标记？'
  await ElMessageBox.confirm(tip, '黑名单确认', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseEditBlack({ ...queryCtx(), id: row.id, blackFlag })
  ElMessage.success(blackFlag === 1 ? '已标记为黑名单' : '已取消黑名单')
  getList()
}

const handleExport = () => {
  window.location.href = enterpriseExportUrl({ ...searchForm, usePage: false })
}

// 批量导入弹窗
const batchImportDialog = reactive<any>({
  visible: false,
  submitting: false,
  form: { fileList: [], fileUrl: '', fileName: '' },
})

const handleBatchImport = () => {
  batchImportDialog.form = { fileList: [], fileUrl: '', fileName: '' }
  batchImportDialog.visible = true
}

const handleBeforeImportFile = (file: any) => {
  const name = file.name || ''
  const parts = name.split('.')
  const ext = parts[parts.length - 1].toLowerCase()
  if (ext !== 'xlsx' && ext !== 'xls') {
    ElMessage.error('请上传 xlsx/xls 格式文件!')
    return false
  }
  return true
}

const handleImportUpload = async (options: any) => {
  try {
    const res = await uploadFile(options)
    if (res.code === 1) {
      batchImportDialog.form.fileUrl = res.fullPath
      batchImportDialog.form.fileName = options.file?.name || ''
      ElMessage.success('文件上传成功')
    } else {
      ElMessage.error('文件上传失败')
    }
  } catch (e) {
    ElMessage.error('文件上传失败')
  }
}

const downloadTemplate = () => {
  window.open(enterpriseBatchImportTemplateUrl())
}

const doBatchImport = async () => {
  if (!batchImportDialog.form.fileUrl) {
    ElMessage.warning('请先上传文件')
    return
  }
  batchImportDialog.submitting = true
  try {
    await enterpriseBatchImport({
      ...queryCtx(),
      fileUrl: batchImportDialog.form.fileUrl,
      fileName: batchImportDialog.form.fileName,
    })
    ElMessage.success('导入任务已提交，正在异步处理中')
    batchImportDialog.visible = false
    getList()
  } finally {
    batchImportDialog.submitting = false
  }
}

const cancelBatchImport = () => {
  batchImportDialog.visible = false
  batchImportDialog.form = { fileList: [], fileUrl: '', fileName: '' }
}

const handleImportRecord = () => {
  router.push({ name: 'enterprise-group-importRecord', query: navCtx() })
}

const levelDesc = (v: any) => (v === 1 ? '注册企业会员' : v === 2 ? '高级企业会员' : '')
const levelTagType = (v: any) => (v === 2 ? 'primary' : v === 1 ? '' : 'info')
const signStatusDesc = (v: any) => (v === 1 ? '合作中' : v === 2 ? '待签约' : v === 3 ? '已终止' : '')
const signStatusTagType = (v: any) => (v === 1 ? 'success' : v === 2 ? 'warning' : v === 3 ? 'info' : 'info')
const archiveStatusDesc = (v: any) => (v === 1 ? '有效' : v === 2 ? '失效' : '')
const blackFlagDesc = (v: any) => (v === 1 ? '是' : '否')

onMounted(() => {
  loadIndustryOptions()
  getList()
})
</script>

<style scoped lang="scss">
.mg-box { padding: 16px; }
.mg-tit-bar { font-size: 18px; font-weight: 600; margin-bottom: 12px; }
.mg-search-box { margin-bottom: 12px; }
.mg-btns { display: flex; gap: 8px; align-items: flex-start; padding-top: 4px; padding-left: 16px; }
.mg-toolbar { margin-bottom: 12px; display: flex; gap: 8px; }
.mg-pagination-box { margin-top: 16px; display: flex; justify-content: flex-end; }
.mg-name-link { font-weight: 500; padding: 0; height: auto; }
:deep(.el-tag) { font-weight: 500; }
.batch-import-tips { margin-top: 8px; color: #909399; font-size: 13px; line-height: 1.8; }
.inner_content { display: flex; align-items: center; }
</style>
