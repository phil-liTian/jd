<template>
  <div class="authorization-binding-container">
    <!-- 搜索和操作区域 -->
    <el-form :model="searchForm" label-position="left" label-width="0">
      <el-input v-model="searchForm.keyword" placeholder="请输入主体名称" clearable class="search-input" @keyup.enter="handleSearch">
        <template #prefix>
          <el-icon><Search /></el-icon>
        </template>
      </el-input>
      <el-select v-model="searchForm.bizStatus" placeholder="请选择状态" clearable class="status-select">
        <el-option label="启用" value="1" />
        <el-option label="禁用" value="2" />
      </el-select>
      <el-button type="primary" @click="handleSearch" icon="Search">查询</el-button>
    </el-form>

    <!-- 操作按钮区域 -->
    <div class="action-section" v-if="!isViewMode">
      <el-button type="primary" @click="handleCreateSubject">新增授权主体</el-button>
    </div>

    <!-- 列表表格 -->
    <el-table :data="tableData.data" stripe border style="width: 100%">
      <el-table-column prop="relation.associateTableName" label="主体名称" min-width="200" show-overflow-tooltip>
        <template #default="{ row }">
          <div class="cell-content">
            <div class="cell-title">{{ row.relation.associateTableName[getLocalesKey()] }}</div>
            <div class="cell-subtitle">主体ID: {{ row.relation.associateTableId }}</div>
          </div>
        </template>
      </el-table-column>

      <el-table-column prop="relation.businessSemantics" label="关系" width="120">
        <template #default="{ row }">
          {{ row.relation.businessSemantics[getLocalesKey()] }}
        </template>
      </el-table-column>

      <el-table-column prop="relation.metaCode" label="对象关系" width="120">
        <template #default="{ row }">
          {{ row.relation.metaCode }}
        </template>
      </el-table-column>

      <el-table-column prop="updator" label="更新人" width="120" show-overflow-tooltip />

      <el-table-column prop="updateTime" label="更新时间" width="180"/>

      <el-table-column prop="bizStatus" label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'" size="small">
            {{ row.bizStatus === 1 ? '启用' : '禁用' }}
          </el-tag>
        </template>
      </el-table-column>

      <el-table-column label="操作" width="150" fixed="right">
        <template #default="{ row }">
          <el-button size="small" type="primary" link @click="handleEditSubject(row)">
            {{ isViewMode ? '查看' : '编辑' }}
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <div class="pagination-section">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="handlePagination" />
    </div>

    <!-- 新增/编辑授权主体弹窗 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="700px" :close-on-click-modal="false" class="custom-dialog">
      <el-form ref="subjectFormRef" :model="subjectForm" :rules="subjectRules" label-width="120px">
        <!-- 选择关联主体 -->
        <el-form-item label="选择关联主体" prop="metaCode">
          <el-select v-model="subjectForm.metaCode" placeholder="请选择关联主体" style="width: 100%" @change="handleSubjectChange" :disabled="isViewMode || isEditMode" filterable>
            <el-option v-for="option in subjectOptions" :key="option.metaCode" :label="getSubjectOptionLabel(option)" :value="option.metaCode" />
          </el-select>
        </el-form-item>

        <!-- 关联主体信息展示区域 -->
        <div v-if="subjectForm.metaCode" class="subject-info-card">
          <div class="info-row">
            <span class="info-label">被关联对象名称：</span>
            <span class="info-value">{{ subjectForm.associateTableName[getLocalesKey()]}}</span>
          </div>
          <div class="info-row">
            <span class="info-label">业务对象关系：</span>
            <span class="info-value">{{ subjectForm.businessSemantics[getLocalesKey()]}}</span>
          </div>
          <div class="info-row">
            <span class="info-label">对象关系Code：</span>
            <span class="info-value">{{ subjectForm.metaCode }}</span>
          </div>
        </div>

        <div class="divider-line"></div>

        <!-- 授权规则配置 -->
        <el-form-item label="授权规则" prop="ruleType">
          <el-radio-group v-model="subjectForm.ruleType" class="authorization-rule-group" :disabled="isViewMode">
            <div class="radio-item-large">
              <el-radio label="1" class="radio-label">
                <div class="radio-content-large">
                  <h3 class="radio-title-large">完全授权</h3>
                  <p class="radio-subtitle-large">被授权主体将获得当前方案下的所有权益</p>
                </div>
              </el-radio>
            </div>

            <div class="radio-item-large">
              <el-radio label="2" class="radio-label">
                <div class="radio-content-large">
                  <h3 class="radio-title-large">在权益类型设置中授权</h3>
                  <p class="radio-subtitle-large">仅获得特定权益类型下的权益内容</p>
                </div>
              </el-radio>
            </div>
          </el-radio-group>
        </el-form-item>
      </el-form>

      <template #footer>
        <span class="dialog-footer" v-if="!isViewMode">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleSaveSubject" :loading="saveLoading"> 保存 </el-button>
        </span>
        <span class="dialog-footer" v-else>
          <el-button @click="dialogVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { listSubjectBenefit, draftListSubjectBenefit, createSubjectBenefit, updateSubjectBenefit, toggleStatusBenefit, listRelationsSubjectBenefit } from '@/api/loyalty'
