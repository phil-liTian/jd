<route lang="json">
{
  "name": "equityList",
  "meta": {
    "auth": true,
    "title": "权益类型配置"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <div class="header-content">
        <h2>权益类型配置</h2>
        <el-cascader v-model="selectedTier" placeholder="请选择权益体系" :options="tierOptions" :props="cascaderProps" @change="handleTierChange" :loading="tierLoading" class="tier-select" clearable />
        <span v-if="selectedTier" class="tier-id-display">权益体系ID: {{ selectedNo }}</span>
      </div>
    </div>

    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" inline>
        <el-form-item label="状态">
          <el-select v-model="searchForm.status" placeholder="请选择状态" class="wd-320">
            <el-option label="全部" value=""></el-option>
            <el-option label="启用" value="0"></el-option>
            <el-option label="禁用" value="1"></el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="权益名称">
          <el-input v-model="searchForm.name" placeholder="请输入权益名称关键词" clearable class="wd-320"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleSearch" icon="Search">查询</el-button>
          <el-button @click="handleReset" icon="Refresh">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <!-- 操作栏 -->
    <div class="page-actions" v-if="checkPermission('BenefitTypeCreate')">
      <el-button type="primary" @click="handleAdd">新增权益</el-button>
    </div>

    <!-- 权益列表 -->
    <div class="equity-list">
      <el-skeleton :loading="loading" :count="6" animated>
        <template #default>
          <div v-if="tableData.data.length === 0 && !isFirstLoad && !loading" class="empty-state">
            <div class="empty-icon">
              <el-icon :size="64" color="#c0c4cc">
                <Goods />
              </el-icon>
            </div>
            <div class="empty-text">暂无权益数据</div>
            <div class="empty-description">请选择权益体系或调整筛选条件</div>
          </div>
          <div v-else-if="tableData.data.length > 0" class="equity-grid">
            <el-card v-for="item in tableData.data" :key="item.id" class="equity-card" shadow="hover">
              <!-- 顶部：图标与开关 -->
              <div class="equity-header-row">
                <div class="equity-logo">
                  <el-icon :size="40" class="icon-color">
                    <component :is="getIconByType(item.type)" />
                  </el-icon>
                </div>
                <div class="equity-switch" v-if="checkPermission('BenefitTypeStatus')">
                  <el-switch v-model="item.enableStatus" :active-value="0" :inactive-value="1" @change="handleStatusChange(item)" />
                </div>
              </div>

              <!-- 标题行：名称 + 状态 + 操作 -->
              <div class="equity-title-row">
                <div class="equity-title-section">
                  <p class="equity-name" :title="item.bocTitle">{{ item.bocTitle }}</p>
                  <el-tag size="small" :type="getStatusTagType(item.versionStatus ?? 0)" effect="light" class="equity-status-tag">
                    {{ getStatusText(item.versionStatus ?? 0) }}
                  </el-tag>
                </div>
                <div class="equity-title-actions">
                  <button class="edit-btn" v-if="checkPermission('BenefitTypeEdit')" @click="handleEdit(item)">
                    <el-icon size="16"><Edit /></el-icon>
                  </button>
                  <div
                    class="dropdown"
                    :class="{ show: item.dropdownVisible }"
                    v-if="checkPermission('BenefitTypeDel') || checkPermission('BenefitTypePublish') || checkPermission('BenefitTypeQuery')"
                  >
                    <button class="dropdown-toggle" @click.stop="toggleDropdown(item)">
                      <span class="three-dots">⋮</span>
                    </button>
                    <div v-show="item.dropdownVisible" class="dropdown-menu">
                      <a href="#" class="dropdown-item" v-if="checkPermission('BenefitTypeDel')" @click.prevent="handleOperation('delete', item)">删除</a>
                      <a href="#" class="dropdown-item" v-if="item.versionStatus != 1 && checkPermission('BenefitTypePublish')" @click.prevent="handleOperation('publish', item)">发布</a>
                      <a href="#" class="dropdown-item" v-if="checkPermission('BenefitTypeQuery')" @click.prevent="handleOperation('detail', item)">查看</a>
                    </div>
                  </div>
                </div>
              </div>

              <!-- 详情 -->
              <div class="equity-details">
                <p class="equity-info-line" v-if="item.bocCondition"><span class="label">适用范围</span>{{ item.bocCondition }}</p>
                <p class="equity-info-line">
                  <span class="label">有效期</span>
                  {{ item.bocTimeType === 1 ? '永久' : `${item.bocEffectiveTime} 至 ${item.bocExpireTime}` }}
                </p>
                <p class="equity-info-line"><span class="label">最后修改</span>{{ item.updator }}，{{ item.updateTime }}</p>
              </div>

              <!-- 底部规则管理 -->
              <div class="equity-rule-action">
                <el-button text type="primary" @click="handleManageRules(item)" class="rule-btn">
                  <el-icon><Setting /></el-icon>
                  权益规则管理
                </el-button>
              </div>
            </el-card>
          </div>
        </template>
      </el-skeleton>
    </div>
  </div>

  <!-- 新增编辑弹窗 -->
  <AddEquityDialog v-model="dialogVisible" @success="fetchEquityList" :isEdit="isEdit" :isView="isView" :equityContext="equityContext" :editData="currentEditItem"></AddEquityDialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import AddEquityDialog from './components/AddEquityDialog.vue'
import { getBenefitConfigTree, pageBenefitConfig, enableBenefitConfig, editBenefitConfig, deleteBenefitConfig, publishBenefitConfig, getBenefitConfigById } from '@/api/operation/equity'
import { Promotion, Goods, Wallet, Medal, Ticket, Star, Edit, Setting, ArrowUp, ArrowDown, Plus } from '@element-plus/icons-vue'
import { saveLastSelection, findLastSelectedInTree, SelectionKey } from '@/utils/lastSelection'
import { getQueryValue, resolveTreeSelection, syncSelectionToQuery } from '@/utils/routeParams'
import checkPermission from '@/utils/permission'

const router = useRouter()
const route = useRoute()

interface EquityItem {
  id: number
  progId?: number
  progNo?: string
  benefitId?: number
  bocTitle?: string
  bocTitleMap?: Record<string, string>
  bocSubTitle?: string
  bocSubTitleMap?: Record<string, string>
  bocTimeType?: number
  bocEffectiveTime?: string
  bocExpireTime?: string
  bocRank?: number
  bocCondition?: string | null
  bocIco?: string | null
  bocContent?: string
  bocPeriodType?: number | null
  bocPeriodValue?: number | null
  versionNo?: string | null
  progDesc?: string | null
  versionStatus?: number
  enableStatus?: number
  dropdownVisible?: boolean
  updator?: string
  updatorId?: number
  updateTime?: string
}

const dialogVisible = ref(false)
const isEdit = ref(false)
const isView = ref(false)
const currentEditItem = ref<any>(null)

// 响应式数据
const loading = ref(false)
const isFirstLoad = ref(true) // 首次加载标识
const selectedTier = ref<string>('') // 选中的层级体系ID
const selectedNo = ref<string>('')
const selectedProgId = ref<string>('') // 选中的忠诚度ID（父级ID）
const selectedProgNo = ref<string>('') // 选中的忠诚度编码
const selectedTierName = ref<string>('') // 选中的层级体系名称
const equityContext = reactive({
  benefitId: '',
  progId: '',
  progNo: ''
})
const tierOptions = ref<any[]>([]) // 层级体系选项
const tierLoading = ref(false) // 下拉框加载状态
// 级联选择器配置
const cascaderProps = {
  checkStrictly: false, // 必须选择子节点
  emitPath: false, // 只返回子节点的值
  value: 'id',
  label: 'name',
  children: 'children',
  disabled: 'disabled'
}

const searchForm = reactive({
  status: '',
  name: ''
})

const tableData = reactive<{
  pageIndex: number
  pageSize: number
  totalCount: number
  data: EquityItem[]
}>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: []
})

