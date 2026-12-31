<template>
  <div class="tier-account-tab">
    <!-- 共用筛选栏：两个 Tab 共享的层级体系下拉 -->
    <div class="shared-filter">
      <span class="filter-label">选择层级体系</span>
      <el-select
        v-model="selectedTierSettingId"
        placeholder="请选择层级体系"
        clearable
        class="tier-select"
        :loading="tierTreeLoading"
        @change="handleTierChange"
      >
        <template #prefix>
          <el-icon class="select-prefix-icon"><Histogram /></el-icon>
        </template>
        <el-option-group
          v-for="group in tierSettingTree"
          :key="group.loyaltyProgId"
          :label="group.progName"
        >
          <el-option
            v-for="item in group.settingList"
            :key="item.tierSettingId"
            :label="item.tierSettingName"
            :value="item.tierSettingId"
          />
        </el-option-group>
      </el-select>
    </div>

    <el-tabs v-model="activeSubTab" class="sub-tabs" @tab-change="handleTabChange">
      <!-- 层级账户总览 -->
      <el-tab-pane v-if="canOverview" label="层级账户总览" name="overview">
        <div v-if="!selectedTierSettingId" class="empty-tip">
          <el-empty description="请先选择层级体系" :image-size="80" />
        </div>
        <div v-else class="tier-grid">
          <div
            v-for="account in tierAccountList"
            :key="account.tierAccountId"
            class="tier-card"
          >
            <div class="card-header">
              <span class="tier-setting-name">{{ account.tierSettingName || '—' }}</span>
              <el-tag
                :type="account.accountStatus === 'NORMAL' ? 'success' : 'info'"
                size="small"
              >
                {{ account.accountStatusName || '—' }}
              </el-tag>
            </div>
            <div class="card-level">
              <span class="level-name">{{ account.tlcTitle || '—' }}</span>
              <span class="level-no">Lv.{{ account.tlcCardLevel ?? '—' }}</span>
            </div>
            <div class="card-info">
              <div class="info-item">
                <span class="info-label">账户编号</span>
                <span class="info-value">{{ account.tierAccountTid || '—' }}</span>
              </div>
              <div class="info-item">
                <span class="info-label">等级到期</span>
                <span class="info-value">{{ account.gradeExpireTime || '—' }}</span>
              </div>
            </div>
            <div class="card-footer">
              <span class="footer-item">创建时间：{{ account.createTime || '—' }}</span>
              <span class="footer-item">最后更新：{{ account.updateTime || '—' }}</span>
            </div>
          </div>
          <el-empty
            v-if="!accountListLoading && tierAccountList.length === 0"
            description="暂无层级账户数据"
          />
        </div>
      </el-tab-pane>

      <!-- 等级变更记录 -->
      <el-tab-pane v-if="canChangeRecord" label="等级变更记录" name="change">
        <div v-if="!selectedTierSettingId" class="empty-tip">
          <el-empty description="请先选择层级体系" :image-size="80" />
        </div>
        <div v-else>
          <el-table
            :data="changeRecordList"
            border
            stripe
            style="width: 100%"
            class="change-table"
          >
            <el-table-column prop="tlcChangeTypeName" label="变更类型" min-width="100" />
            <el-table-column prop="oldTlcTitle" label="变更前" min-width="120">
              <template #default="{ row }">{{ row.oldTlcTitle || '-' }}</template>
            </el-table-column>
            <el-table-column prop="newTlcTitle" label="变更后" min-width="120">
              <template #default="{ row }">{{ row.newTlcTitle || '-' }}</template>
            </el-table-column>
            <el-table-column prop="changeTypeName" label="变更方式" min-width="100" />
            <el-table-column prop="changeReason" label="原因/说明" min-width="180" show-overflow-tooltip>
              <template #default="{ row }">{{ row.changeReason || '-' }}</template>
            </el-table-column>
            <el-table-column prop="operatorName" label="操作人" min-width="100">
              <template #default="{ row }">{{ row.operatorName || '-' }}</template>
            </el-table-column>
            <el-table-column prop="changeTime" label="变更时间" min-width="160" />
          </el-table>
          <el-pagination
            v-if="changeRecordTotal > 0"
            v-model:current-page="pageNum"
            v-model:page-size="pageSize"
            :total="changeRecordTotal"
            :page-sizes="[10, 20, 50, 100]"
            layout="total, sizes, prev, pager, next, jumper"
            class="change-pagination"
            @size-change="loadChangeRecordList"
            @current-change="loadChangeRecordList"
          />
        </div>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { Histogram } from '@element-plus/icons-vue'
