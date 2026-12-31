<template>
  <div class="info-section">
    <!-- 层级设定表格 -->
    <div class="table-section">
      <div class="filter-row">
        <div class="update-header">
          <div class="update-info">
            <span class="update-time">最近更新时间: {{ latestUpdateTime }}</span>
            <span class="modifier">修改人: {{ lastModifier }}</span>
            <!-- <span class="history-link" @click="showHistoryRecords" v-if="versionStatus === 42">历史更新记录</span> -->
          </div>
          <div class="update-actions">
            <el-button type="primary" @click="showSettings" v-if="checkPermission('TierConfigEdit')">{{ versionStatus === 42 ? '设置' : ' 去修改' }}</el-button>
          </div>
        </div>

        <div class="status-tabs-container">
          <el-tabs v-model="bizStatus" @tab-change="handleStatusFilterChange" type="card" class="status-tabs">
            <el-tab-pane label="生效中" name="1" />
            <el-tab-pane v-if="versionStatus === 42" label="已删除" name="3" />
          </el-tabs>
        </div>
      </div>

      <div class="table-container">
        <el-table :data="levelTableData" style="width: 100%" border empty-text="暂无数据">
          <el-table-column prop="tlcCardLevel" label="Level" width="100" />
          <el-table-column prop="levelId" label="ID" width="100" />
          <el-table-column prop="tlcTitle" label="层级名称" min-width="150" />
          <el-table-column label="是否默认" min-width="100">
            <template #default="{ row }">
              <span>{{ row.tlcIsDefault === 1 ? '是' : '否' }}</span>
            </template>
          </el-table-column>
          <el-table-column label="卡样" min-width="100">
            <template #default="{ row }">
              <div v-if="row.tlcPhoto" class="card-sample">
                <el-image :src="row.tlcPhoto" :preview-src-list="[row.tlcPhoto]" :z-index="9999" :preview-teleported="true" fit="contain" />
              </div>
              <span v-else>无</span>
            </template>
          </el-table-column>
          <el-table-column prop="creator" label="创建人" min-width="150" />
          <el-table-column prop="createTime" label="创建时间" min-width="150" />
          <el-table-column prop="updator" label="最后修改人" min-width="150" />
          <el-table-column prop="updateTime" label="最后修改时间" min-width="150" />
        </el-table>
        <div class="pagination-container">
          <el-pagination
            v-model:current-page="pageData.pageIndex"
            v-model:page-size="pageData.pageSize"
            :total="pageData.total"
            :page-sizes="[10, 20, 50, 100]"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange"
            @current-change="handlePageChange"
          />
        </div>
      </div>
    </div>

    <!-- 升降级功能开关 -->
    <div class="upgrade-downgrade-section">
      <h3>升降级功能开关</h3>
      <div class="switch-container">
        <div class="switch-item">
          <div class="switch-wrapper">
            <span class="switch-label">升级开关</span>
            <el-switch v-model="upgradeSwitch" disabled />
          </div>
          <div class="switch-description">开关开启后，系统会根据升级规则执行升级</div>
        </div>
        <div class="switch-item">
          <div class="switch-wrapper">
            <span class="switch-label">降级开关</span>
            <el-switch v-model="downgradeSwitch" disabled />
          </div>
          <div class="switch-description">开关开启后，系统会根据降级规则执行降级</div>
        </div>
      </div>
    </div>
  </div>

  <!-- 历史更新记录弹框 -->
  <el-dialog v-model="historyDialogVisible" title="历史更新记录" width="800px" :close-on-click-modal="false">
    <div class="history-dialog-content">
      <el-table :data="historyData" style="width: 100%" border>
        <el-table-column prop="versionNo" label="版本号" width="80" />
        <el-table-column prop="tierSettingName" label="层级体系名称" min-width="100" />
        <el-table-column prop="tierSettingDesc" label="层级体系描述" min-width="100" />
        <el-table-column prop="creator" label="创建人" width="120" />
        <el-table-column prop="createTime" label="创建时间" width="180" />
        <el-table-column prop="updator" label="更新人" width="120" />
        <el-table-column prop="updateTime" label="更新时间" width="180" />
      </el-table>
      <div class="pagination-container">
        <el-pagination
          v-model:current-page="historyPageData.pageIndex"
          v-model:page-size="historyPageData.pageSize"
          :total="historyPageData.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleHistorySizeChange"
          @current-change="handleHistoryPageChange"
        />
      </div>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { queryTierLevelList, queryHistoryTierLevelList, queryTierLevelDetail } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

