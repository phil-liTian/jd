<route lang="json">
{
  "name": "levelSetting",
  "meta": {
    "auth": true,
    "title": "层级体系设置"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <div class="header-content">
        <h2>层级体系设置</h2>
        <el-cascader v-model="selectedTier" placeholder="请选择层级体系" :options="tierOptions" :props="cascaderProps" @change="handleTierChange" :loading="tierLoading" class="tier-select" />
        <span v-if="selectedTier" class="tier-id-display">层级体系ID: {{ selectedNo }}</span>
      </div>
    </div>
    <!-- Tab标签页 -->
    <div class="tab-container">
      <el-tabs v-model="activeTab" @tab-change="handleTabChange">
        <el-tab-pane v-if="checkPermission('TierConfigQuery')" label="层级设置" name="levelSetting">
          <LevelSettingTab :selected-tier="selectedTier" :prog-id="selectedProgId" :tier-name="selectedTierName" />
        </el-tab-pane>

        <el-tab-pane label="体系基本信息" name="basicInfo">
          <BasicInfoTab :selected-tier="selectedTier" :prog-id="selectedProgId" :prog-no="selectedNo"/>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { tierSettingTree } from '@/api/operation/level'
import LevelSettingTab from './components/LevelSettingTab.vue'
import BasicInfoTab from './components/BasicInfoTab.vue'
import { saveLastSelection, findLastSelectedInTree, SelectionKey } from '@/utils/lastSelection'
import { getQueryValue, resolveTreeSelection, resolveTabFromQuery, syncSelectionToQuery } from '@/utils/routeParams'
import checkPermission from '@/utils/permission'

const router = useRouter()
const route = useRoute()

// 响应式数据
const loading = ref(false)
// 支持 URL 参数 tab 直达指定页签（levelSetting/basicInfo）；无「层级设置」权限时回落 basicInfo
const allowedTabs = ['levelSetting', 'basicInfo'].filter(
  (tab) => tab !== 'levelSetting' || checkPermission('TierConfigQuery')
)
const activeTab = ref(resolveTabFromQuery(route.query, allowedTabs, allowedTabs[0] || 'basicInfo'))
const selectedTier = ref<string>('') // 选中的层级体系ID
const selectedNo = ref<string>('')
const selectedProgId = ref<string>('') // 选中的忠诚度ID（父级ID）
const selectedTierName = ref<string>('') // 选中的层级体系名称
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

// 获取层级体系树数据
const loadTierOptions = async () => {
  try {
    tierLoading.value = true
    const response: any = await tierSettingTree({ langCode: getLocalesKey() })

    if (response && response.bizCode === 1) {
      // 处理数据，过滤掉children为[]或null的整条数据
      const processData = (data: any[]) => {
        return data
          .filter((item) => {
            // 过滤掉children为空数组或null的数据
            return item.children && Array.isArray(item.children) && item.children.length > 0
          })
          .map((item) => ({
            ...item,
            disabled: false, // 父级不禁用
            children: item.children.map((child: any) => ({
              ...child,
              disabled: false // 子节点不禁用
            }))
          }))
      }

      tierOptions.value = processData(response.data || [])

      // 选择优先级：URL 参数 > 上次选择 > 默认首个（URL 参数供用户中心等外部系统直连）
      const queryTierSettingId = getQueryValue(route.query, 'tierSettingId')
      const queryProgId = getQueryValue(route.query, 'progId')
      const fromQuery = queryTierSettingId ? resolveTreeSelection(tierOptions.value, queryTierSettingId, queryProgId || undefined) : null
      if (queryTierSettingId && !fromQuery) {
        ElMessage.warning(`未找到层级体系 [${queryTierSettingId}]，已展示默认体系`)
      }

      if (fromQuery) {
        selectedTier.value = String(fromQuery.child.id ?? '')
        selectedNo.value = String(fromQuery.child.no ?? '')
        selectedProgId.value = String(fromQuery.parent.id ?? '')
        selectedTierName.value = fromQuery.child.name || ''
      } else {
        // 优先尝试恢复上次选择
        const lastSelected = findLastSelectedInTree(SelectionKey.TIER_SETTING, tierOptions.value)
        if (lastSelected) {
          selectedTier.value = lastSelected.child.id
          selectedNo.value = lastSelected.child.no
          selectedProgId.value = lastSelected.parent.id
          selectedTierName.value = lastSelected.child.name
        } else {
          // 找到第一个有有效子节点的父级，默认选择其第一个子级
          const firstValidParent = tierOptions.value[0]
          if (firstValidParent && firstValidParent.children && firstValidParent.children.length > 0) {
            selectedTier.value = firstValidParent.children[0].id
            selectedNo.value = firstValidParent.children[0].no
            selectedProgId.value = firstValidParent.id // 存储父级ID作为忠诚度ID
            selectedTierName.value = firstValidParent.children[0].name // 存储层级体系名称
          }
        }
      }
      // 保存当前选择
      if (selectedTier.value) {
        saveLastSelection(SelectionKey.TIER_SETTING, selectedTier.value)
      }
    }
  } catch (error) {
    console.error('获取层级体系数据失败:', error)
  } finally {
    tierLoading.value = false
  }
}

// 处理层级体系变更
const handleTierChange = (value: any) => {
  selectedTier.value = value || ''
  selectedTierName.value = '' // 重置层级体系名称
  
  // 根据选择的子级ID找到对应的父级ID和名称
  if (value) {
    for (const parent of tierOptions.value) {
      if (parent.children && parent.children.some((child: any) => child.id === value)) {
        selectedProgId.value = parent.id
        const selectedChild = parent.children.find((child: any) => child.id === value)
        selectedTierName.value = selectedChild?.name || ''
        selectedNo.value = selectedChild?.no
        break
      }
    }
    // 保存选中的层级体系ID到 localStorage
    saveLastSelection(SelectionKey.TIER_SETTING, value)
    // 同步当前选择到 URL，用户复制地址即可直达
    syncSelectionToQuery(router, route, { tierSettingId: value, progId: selectedProgId.value })
  } else {
    selectedProgId.value = ''
    selectedTierName.value = ''
  }
}

// 切换页签时同步到 URL
const handleTabChange = (tabName: string) => {
  syncSelectionToQuery(router, route, { tab: tabName })
}

// 页面初始化
onMounted(() => {
  loadTierOptions()
})
</script>

<style scoped>
.page-header {
  margin-bottom: 20px;
}

.header-content {
  display: flex;
  align-items: center;
  gap: 20px;
}

:deep(.tier-select) {
  width: 280px;
}

.tier-id-display {
  font-size: 14px;
  color: #606266;
}
</style>
