<route lang="json">
{
  "name": "ruleManage",
  "meta": {
    "auth": true,
    "title": "权益配置"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <div class="header-content">
        <h2>权益配置</h2>
        <div class="tier-info">
          <span class="tier-name" v-if="tierSettingName">{{ tierSettingName }}</span>
          <span class="tier-id" v-if="tierSettingId">ID: {{ tierSettingId }}</span>
        </div>
        <div class="header-actions">
          <el-button @click="handleBack">返回</el-button>
        </div>
      </div>
    </div>

    <div class="content-wrapper">
      <!-- 左侧规则类型列表 -->
      <RuleTypeTabs v-model:active-tab="activeTab" @tab-change="handleTabChange" />

      <!-- 右侧配置内容区域 -->
      <div class="config-content">
        <component :is="currentConfigComponent" :key="activeTab" ref="configRef" :prog-id="selectedProgId" :benefit-id="selectedTier" :boc-id="bocId" :pno="selectedProgNo" :tnm="selectedTierName" />
      </div>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, computed, shallowRef, onMounted, reactive } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import RuleTypeTabs from './components/RuleTypeTabs.vue'
import EquityQuotaRuleConfig from './components/EquityQuotaRuleConfig.vue'
import EquityDistributionRuleConfig from './components/EquityDistributionRuleConfig.vue'
import EquityUsageRuleConfig from './components/EquityUsageRuleConfig.vue'
import { getLocalesKey } from '@/i18n'

const router = useRouter()
const activeTab = ref('equity-quota')
const route = useRoute()

const loading = ref(false)
const selectedTier = ref<string>('') // 选中的层级体系ID
const selectedProgId = ref<string>('') // 选中的忠诚度ID（父级ID）
const selectedProgNo = ref<string>('') // 选中的忠诚度编码
const selectedTierName = ref<string>('') // 选中的层级体系名称
const bocId = ref<string>('')

// 计算属性：从路由state获取层级体系名称
const tierSettingName = computed(() => {
  return selectedTierName.value
})

const tierSettingId = computed(() => {
  return selectedTier.value
})

// 动态映射配置组件
const configComponents = {
  'equity-quota': shallowRef(EquityQuotaRuleConfig),
  'equity-distribution': shallowRef(EquityDistributionRuleConfig),
  'equity-usage': shallowRef(EquityUsageRuleConfig)
}

// 当前显示的配置组件
const currentConfigComponent = computed(() => {
  const componentRef = (configComponents as any)[activeTab.value] || (configComponents as any)['equity-quota']
  return componentRef.value
})

// tab切换处理
const handleTabChange = (tabName: string) => {
  activeTab.value = tabName
}

// 返回列表页
const handleBack = () => {
  router.push({ name: 'equityList' })
}

onMounted(() => {
  console.log('路由参数:', route.query) // 这里获取路由参数
  // 强制同步 tnm 参数
  selectedTierName.value = (route.query.tnm as string) || selectedTierName.value
  if (route.query.tid || route.query.pid || route.query.pno || route.query.tnm || route.query.id) {
    selectedTier.value = (route.query.tid as string) || ''
    selectedProgId.value = (route.query.pid as string) || ''
    selectedProgNo.value = (route.query.pno as string) || ''
    bocId.value = (route.query.id as string) || ''
  }
  
  // 从路由参数获取tab信息，如果存在则设置activeTab
  if (route.query.tab) {
    const tabParam = route.query.tab as string
    // 支持数字形式（1、2、3）和字符串形式
    const tabMap: Record<string, string> = {
      '1': 'equity-quota',
      '2': 'equity-distribution',
      '3': 'equity-usage'
    }
    activeTab.value = tabMap[tabParam] || tabParam
  }
})
</script>

<style scoped>
.header-content {
  display: flex;
  align-items: center;
  gap: 20px;
}

.header-actions {
  margin-left: auto;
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

.content-wrapper {
  display: flex;
  gap: 16px;
  margin-top: 20px;
  max-width: 100%;
}

.config-content {
  flex: 1;
  background: #fff;
  padding: 5px 0px;
  border-radius: 4px;
  min-width: 0;
  overflow-x: hidden;
}

.save-btn-container {
  margin-top: 30px;
  text-align: center;
}
</style>
