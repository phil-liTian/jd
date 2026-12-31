<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- 上方：基础信息卡 -->
      <el-card class="info-card" shadow="never">
        <template #header>
          <div class="card-head">
            <span>企业基础信息</span>
            <span class="card-actions">
              <el-button type="primary" link @click="goBack">返回上一页</el-button>
              <el-button v-if="detail.editable" type="primary" link @click="handleEdit">编辑</el-button>
              <el-button v-if="detail.editable && detail.archiveStatus === 1" type="danger" link @click="handleDisable">停用</el-button>
              <el-button v-if="detail.editable && detail.archiveStatus === 2" type="success" link @click="handleEnable">启用</el-button>
            </span>
          </div>
        </template>
        <el-descriptions class="info-desc" :column="3" border label-width="120">
          <el-descriptions-item label="企业名称">{{ detail.enterpriseName }}</el-descriptions-item>
          <el-descriptions-item label="统一社会信用代码">{{ detail.creditCode }}</el-descriptions-item>
          <el-descriptions-item label="行业类型">{{ industryName(detail.industryType) || '-' }}</el-descriptions-item>
          <el-descriptions-item label="联系人姓名">{{ detail.contactName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="联系电话">{{ detail.contactPhone || '-' }}</el-descriptions-item>
          <el-descriptions-item label="签约状态">{{ signStatusDesc(detail.signStatus) }}</el-descriptions-item>
          <el-descriptions-item label="合同有效期">{{ contractRange }}</el-descriptions-item>
          <el-descriptions-item label="企业等级">{{ levelDesc(detail.enterpriseLevel) }}</el-descriptions-item>
          <el-descriptions-item label="档案状态">
            <el-tag :type="detail.archiveStatus === 1 ? 'success' : 'info'">{{ archiveStatusDesc(detail.archiveStatus) }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="关联项目" :span="3">
            <span class="related-malls">{{ (detail.relatedMallNames && detail.relatedMallNames.length) ? detail.relatedMallNames.join('，') : '（未关联）' }}</span>
          </el-descriptions-item>
          <el-descriptions-item label="创建人/创建时间">{{ `${detail.creator || '-'}  ${detail.createTime || ''}` }}</el-descriptions-item>
          <el-descriptions-item label="更新人/更新时间">{{ `${detail.updator || '-'}  ${detail.updateTime || ''}` }}</el-descriptions-item>
        </el-descriptions>
      </el-card>

      <!-- 下方：Tab -->
      <el-card class="tab-card" shadow="never">
        <el-tabs v-model="activeTab">
          <!-- 员工关系 -->
          <el-tab-pane label="员工关系" name="employee">
            <div class="tab-toolbar">
              <el-input v-model="empSearch.mobile" clearable placeholder="手机号(精准)" style="width: 180px" />
              <el-input v-model="empSearch.employeeNo" clearable placeholder="工号(精准)" style="width: 180px" />
              <el-select v-model="empSearch.relationStatus" placeholder="关系状态" style="width: 140px">
                <el-option label="不限" :value="0" />
                <el-option label="在职" :value="1" />
                <el-option label="非企业员工" :value="2" />
              </el-select>
              <el-button type="primary" @click="handleEmpSearch">查询</el-button>
              <el-button v-if="detail.editable" type="primary" :icon="Plus" @click="handleAddEmployee">新增员工关系</el-button>
              <el-button v-if="detail.editable" type="primary" plain :icon="Upload" @click="handleEmpBatchImport">批量导入</el-button>
              <el-button v-if="detail.editable" type="primary" plain :icon="Document" @click="handleEmpImportRecord">批量导入记录</el-button>
              <el-button type="success" plain :icon="Download" @click="handleEmpExport">导出</el-button>
            </div>
            <el-table :data="empData.data" stripe>
              <el-table-column label="用户手机号" prop="mobile" width="140" />
              <el-table-column label="用户姓名" prop="userName" width="120">
                <template #default="{ row }">{{ row.userName || '-' }}</template>
              </el-table-column>
              <el-table-column label="员工工号" prop="employeeNo" width="140" />
              <el-table-column label="岗位信息" prop="position" width="160" />
              <el-table-column label="入职时间" prop="entryTime" width="170" />
              <el-table-column label="关系状态" width="90">
                <template #default="{ row }">
                  <el-tag :type="row.relationStatus === 1 ? 'success' : 'info'">{{ relationStatusDesc(row.relationStatus) }}</el-tag>
                </template>
              </el-table-column>
              <el-table-column label="绑定时间" prop="createTime" width="170" />
              <el-table-column fixed="right" label="操作" min-width="180">
                <template #default="{ row }">
                  <el-button v-if="detail.editable && row.relationStatus === 1" link type="primary" @click="handleEditEmployee(row)">编辑</el-button>
                  <el-button v-if="detail.editable && row.relationStatus === 1" link type="danger" @click="handleMarkResigned(row)">标记非企业员工</el-button>
                </template>
              </el-table-column>
            </el-table>
            <div class="mg-pagination-box">
              <el-pagination
                v-model:current-page="empSearch.pageIndex"
                v-model:page-size="empSearch.pageSize"
                :total="empData.total"
                :page-sizes="[10, 20, 30, 50]"
                layout="total, sizes, prev, pager, next, jumper"
                background
                @size-change="getEmpList"
                @current-change="getEmpList"
              />
            </div>
          </el-tab-pane>

          <!-- 等级变更记录 -->
          <el-tab-pane label="等级变更记录" name="levelLog">
            <div class="tab-toolbar">
              <el-select v-model="logSearch.changeSource" placeholder="变更来源" style="width: 160px">
                <el-option label="不限" :value="0" />
                <el-option label="手动" :value="1" />
                <el-option label="接口" :value="2" />
              </el-select>
              <el-date-picker
                v-model="logSearch.changeRange"
                type="datetimerange"
                value-format="YYYY-MM-DD HH:mm:ss"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="defaultTime"
                style="width: 360px"
              />
              <el-button type="primary" @click="handleLogSearch">查询</el-button>
              <el-button type="success" plain :icon="Download" @click="handleLogExport">导出</el-button>
            </div>
            <el-table :data="logData.data" stripe>
              <el-table-column label="变更前等级" width="140">
                <template #default="{ row }">{{ levelDesc(row.fromLevel) }}</template>
              </el-table-column>
              <el-table-column label="变更后等级" width="140">
                <template #default="{ row }">{{ levelDesc(row.toLevel) }}</template>
              </el-table-column>
              <el-table-column label="变更来源" width="100">
                <template #default="{ row }">{{ changeSourceDesc(row.changeSource) }}</template>
              </el-table-column>
              <el-table-column label="操作人" prop="operator" width="140" />
              <el-table-column label="变更时间" prop="createTime" width="170" />
              <el-table-column label="备注" prop="remark" min-width="200" />
            </el-table>
            <div class="mg-pagination-box">
              <el-pagination
                v-model:current-page="logSearch.pageIndex"
                v-model:page-size="logSearch.pageSize"
                :total="logData.total"
                :page-sizes="[10, 20, 30, 50]"
                layout="total, sizes, prev, pager, next, jumper"
                background
                @size-change="getLogList"
                @current-change="getLogList"
              />
            </div>
          </el-tab-pane>
        </el-tabs>
      </el-card>
    </div>

    <!-- 新增员工关系弹窗 -->
    <el-dialog v-model="empDialog.visible" :title="empDialog.isEdit ? '编辑员工关系' : '新增员工关系'" width="520">
      <el-form ref="empFormRef" :model="empDialog.form" :rules="empRules" label-width="110px">
        <el-form-item v-if="!empDialog.isEdit" label="用户手机号" prop="mobile">
          <el-input v-model="empDialog.form.mobile" placeholder="请输入手机号" />
        </el-form-item>
        <el-form-item v-else label="用户手机号">
          <span>{{ empDialog.form.mobile }}</span>
        </el-form-item>
        <el-form-item label="用户姓名" prop="userName">
          <el-input v-model="empDialog.form.userName" maxlength="50" placeholder="请输入用户姓名" />
        </el-form-item>
        <el-form-item label="员工工号" prop="employeeNo">
          <el-input v-model="empDialog.form.employeeNo" maxlength="50" show-word-limit placeholder="请输入员工工号" />
        </el-form-item>
        <el-form-item label="岗位信息" prop="position">
          <el-input v-model="empDialog.form.position" maxlength="100" show-word-limit placeholder="请输入岗位信息" />
        </el-form-item>
        <el-form-item label="入职时间" prop="entryTime">
          <el-date-picker v-model="empDialog.form.entryTime" type="date" value-format="YYYY-MM-DD" placeholder="选填" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="empDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="handleEmpSubmit">确认</el-button>
      </template>
    </el-dialog>

    <!-- 员工关系批量导入弹窗 -->
    <el-dialog v-model="empImportDialog.visible" title="批量导入员工关系" width="520">
      <el-form label-width="100px">
        <el-form-item label="上传文件：">
          <div class="inner_content">
            <el-upload
              v-model:file-list="empImportDialog.form.fileList"
              class="upload-demo"
              action="#"
              :before-upload="handleBeforeEmpImportFile"
              :http-request="(opt) => handleEmpImportUpload(opt)"
              :show-file-list="true"
              :limit="1"
            >
              <el-button :icon="Upload" size="default" :disabled="empImportDialog.form.fileList.length">上传文件</el-button>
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
        <div>2.需按照模版格式添加数据。<el-link type="primary" @click="downloadEmpTemplate">点击下载模版</el-link></div>
        <div>3.用户手机号必填，非我方mp用户也可导入。</div>
        <div>4.同企业同手机号在职不可重复，重复行将记为失败。</div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" :loading="empImportDialog.submitting" :disabled="!empImportDialog.form.fileUrl" @click="doEmpBatchImport">开始导入</el-button>
          <el-button @click="cancelEmpBatchImport">关闭</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { Plus, Download, Upload, Document } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  enterpriseDetail,
  enterpriseDisablePreview,
  enterpriseDisable,
  enterpriseEnable,
  enterpriseEmployeeList,
  enterpriseEmployeeAdd,
  enterpriseEmployeeEdit,
  enterpriseEmployeeMarkResigned,
  enterpriseEmployeeExportUrl,
  enterpriseEmployeeBatchImport,
  enterpriseEmployeeBatchImportTemplateUrl,
  enterpriseLevelLogList,
  enterpriseLevelLogExportUrl,
} from '@/api/enterprise'
import { uploadFile } from '@/utils/img'
import { useIndustryType } from '@/utils/useIndustryType'

const route = useRoute()
const router = useRouter()

const mallId = computed(() => Number(route.query.mallID || 0))
const groupId = computed(() => Number(route.query.mgroupID || 0))
const enterpriseId = computed(() => Number(route.query.id || 0))
// 集团层带 mgroupID；项目层带 mallID
const isGroup = computed(() => !!route.query.mgroupID)
// 页面跳转专用:集团层用 mgroupID(与各页面 route.query.mgroupID 约定一致),项目层用 mallID
const navCtx = () => {
  const q: any = {}
  if (isGroup.value) q.mgroupID = groupId.value
  else q.mallID = mallId.value
  return q
}
const ctx = computed(() => ({
  mallId: mallId.value,
  groupId: groupId.value,
  enterpriseId: enterpriseId.value,
}))

const detail = reactive<any>({})

const { industryName, loadIndustryOptions } = useIndustryType()
const activeTab = ref('employee')
const defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

const loadDetail = async () => {
  const { d } = await enterpriseDetail({ id: enterpriseId.value, mallId: mallId.value, groupId: groupId.value })
  Object.assign(detail, d?.data || {})
}

const goBack = () => router.back()
const handleEdit = () => router.push({ name: 'enterprise-group-edit', query: { ...navCtx(), id: enterpriseId.value } })
const handleDisable = async () => {
  const { d } = await enterpriseDisablePreview({ id: enterpriseId.value, mallId: mallId.value, groupId: groupId.value })
  const count = d?.data || 0
  const tip = count > 0 ? `该企业下当前有 ${count} 条在职员工关系，停用后将自动联动失效。请确认是否停用？` : '确认停用该企业档案？'
  await ElMessageBox.confirm(tip, '停用确认', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseDisable({ id: enterpriseId.value, mallId: mallId.value, groupId: groupId.value })
  ElMessage.success('已停用')
  loadDetail()
  if (activeTab.value === 'employee') getEmpList()
}
const handleEnable = async () => {
  await ElMessageBox.confirm('确认启用该企业档案？', '启用确认', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseEnable({ id: enterpriseId.value, mallId: mallId.value, groupId: groupId.value })
  ElMessage.success('已启用')
  loadDetail()
}

// region 员工关系
const empSearch = reactive<any>({ pageIndex: 1, pageSize: 10, ...ctx.value, mobile: '', employeeNo: '', relationStatus: 1 })
const empData = reactive<any>({ data: [], total: 0 })
const getEmpList = async () => {
  Object.assign(empSearch, ctx.value)
  const { d } = await enterpriseEmployeeList(empSearch)
  empData.data = d?.data?.data || []
  empData.total = d?.data?.totalCount || 0
}
const handleEmpSearch = () => { empSearch.pageIndex = 1; getEmpList() }
const handleEmpExport = () => {
  window.location.href = enterpriseEmployeeExportUrl({ ...empSearch, usePage: false })
}

const empDialog = reactive<any>({ visible: false, isEdit: false, form: {} })
const empFormRef = ref<FormInstance>()
const empRules: FormRules = {
  mobile: [{ required: true, message: '手机号不能为空', trigger: 'blur' }, { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' }],
}
const handleAddEmployee = () => {
  empDialog.isEdit = false
  empDialog.form = { ...ctx.value, mobile: '', userName: '', employeeNo: '', position: '', entryTime: '' }
  empDialog.visible = true
}
const handleEditEmployee = (row: any) => {
  empDialog.isEdit = true
  empDialog.form = { ...ctx.value, id: row.id, mobile: row.mobile, userName: row.userName, employeeNo: row.employeeNo, position: row.position, entryTime: row.entryTime }
  empDialog.visible = true
}
const handleEmpSubmit = async () => {
  await empFormRef.value?.validate()
  let res: any
  if (empDialog.isEdit) {
    res = await enterpriseEmployeeEdit(empDialog.form)
  } else {
    res = await enterpriseEmployeeAdd(empDialog.form)
  }
  // 响应拦截器对业务错误（如手机号重复）只弹出提示、不 reject，需根据返回体判断是否成功；失败时保留弹框供用户修正
  // 接口层成功(m===1)后还需判断业务码 d.bizCode：仅 bizCode===1 视为业务成功，否则提示 d.msg 并保留弹框
  const biz = res?.d
  if (res && (res.m === 1 || res.success) && biz && biz.bizCode === 1) {
    ElMessage.success(empDialog.isEdit ? '编辑成功' : '新增成功')
    empDialog.visible = false
    getEmpList()
  } else {
    ElMessage.error(biz?.msg || '保存失败')
  }
}
const handleMarkResigned = async (row: any) => {
  await ElMessageBox.confirm('确认将该员工标记为非企业员工？', '标记非企业员工', { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' })
  await enterpriseEmployeeMarkResigned({ id: row.id, enterpriseId: enterpriseId.value, mallId: mallId.value, groupId: groupId.value })
  ElMessage.success('已标记非企业员工')
  getEmpList()
}

// 员工关系批量导入弹窗
const empImportDialog = reactive<any>({
  visible: false,
  submitting: false,
  form: { fileList: [], fileUrl: '', fileName: '' },
})
const handleEmpBatchImport = () => {
  empImportDialog.form = { fileList: [], fileUrl: '', fileName: '' }
  empImportDialog.visible = true
}
const handleBeforeEmpImportFile = (file: any) => {
  const name = file.name || ''
  const parts = name.split('.')
  const ext = parts[parts.length - 1].toLowerCase()
  if (ext !== 'xlsx' && ext !== 'xls') {
    ElMessage.error('请上传 xlsx/xls 格式文件!')
    return false
  }
  return true
}
const handleEmpImportUpload = async (options: any) => {
  try {
    const res = await uploadFile(options)
    if (res.code === 1) {
      empImportDialog.form.fileUrl = res.fullPath
      empImportDialog.form.fileName = options.file?.name || ''
      ElMessage.success('文件上传成功')
    } else {
      ElMessage.error('文件上传失败')
    }
  } catch (e) {
    ElMessage.error('文件上传失败')
  }
}
const downloadEmpTemplate = () => {
  window.open(enterpriseEmployeeBatchImportTemplateUrl())
}
const doEmpBatchImport = async () => {
  if (!empImportDialog.form.fileUrl) {
    ElMessage.warning('请先上传文件')
    return
  }
  empImportDialog.submitting = true
  try {
    await enterpriseEmployeeBatchImport({
      mallId: mallId.value,
      groupId: groupId.value,
      enterpriseId: enterpriseId.value,
      fileUrl: empImportDialog.form.fileUrl,
      fileName: empImportDialog.form.fileName,
    })
    ElMessage.success('导入任务已提交，正在异步处理中')
    empImportDialog.visible = false
    getEmpList()
  } finally {
    empImportDialog.submitting = false
  }
}
const cancelEmpBatchImport = () => {
  empImportDialog.visible = false
  empImportDialog.form = { fileList: [], fileUrl: '', fileName: '' }
}
const handleEmpImportRecord = () => {
  router.push({
    name: 'enterprise-group-importRecord',
    query: { ...navCtx(), bizType: 2, enterpriseId: enterpriseId.value },
  })
}
// endregion

// region 等级变更记录
const logSearch = reactive<any>({ pageIndex: 1, pageSize: 10, ...ctx.value, changeSource: 0, changeRange: [], changeStartTime: '', changeEndTime: '' })
const logData = reactive<any>({ data: [], total: 0 })
const getLogList = async () => {
  Object.assign(logSearch, ctx.value)
  if (logSearch.changeRange && logSearch.changeRange.length === 2) {
    logSearch.changeStartTime = logSearch.changeRange[0]
    logSearch.changeEndTime = logSearch.changeRange[1]
  } else {
    logSearch.changeStartTime = ''
    logSearch.changeEndTime = ''
  }
  const { d } = await enterpriseLevelLogList(logSearch)
  logData.data = d?.data?.data || []
  logData.total = d?.data?.totalCount || 0
}
const handleLogSearch = () => { logSearch.pageIndex = 1; getLogList() }
const handleLogExport = () => {
  window.location.href = enterpriseLevelLogExportUrl({ ...logSearch, usePage: false })
}
// endregion

const contractRange = computed(() => (detail.contractStartTime && detail.contractEndTime) ? `${detail.contractStartTime} 至 ${detail.contractEndTime}` : '-')
const levelDesc = (v: any) => (v === 1 ? '注册企业会员' : v === 2 ? '高级企业会员' : '')
const signStatusDesc = (v: any) => (v === 1 ? '合作中' : v === 2 ? '待签约' : v === 3 ? '已终止' : '')
const archiveStatusDesc = (v: any) => (v === 1 ? '有效' : v === 2 ? '失效' : '')
const relationStatusDesc = (v: any) => (v === 1 ? '在职' : v === 2 ? '非企业员工' : '')
const changeSourceDesc = (v: any) => (v === 1 ? '手动' : v === 2 ? '接口' : '')

onMounted(async () => {
  await loadIndustryOptions()
  await loadDetail()
  await getEmpList()
  await getLogList()
})
</script>

<style scoped lang="scss">
.mg-box { padding: 16px; }
.info-card, .tab-card { margin-bottom: 16px; }
.card-head { display: flex; justify-content: space-between; align-items: center; font-weight: 600; }
.tab-toolbar { display: flex; gap: 8px; margin-bottom: 12px; flex-wrap: wrap; align-items: center; }
.mg-pagination-box { margin-top: 16px; display: flex; justify-content: flex-end; }
.related-malls { display: inline-block; width: 100%; word-break: break-all; white-space: normal; line-height: 1.6; }
// el-descriptions：label 固定宽度不换行，content 按内容自适应（不强制均分），仅设最小宽度兜底
.info-desc :deep(.el-descriptions__label) { width: 120px; white-space: nowrap; }
.info-desc :deep(.el-descriptions__content) { min-width: 140px; word-break: break-word; }
.batch-import-tips { margin-top: 8px; color: #909399; font-size: 13px; line-height: 1.8; }
.inner_content { display: flex; align-items: center; }
</style>
