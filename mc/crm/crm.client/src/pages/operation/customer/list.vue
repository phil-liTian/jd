<route lang="json">
{
  "name": "customerList",
  "meta": {
    "auth": true,
    "title": "客户列表"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <div class="header-content">
        <h2>客户列表</h2>
        <el-select v-model="selectedTier" placeholder="请选择客户方案" :loading="tierLoading" class="tier-select" @change="handleTierChange">
          <el-option v-for="item in tierOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
        <span v-if="selectedTier" class="tier-id-display">客户方案ID: {{ selectedNo }}</span>
      </div>
    </div>
    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" label-width="80px">
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="客户ID">
              <el-input v-model="searchForm.customerId" placeholder="请输入客户ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="客户编号">
              <el-input v-model="searchForm.customerNo" placeholder="请输入客户编号" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号">
              <el-input v-model="searchForm.mobile" placeholder="请输入手机号" clearable maxlength="11" @input="searchForm.mobile = searchForm.mobile.replace(/[^\d]/g, '')" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker v-model="searchForm.dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="客户状态">
              <el-select v-model="searchForm.customerStatus" placeholder="请选择状态" clearable style="width: 100%">
                <el-option label="全部" value="" />
                <el-option label="未激活" value="UNACTIVATED" />
                <el-option label="正常" value="NORMAL" />
                <el-option label="冻结" value="FROZEN" />
                <el-option label="已注销" value="CANCELLED" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24" style="text-align: right">
            <el-form-item>
              <el-button type="primary" @click="handleSearch" icon="Search">查询</el-button>
              <el-button @click="handleReset" icon="Refresh">重置</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>

    <!-- 新增客户弹框 -->
    <el-dialog v-model="addDialogVisible" title="新增客户" width="700px" :close-on-click-modal="false" @close="handleDialogClose">
      <div class="dialog-program-tip">
        <el-icon><InfoFilled /></el-icon>
        当前客户方案ID：<strong>{{ selectedNo || '—' }}</strong>
      </div>
      <el-form ref="addFormRef" :model="addForm" :rules="addFormRules" label-width="100px" class="add-form">
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="addForm.mobile" placeholder="请输入手机号" clearable maxlength="11" @input="addForm.mobile = addForm.mobile.replace(/[^\d]/g, '')" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="客户名称" prop="customerName">
              <el-input v-model="addForm.customerName" placeholder="请输入客户名称" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="来源项目" prop="projectId">
              <el-select v-model="addForm.projectId" placeholder="请选择来源项目" clearable :loading="projectLoading" style="width: 100%">
                <el-option v-for="item in projectOptions" :key="item.projectId" :label="item.projectName" :value="item.projectId" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="性别" prop="gender">
              <el-select v-model="addForm.gender" placeholder="请选择性别" clearable style="width: 100%">
                <el-option label="男" value="MALE" />
                <el-option label="女" value="FEMALE" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="出生日期" prop="birthDate">
              <el-date-picker v-model="addForm.birthDate" type="date" placeholder="请选择出生日期" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮箱地址" prop="email">
              <el-input v-model="addForm.email" placeholder="请输入邮箱地址" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮编" prop="postalCode">
              <el-input v-model="addForm.postalCode" placeholder="请输入邮编" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="国籍" prop="nationality">
              <el-input v-model="addForm.nationality" placeholder="请输入国籍" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="学历" prop="education">
              <el-select v-model="addForm.education" placeholder="请选择学历" clearable style="width: 100%">
                <el-option label="初中及以下" value="JUNIOR" />
                <el-option label="高中/中专" value="HIGH_SCHOOL" />
                <el-option label="大专" value="COLLEGE" />
                <el-option label="本科" value="BACHELOR" />
                <el-option label="硕士" value="MASTER" />
                <el-option label="博士及以上" value="DOCTOR" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="职业" prop="occupation">
              <el-input v-model="addForm.occupation" placeholder="请输入职业" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="居住地类型" prop="residenceType">
              <el-select v-model="addForm.residenceType" placeholder="请选择居住地类型" clearable style="width: 100%">
                <el-option label="城市" value="URBAN" />
                <el-option label="农村" value="RURAL" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="地址" prop="address">
              <el-input v-model="addForm.address" placeholder="请输入地址" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-divider />
          </el-col>
          <el-col :span="24">
            <el-form-item label="新增备注" prop="remark">
              <el-input v-model="addForm.remark" placeholder="请输入备注" type="textarea" clearable />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button @click="handleDialogClose">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>

    <!-- 客户明细列表 -->
    <div class="table-container">
      <div class="table-header">
        <span class="table-title">客户明细</span>
        <div class="table-actions">
          <el-button v-if="canAdd && deployEdition !== 'base'" type="primary" @click="handleAdd">新增客户</el-button>
          <el-button :loading="exportLoading" @click="handleExport">导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <template #empty>
          <el-empty :description="emptyStateText" :image-size="80" />
        </template>
        <el-table-column label="客户ID" prop="id" width="80" />
        <el-table-column label="TID" prop="tid" width="200" show-overflow-tooltip />
        <el-table-column label="客户编号" prop="customerNo" min-width="280" show-overflow-tooltip />
        <el-table-column label="手机号" prop="mobile" width="140" />
        <el-table-column label="客户名称" prop="customerName" min-width="120" show-overflow-tooltip />
        <el-table-column label="客户状态" prop="customerStatusName" width="100">
          <template #default="{ row }">
            <el-tag
              :type="
                row.customerStatus === 'NORMAL'
                  ? 'success'
                  : row.customerStatus === 'UNACTIVATED'
                    ? 'info'
                    : row.customerStatus === 'FROZEN'
                      ? 'warning'
                      : 'danger'
              "
              size="small"
            >
              {{ row.customerStatusName || row.customerStatus }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" prop="createTime" width="170" />
        <el-table-column label="最后更新时间" prop="updateTime" width="170" />
        <el-table-column label="操作" fixed="right" width="160">
          <template #default="{ row }">
            <el-button v-if="checkPermission('API_customer_detail360')" type="primary" link @click="handleView(row)">查看</el-button>
            <el-button
              v-if="(row.customerStatus === 'NORMAL' && canFreeze && checkPermission('API_customer_freeze')) || (row.customerStatus === 'FROZEN' && canUnfreeze && checkPermission('API_customer_unfreeze'))"
              :type="row.customerStatus === 'NORMAL' ? 'warning' : 'success'"
              link
              @click="handleFreezeToggle(row)"
            >
              {{ row.customerStatus === 'NORMAL' ? '冻结' : '解冻' }}
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <div class="pagination-wrap">
        <el-pagination
          v-model:current-page="tableData.pageNum"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchCustomerList"
          @current-change="fetchCustomerList"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { InfoFilled } from '@element-plus/icons-vue'
import { getCustomerPage, createCustomer, getSelectDataCustomerList, getProjectList, freezeCustomer, unfreezeCustomer, getCustProgramConfigQuery, getEnvConfig } from '@/api/customer'
import { saveLastSelection, findLastSelectedOption, SelectionKey } from '@/utils/lastSelection'
import checkPermission from '@/utils/permission'

const loading = ref(false)

// 当前客户方案ID
const currentProgramId = ref<number>()

// 客户方案下拉
const selectedTier = ref<number>()
const selectedNo = ref<string>('')
const tierOptions = ref<{ label: string; value: number; code: string }[]>([])
const tierLoading = ref(false)

// 新增弹框
const addDialogVisible = ref(false)
const submitLoading = ref(false)
const addFormRef = ref<FormInstance>()

const router = useRouter()
const route = useRoute()

const addForm = reactive({
  mobile: '',
  customerName: '',
  projectId: undefined as number | undefined,
  gender: '',
  birthDate: '',
  email: '',
  postalCode: '',
  nationality: '',
  education: '',
  occupation: '',
  residenceType: '',
  address: '',
  remark: ''
})

// 来源项目下拉
const projectOptions = ref<{ projectId: number; projectName: string }[]>([])
const projectLoading = ref(false)

const addFormRules = {
  mobile: [
    { required: true, message: '请输入手机号', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号格式', trigger: 'blur' }
  ],
  customerName: [{ required: true, message: '请输入客户名称', trigger: 'blur' }],
  projectId: [{ required: true, message: '请选择来源项目', trigger: 'change' }]
}

const resetAddForm = () => {
  addForm.mobile = ''
  addForm.customerName = ''
  addForm.projectId = undefined
  addForm.gender = ''
  addForm.birthDate = ''
  addForm.email = ''
  addForm.postalCode = ''
  addForm.nationality = ''
  addForm.education = ''
  addForm.occupation = ''
  addForm.residenceType = ''
  addForm.address = ''
}

const handleDialogClose = () => {
  addDialogVisible.value = false
  addFormRef.value?.clearValidate()
  resetAddForm()
}

const handleSubmit = async () => {
  if (!addFormRef.value) return
  await addFormRef.value.validate(async (valid) => {
    if (!valid) return
    submitLoading.value = true
    try {
      const params: any = {
        progId: currentProgramId.value,
        mobile: addForm.mobile,
        customerName: addForm.customerName,
        projectId: addForm.projectId
      }
      if (addForm.gender) params.gender = addForm.gender
      if (addForm.birthDate) params.birthDate = addForm.birthDate
      if (addForm.email) params.email = addForm.email
      if (addForm.postalCode) params.postalCode = addForm.postalCode
      if (addForm.nationality) params.nationality = addForm.nationality
      if (addForm.education) params.education = addForm.education
      if (addForm.occupation) params.occupation = addForm.occupation
      if (addForm.residenceType) params.residenceType = addForm.residenceType
      if (addForm.address) params.address = addForm.address
      if (addForm.remark) params.remark = addForm.remark
      const res: any = await createCustomer(params)
      if (res && res.bizCode === 1) {
        ElMessage.success('新增客户成功')
        handleDialogClose()
        fetchCustomerList()
      }
    } catch (error) {
      console.error('新增客户失败:', error)
    } finally {
      submitLoading.value = false
    }
  })
}

// 加载客户方案下拉选项，initialProgId 为优先选中的方案ID（如从详情页返回时传入）
const loadTierOptions = async (initialProgId?: number) => {
  try {
    tierLoading.value = true
    const res: any = await getSelectDataCustomerList({})
    if (res && res.bizCode === 1 && res.data?.programList?.length) {
      tierOptions.value = res.data.programList.map((item: any) => ({
        label: item.progName || '',
        value: item.custProgId as number,
        code: item.progNo || ''
      }))
      // 优先使用传入的 initialProgId
      let matchedOption = initialProgId ? tierOptions.value.find(item => item.value === initialProgId) : null
      // 其次尝试恢复上次选择
      if (!matchedOption) {
        matchedOption = findLastSelectedOption(SelectionKey.CUSTOMER_PROGRAM, tierOptions.value, 'value')
      }
      const defaultOption = matchedOption || (tierOptions.value.length > 0 ? tierOptions.value[0] : null)
      if (defaultOption) {
        selectedTier.value = defaultOption.value
        selectedNo.value = defaultOption.code
        currentProgramId.value = defaultOption.value
        // 保存选中的方案ID到 localStorage
        saveLastSelection(SelectionKey.CUSTOMER_PROGRAM, defaultOption.value)
      }
    }
  } catch (error) {
    console.error('获取客户方案失败:', error)
  } finally {
    tierLoading.value = false
  }
  loadProgramConfigOptions()
  // 方案加载完成后再请求列表，确保 currentProgramId 已赋值
  fetchCustomerList()
}

// 处理客户方案变更
const handleTierChange = (value: number) => {
  selectedTier.value = value || undefined
  if (value) {
    const selected = tierOptions.value.find((item) => item.value === value)
    selectedNo.value = selected?.code || ''
    currentProgramId.value = value
    // 保存选中的方案ID到 localStorage
    saveLastSelection(SelectionKey.CUSTOMER_PROGRAM, value)
  } else {
    selectedNo.value = ''
    currentProgramId.value = undefined
  }
  tableData.pageNum = 1
  loadProgramConfigOptions()
  fetchCustomerList()
}

const searchForm = reactive({
  id: '',
  customerId: '',
  customerNo: '',
  mobile: '',
  dateRange: [] as string[],
  customerStatus: ''
})

const tableData = reactive<{
  pageNum: number
  pageSize: number
  total: number
  data: any[]
}>({
  pageNum: 1,
  pageSize: 20,
  total: 0,
  data: []
})

const actionConfig = ref<Set<string>>(new Set())

const canAdd = computed(() => actionConfig.value.has('add'))
const canFreeze = computed(() => actionConfig.value.has('freeze'))
const canUnfreeze = computed(() => actionConfig.value.has('unfreeze'))

// 空态文案：区分「当前集团下无任何可用客户方案」与「尚未选择客户方案」两种情形
const emptyStateText = computed(() => {
  if (currentProgramId.value) return '暂无数据'
  if (tierLoading.value) return '加载中…'
  return tierOptions.value.length === 0 ? '当前集团下暂无可用客户方案，请切换集团或联系管理员开通权限' : '请先选择客户方案'
})

const fetchCustomerList = async () => {
  // 生效客户方案为空（当前集团无可用方案或尚未选择）时不发查询，避免无参请求被后端校验拒绝
  if (!currentProgramId.value) {
    tableData.data = []
    tableData.total = 0
    return
  }
  loading.value = true
  try {
    const params: any = {
      progId: currentProgramId.value,
      pageNum: tableData.pageNum,
      pageSize: tableData.pageSize
    }
    if (searchForm.customerId) params.customerId = searchForm.customerId
    if (searchForm.customerNo) params.customerNo = searchForm.customerNo
    if (searchForm.mobile) params.mobile = searchForm.mobile
    if (searchForm.customerStatus) params.customerStatus = searchForm.customerStatus
    if (searchForm.dateRange?.[0]) params.createTimeStart = searchForm.dateRange[0] + ' 00:00:00'
    if (searchForm.dateRange?.[1]) params.createTimeEnd = searchForm.dateRange[1] + ' 23:59:59'
    const res: any = await getCustomerPage(params)

    if (res?.d?.bizCode === 1) {
      const page = res.d.data || {}
      tableData.data = page.records || []
      tableData.total = page.total || 0
    } else {
      tableData.data = []
      tableData.total = 0
      // returnOrg 请求拦截器不弹错，业务失败必须在此提示，否则被静默吞成空列表
      ElMessage.error(res?.d?.msg || '查询客户列表失败')
    }
  } catch (error) {
    console.error('获取客户列表失败:', error)
    tableData.data = []
    tableData.total = 0
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  tableData.pageNum = 1
  fetchCustomerList()
}

const handleReset = () => {
  searchForm.customerId = ''
  searchForm.customerNo = ''
  searchForm.mobile = ''
  searchForm.dateRange = []
  searchForm.customerStatus = ''
  tableData.pageNum = 1
  fetchCustomerList()
}

const handleAdd = () => {
  addDialogVisible.value = true
  loadProjectOptions()
}

// 加载来源项目列表
const loadProjectOptions = async () => {
  if (!currentProgramId.value) return
  try {
    projectLoading.value = true
    const res: any = await getProjectList({ progId: currentProgramId.value })
    if (res && res.bizCode === 1 && res.data?.projectList?.length) {
      projectOptions.value = res.data.projectList
    } else {
      projectOptions.value = []
    }
  } catch (error) {
    console.error('获取来源项目失败:', error)
    projectOptions.value = []
  } finally {
    projectLoading.value = false
  }
}

// 部署形态：base=基准版（隐藏新增客户入口，客户数据由用户中心统一创建），standard=常规环境
// 默认 standard + 拉取失败保持 standard：接口异常时宁可多显示也不能把新增客户功能藏没
const deployEdition = ref('standard')

// 拉取部署形态
const loadDeployEdition = async () => {
  try {
    const res: any = await getEnvConfig()
    if (res?.bizCode === 1 && res?.data?.deployEdition) {
      deployEdition.value = res.data.deployEdition
    }
  } catch (error) {
    console.warn('获取部署形态失败，按常规环境处理:', error)
  }
}

// 加载客户方案配置查询
const loadProgramConfigOptions = async () => {
  if (!currentProgramId.value) return
  try {
    const res: any = await getCustProgramConfigQuery({ custProgId: currentProgramId.value })
    if (res && res.bizCode === 1 && Array.isArray(res.data?.actionList)) {
      actionConfig.value = new Set<string>(res.data.actionList.filter((a: any) => a.enabled).map((a: any) => a.actionCode))
    } else {
      actionConfig.value = new Set()
    }
  } catch (error) {
    console.error('获取客户方案配置失败:', error)
    actionConfig.value = new Set()
  }
}

const exportLoading = ref(false)

const handleExport = () => {
  if (!currentProgramId.value) {
    ElMessage.warning('请先选择客户方案')
    return
  }
  // 导出复用列表接口，追加 ?output=excel 返回文件流，用 window.open 直接下载
  const params: Record<string, any> = {
    progId: currentProgramId.value,
    customerId: searchForm.customerId || null,
    customerNo: searchForm.customerNo || null,
    mobile: searchForm.mobile || null,
    customerStatus: searchForm.customerStatus || null,
    createTimeStart: searchForm.dateRange?.[0] ? `${searchForm.dateRange[0]} 00:00:00` : null,
    createTimeEnd: searchForm.dateRange?.[1] ? `${searchForm.dateRange[1]} 23:59:59` : null
  }
  const query = Object.entries(params)
    .filter(([, v]) => v !== null && v !== '' && v !== undefined)
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v as string | number)}`)
    .join('&')
  exportLoading.value = true
  window.open(`/api/clyops/mp/flow/trigger/API_customer_list_page?output=excel${query ? `&${query}` : ''}`, '_blank')
  // window.open 为非阻塞行为，无下载完成回调，短延时分摊 loading 态
  setTimeout(() => {
    exportLoading.value = false
  }, 1500)
}

const handleView = (row: any) => {
  // TODO: 跳转到客户详情页
  console.log('查看客户:', row)
  router.push({
    path: '/operation/customer/detail',
    query: {
      customerId: row.id,
      progId: currentProgramId.value
    }
  })
}

const handleFreezeToggle = (row: any) => {
  const isFreezing = row.customerStatus === 'NORMAL'
  const action = isFreezing ? '冻结' : '解冻'
  const target = row.customerName ? `客户「${row.customerName}」` : '该客户'
  ElMessageBox.confirm(`确定要${action}${target}吗？`, `${action}确认`, {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const baseParams = {
        progId: currentProgramId.value,
        customerId: row.id,
      }
      if (isFreezing) {
        await freezeCustomer(baseParams)
      } else {
        await unfreezeCustomer(baseParams)
      }
      row.customerStatus = isFreezing ? 'FROZEN' : 'NORMAL'
      row.customerStatusName = isFreezing ? '冻结' : '正常'
      ElMessage.success(`${action}成功`)
    } catch (error) {
      console.error(`${action}失败:`, error)
    }
  }).catch(() => {})
}

onMounted(() => {
  const initialProgId = Number(route.query.progId) || undefined
  loadTierOptions(initialProgId)
  loadDeployEdition()
})
</script>

<style scoped>
.page-header {
  margin-bottom: 16px;
}

.header-content {
  display: flex;
  align-items: center;
  gap: 20px;
}

.tier-select {
  width: 220px;
}

.tier-id-display {
  font-size: 14px;
  color: #606266;
}
.page-main {
  min-height: 100%;
  padding-bottom: 24px;
}

.filter-bar {
  background: #fff;
  padding: 16px 20px 0;
  border-radius: 10px;
  margin-bottom: 16px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-container {
  background: #fff;
  border-radius: 10px;
  padding: 16px 20px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}

.table-title {
  font-size: 15px;
  font-weight: 600;
  color: #303133;
}

.table-actions {
  display: flex;
  gap: 8px;
}

.dialog-program-tip {
  display: flex;
  align-items: center;
  gap: 6px;
  background: #ecf5ff;
  border: 1px solid #b3d8ff;
  border-radius: 6px;
  padding: 10px 14px;
  margin-bottom: 20px;
  font-size: 14px;
  color: #409eff;
}

.dialog-program-tip strong {
  color: #303133;
}

.add-form {
  padding-right: 8px;
}

.pagination-wrap {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.wd-160 {
  width: 160px;
}

.wd-200 {
  width: 200px;
}

.wd-300 {
  width: 300px;
}
</style>