import Pagination from '@/components/Pagination/index.vue'

// 定义类型
interface SearchForm {
  keyword: string
  bizStatus: string
}

interface TableData {
  pageIndex: number
  pageSize: number
  totalCount: number
  data: SubjectItem[]
}

interface SubjectForm {
  id: string
  benefitId: number
  relModelId: number
  modelRelFqn: string
  ruleType: AuthorizationRuleType
  updator: string
  updateTime: string
  bizStatus: BizStatusType
  relation: {
    metaCode: string
    businessSemanticsType: number
    businessSemantics: {
      zh_CN?: string
      zh_HK?: string
      en_US?: string
    }
    associateTableId: number
    associateTableName: {
      zh_CN?: string
      zh_HK?: string
      en_US?: string
    }
  }
}

type AuthorizationRuleType = '1' | '2'
type BizStatusType = 1 | 2

interface SubjectItem {
  id: string
  subjectId: string
  subjectName: string
  relation: string
  objectRelation: string
  ruleType: AuthorizationRuleType
  updator: string
  updateTime: string
  bizStatus: BizStatusType
}

// Props 定义
const props = defineProps<{
  isViewMode: boolean
  selectedLevelSystem?: {
    id: string
  }
}>()

// 路由
const route = useRoute()

// 响应式数据
const searchForm = reactive<SearchForm>({
  keyword: '',
  bizStatus: ''
})

const tableData = reactive<TableData>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: []
})

interface SubjectOption {
  metaCode: string
  associateTableName?: {
    zh_CN?: string
    zh_HK?: string
    en_US?: string
  }
  businessSemantics?: {
    zh_CN?: string
    zh_HK?: string
    en_US?: string
  }
  businessSemanticsType?: number
  associateTableId?: number
}

const subjectOptions = ref<SubjectOption[]>([])

const tableLoading = ref(false)
const saveLoading = ref(false)
const dialogVisible = ref(false)
const dialogTitle = ref('')
const isEditMode = ref(false)

const subjectFormRef = ref<InstanceType<typeof import('element-plus').ElForm>>()
const subjectForm = reactive<SubjectForm>({
  subjectId: undefined,
  subjectName: '',
  relation: '',
  objectRelation: '',
  ruleType: '1',
  associateTableName: undefined,
  businessSemantics: undefined,
  metaCode: undefined
})

// 表单验证规则
const subjectRules = {
  metaCode: [{ required: true, message: '请选择关联主体', trigger: 'change' }], // 添加这个验证
  subjectName: [{ required: true, message: '请输入授权主体名称', trigger: 'blur' }],
  relation: [{ required: true, message: '请选择关联关系', trigger: 'change' }],
  objectRelation: [{ required: true, message: '请选择对象关系', trigger: 'change' }],
  ruleType: [{ required: true, message: '请选择授权规则', trigger: 'change' }]
}

