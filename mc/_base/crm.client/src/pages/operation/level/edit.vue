<route lang="json">
{
  "name": "levelEdit",
  "meta": {
    "auth": true,
    "title": "层级设置编辑"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <div class="header-left">
        <h2>层级设置编辑</h2>
        <div class="tier-info">
          <span class="tier-name" v-if="tierSettingName">{{ tierSettingName }}</span>
          <span class="tier-id" v-if="tierSettingId">ID: {{ tierSettingId }}</span>
        </div>
      </div>
      <div class="header-right">
        <el-button type="default" plain @click="handleClick('handleGoBack')">返回</el-button>
      </div>
    </div>
    <!-- Tab标签页 -->
    <div class="tab-container">
      <div class="action-buttons">
        <el-button type="default" @click="handleClick('handleReset')" icon="Refresh">重置</el-button>
        <el-button type="success" @click="handleClick('handleSaveAndPublish')" icon="Promotion" v-if="checkPermission('TierConfigEdit')">保存并发布</el-button>
        <el-button type="primary" plain @click="handleClick('handleSaveDraft')" icon="Document" v-if="checkPermission('TierConfigEdit')">保存草稿</el-button>
      </div>
      <!-- 层级设定表格 -->
      <div class="table-section">
        <div class="table-container">
          <el-table :data="levelTableData.filter((item) => !item.isDel)" style="width: 100%" border>
            <el-table-column prop="level" label="Level" width="80" />
            <el-table-column prop="id" label="ID" width="80" />
            <el-table-column label="层级名称" min-width="200">
              <template #default="{ row }">
                <template v-if="row.isInsertRow">
                  <!-- 插入行不显示内容 -->
                </template>
                <template v-else>
                  <el-input-i18n v-model="row.levelName" size="small" :maxlength="32" style="width: 150px; min-width: 150px" />
                </template>
              </template>
            </el-table-column>
            <el-table-column label="是否默认" width="120">
              <template #default="{ row }">
                <template v-if="!row.isInsertRow">
                  <el-select v-model="row.isDefault" placeholder="选择" size="small" @change="handleDefaultChange(row)">
                    <el-option label="是" :value="true" />
                    <el-option label="否" :value="false" />
                  </el-select>
                </template>
              </template>
            </el-table-column>
            <el-table-column label="卡样" width="150">
              <template #default="{ row }">
                <template v-if="!row.isInsertRow">
                  <div class="card-sample">
                    <template v-if="row.cardSample">
                      <div class="upload-wrapper">
                        <img :src="row.cardSample" @error="handleImageError" @load="handleImageLoad" referrerpolicy="no-referrer" crossorigin="anonymous" style="width: 80px; height: 40px; object-fit: cover; display: block" />
                        <el-upload class="upload-overlay" :show-file-list="false" :before-upload="(file) => beforeUpload(file, row)" :http-request="(options) => handleUploadRequest(options, row)" accept="image/*">
                          <div class="upload-mask">
                            <el-icon class="upload-icon"><Upload /></el-icon>
                            <span class="upload-text">重新上传</span>
                          </div>
                        </el-upload>
                      </div>
                    </template>
                    <template v-else>
                      <el-upload class="upload-trigger" :show-file-list="false" :before-upload="(file) => beforeUpload(file, row)" :http-request="(options) => handleUploadRequest(options, row)" accept="image/*">
                        <div class="default-card">
                          <el-icon class="upload-empty-icon"><Plus /></el-icon>
                          <span>上传图片</span>
                        </div>
                      </el-upload>
                    </template>
                  </div>
                </template>
              </template>
            </el-table-column>
            <el-table-column prop="creator" label="创建人" width="120" />
            <el-table-column prop="createTime" label="创建时间" min-width="150" />
            <el-table-column prop="lastModifier" label="最后修改人" width="120" />
            <el-table-column prop="lastModifyTime" label="最后修改时间" min-width="150" />
            <el-table-column label="操作" min-width="200">
              <template #default="{ row, $index }">
                <div class="operation-group" v-if="checkPermission('TierConfigEdit')">
                  <el-tooltip content="上移" placement="top">
                    <el-button type="primary" size="small" @click="moveUp(row)" icon="Top" circle :disabled="$index <= 0" />
                  </el-tooltip>
                  <el-tooltip content="下移" placement="top">
                    <el-button type="primary" size="small" @click="moveDown(row)" icon="Bottom" circle :disabled="$index >= levelTableData.filter((item) => !item.isDel).length - 1" />
                  </el-tooltip>
                  <el-tooltip content="在该层级下方插入新层级" placement="top">
                    <el-button type="primary" size="small" @click="insertRowBelow(row)" icon="Plus" circle />
                  </el-tooltip>
                  <el-button type="text" size="small" @click="handleDelete(row, $index)">删除</el-button>
                </div>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>

      <!-- 升降级功能开关 -->
      <div class="upgrade-downgrade-section">
        <h3>升降级功能开关</h3>
        <div class="switch-container">
          <div class="switch-item">
            <div class="switch-wrapper">
              <span class="switch-label">升级开关</span>
              <el-switch v-model="upgradeSwitch" @change="handleUpgradeSwitchChange" />
            </div>
            <div class="switch-description">开关开启后，系统会根据升级规则执行升级</div>
          </div>
          <div class="switch-item">
            <div class="switch-wrapper">
              <span class="switch-label">降级开关</span>
              <el-switch v-model="downgradeSwitch" @change="handleDowngradeSwitchChange" />
            </div>
            <div class="switch-description">开关开启后，系统会根据降级规则执行降级</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { debounce } from 'lodash'
import { Upload, Plus } from '@element-plus/icons-vue'
import { queryTierLevelDetail, resetTierLevelConfig, saveTierLevelConfig, tierSettingTree } from '@/api/operation/level'
import { getQueryValue, resolveTreeSelection } from '@/utils/routeParams'
import { UpLoad } from '@/api/upload'
import checkPermission from '@/utils/permission'

const router = useRouter()
const route = useRoute()

// 响应式数据
const loading = ref(false)
const activeTab = ref('levelSetting') // 默认显示层级设置tab
const statusFilter = ref('')
const latestUpdateTime = ref('2023-01-18 16:45:00')
const lastModifier = ref('赵六')
const versionNoFromApi = ref('') // 存储接口返回的versionNo
const tierSettingName = ref('') // 层级体系名称
const tierSettingId = ref('') // 层级体系ID

// 层级表格数据
interface LevelTableItem {
  id: number
  level: number
  levelName: Record<string, string> // 多语言对象
  isDefault: boolean
  cardSample: string
  creator: string
  createTime: string
  lastModifier: string
  lastModifyTime: string
  isDel?: boolean // 是否被删除
  fromInterface?: boolean // 是否从接口获取的数据
}

const levelTableData = ref<LevelTableItem[]>([])

// 升降级开关状态
const upgradeSwitch = ref(false)
const downgradeSwitch = ref(false)

// 表格数据结构
const tableData = reactive<any>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: []
})