import { getTierAccountTree, getTierAccountList, getTierChangeQuery } from '@/api/customer'
import checkPermission from '@/utils/permission'

interface TierAccountItem {
  tierSettingId?: number
  tierSettingName?: string
  tierAccountId?: number
  tierAccountTid?: string
  tlcCardLevel?: number
  tlcTitle?: string
  accountStatus?: string
  accountStatusName?: string
  gradeExpireTime?: string
  createTime?: string
  updateTime?: string
}

interface TierAccountInList {
  tierAccountId: number
}

interface TierSettingItem {
  tierSettingId: number
  tierSettingName: string
  accountList?: TierAccountInList[]
}

interface TierSettingGroup {
  loyaltyProgId: number
  progName: string
  settingList: TierSettingItem[]
}

/** 根据 tierSettingId 快速查找 loyaltyProgId 和 tierAccountId */
interface TierSettingMeta {
  loyaltyProgId: number
  tierSettingId: number
  tierAccountId: number
}

interface ChangeRecord {
  id?: number
  tierAccountId?: number
  oldTlcId?: number
  oldTlcCardLevel?: number
  oldTlcTitle?: string
  newTlcId?: number
  newTlcCardLevel?: number
  newTlcTitle?: string
  changeReason?: string
  changeType?: string
  tlcChangeType?: string
  tlcChangeTypeName?: string
  changeTypeName?: string
  operatorId?: number
  operatorName?: string
  changeTime?: string
  tierAccountTid?: string
  tid?: string
  accountOwnerId?: number
  accountOwnerTid?: string
}

const props = defineProps<{
  customerId?: string | number
  custProgId?: string | number
  active?: boolean
}>()

const canOverview = checkPermission('API_tier_account_list')
const canChangeRecord = checkPermission('API_tier_change_query')
/** 优先选中有权限的第一个子 Tab，避免默认 overview 被隐藏后内容空白 */
const activeSubTab = ref(canOverview ? 'overview' : 'change')
const selectedTierSettingId = ref<number>()

// 层级体系下拉树数据
const tierSettingTree = ref<TierSettingGroup[]>([])
const tierTreeLoading = ref(false)
// tierSettingId -> { loyaltyProgId, tierAccountId } 映射表
const tierSettingMetaMap = ref<Map<number, TierSettingMeta>>(new Map())

// 层级账户总览数据
const tierAccountList = ref<TierAccountItem[]>([])
const accountListLoading = ref(false)

// 等级变更记录数据
const changeRecordList = ref<ChangeRecord[]>([])
const changeRecordLoading = ref(false)
const changeRecordTotal = ref(0)

const pageNum = ref(1)
const pageSize = ref(20)

/** 加载层级体系树，并构建 tierSettingId -> meta 映射 */
async function loadTierSettingTree() {
  tierTreeLoading.value = true
  try {
    const res = await getTierAccountTree({ custProgId: props.custProgId, accountOwnerId: props.customerId })
    if (res?.bizCode === 1 && Array.isArray(res.data?.loyaltyProgList)) {
      const rawList = res.data.loyaltyProgList as TierSettingGroup[]
      const list = rawList
        .map((g) => ({
          ...g,
          settingList: (g.settingList || []).filter(
            (s) => s.accountList && s.accountList.length > 0
          )
        }))
        .filter((g) => g.settingList.length > 0)
      tierSettingTree.value = list
      // 构建映射：tierSettingId -> { loyaltyProgId, tierAccountId }
      const metaMap = new Map<number, TierSettingMeta>()
      list.forEach((group) => {
        group.settingList.forEach((setting) => {
          const tierAccountId = setting.accountList?.[0]?.tierAccountId
          if (tierAccountId !== undefined) {
            metaMap.set(setting.tierSettingId, {
              loyaltyProgId: group.loyaltyProgId,
              tierSettingId: setting.tierSettingId,
              tierAccountId
            })
          }
        })
      })
      tierSettingMetaMap.value = metaMap
    }
  } finally {
    tierTreeLoading.value = false
  }
}

/** 加载层级账户总览 */
async function loadTierAccountList() {
  accountListLoading.value = true
  try {
    const res = await getTierAccountList({
      custProgId: props.custProgId,
      customerId: props.customerId,
      tierSettingId: selectedTierSettingId.value
    })
    if (res?.bizCode === 1 && Array.isArray(res.data?.tierAccountList)) {
      tierAccountList.value = res.data.tierAccountList
    } else {
      tierAccountList.value = []
    }
  } finally {
    accountListLoading.value = false
  }
}