// 获取下拉选项
const getSubjectOptions = async () => {
  try {
    const params = {
      progId: route.query.progId,
      benefitId: props.selectedLevelSystem?.id,
      langCode: getLocalesKey()
    }

    const response = await listRelationsSubjectBenefit(params)

    if (response.bizCode === 1) {
      subjectOptions.value = response.data || []
    }
  } catch (error: any) {
    subjectOptions.value = []
  }
}

// 获取下拉选项标签
const getSubjectOptionLabel = (option: SubjectOption) => {
  const associateTableName = option.associateTableName[getLocalesKey()]
  const businessSemantics = option.businessSemantics[getLocalesKey()]
  const metaCode = option.metaCode

  return `${associateTableName}-${businessSemantics}（${metaCode}）`
}

// 处理主体变更
const handleSubjectChange = (metaCode: string) => {
  // 根据选择的 metaCode 找到对应的选项
  const selectedOption = subjectOptions.value.find(option => 
    option.metaCode === metaCode
  )
  
  if (selectedOption) {
    // 更新表单字段
    subjectForm.associateTableId = selectedOption.associateTableId
    subjectForm.associateTableName = selectedOption.associateTableName
    subjectForm.businessSemantics = selectedOption.businessSemantics
    subjectForm.metaCode = selectedOption.metaCode
    
    // 设置 subjectName 为关联对象名称
    if (selectedOption.associateTableName && selectedOption.associateTableName[getLocalesKey()]) {
      subjectForm.subjectName = selectedOption.associateTableName[getLocalesKey()] || ''
    }
    
    // 同步更新 selectedOptionText 以便在界面显示
    subjectForm.selectedOptionText = getSubjectOptionLabel(selectedOption)
  }
}

// 获取授权主体列表
const getSubjectList = async () => {
  tableLoading.value = true
  try {
    const benefitId = props.selectedLevelSystem?.id

    if (!benefitId) {
      return
    }

    const params = {
      keyword: searchForm.keyword,
      bizStatus: searchForm.bizStatus,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      benefitId: benefitId,
      progId: route.query.progId,
      langCode: getLocalesKey()
    }

    const response = props.isViewMode ? await listSubjectBenefit(params) : await draftListSubjectBenefit(params)

    if (response.bizCode === 1) {
      tableData.data = response.data.data || []
      tableData.totalCount = response.data.totalCount || 0
    }
  } catch (error: any) {
  } finally {
    tableLoading.value = false
  }
}

// 搜索
const handleSearch = () => {
  tableData.pageIndex = 1
  getSubjectList()
}

// 分页
const handlePagination = () => {
  getSubjectList()
}

// 新增授权主体
const handleCreateSubject = () => {
  dialogTitle.value = '新增授权主体'
  isEditMode.value = false
  resetSubjectForm()
  dialogVisible.value = true
}

// 编辑授权主体
const handleEditSubject = (row: SubjectItem) => {
  dialogTitle.value = '编辑授权主体'
  isEditMode.value = true
  Object.assign(subjectForm, {
    id: row.id,
    subjectName: row.relation.associateTableName[getLocalesKey()] || '', // 使用正确的字段
    relation: row.relation.businessSemantics[getLocalesKey()] || '', // 使用正确的字段
    objectRelation: row.relation.metaCode, // 使用正确的字段
    ruleType: row.ruleType.toString() as AuthorizationRuleType, // 转换为字符串
    metaCode: row.relation.metaCode,
    associateTableId: row.relation.associateTableId,
    associateTableName: row.relation.associateTableName,
    businessSemantics: row.relation.businessSemantics
  })
  dialogVisible.value = true
}

