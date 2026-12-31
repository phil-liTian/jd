<route lang="json">
{
  "name": "levelBasicRuleEdit",
  "meta": {
    "auth": true,
    "title": "基础升降级规则编辑"
  }
}
</route>

<template>
  <div class="page-main account-manage">
    <!-- 页面顶部：层级规则管理 + accountTree -->
    <div class="page-header">
      <div class="header-left">
        <h2>层级规则管理</h2>
        <accountTree @change-account="changeAccount" />
      </div>
      <div class="header-right">
        <el-button type="default" plain @click="handleClick('handleGoBack')">返回</el-button>
      </div>
    </div>

    <!-- 标题行 -->
    <div class="edit-header">
      <h2 class="edit-title">基础升降级规则编辑</h2>
      <div class="header-actions">
        <el-button @click="handleClick('handleReset')">重置</el-button>
        <el-button type="primary" @click="handleClick('savePublish')" v-if="checkPermission('TierBasicrulePublish')">保存并发布</el-button>
        <el-button type="primary" plain @click="handleClick('save')" v-if="checkPermission('TierBasicruleEdit')">保存草稿</el-button>
      </div>
    </div>

    <!-- 二级 tab：升级规则 / 保级/降级规则 -->
    <div class="tabs-wrapper" v-if="loadOK">
      <span class="tab-extra-tip">
        <template v-if="activeSubTab === 'upgrade'">升级规则修改后，发生积分、消费的会员会立即按新规则计算升级。</template>
        <template v-else>保级/降级规则修改后，需要重新计算所有账户降级/保级进度。</template>
      </span>
      <el-tabs v-model="activeSubTab" class="main-tabs" @tab-click="tabClick">
        <el-tab-pane label="升级规则" name="upgrade">
          <div class="sub-tab-content">
            <div class="empty-tip" v-if="!accountInfo">请先选择账户</div>
            <template v-else>
              <!-- 提示语 -->
              <el-alert
                description="为各个等级设置升级规则。用户满足规则条件后，将升至对应的目标等级。若设置多条规则，满足其一即可升级。最低等级无升级规则。"
                type="info"
                :closable="false"
                show-icon
                class="upgrade-alert"
                style="margin-bottom: 16px"
              />

              <!-- 各等级升级目标块 -->
              <div class="level-blocks">
                <template v-for="(level, index) in tierLevelList" :key="level.levelId">
                  <div class="level-block">
                    <!-- 块头部 -->
                    <div class="level-block-header upgrade-header">
                      <span class="level-target-label"
                        >升级目标：<span class="level-target-name">{{ level.levelTitle }}</span></span
                      >
                      <span class="level-index">{{ index + 1 }}</span>
                    </div>
                    <!-- 块内容 -->
                    <div class="level-block-body">
                      <!-- 最低等级（第一个）：提示无升级规则 -->
                      <template v-if="index === 0">
                        <div class="lowest-level-tip">最低等级无需设置升级规则。</div>
                      </template>
                      <!-- 其他等级：展示 levelRule 规则配置 -->
                      <template v-else>
                        <levelRule :key="ruleKey" :ref="(el: any) => setLevelRuleRef(el, index)" ruleType="basicRule" :propInfo="level.ruleInfo" :accountInfo="accountInfo" :targetLevel="level" :tierLevelList="tierLevelList" />
                      </template>
                    </div>
                  </div>
                </template>

                <!-- 无等级数据时的提示 -->
                <div v-if="tierLevelList.length === 0" class="empty-tip">暂无等级数据</div>
              </div>
            </template>
          </div>
        </el-tab-pane>

        <el-tab-pane label="保级/降级规则" name="downgrade">
          <div class="sub-tab-content">
            <div class="empty-tip" v-if="!accountInfo">请先选择账户</div>
            <template v-else>
              <!-- 提示语 -->
              <el-alert
                description="设置会员到期后的保级与降级规则。系统将先判断是否满足保级规则，若不满足则执行降级处理。最低等级仅需设置有效期。"
                type="info"
                :closable="false"
                show-icon
                class="upgrade-alert"
                style="margin-bottom: 16px"
              />

              <!-- 各等级保级/降级块 -->
              <div class="level-blocks">
                <template v-for="(level, index) in tierLevelList" :key="level.levelId">
                  <div class="level-block">
                    <!-- 块头部 -->
                    <div class="level-block-header downgrade-header">
                      <span class="level-target-label"
                        >当前等级：<span class="level-target-name">{{ level.levelTitle }}</span></span
                      >
                      <span class="level-index downgrade-index">{{ index + 1 }}</span>
                    </div>
                    <!-- 块内容 -->
                    <div class="level-block-body">
                      <retainRule :key="ruleKey" :ref="(el: any) => setRetainRuleRef(el, index)" :isLowest="index === 0" :currentLevelIndex="index" :tierLevelList="tierLevelList" :propInfo="level.retainRuleInfo" />
                    </div>
                  </div>
                </template>

                <!-- 无等级数据时的提示 -->
                <div v-if="tierLevelList.length === 0" class="empty-tip">暂无等级数据</div>
              </div>
            </template>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { debounce } from 'lodash'