// 加载层级详情数据
const loadTierLevelDetail = async () => {
  try {
    loading.value = true
    const { progId, tierSettingId: queryTierSettingId, tierSettingName: queryTierSettingName } = route.query

    // 设置层级体系名称和ID
    if (queryTierSettingName) {
      tierSettingName.value = String(queryTierSettingName)
    }
    if (queryTierSettingId) {
      tierSettingId.value = String(queryTierSettingId)
    }

    if (!progId || !queryTierSettingId) {
      return
    }

    const response = await queryTierLevelDetail({
      progId: progId,
      tierSettingId: queryTierSettingId,
      forEdit: true
    })

    if (response.data) {
      const data = response.data

      // 映射接口数据到表格数据
      // 始终整体替换，接口返回空数组（如重置后的零层级体系）时也要清空，避免保留旧行
      levelTableData.value = (data.tierLevelConfigs || []).map((config: any, index: number) => ({
        id: Number(config.levelId) || 0,
        level: config.tlcCardLevel,
        levelName: config.tlcTitleMap || (typeof config.tlcTitle === 'string' ? { zh: config.tlcTitle } : { zh: '' }),
        isDefault: config.tlcIsDefault === 1,
        cardSample: config.tlcPhoto || '',
        creator: config.creator || '',
        createTime: config.createTime || '',
        lastModifier: config.updator || '',
        lastModifyTime: config.updateTime || '',
        fromInterface: true // 标记这是从接口获取的数据
      }))

      // 设置升降级开关状态
      upgradeSwitch.value = data.tbcAutoUpgrade === 1
      downgradeSwitch.value = data.tbcAutoDegrade === 1

      // 更新页面其他信息
      latestUpdateTime.value = data.updateTime || ''
      lastModifier.value = data.updator || ''

      // 存储接口返回的versionNo
      versionNoFromApi.value = data.versionNo || ''
    }
  } catch (error) {
    console.error('加载层级详情失败:', error)
  } finally {
    loading.value = false
  }
}

