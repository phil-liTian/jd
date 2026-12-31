<template>
  <div class="basic-rule">
    <!-- 顶部：最近更新时间 + 历史更新记录 + 设置按钮 -->
    <div class="basic-rule-header">
      <div class="header-left">
        <span class="update-time">最近更新时间：{{ (basicRuleData && basicRuleData.updateTime) || '-' }}</span>
        <span class="update-time">修改人：{{ (basicRuleData && basicRuleData.updator) || '-' }}</span>

        <!-- <el-button type="primary" link @click="showHistory">历史更新记录</el-button> -->
      </div>
      <div class="header-right">
        <el-button type="primary" @click="handleSetting" v-if="checkPermission('TierBasicruleEdit')">{{ hasDraft ? '继续编辑' : '设置' }}</el-button>
      </div>
    </div>

    <!-- 二级 tab：升级规则 / 保级/降级规则 -->
    <el-tabs v-model="activeSubTab" class="sub-tabs" v-if="loadOK">
      <el-tab-pane label="升级规则" name="upgrade">
        <div class="sub-tab-content">
          <!-- 升级规则内容 -->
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
                      <levelRule :ref="(el: any) => setLevelRuleRef(el, index)" :isDisabled="true" ruleType="basicRule" :propInfo="level.ruleInfo" :accountInfo="accountInfo" :targetLevel="level" :tierLevelList="tierLevelList" />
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
          <!-- 保级/降级规则内容 -->
          <div class="empty-tip" v-if="!accountInfo">请先选择账户</div>
          <template v-else>
            <!-- 提示语 -->
            <el-alert description="设置会员到期后的保级与降级规则。系统将先判断是否满足保级规则，若不满足则执行降级处理。最低等级仅需设置有效期。" type="info" :closable="false" show-icon class="upgrade-alert" style="margin-bottom: 16px" />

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
                    <retainRule :ref="(el: any) => setRetainRuleRef(el, index)" :isDisabled="true" :isLowest="index === 0" :currentLevelIndex="index" :tierLevelList="tierLevelList" :propInfo="level.retainRuleInfo" />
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

    <!-- 历史更新记录 弹窗 -->
    <el-dialog v-model="historyVisible" title="历史更新记录" width="760px">
      <el-table :data="historyList" border stripe>
        <el-table-column label="版本号" prop="versionNo" width="80" />
        <el-table-column label="版本状态" prop="versionStatus" width="100" />
        <el-table-column label="修改时间" prop="lastModifyTime" width="180" />
        <el-table-column label="修改人" prop="lastModifier" width="120" />
        <el-table-column label="发布时间" prop="publishTime">
          <template #default="{ row }">{{ row.publishTime || '-' }}</template>
        </el-table-column>
      </el-table>
      <div class="history-pagination">
        <el-pagination
          v-model:current-page="historyPageIndex"
          v-model:page-size="historyPageSize"
          :total="historyTotal"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @current-change="loadHistoryList"
          @size-change="() => loadHistoryList(1)"
        />
      </div>
      <template #footer>
        <el-button @click="historyVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import levelRule from './ruleConfig/levelRule.vue'
import retainRule from './ruleConfig/retainRule.vue'
import { queryTierLevelList, postTierBasicRuleConfigGetByTierSetting, postTierBasicRuleHistory, postTierBasicRuleEdit } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

import storGlobal from '@/stores'
const globalStore = storGlobal()

const props = defineProps<{
  accountInfo?: any
}>()

const emit = defineEmits(['setting'])
const loadOK = ref(false)

const activeSubTab = ref('upgrade')
const historyVisible = ref(false)
const historyList = ref<any[]>([])
const historyTotal = ref(0)
const historyPageIndex = ref(1)
const historyPageSize = ref(10)
const historyLoading = ref(false)

// 接口返回数据
const hasDraft = ref<boolean>(false)
const versionStatus = ref<number | null>(null)
const basicRuleData = ref<any>(null)

// 等级列表
const tierLevelList = ref<any[]>([])

// levelRule 组件 refs
const levelRuleRefs: any = {}
const setLevelRuleRef = (el: any, index: number) => {
  if (el) {
    levelRuleRefs[index] = el
  }
}

// retainRule 组件 refs
const retainRuleRefs: any = {}
const setRetainRuleRef = (el: any, index: number) => {
  if (el) {
    retainRuleRefs[index] = el
  }
}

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

// 加载基础规则（头部信息 + hasDraft + versionStatus）
const loadBasicRule = () => {
  if (!props.accountInfo) return
  const param = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    tierSettingId: props.accountInfo.id
  }
  postTierBasicRuleConfigGetByTierSetting(param).then((res) => {
    if (res.data) {
      basicRuleData.value = res.data
      hasDraft.value = !!res.data.hasDraft
      versionStatus.value = res.data.versionStatus ?? null

      // 若接口直接返回了 levels 则优先使用，否则用已加载的等级列表
      const baseLevels = res.data.levels && res.data.levels.length > 0 ? res.data.levels : tierLevelList.value
      tierLevelList.value = mergeRuleIntoLevels(baseLevels, res.data.upgradeRules ?? null, res.data.retentionRules ?? null)
    }
    loadOK.value = true
  })
}

// 加载等级列表
const loadTierLevelList = async () => {
  if (!props.accountInfo) return
  const param = {
    pageIndex: 1,
    pageSize: 1000,
    progId: props.accountInfo.parentId || props.accountInfo.id,
    tierSettingId: props.accountInfo.id
  }
  const response: any = await globalStore.getQueryTierLevelList(param)
  tierLevelList.value = response.data || []
  loadBasicRule()
}

watch(
  () => props.accountInfo,
  (val) => {
    if (val) {
      loadTierLevelList()
    } else {
      tierLevelList.value = []
      hasDraft.value = false
      versionStatus.value = null
      basicRuleData.value = null
    }
  },
  { immediate: true }
)

const loadHistoryList = (page = historyPageIndex.value) => {
  if (!props.accountInfo) return
  historyLoading.value = true
  postTierBasicRuleHistory({
    progId: props.accountInfo.parentId || props.accountInfo.id,
    tierSettingId: props.accountInfo.id,
    pageIndex: page,
    pageSize: historyPageSize.value
  })
    .then((res) => {
      const pager = res.data?.data
      historyList.value = pager?.list || []
      historyTotal.value = pager?.total || 0
      historyPageIndex.value = page
    })
    .finally(() => {
      historyLoading.value = false
    })
}

const showHistory = () => {
  historyPageIndex.value = 1
  historyVisible.value = true
  loadHistoryList(1)
}

const handleSetting = () => {
  emit('setting')
}
</script>

<style scoped lang="scss">
.basic-rule {
  .basic-rule-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 12px 16px;
    background: #f5f7fa;
    border-radius: 4px;
    margin-bottom: 12px;

    .header-left {
      display: flex;
      align-items: center;
      gap: 16px;

      .update-time {
        color: #606266;
        font-size: 14px;
      }
    }
  }

  .sub-tabs {
    :deep(.el-tabs__header) {
      margin-bottom: 0;
    }
    :deep(.el-tabs__content) {
      padding: 15px 0;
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

    .history-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 12px;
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
}
</style>