/** 加载等级变更记录 */
async function loadChangeRecordList() {
  changeRecordLoading.value = true
  try {
    const meta = selectedTierSettingId.value
      ? tierSettingMetaMap.value.get(selectedTierSettingId.value)
      : undefined
    const res = await getTierChangeQuery({
      loyaltyProgId: meta?.loyaltyProgId,
      tierSettingId: meta?.tierSettingId,
      tierAccountId: meta?.tierAccountId,
      pageNum: pageNum.value,
      pageSize: pageSize.value
    })
    if (res?.bizCode === 1) {
      changeRecordList.value = Array.isArray(res.data?.records) ? res.data.records : []
      changeRecordTotal.value = res.data?.total ?? 0
    } else {
      changeRecordList.value = []
      changeRecordTotal.value = 0
    }
  } finally {
    changeRecordLoading.value = false
  }
}

/** 切换层级体系：有值才请求，清空则重置数据 */
function handleTierChange(val: number | undefined) {
  if (!val) {
    tierAccountList.value = []
    changeRecordList.value = []
    return
  }
  if (activeSubTab.value === 'overview') {
    loadTierAccountList()
  } else {
    loadChangeRecordList()
  }
}

/** 切换 Tab 时，有选中体系才加载 */
function handleTabChange(name: string | number) {
  if (!selectedTierSettingId.value) return
  if (name === 'overview') {
    loadTierAccountList()
  } else {
    loadChangeRecordList()
  }
}

// 切换到本 Tab 时加载下拉树（仅首次）
watch(
  () => props.active,
  (val) => {
    if (val) {
      loadTierSettingTree()
    }
  },
  { immediate: true }
)
</script>

<style scoped lang="scss">
.tier-account-tab {
  padding: 16px 0;

  .shared-filter {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 20px;

    .filter-label {
      font-size: 13px;
      color: #606266;
      white-space: nowrap;
      font-weight: 500;
    }

    .tier-select {
      width: 280px;

      :deep(.el-input__wrapper) {
        border-radius: 8px;
        box-shadow: 0 0 0 1px #dcdfe6 inset;
        padding-left: 8px;
        transition: box-shadow 0.2s;

        &:hover {
          box-shadow: 0 0 0 1px var(--el-color-primary-light-3) inset;
        }

        &.is-focus {
          box-shadow: 0 0 0 1px var(--el-color-primary) inset;
        }
      }

      :deep(.el-input__prefix) {
        color: var(--el-color-primary);
      }
    }
  }

  .empty-tip {
    padding: 32px 0;
  }

  .sub-tabs {
    :deep(.el-tabs__header) {
      margin-bottom: 16px;
    }
  }

  .tier-grid {
    display: flex;
    flex-wrap: wrap;
    gap: 16px;
    min-height: 80px;

    .tier-card {
      flex: 0 0 calc(33.333% - 11px);
      min-width: 220px;
      background: #fff;
      border: 1px solid #e4e7ed;
      border-radius: 8px;
      padding: 18px 20px 14px;
      box-shadow: 0 1px 4px rgba(0, 0, 0, 0.05);
      box-sizing: border-box;

      .card-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 12px;

        .tier-setting-name {
          font-size: 14px;
          font-weight: 600;
          color: #303133;
        }
      }

      .card-level {
        display: flex;
        align-items: center;
        gap: 10px;
        margin-bottom: 12px;

        .level-name {
          display: inline-block;
          font-size: 20px;
          font-weight: 700;
          color: var(--el-color-warning);
          background: var(--el-color-warning-light-9);
          padding: 4px 14px;
          border-radius: 6px;
          line-height: 1.4;
        }

        .level-no {
          font-size: 13px;
          color: #909399;
        }
      }

      .card-info {
        display: flex;
        flex-direction: column;
        gap: 6px;
        margin-bottom: 12px;

        .info-item {
          display: flex;
          align-items: center;
          gap: 6px;

          .info-label {
            font-size: 12px;
            color: #909399;
            min-width: 56px;
          }

          .info-value {
            font-size: 12px;
            color: #303133;
          }
        }
      }

      .card-footer {
        display: flex;
        flex-direction: column;
        gap: 4px;
        padding-top: 10px;
        border-top: 1px solid #f0f0f0;

        .footer-item {
          font-size: 12px;
          color: #909399;
        }
      }
    }
  }

  .change-pagination {
    margin-top: 16px;
    justify-content: flex-end;
  }
}
</style>