// 重置功能
const handleReset = async () => {
  try {
    const { progId, tierSettingId } = route.query

    if (!progId || !tierSettingId) {
      return
    }

    loading.value = true
    const response = await resetTierLevelConfig({
      progId: Number(progId),
      tierSettingId: Number(tierSettingId)
    })

    if (response && response.bizCode === 1) {
      ElMessage.success('重置成功')
      // 重新加载数据
      await loadTierLevelDetail()
    } else {
      ElMessage.error('重置失败')
    }
  } catch (error) {
    console.error('重置失败:', error)
    ElMessage.error('重置失败')
  } finally {
    loading.value = false
  }
}

// 构建保存参数
const buildSaveParams = (isPublish: boolean) => {
  const { progId, tierSettingId } = route.query

  if (!progId || !tierSettingId) {
    throw new Error('缺少必要的参数：progId 或 tierSettingId')
  }

  // 构建tierLevelConfigs数组，包含被删除的数据
  const tierLevelConfigs = levelTableData.value
    .filter((item) => !item.isDel) // 过滤掉被标记为删除的数据（界面显示用）
    .concat(levelTableData.value.filter((item) => item.isDel)) // 添加被删除的数据
    .map((item, index) => ({
      levelId: item.id || 0,
      tlcCardLevel: index + 1,
      tlcTitle: item.levelName[getLocalesKey()],
      tlcTitleMap: item.levelName || { zh: '' },
      tlcIsDefault: item.isDefault ? 1 : 0,
      tlcPhoto: item.cardSample || '',
      del: item.isDel || false // 传递删除标记
    }))

  return {
    progId: Number(progId),
    tierSettingId: Number(tierSettingId),
    progDesc: '',
    versionNo: versionNoFromApi.value || '1.01', // 如果有接口返回的versionNo就使用，否则使用默认值1.01
    tbcAutoUpgrade: upgradeSwitch.value ? 1 : 0,
    tbcAutoDegrade: downgradeSwitch.value ? 1 : 0,
    tierLevelConfigs,
    isPublish
  }
}

// 保存并发布功能
const handleSaveAndPublish = async () => {
  try {
    loading.value = true
    const params = buildSaveParams(true) // isPublish = true

    const response = await saveTierLevelConfig(params)

    if (response && response.bizCode === 1) {
      ElMessage.success('保存并发布成功')
      // 重新加载数据
      await loadTierLevelDetail()
    } else {
      ElMessage.error('保存并发布失败')
    }
  } catch (error) {
    console.error('保存并发布失败:', error)
    ElMessage.error('保存并发布失败')
  } finally {
    loading.value = false
  }
}

// 保存草稿功能
const handleSaveDraft = async () => {
  try {
    loading.value = true
    const params = buildSaveParams(false) // isPublish = false

    const response = await saveTierLevelConfig(params)

    if (response && response.bizCode === 1) {
      ElMessage.success('保存草稿成功')
      await loadTierLevelDetail()
    } else {
      // ElMessage.error('保存草稿失败')
    }
  } catch (error) {
    console.error('保存草稿失败:', error)
    // ElMessage.error('保存草稿失败')
  } finally {
    loading.value = false
  }
}

// 创建空白层级
const createNewLevel = (): LevelTableItem => ({
  id: 0, // 使用0作为临时ID
  level: 0, // 由 reorderLevels 统一赋值
  levelName: { zh: '' },
  isDefault: false,
  cardSample: '',
  creator: '',
  createTime: '',
  lastModifier: '',
  lastModifyTime: ''
})

// 处理上传请求
const handleUploadRequest = async (options: any, row: any) => {
  try {
    const formData = new FormData()
    formData.append('file', options.file)
    formData.append('folder', 'passcrm')
    formData.append('UpLoadFileType', '1')
    formData.append('AuthType', '3')

    const response = await UpLoad(formData)
    if (response && response.code === 1 && response.fullPath) {
      row.cardSample = response.fullPath
      options.onSuccess(response)
    }
  } catch (error) {
    console.error('上传失败:', error)
    options.onError(error)
  }
}

// 上传前处理
const beforeUpload = (file: File, row: any) => {
  // 可以添加验证逻辑
  const isImage = file.type.startsWith('image/')
  const isLt2M = file.size / 1024 / 1024 < 2

  if (!isImage) {
    ElMessage.error('只能上传图片文件!')
    return false
  }
  if (!isLt2M) {
    ElMessage.error('上传图片大小不能超过 2MB!')
    return false
  }
  return true
}