import levelRule from './ruleConfig/levelRule.vue'
import retainRule from './ruleConfig/retainRule.vue'
import accountTree from '../components/accountTree.vue'
import { queryTierLevelList, postTierBasicRuleEdit, postTierBasicRuleConfigSave, postTierBasicRuleConfigResetConfig, postTierBasicRuleConfigSavePublish } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

import storGlobal from '@/stores'
const globalStore = storGlobal()

const router = useRouter()
const route = useRoute()

const ruleKey = ref(0)
const accountInfo = ref<any>(null)
const changeAccount = (item: any) => {
  accountInfo.value = item
  init()
}

const activeSubTab = ref('upgrade')
const upgradeRuleParam = ref([])
const retentionRuleParam = ref([])

// 草稿详情
const draftId = ref<number | null>(null)
const draftFromId = ref<number | null>(null)
const draftVersionNo = ref<number | null>(null)
const draftVersionStatus = ref<number | null>(null)

// 等级列表
const tierLevelList = ref<any[]>([])

// levelRule 组件 refs
const levelRuleRefs: any = {}
const setLevelRuleRef = (el: any, index: number) => {
  if (el) {
    levelRuleRefs['setLevelRuleRef' + index] = el
  }
}

// retainRule 组件 refs
const retainRuleRefs: any = {}
const setRetainRuleRef = (el: any, index: number) => {
  if (el) {
    retainRuleRefs['retainFilterRef' + index] = el
  }
}

// 草稿规则缓存
const draftUpgradeRules = ref<any>(null)
const draftRetentionRules = ref<any>(null)
const draftLevels = ref<any[]>([])

// 合并等级列表与草稿规则数据
const mergeRuleIntoLevels = (levels: any[], upgradeRules: any, retentionRules: any) => {
  return levels.map((level) => {
    // 升级规则：从 upgradeRules 中按 levelId 匹配
    let ruleInfo: any = null
    if (upgradeRules && Array.isArray(upgradeRules)) {
      ruleInfo = upgradeRules.find((r: any) => r.targetLevelId === level.levelId || r.targetLevelId === level.levelId) ?? null
    }
    // 保级/降级规则：从 retentionRules 中按 levelId 匹配
    let retainRuleInfo: any = null
    if (retentionRules && Array.isArray(retentionRules)) {
      retainRuleInfo = retentionRules.find((r: any) => r.currentLevelId === level.levelId || r.currentLevelId === level.levelId) ?? null
    }
    return { ...level, ruleInfo, retainRuleInfo }
  })
}

watch(
  accountInfo,
  async (val) => {
    if (val) {
      // 先重置草稿缓存，再串行加载：先等级列表，后草稿规则（草稿规则加载时会自动合并）
      draftUpgradeRules.value = null
      draftRetentionRules.value = null
      draftLevels.value = []
      const progId = val.progId || val.parentId || val.id
      const tierSettingId = val.id
      const param = {
        pageIndex: 1,
        pageSize: 1000,
        progId,
        tierSettingId
      }
      const response: any = await globalStore.getQueryTierLevelList(param)
      const levels = response.data || []
      // 先把原始等级列表存下来，等草稿规则加载后再合并
      tierLevelList.value = levels
      // 加载草稿规则并合并
      const ruleParam = { progId, tierSettingId }
      postTierBasicRuleEdit(ruleParam).then((ruleRes) => {
        const data = ruleRes.data
        if (data) {
          draftId.value = data.id ?? null
          draftFromId.value = data.fromId ?? null
          draftVersionNo.value = data.versionNo ?? null
          draftVersionStatus.value = data.versionStatus ?? null
          draftUpgradeRules.value = data.upgradeRules ?? null
          draftRetentionRules.value = data.retentionRules ?? null
          // 若接口直接返回了 levels 则优先使用，否则用已加载的等级列表
          const baseLevels = data.levels && data.levels.length > 0 ? data.levels : levels
          tierLevelList.value = mergeRuleIntoLevels(baseLevels, data.upgradeRules ?? null, data.retentionRules ?? null)

          upgradeRuleParam.value = data.upgradeRules
          retentionRuleParam.value = data.retentionRules
        }

        ruleKey.value++
      })
    } else {
      tierLevelList.value = []
      draftId.value = null
      draftFromId.value = null
      draftVersionNo.value = null
      draftVersionStatus.value = null
      draftUpgradeRules.value = null
      draftRetentionRules.value = null
      draftLevels.value = []
    }
  },
  { immediate: true }
)

