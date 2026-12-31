<route lang="json">
{
  "name": "levelRuleList",
  "meta": {
    "auth": true,
    "title": "层级规则管理"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <div class="page-header">
      <h2>层级规则管理</h2>
      <accountTree @change-account="changeAccount" />
    </div>

    <!-- 一级 tab -->
    <el-tabs v-model="activeMainTab" class="main-tabs">
      <!-- 基础升降级规则 -->
      <el-tab-pane v-if="canBasic" label="基础升降级规则" name="basic" lazy>
        <basicRule
          v-if="checkAccount && canBasic"
          :key="checkAccount.id"
          :accountInfo="checkAccount"
          :lastUpdateTime="lastUpdateTime"
          @setting="handleBasicSetting"
        >
          <template #downgrade>
            <div class="placeholder-tip">保级/降级规则内容暂无</div>
          </template>
        </basicRule>
      </el-tab-pane>

      <!-- 特殊升级规则 -->
      <el-tab-pane v-if="canSpecial" label="特殊升级规则" name="special" lazy>
        <grantTable v-if="checkAccount && canSpecial" :key="checkAccount.id" :accountInfo="checkAccount" />
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { useRouter } from 'vue-router'
import grantTable from './grantTabs/grantTable.vue'
import accountTree from '../components/accountTree.vue'
import basicRule from './basicRule.vue'
import checkPermission from '@/utils/permission'
import { useUserStore } from '@/stores/user'

import storGlobal from '@/stores'
const globalStore = storGlobal()
const userStore = useUserStore()

const router = useRouter()

/** 依赖 permissions 使权限异步到达后重新计算 */
const canBasic = computed(() => {
  void userStore.permissions
  return checkPermission('TierBasicruleQuery')
})
const canSpecial = computed(() => {
  void userStore.permissions
  return checkPermission('TierUpgraderuleQuery')
})

function resolveDefaultTab() {
  if (canBasic.value) return 'basic'
  if (canSpecial.value) return 'special'
  return 'basic'
}

const activeMainTab = ref(resolveDefaultTab())

// 权限异步加载后，若当前选中 Tab 被隐藏则回落到第一个可见页签
watch([canBasic, canSpecial], () => {
  if (activeMainTab.value === 'basic' && !canBasic.value) {
    activeMainTab.value = resolveDefaultTab()
  } else if (activeMainTab.value === 'special' && !canSpecial.value) {
    activeMainTab.value = resolveDefaultTab()
  }
})

// 账户选择
const checkAccount = ref<Record<string, any> | null>(null)
const changeAccount = (item: Record<string, any>) => {
  checkAccount.value = item
  init()
}

// 基础升降级规则 - 最近更新时间（TODO: 从接口获取）
const lastUpdateTime = ref('')

const handleBasicSetting = () => {
  router.push({ name: 'levelBasicRuleEdit', query: checkAccount.value ? { tierSettingId: checkAccount.value.id, accountId: checkAccount.value.id } : {} })
}

const init = async () => {
  // 未有效选中层级体系（集团无可用体系或树为空）时不发查询，避免无前置参数请求
  if (!checkAccount.value?.id) return
  await globalStore.getSubjectProperty({ progId: checkAccount.value.parentId || checkAccount.value.id, triggerTypeList: [1, 3], accountId: checkAccount.value.id, accountType: 2 })
}
</script>

<style scoped lang="scss">
.page-header {
  display: flex;
  align-items: center;
}

.main-tabs {
  :deep(.el-tabs__header) {
    margin-bottom: 0;
    .el-tabs__nav-scroll {
      padding: 0 10px;
    }
  }
  :deep(.el-tabs__content) {
    padding: 15px;
  }
  :deep(.el-tabs__nav-wrap:after) {
    height: 1px;
  }
}

.sub-tabs {
  :deep(.el-tabs__header) {
    margin-bottom: 0;
    .el-tabs__nav-scroll {
      padding: 0 10px;
    }
  }
  :deep(.el-tabs__content) {
    padding: 15px 0;
  }
  :deep(.el-tabs__nav-wrap:after) {
    height: 1px;
  }
}

.placeholder-tip {
  color: #909399;
  padding: 20px 0;
}
</style>