// 保存授权主体
const handleSaveSubject = async () => {
  try {
    const valid = await subjectFormRef.value?.validate()
    if (!valid) return

    saveLoading.value = true

    const params = {
      progId: route.query.progId,
      benefitId: props.selectedLevelSystem?.id,
      subject: {
        relModelId: subjectForm.associateTableId,
        modelRelFqn: subjectForm.metaCode,
        ruleType: subjectForm.ruleType,
        bizStatus: 1
      }
    }

    const response = isEditMode.value ? await updateSubjectBenefit(params) : await createSubjectBenefit(params)

    if (response.bizCode === 1) {
      ElMessage.success(isEditMode.value ? '编辑成功' : '新增成功')
      dialogVisible.value = false
      getSubjectList()
    } else {
      throw new Error(response.message || '保存失败')
    }
  } catch (error: any) {
    console.error('保存失败:', error)
  } finally {
    saveLoading.value = false
  }
}

// 重置表单
const resetSubjectForm = () => {
  subjectForm.id = undefined
  subjectForm.subjectId = undefined
  subjectForm.metaCode = undefined
  subjectForm.subjectName = ''
  subjectForm.relation = ''
  subjectForm.objectRelation = ''
  subjectForm.ruleType = '1'
  subjectForm.associateTableName = undefined
  subjectForm.businessSemantics = undefined
}

// 获取关系文本
const getRelationText = (relation: string) => {
  const relationMap: Record<string, string> = {
    include: '包含',
    exclude: '排除'
  }
  return relationMap[relation] || relation
}

// 获取对象关系文本
const getObjectRelationText = (objectRelation: string) => {
  const objectRelationMap: Record<string, string> = {
    direct: '直接',
    indirect: '间接'
  }
  return objectRelationMap[objectRelation] || objectRelation
}

// 格式化日期时间
const formatDateTime = (dateTime: string) => {
  if (!dateTime) return ''
  return dateTime.replace('T', ' ').substring(0, 19)
}

// 监听 selectedLevelSystem 变化，重新加载数据
watch(
  () => props.selectedLevelSystem,
  (newVal) => {
    if (newVal?.id) {
      tableData.pageIndex = 1
      getSubjectList()
      getSubjectOptions()
    } else {
      // 如果没有选中权益方案，清空数据
      tableData.data = []
      tableData.totalCount = 0
      subjectOptions.value = []
    }
  },
  { immediate: true }
)

// 初始化
onMounted(() => {
  getSubjectList()
  getSubjectOptions()
})
</script>

<style scoped>
.authorization-binding-container {
  padding: 20px;
  min-height: 100vh;
}

/* 搜索和操作区域 */
:deep(.el-form:not(.custom-dialog *)) {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 20px;
  flex-wrap: wrap;
}

:deep(.el-form-item) {
  margin-bottom: 0;
}

.search-input {
  width: 280px;
}

.status-select {
  width: 180px;
}

.action-section {
  margin-left: 0 !important;
  padding-left: 0 !important;
  margin-bottom: 16px;
}

/* 表格区域 */
.table-section {
  border-radius: 8px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
  padding: 20px;
}