// 删除行处理
const handleDelete = (row: any, index: number) => {
  // 至少保留一条层级数据：当前可见层级数 <= 1 时禁止删除
  const visibleCount = levelTableData.value.filter((item) => !item.isDel).length
  if (visibleCount <= 1) {
    ElMessage.warning('至少需要保留一条层级数据，无法删除')
    return
  }
  ElMessageBox.confirm('确定要删除这个层级吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(() => {
      const wasDefault = row.isDefault
      // 如果是从接口获取的数据，设置isDel=true而不是直接删除
      if (row.fromInterface) {
        row.isDel = true
        // 软删行不再参与默认标记，先让位再转移，保证全数组至多一个默认
        row.isDefault = false
      } else {
        // 通过对象引用查找在原始数据中的索引并删除
        const actualIndex = levelTableData.value.indexOf(row)
        if (actualIndex !== -1) {
          levelTableData.value.splice(actualIndex, 1)
          // 删除后重新排序所有level
          reorderLevels()
        }
      }
      // 删除的是默认层级时，自动把默认标记转移给剩余的第一个层级
      if (wasDefault) {
        const nextDefault = levelTableData.value.find((item) => !item.isDel)
        if (nextDefault) {
          nextDefault.isDefault = true
          const nextName = nextDefault.levelName?.[getLocalesKey()] || nextDefault.levelName?.zh || ''
          ElMessage.info(`已将默认层级转移为「${nextName}」`)
        }
      }
      ElMessage.success('删除成功')
    })
    .catch(() => {
      // 用户取消删除
    })
}

// 默认层级唯一：勾选某行为默认时清除其他行的默认标记
const handleDefaultChange = (row: LevelTableItem) => {
  if (row.isDefault) {
    levelTableData.value.forEach((item) => {
      if (item !== row && item.isDefault && !item.isDel) {
        item.isDefault = false
      }
    })
    return
  }
  // 取消默认时若无其他默认行，拦截并恢复（与后端「恰好一个默认」强约束一致）
  const hasOtherDefault = levelTableData.value.some((item) => item !== row && !item.isDel && item.isDefault)
  if (!hasOtherDefault) {
    row.isDefault = true
    ElMessage.warning('必须保留一个默认层级，请先为其他层级设置默认')
  }
}

// 保证存在默认层级：没有任何默认标记时把剩余的第一个层级置为默认（修复零层级体系后新增首行的场景）
const ensureDefaultExists = () => {
  const aliveRows = levelTableData.value.filter((item) => !item.isDel)
  if (aliveRows.length > 0 && !aliveRows.some((item) => item.isDefault)) {
    aliveRows[0].isDefault = true
  }
}

// 重新排序level值，确保从1开始递增
// 重新排序level值，确保从1开始递增
const reorderLevels = () => {
  levelTableData.value.forEach((item, index) => {
    item.level = index + 1
  })
}

// 在指定位置下方插入新行
const insertRowBelow = (row: LevelTableItem) => {
  const actualIndex = levelTableData.value.indexOf(row)
  if (actualIndex === -1) return
  levelTableData.value.splice(actualIndex + 1, 0, createNewLevel())
  reorderLevels()
  ensureDefaultExists()
}

// 上移
const moveUp = (row: LevelTableItem) => {
  const index = levelTableData.value.indexOf(row)
  if (index <= 0) return
  const list = levelTableData.value
  const [item] = list.splice(index, 1)
  if (item) list.splice(index - 1, 0, item)
  reorderLevels()
}

// 下移
const moveDown = (row: LevelTableItem) => {
  const list = levelTableData.value
  const index = list.indexOf(row)
  if (index === -1 || index >= list.length - 1) return
  const [item] = list.splice(index, 1)
  if (item) list.splice(index + 1, 0, item)
  reorderLevels()
  ensureDefaultExists()
}

// 返回按钮处理函数
const handleGoBack = () => {
  router.back()
}