// 根据权益类型返回对应图标
const getIconByType = (type?: string) => {
  const iconMap: Record<string, any> = {
    discount: Promotion, // 折扣
    coupon: Ticket, // 优惠券
    point: Star, // 积分
    gift: Goods, // 礼品
    wallet: Wallet, // 钱包
    medal: Medal, // 勋章
    default: Goods // 默认图标
  }

  return iconMap[type] || iconMap.default
}

// 根据状态返回标签类型
const getStatusTagType = (status: number | string): any => {
  const statusMap: Record<string, string> = {
    0: 'warning', // 草稿
    1: 'success', // 已发布
    2: 'danger', // 发布失败
    3: 'warning', // 待审核
    4: 'info', // 审核中
    5: 'success', // 审核成功
    6: 'danger', // 审核失败
    7: 'danger' // 已失效
  }

  return statusMap[status.toString()] || 'info'
}

// 根据状态返回文本
const getStatusText = (status: number | string) => {
  const statusTextMap: Record<string, string> = {
    0: '草稿',
    1: '已发布',
    2: '发布失败',
    3: '待审核',
    4: '审核中',
    5: '审核成功',
    6: '审核失败',
    7: '已发布(无草稿)'
  }

  return statusTextMap[status.toString()] || '未知'
}

// 初始化
onMounted(async () => {
  await loadTierOptions()

  await fetchEquityList()
})