:deep(.el-table) {
  border-radius: 8px;
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

:deep(.el-table th) {
  background-color: #f8fafc !important;
  font-weight: 600;
  color: #333;
}

:deep(.el-table .el-table__row:hover > td) {
  background-color: #f5fbff;
}

/* 单元格内容样式 */
.cell-content {
  display: flex;
  flex-direction: column;
}

.cell-title {
  font-weight: 600;
  color: #1d2129;
  font-size: 14px;
}

.cell-subtitle {
  font-size: 12px;
  color: #86909c;
  margin-top: 4px;
}

/* 表单部分 */
.form-section {
  margin-bottom: 24px;
  padding: 20px;
  background-color: #fafdff;
  border-radius: 8px;
  border-left: 4px solid #409eff;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  margin-bottom: 20px;
  color: #1d2129;
  position: relative;
  padding-left: 12px;
}

.section-title::before {
  content: '';
  position: absolute;
  left: 0;
  top: 50%;
  transform: translateY(-50%);
  height: 20px;
  width: 4px;
  background: #409eff;
  border-radius: 2px;
}

.authorization-rule-group {
  width: 100%;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.radio-item {
  display: flex;
  align-items: flex-start;
  margin-bottom: 0;
  padding: 18px;
  border: 1px solid #e4e7ed;
  border-radius: 8px;
  transition: all 0.3s ease;
  cursor: pointer;
  background-color: #fff;
  position: relative;
}

.radio-item:hover:not(.is-disabled) {
  border-color: #409eff;
  background-color: #f0f8ff;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(64, 158, 255, 0.15);
}

.radio-item .el-radio {
  display: flex;
  align-items: flex-start;
  width: 100%;
}

.radio-item .el-radio__input {
  margin-top: 4px;
}

.radio-content {
  margin-left: 12px;
  flex: 1;
}

.radio-title {
  font-weight: 600;
  color: #303133;
  margin-bottom: 6px;
  font-size: 15px;
}

.radio-subtitle {
  font-size: 13px;
  color: #909399;
  line-height: 1.6;
}

/* 选中状态的样式 */
.radio-item:has(.el-radio.is-checked) {
  border-color: #409eff;
  background-color: #ecf5ff;
  box-shadow: 0 0 0 2px rgba(64, 158, 255, 0.2);
}

.radio-item .el-radio.is-checked .radio-title {
  color: #409eff;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  padding-top: 10px;
}

:deep(.el-form-item__content) {
  align-items: flex-start;
}

/* 对话框整体样式 */
.custom-dialog :deep(.el-dialog) {
  border-radius: 12px;
  overflow: hidden;
  padding: 24px;
}

.custom-dialog :deep(.el-dialog__header) {
  background: linear-gradient(135deg, #409eff, #337ecc);
  color: white;
  padding: 16px 20px;
}

.custom-dialog :deep(.el-dialog__title) {
  color: white;
  font-weight: 600;
}

.custom-dialog :deep(.el-dialog__body .el-form-item) {
  margin-bottom: 20px;
  position: relative;
}

.custom-dialog :deep(.el-dialog__body) {
  padding: 24px;
}

.custom-dialog :deep(.el-dialog__footer) {
  background-color: #f8f9fc;
  padding: 16px 24px;
}

/* 主体信息卡片 */
.subject-info-card {
  background: #f4f4f4;
  border-radius: 8px;
  padding: 16px;
  margin: 16px 0 24px 20px;
}
.info-row {
  display: flex;
  margin-bottom: 8px;
  font-size: 14px;
}

.info-label {
  font-weight: 500;
  color: #606266;
  min-width: 130px;
}

.info-value {
  color: #303133;
  flex: 1;
}

.authorization-rule-group {
  width: 100%;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.radio-item-large {
  display: flex;
  align-items: flex-start;
  margin-bottom: 0;
  padding: 10px;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  transition: all 0.3s ease;
  cursor: pointer;
  background-color: #fff;
  position: relative;
  width: 100%;
  height: 80px;
}

.radio-item-large .el-radio {
  display: flex;
  align-items: flex-start;
  width: 100%;
}

.radio-item-large .el-radio__input {
  margin-top: 6px;
  margin-right: 16px;
}

.radio-content-large {
  flex: 1;
}

.radio-title-large {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
}

.radio-subtitle-large {
  font-size: 12px;
  color: #909399;
  margin: 0;
}

/* 选中状态的样式 */
.radio-item-large:has(.el-radio.is-checked) {
  border-color: #409eff;
  background-color: #ecf5ff;
}

.radio-item-large .el-radio.is-checked .radio-title-large {
  color: #409eff;
}

:deep(.el-radio__input) {
  margin-top: 10px;
}

/* 按钮区域 */
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  padding-top: 10px;
}

.divider-line {
  margin: 20px 0;
}
</style>