import storGlobal from '@/stores'
const globalStore = storGlobal()
const route = useRoute()
const router = useRouter()

const latestUpdateTime = ref('')
const lastModifier = ref('')
const bizStatus = ref('1')
const versionStatus = ref(0) // 添加版本状态

// 分页数据
const pageData = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

// 历史记录分页数据
const historyPageData = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

// 表格加载状态
const tableLoading = ref(false)

// 层级表格数据
const levelTableData = ref([])

// 历史记录弹框状态
const historyDialogVisible = ref(false)
const historyLoading = ref(false)
const historyData = ref<any[]>([])

// 升降级开关状态
const upgradeSwitch = ref(false)
const downgradeSwitch = ref(false)

const props = defineProps<{
  selectedTier: string
  progId: string
  tierName?: string
}>()

// 监听selectedTier变化，重新加载数据
watch(
  () => [props.selectedTier, props.progId],
  ([newTier, newProgId]) => {
    if (newTier && newProgId) {
      loadLevelData()
    }
  },
  { immediate: true }
)

// 加载列表数据
const loadLevelList = async () => {
  if (!props.selectedTier || !props.progId) {
    levelTableData.value = []
    pageData.total = 0
    return
  }

  const param = {
    pageIndex: pageData.pageIndex,
    pageSize: pageData.pageSize,
    progId: props.progId,
    tierSettingId: props.selectedTier,
    bizStatus: bizStatus.value
  }

  try {
    const resdata = await queryTierLevelList(param)
    const response: any = resdata.data

    if (response) {
      // 确保返回的数据是数组
      const data = response.data.filter((x) => x.bizStatus == bizStatus.value) || []
      levelTableData.value = Array.isArray(data) ? [...data] : []
      pageData.total = response.totalCount || 0
    } else {
      levelTableData.value = []
      pageData.total = 0
    }
  } catch (error) {
    console.error('加载层级列表失败:', error)
    levelTableData.value = []
    pageData.total = 0
  }
}

// 加载详细配置数据
const loadLevelDetail = async () => {
  if (!props.selectedTier || !props.progId || bizStatus.value !== '1') {
    return
  }

  try {
    const detailParams = {
      progId: props.progId,
      tierSettingId: props.selectedTier,
      forEdit: false
    }
    const detailResponse: any = await queryTierLevelDetail(detailParams)

    if (detailResponse.bizCode === 1 && detailResponse.data) {
      latestUpdateTime.value = detailResponse.data.updateTime || '无'
      lastModifier.value = detailResponse.data.updator || '无'
      versionStatus.value = detailResponse.data.versionStatus || 0
      upgradeSwitch.value = Boolean(detailResponse.data.tbcAutoUpgrade)
      downgradeSwitch.value = Boolean(detailResponse.data.tbcAutoDegrade)
    } else {
      latestUpdateTime.value = '无'
      lastModifier.value = '无'
      versionStatus.value = 0
      upgradeSwitch.value = false
      downgradeSwitch.value = false
    }
  } catch (error) {
    console.error('加载层级详情失败:', error)
    latestUpdateTime.value = '无'
    lastModifier.value = '无'
    versionStatus.value = 0
    upgradeSwitch.value = false
    downgradeSwitch.value = false
  }
}

// 加载层级数据
const loadLevelData = async () => {
  if (!props.selectedTier || !props.progId) {
    levelTableData.value = []
    pageData.total = 0
    tableLoading.value = false
    return
  }

  try {
    tableLoading.value = true

    // 分别调用两个接口
    await Promise.all([loadLevelList(), loadLevelDetail()])
  } catch (error) {
    console.error('加载层级数据失败:', error)
    levelTableData.value = []
    pageData.total = 0
  } finally {
    tableLoading.value = false
  }
}

// 处理分页变化
const handlePageChange = (page: number) => {
  pageData.pageIndex = page
  loadLevelList()
}

// 处理每页条数变化
const handleSizeChange = (size: number) => {
  pageData.pageSize = size
  pageData.pageIndex = 1
  loadLevelList()
}

// 处理状态筛选变化
const handleStatusFilterChange = (name: string | number) => {
  pageData.pageIndex = 1
  loadLevelList()
}