// 页面初始化
// 仅携带子体系 ID 时，从体系树反查所属计划并补齐 URL 参数（供用户中心等外部系统直连）
const ensureProgIdFromQuery = async (): Promise<void> => {
  const queryTierSettingId = getQueryValue(route.query, 'tierSettingId')
  if (!route.query.progId && queryTierSettingId) {
    try {
      const response: any = await tierSettingTree({ langCode: getLocalesKey() })
      if (response && response.bizCode === 1) {
        const hit = resolveTreeSelection(response.data || [], queryTierSettingId)
        if (hit) {
          // 回写 progId / 体系名称，后续读取 route.query 的保存、重置、详情加载沿用既有逻辑
          await router.replace({
            query: {
              ...route.query,
              progId: String(hit.parent.id ?? ''),
              tierSettingName: route.query.tierSettingName || hit.child.name || ''
            }
          })
        } else {
          ElMessage.warning(`未找到层级体系 [${queryTierSettingId}]，请确认后重试`)
        }
      }
    } catch (error) {
      console.error('反查层级体系所属计划失败:', error)
    }
  }
}

onMounted(async () => {
  await ensureProgIdFromQuery()
  loadTierLevelDetail()
})

const actionMap: Record<string, (...args: any[]) => any> = {
  handleGoBack,
  handleReset,
  handleSaveAndPublish,
  handleSaveDraft
}
const handleClick = debounce(
  (action: keyof typeof actionMap) => {
    actionMap[action] && actionMap[action]()
  },
  500,
  { leading: true, trailing: false }
)
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 20px;
}

.header-right {
  display: flex;
  align-items: center;
}

.tier-info {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 6px 16px;
  background: #f5f7fa;
  border-radius: 5px;
}

.tier-name {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.tier-id {
  font-size: 14px;
  color: #606266;
}

.action-buttons {
  margin-bottom: 16px;
  padding: 16px;
  background: #fff;
  border-radius: 4px;
  display: flex;
  gap: 12px;
  align-items: center;
  box-shadow: 0 1px 2px 0 rgba(0, 0, 0, 0.03);
}

.action-buttons .el-button {
  margin-right: 8px;
}
.tab-container {
  margin-top: 16px;
  background: #fff;
  border-radius: 4px;
  padding: 16px;
}

.action-section {
  margin-bottom: 16px;
}

.table-section {
  background: #fff;
  border-radius: 4px;
  padding: 16px;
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

.tab-content {
  padding: 16px;
}

.card-sample {
  display: flex;
  align-items: center;
  justify-content: center;
}

.upload-wrapper {
  position: relative;
  display: inline-block;
}

.upload-wrapper .el-image {
  display: block;
}

.upload-overlay {
  position: absolute;
  top: 0;
  left: 0;
  width: 80px;
  height: 40px;
  overflow: hidden;
}

.upload-overlay :deep(.el-upload) {
  width: 100%;
  height: 100%;
}

.upload-mask {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  width: 80px;
  height: 40px;
  background: rgba(0, 0, 0, 0.6);
  color: #fff;
  opacity: 0;
  transition: opacity 0.3s ease;
  cursor: pointer;
}

.upload-overlay:hover .upload-mask {
  opacity: 1;
}

.upload-icon {
  font-size: 14px;
  margin-bottom: 2px;
}

.upload-text {
  font-size: 10px;
}

.upload-trigger {
  display: inline-block;
}

.upload-trigger :deep(.el-upload) {
  display: block;
}

.upload-empty-icon {
  font-size: 16px;
  margin-bottom: 2px;
}

.update-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-bottom: 12px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 16px;
}

.update-info {
  display: flex;
  align-items: center;
  gap: 20px;
}

.update-info .update-time,
.update-info .modifier {
  font-size: 14px;
  color: #606266;
}

.update-actions {
  display: flex;
  gap: 12px;
}

.insert-btn-container {
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 8px 0;
}

.insert-button {
  width: auto;
  height: 28px;
}

.operation-group {
  display: flex;
  align-items: center;
  gap: 4px;
}

.operation-group .el-button-group {
  display: flex;
}

.operation-group .el-button-group .el-button {
  padding: 4px 8px;
  min-height: 24px;
}

.operation-group .el-button--text {
  padding: 4px 8px;
  margin-left: 4px;
}

.insert-button {
  padding: 4px 10px;
  font-size: 12px;
  border-radius: 4px;
  background-color: #409eff;
  color: white;
  border: 1px solid #409eff;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
}

.insert-button:hover {
  background-color: #66b1ff;
  border-color: #66b1ff;
  transform: translateY(-1px);
  box-shadow: 0 2px 8px rgba(64, 158, 255, 0.3);
}

.insert-button:active {
  transform: translateY(0);
}

.default-card {
  width: 80px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f7fa;
  border: 1px dashed #dcdfe6;
  border-radius: 4px;
  font-size: 12px;
  color: #909399;
}
</style>