const initializeDropdowns = () => {
  // 为每个权益项添加下拉菜单可见性状态
  tableData.data.forEach((item) => {
    if (typeof item.dropdownVisible === 'undefined') {
      item.dropdownVisible = false
    }
  })
}

// 获取权益列表
const fetchEquityList = async () => {
  loading.value = true
  try {
    if (!selectedProgId.value || !selectedTier.value) {
      tableData.data = []
      tableData.totalCount = 0
      isFirstLoad.value = false
      return
    }

    const params = {
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      progId: selectedProgId.value,
      benefitId: selectedTier.value,
      enableStatus: searchForm.status,
      bocTitle: searchForm.name,
      langCode: getLocalesKey()
    }

    const res: any = await pageBenefitConfig(params)

    if (res && res.bizCode === 1) {
      const page = res.data || {}
      const records = page.data || []
      tableData.data = records.map((item: any) => ({
        ...item,
        dropdownVisible: typeof item.dropdownVisible === 'boolean' ? item.dropdownVisible : false
      }))
      tableData.totalCount = page.totalCount
      initializeDropdowns()
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (error) {
    console.error('获取权益列表失败:', error)
    tableData.data = []
    tableData.totalCount = 0
  } finally {
    loading.value = false
    isFirstLoad.value = false
  }
}

// 修改 toggleDropdown 方法 - 为特定项目切换下拉菜单
const toggleDropdown = (item: EquityItem) => {
  tableData.data.forEach((card) => {
    if (card !== item) card.dropdownVisible = false
  })
  item.dropdownVisible = !item.dropdownVisible
}

// 处理下拉菜单操作
const handleOperation = async (operation: string, item: EquityItem) => {
  item.dropdownVisible = false
  const id = item.id
  try {
    switch (operation) {
      case 'delete':
        await handleDelete(item)
        break
      case 'publish':
        await handlePublish(item)
        break
      case 'detail':
        await handleViewDetail(item)
        break
      default:
        console.log(`执行操作: ${operation}`, item)
    }
  } catch (error) {
    console.error(`操作失败: ${operation}`, error)
  }
}

// 删除确认
const handleDelete = async (item: EquityItem) => {
  await ElMessageBox.confirm(`确定要删除权益「${item.bocTitle}」吗？`, '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
  await deleteBenefitConfig({ id: item.id, benefitId: selectedTier.value })
  ElMessage.success('删除成功')
  await fetchEquityList()
}

// 新增权益
const handleAdd = () => {
  isEdit.value = false
  isView.value = false
  currentEditItem.value = null
  dialogVisible.value = true
}

// 编辑权益
const handleEdit = async (row: any) => {
  try {
    const res: any = await editBenefitConfig({ id: row.id, benefitId: selectedTier.value })
    if (res?.bizCode === 1) {
      isEdit.value = true
      isView.value = false
      currentEditItem.value = res.data
      dialogVisible.value = true
    }
  } catch (error) {
    console.error('获取编辑数据失败:', error)
  }
}

// 权益规则管理
const handleManageRules = (row: any) => {
  router.push({
    name: 'ruleManage',
    query: {
      id: row.id,
      tid: selectedTier.value,
      pid: selectedProgId.value,
      pno: selectedProgNo.value,
      tnm: selectedTierName.value
    }
  })
}

// 处理状态变更
const handleStatusChange = async (item: EquityItem) => {
  const prevStatus = item.enableStatus
  const displayName = item.bocTitle
  try {
    await enableBenefitConfig({ id: item.id, benefitId: selectedTier.value })
    ElMessage.success(`权益「${displayName}」已${item.enableStatus === 0 ? '启用' : '禁用'}`)
    await fetchEquityList()
  } catch (error) {
    item.enableStatus = prevStatus
    console.error('更新启用状态失败:', error)
  }
}

// 处理发布
const handlePublish = async (item: EquityItem) => {
  const res: any = await publishBenefitConfig({ id: item.id, benefitId: selectedTier.value })
  if (res?.bizCode === 1) {
    ElMessage.success(`权益「${item.bocTitle}」发布成功`)
    await fetchEquityList()
  }
}

// 搜索
const handleSearch = () => {
  tableData.pageIndex = 1
  fetchEquityList()
}

// 重置
const handleReset = () => {
  searchForm.status = ''
  searchForm.name = ''
  tableData.pageIndex = 1
  fetchEquityList()
}

// 查看权益详情
const handleViewDetail = async (item: EquityItem) => {
  try {
    const res: any = await getBenefitConfigById({ id: item.id, benefitId: selectedTier.value })
    if (res?.bizCode === 1) {
      const detailData = res.data
      // 确保数据结构完整，包含多语言字段
      const processedData = {
        ...detailData,
        bocTitleMap: detailData.bocTitleMap,
        bocSubTitleMap: detailData.bocSubTitleMap
      }
      isView.value = true
      isEdit.value = false
      currentEditItem.value = processedData
      dialogVisible.value = true
    }
  } catch (error) {
    console.error('获取权益详情失败:', error)
  }
}

const loadTierOptions = async () => {
  try {
    tierLoading.value = true
    const response: any = await getBenefitConfigTree({ langCode: getLocalesKey() })

    if (response && response.bizCode === 1) {
      // 处理数据，过滤掉没有有效子节点的父级
      const processData = (data: any[]) => {
        return data
          .filter((item) => {
            // 过滤掉没有children或children为空的节点
            const hasValidChildren = item.children && item.children.length > 0
            return hasValidChildren
          })
          .map((item) => {
            return {
              ...item,
              disabled: false // 子节点不禁用
            }
          })
      }
      tierOptions.value = processData(response.data || [])

      // 选择优先级：URL 参数 > 上次选择 > 默认首个（URL 参数供用户中心等外部系统直连）
      const queryBenefitId = getQueryValue(route.query, 'benefitSettingId', 'benefitId')
      const queryProgId = getQueryValue(route.query, 'progId')
      const fromQuery = queryBenefitId ? resolveTreeSelection(tierOptions.value, queryBenefitId, queryProgId || undefined) : null
      if (queryBenefitId && !fromQuery) {
        ElMessage.warning(`未找到权益体系 [${queryBenefitId}]，已展示默认体系`)
      }

      if (fromQuery) {
        selectedTier.value = String(fromQuery.child.id ?? '')
        selectedNo.value = String(fromQuery.child.no ?? '')
        selectedProgId.value = String(fromQuery.parent.id ?? '')
        selectedProgNo.value = String(fromQuery.parent.no ?? '')
        selectedTierName.value = fromQuery.child.name || ''
        equityContext.benefitId = selectedTier.value
        equityContext.progId = selectedProgId.value
        equityContext.progNo = selectedProgNo.value
      } else {
        // 优先尝试恢复上次选择
        const lastSelected = findLastSelectedInTree(SelectionKey.EQUITY_BENEFIT, tierOptions.value)
        if (lastSelected) {
          selectedTier.value = lastSelected.child.id
          selectedNo.value = lastSelected.child.no
          selectedProgId.value = lastSelected.parent.id
          selectedProgNo.value = lastSelected.parent.no
          selectedTierName.value = lastSelected.child.name
          equityContext.benefitId = selectedTier.value
          equityContext.progId = selectedProgId.value
          equityContext.progNo = selectedProgNo.value
        } else {
          // 找到第一个有有效子节点的父级，默认选择其第一个子级
          const firstValidParent = tierOptions.value.find((item) => !item.disabled)
          if (firstValidParent && firstValidParent.children && firstValidParent.children.length > 0) {
            selectedTier.value = firstValidParent.children[0].id
            selectedNo.value = firstValidParent.children[0].no
            selectedProgId.value = firstValidParent.id // 存储父级ID作为忠诚度ID
            selectedProgNo.value = firstValidParent.no
            selectedTierName.value = firstValidParent.children[0].name // 存储层级体系名称
            equityContext.benefitId = selectedTier.value
            equityContext.progId = selectedProgId.value
            equityContext.progNo = selectedProgNo.value
          } else {
            equityContext.benefitId = ''
            equityContext.progId = ''
            equityContext.progNo = ''
          }
        }
      }
      // 保存当前选择到 localStorage
      if (selectedTier.value) {
        saveLastSelection(SelectionKey.EQUITY_BENEFIT, selectedTier.value)
      }
    }
  } catch (error) {
    console.error('获取层级体系数据失败:', error)
  } finally {
    tierLoading.value = false
  }
}

// 处理层级体系变更
const handleTierChange = async (value: any) => {
  selectedTier.value = value || ''
  selectedTierName.value = '' // 重置层级体系名称

  // 根据选择的子级ID找到对应的父级ID和名称
  if (value) {
    for (const parent of tierOptions.value) {
      if (parent.children && parent.children.some((child: any) => child.id === value)) {
        selectedProgId.value = parent.id
        selectedProgNo.value = parent.no
        const selectedChild = parent.children.find((child: any) => child.id === value)
        selectedTierName.value = selectedChild?.name || ''
        selectedNo.value = selectedChild?.no || ''
        equityContext.benefitId = selectedTier.value
        equityContext.progId = selectedProgId.value
        equityContext.progNo = selectedProgNo.value
        break
      }
    }
    // 保存选中的权益体系ID到 localStorage
    saveLastSelection(SelectionKey.EQUITY_BENEFIT, value)
    // 同步当前选择到 URL，用户复制地址即可直达
    syncSelectionToQuery(router, route, { benefitSettingId: value, progId: selectedProgId.value })
  } else {
    selectedProgId.value = ''
    selectedProgNo.value = ''
    selectedTierName.value = ''
    equityContext.benefitId = ''
    equityContext.progId = ''
    equityContext.progNo = ''
  }

  fetchEquityList()
}
</script>

<style scoped>
:deep(.tier-select) {
  width: 280px;
}

.page-actions {
  margin-bottom: 20px;
}

.filter-bar {
  background: #fff;
  padding: 20px;
  border-radius: 4px;
  margin-bottom: 20px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.page-main {
  min-height: 100%;
  padding-bottom: 24px;
}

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

.page-actions {
  margin-bottom: 16px;
}

.filter-bar {
  background: #fff;
  padding: 16px 20px;
  border-radius: 10px;
  margin-bottom: 16px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.equity-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
  gap: 16px;
}

.equity-card {
  border: 1px solid #ebeef5;
  border-radius: 14px;
  background: #fff;
  min-height: 250px;
  display: flex;
  flex-direction: column;
  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease;
}

.equity-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 24px rgba(31, 35, 41, 0.08);
}

.equity-header-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.equity-logo {
  width: 56px;
  height: 56px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  background: linear-gradient(180deg, #f5f8ff 0%, #eef4ff 100%);
}

.icon-color {
  color: #4976f4;
}

.equity-switch .el-switch {
  --el-switch-on-color: #ff4d4f;
  --el-switch-off-color: #dcdfe6;
}

.equity-title-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.equity-title-section {
  display: flex;
  align-items: center;
  gap: 10px;
  min-width: 0;
}

.equity-name {
  font-size: 16px;
  font-weight: 600;
  margin: 0;
  color: #303133;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.equity-status-tag {
  border-radius: 10px;
  padding: 0 10px;
  line-height: 24px;
}

.equity-title-actions {
  display: flex;
  align-items: center;
  gap: 6px;
}

.edit-btn {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  color: #606266;
  padding: 6px 5px;
  border: 0;
  border-radius: 8px;
  background: #fff;
  font-size: 13px;
  transition: all 0.2s ease;
}

.edit-btn:hover {
  color: #4976f4;
  border-color: #d6e2ff;
  background: #f5f8ff;
}

.dropdown {
  position: relative;
}

.dropdown-toggle {
  width: 32px;
  height: 32px;
  border-radius: 8px;
  border: 0;
  background: #fff;
  color: #909399;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s ease;
}

.dropdown-toggle:hover {
  color: #4976f4;
  border-color: #d6e2ff;
  background: #f5f8ff;
}

.dropdown-menu {
  position: absolute;
  right: 0;
  top: 40px;
  min-width: 120px;
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  box-shadow: 0 10px 24px rgba(0, 0, 0, 0.08);
  padding: 6px 0;
  z-index: 10;
}

.dropdown-item {
  display: block;
  padding: 10px 14px;
  color: #606266;
  font-size: 13px;
  text-decoration: none;
  transition: all 0.2s ease;
}

.dropdown-item:hover {
  background: #f5f8ff;
  color: #4976f4;
}

.equity-details {
  flex: 1;
  display: grid;
  gap: 8px;
  color: #606266;
  font-size: 14px;
  margin-bottom: 6px;
  height: 75px;
}

.equity-info-line {
  display: flex;
  gap: 10px;
  line-height: 1.6;
}

.equity-info-line .label {
  color: #909399;
  min-width: 80px;
  font-weight: 500;
}

.equity-rule-action {
  margin-top: 20px;
  padding: 12px 12px 0;
  border-top: 1px solid #f4f4f4;
  text-align: center;
  border-radius: 0 0 12px 12px;
}

:deep(.rule-btn) {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  color: #4976f4;
  font-weight: 600;
}
:deep(.rule-btn:hover),
:deep(.rule-btn:focus),
:deep(.rule-btn:active) {
  color: #4976f4;
  background-color: transparent !important;
  box-shadow: none !important;
}

.add-card {
  align-items: center;
  justify-content: center;
  color: #909399;
  border-style: dashed;
  cursor: pointer;
  background: #f7f8fa;
}

.add-card-content {
  width: 100%;
  height: 100%;
  min-height: 240px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 12px;
}

.add-icon {
  color: #4976f4;
}

.add-text {
  font-size: 15px;
  color: #606266;
}

/* 空数据状态样式 */
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 20px;
  text-align: center;
  background: #fff;
  border-radius: 14px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.empty-icon {
  margin-bottom: 16px;
}

.empty-text {
  font-size: 18px;
  color: #303133;
  font-weight: 500;
  margin-bottom: 8px;
}

.empty-description {
  font-size: 14px;
  color: #909399;
}
</style>