// 重置（重新调用接口，恢复草稿/初始规则数据）
const handleReset = () => {
  ElMessageBox.confirm('确认重置所有规则配置？', '提示', {
    confirmButtonText: '确认',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(() => {
      if (!accountInfo.value) return
      const val = accountInfo.value
      const progId = val.progId || val.parentId || val.id
      const tierSettingId = val.id
      const param = {
        progId,
        tierSettingId
      }
      postTierBasicRuleConfigResetConfig(param).then((res) => {
        ElMessage.success('已重置')
        router.push({
          path: '/operation/level/rule/list',
          query: {
            accountId: accountInfo.value.id
          }
        })
      })
    })
    .catch(() => {})
}

// 保存草稿  /  保存并发布
const handleSaveDraft = (type: string) => {
  // TODO: 收集表单数据并调用草稿接口
  if (activeSubTab.value == 'upgrade') {
    const collected = getUpgradeRuleParams()
    // 校验失败（返回 undefined）时中止提交，提示由子组件内部弹出；保留原暂存参数不被覆盖
    if (!collected) return
    upgradeRuleParam.value = collected
  } else if (activeSubTab.value == 'downgrade') {
    const collected = getRetainRuleParams()
    if (!collected) return
    retentionRuleParam.value = collected
  }

  const param = {
    id: draftId.value,
    progId: accountInfo.value.progId || accountInfo.value.parentId || accountInfo.value.id,
    tierSettingId: accountInfo.value.id,
    progNo: accountInfo.value.no,
    upgradeRules: upgradeRuleParam.value,
    retentionRules: retentionRuleParam.value
  }
  if (type == 'save') {
    postTierBasicRuleConfigSave(param).then((v) => {
      ElMessage.success('保存草稿成功')
      router.push({
        path: '/operation/level/rule/list',
        query: {
          accountId: accountInfo.value.id
        }
      })
    })
  }
  if (type == 'savePublish') {
    postTierBasicRuleConfigSavePublish(param).then((v) => {
      ElMessage.success('保存并发布成功')
      router.push({
        path: '/operation/level/rule/list',
        query: {
          accountId: accountInfo.value.id
        }
      })
    })
  }
}

const getUpgradeRuleParams = () => {
  let paramsList = []
  for (let i = 0; i < tierLevelList.value.length; i++) {
    const x = tierLevelList.value[i]
    if (i == 0) {
      paramsList.push({
        targetLevelId: x.levelId,
        targetCardLevel: x.cardLevel,
        targetLevelTitle: x.levelTitle,
        sourceLevelId: null,
        sourceCardLevel: null,
        sourceLevelTitle: null
      })
    } else {
      // 子组件校验失败返回 undefined，中止收集
      const levelRule = levelRuleRefs['setLevelRuleRef' + i] && levelRuleRefs['setLevelRuleRef' + i].exportParam()
      if (!levelRule) return
      paramsList.push({
        targetLevelId: x.levelId,
        targetCardLevel: x.cardLevel,
        targetLevelTitle: x.levelTitle,
        sourceLevelId: tierLevelList.value[i - 1].levelId,
        sourceCardLevel: tierLevelList.value[i - 1].cardLevel,
        sourceLevelTitle: tierLevelList.value[i - 1].levelTitle,
        condition: levelRule.tucAction,
        expireTimeDsl: levelRule.tucExpireTimeDsl
      })
    }
  }
  return paramsList
}
const getRetainRuleParams = () => {
  let paramsList = []
  for (let i = 0; i < tierLevelList.value.length; i++) {
    // 子组件校验失败返回 undefined，中止收集
    const retainRule = retainRuleRefs['retainFilterRef' + i] && retainRuleRefs['retainFilterRef' + i].exportParam()
    if (!retainRule) return
    paramsList.push(retainRule)
  }
  return paramsList
}
const tabClick = (item) => {
  if (activeSubTab.value == 'upgrade') {
    // 校验失败时保留原有暂存参数，避免覆盖为 undefined
    const collected = getUpgradeRuleParams()
    if (collected) upgradeRuleParam.value = collected
  } else if (activeSubTab.value == 'downgrade') {
    const collected = getRetainRuleParams()
    if (collected) retentionRuleParam.value = collected
  }
  setTimeout(() => {}, 10)
}

const loadOK = ref(false)
const init = async () => {
  await globalStore.getSubjectProperty({ progId: accountInfo.value.parentId, triggerTypeList: [1, 3], accountId: accountInfo.value.id, accountType: 2 })
  loadOK.value = true
}

const handleGoBack = () => {
  router.push({
    path: '/operation/level/rule/list',
    query: {
      accountId: accountInfo.value.id
    }
  })
}
onMounted(() => {})

const actionMap: Record<string, (...args: any[]) => any> = {
  handleGoBack,
  handleReset,
  savePublish: () => handleSaveDraft('savePublish'),
  save: () => handleSaveDraft('save')
}
const handleClick = debounce(
  (action: keyof typeof actionMap) => {
    actionMap[action] && actionMap[action]()
  },
  500,
  { leading: true, trailing: false }
)
</script>

<style scoped lang="scss">
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;

  .header-right {
    margin-left: auto;
  }
}

.edit-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  background: #f5f7fa;
  border-radius: 4px;
  margin-bottom: 12px;

  .edit-title {
    font-size: 16px;
    font-weight: 600;
    color: #303133;
    margin: 0;
  }

  .header-actions {
    display: flex;
    gap: 8px;
  }
}