// 显示历史记录
const showHistoryRecords = async () => {
  if (!props.selectedTier || !props.progId) {
    ElMessage.warning('请先选择层级体系')
    return
  }

  historyDialogVisible.value = true
  await loadHistoryData()
}

// 加载历史记录数据
const loadHistoryData = async () => {
  if (!props.selectedTier || !props.progId) {
    return
  }

  historyLoading.value = true

  try {
    const params = {
      progId: props.progId,
      tierSettingId: props.selectedTier,
      pageIndex: historyPageData.pageIndex,
      pageSize: historyPageData.pageSize
    }

    const response: any = await queryHistoryTierLevelList(params)
    if (response && response.bizCode === 1) {
      // 确保返回的数据是数组
      const data = response.data.data || []
      historyData.value = Array.isArray(data) ? [...data] : []
      historyPageData.total = response.data?.totalCount || 0
    } else {
      historyData.value = []
      historyPageData.total = 0
    }
  } catch (error) {
    console.error('获取历史记录失败:', error)
    historyData.value = []
    historyPageData.total = 0
  } finally {
    historyLoading.value = false
  }
}

// 处理历史记录分页变化
const handleHistoryPageChange = (page: number) => {
  historyPageData.pageIndex = page
  loadHistoryData()
}

// 处理历史记录每页条数变化
const handleHistorySizeChange = (size: number) => {
  historyPageData.pageSize = size
  historyPageData.pageIndex = 1
  loadHistoryData()
}

const showSettings = () => {
  if (!props.selectedTier || !props.progId) {
    ElMessage.warning('请先选择层级体系')
    return
  }

  // 跳转到编辑页面，传递参数
  router.push({
    name: 'levelEdit',
    query: {
      progId: props.progId,
      tierSettingId: props.selectedTier,
      tierSettingName: props.tierName || ''
    }
  })
}

const emit = defineEmits<{
  (e: 'save', data: FormData): void
  (e: 'businessScopeChange', value: string): void
}>()
</script>

<style scoped>
/* 样式部分保持不变 */
.tab-container {
  margin-top: 16px;
  background: #fff;
  border-radius: 4px;
  padding: 16px;
}

.table-section {
  background: #fff;
  border-radius: 4px;
  padding: 0 16px 0 !important;
  margin-bottom: 24px;
}

.table-container {
  overflow-x: auto;
  overflow-y: hidden;
  min-width: 100%;
}

.table-container .el-table {
  min-width: 1200px;
}

.upgrade-downgrade-section {
  background: #fff;
  border-radius: 4px;
  padding: 16px;
}

.upgrade-downgrade-section h3 {
  margin-top: 0;
  margin-bottom: 16px;
  font-weight: 600;
}

.switch-container {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.switch-item {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.switch-wrapper {
  display: flex;
  align-items: center;
  gap: 12px;
}

.switch-label {
  font-size: 14px;
  color: #606266;
  min-width: 80px;
}

.switch-description {
  font-size: 12px;
  color: #909399;
  margin-left: 92px;
  padding-top: 4px;
}

.card-sample {
  display: flex;
  align-items: center;
  justify-content: center;
}

.card-sample .el-image {
  max-width: 120px;
  max-height: 60px;
  width: auto;
  height: auto;
  cursor: pointer;
}

.card-sample .el-image :deep(.el-image__inner) {
  object-fit: contain !important;
}

.update-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 16px;
  background: #f5f7fa;
  border-radius: 4px;
  margin-bottom: 12px;
}

.update-info {
  display: flex;
  align-items: center;
  gap: 20px;
  flex: 1;
}

.update-info .update-time,
.update-info .modifier {
  font-size: 14px;
  color: #606266;
}

.update-info .history-link {
  font-size: 14px;
  color: #409eff;
  cursor: pointer;
  margin-left: 20px;
}

.update-info .history-link:hover {
  color: #66b1ff;
  text-decoration: underline;
}

.update-actions {
  display: flex;
  gap: 12px;
  margin-left: auto;
}

.pagination-container {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}

.history-dialog-content .el-table {
  margin-top: 10px;
}

.history-dialog-content .el-table th {
  background-color: #f5f7fa;
  font-weight: 600;
  color: #606266;
}

.history-dialog-content .el-table td {
  padding: 12px 0;
}
</style>