.tabs-wrapper {
  position: relative;

  .tab-extra-tip {
    position: absolute;
    right: 0;
    top: 0;
    height: 40px;
    display: flex;
    align-items: center;
    font-size: 13px;
    color: #909399;
    z-index: 1;
    pointer-events: none;
  }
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

.sub-tab-content {
  min-height: 100px;
}

.empty-tip {
  color: #909399;
  text-align: center;
  padding: 40px 0;
}

// 升级规则提示（蓝色背景）
:deep(.upgrade-alert) {
  background-color: #ecf5ff;
  border-color: #409eff;

  .el-alert__icon {
    color: #409eff;
  }

  .el-alert__description {
    color: #409eff;
  }
}

// 等级块列表
.level-blocks {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

// 单个等级块
.level-block {
  border: 1px solid #dcdfe6;
  border-radius: 6px;
  overflow: hidden;

  .level-block-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    background: #f5f7fa;
    padding: 10px 16px;
    border-bottom: 1px solid #dcdfe6;

    &.upgrade-header .level-target-label::before {
      background-color: #409eff;
    }

    &.upgrade-header .level-target-name {
      color: #409eff;
    }

    &.upgrade-header .level-index {
      color: #409eff;
      background: #ecf5ff;
    }

    &.downgrade-header .level-target-label::before {
      background-color: #e6a23c;
    }

    &.downgrade-header .level-target-name {
      color: #e6a23c;
    }

    &.downgrade-header .level-index {
      background: #e6a23c;
    }

    .level-target-label {
      display: flex;
      align-items: center;
      font-size: 14px;
      color: #303133;
      font-weight: 500;

      &::before {
        content: '';
        display: inline-block;
        width: 3px;
        height: 14px;
        border-radius: 2px;
        margin-right: 10px;
        flex-shrink: 0;
      }
    }

    .level-index {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 24px;
      height: 24px;
      border-radius: 50%;
      color: #fff;
      font-size: 12px;
      font-weight: bold;
      flex-shrink: 0;
    }
  }

  .level-block-body {
    padding: 16px;

    .lowest-level-tip {
      color: #909399;
      font-size: 13px;
      padding: 20px 0;
      text-align: center;
    }
  }
}
</style>
