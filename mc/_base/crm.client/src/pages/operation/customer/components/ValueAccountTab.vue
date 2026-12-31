<template>
  <div class="value-account-tab">
    <!-- 共用筛选栏：两个 Tab 共享的账户选择下拉框 -->
    <div class="shared-filter">
      <span class="filter-label">选择账户</span>
      <el-select
        v-model="selectedAccountSettingId"
        placeholder="请选择账户"
        clearable
        class="account-select"
        :loading="accountTreeLoading"
        @change="handleAccountChange"
      >
        <template #prefix>
          <el-icon class="select-prefix-icon"><Wallet /></el-icon>
        </template>
        <el-option-group
          v-for="group in accountSettingTree"
          :key="group.loyaltyProgId"
          :label="group.progName"
        >
          <el-option
            v-for="item in group.settingList"
            :key="item.accountSettingId"
            :label="item.accountSettingName"
            :value="item.accountSettingId"
          />
        </el-option-group>
      </el-select>
    </div>

    <el-tabs v-model="activeSubTab" class="sub-tabs" @tab-change="handleTabChange">
      <!-- 账户总览 -->
      <el-tab-pane v-if="canOverview" label="账户总览" name="overview">
        <div v-if="!selectedAccountSettingId" class="empty-tip">
          <el-empty description="请先选择账户" :image-size="80" />
        </div>
        <div v-else class="account-grid">
          <div v-for="item in accountList" :key="item.accountId" class="account-card">
            <div class="card-header">
              <span class="account-name">{{ item.accountSettingName || '—' }}</span>
              <el-tag :type="item.accountStatus === 'ACTIVATED' ? 'success' : 'info'" size="small">
                {{ item.accountStatusName || '—' }}
              </el-tag>
            </div>
            <div class="card-balances">
              <div class="balance-item">
                <span class="balance-label">总余额</span>
                <span class="balance-value primary">{{ item.totalBalance ?? '—' }}</span>
              </div>
              <div class="balance-item">
                <span class="balance-label">可用</span>
                <span class="balance-value success">{{ item.availableBalance ?? '—' }}</span>
              </div>
              <div class="balance-item">
                <span class="balance-label">冻结</span>
                <span class="balance-value warning">{{ item.frozenBalance ?? '—' }}</span>
              </div>
              <div class="balance-item">
                <span class="balance-label">待入账</span>
                <span class="balance-value info">{{ item.pendingBalance ?? '—' }}</span>
              </div>
            </div>
            <div class="card-footer">
              <span class="footer-item">创建时间：{{ item.createTime || '—' }}</span>
              <span class="footer-item">最后更新：{{ item.updateTime || '—' }}</span>
            </div>
          </div>
          <el-empty v-if="!accountListLoading && (!accountList || accountList.length === 0)" description="暂无账户数据" />
        </div>
      </el-tab-pane>

      <!-- 账户变更记录 -->
      <el-tab-pane v-if="canChangeRecord" label="账户变更记录" name="change">
        <div v-if="!selectedAccountSettingId" class="empty-tip">
          <el-empty description="请先选择账户" :image-size="80" />
        </div>
        <div v-else>
          <el-table :data="changeRecordList" border stripe style="width: 100%" class="change-table">
            <el-table-column prop="transTypeName" label="变更类型" min-width="120" />
            <el-table-column prop="transAmount" label="变更值" min-width="120" align="right">
              <template #default="{ row }">
                <span v-if="row.transAmount != null" :class="row.balanceAfter >= row.balanceBefore ? 'value-positive' : 'value-negative'">
                  {{ row.balanceAfter >= row.balanceBefore ? '+' : '-' }}{{ row.transAmount }}
                </span>
                <span v-else>—</span>
              </template>
            </el-table-column>
            <el-table-column prop="changeMethodName" label="变更方式" min-width="120" />
            <el-table-column prop="businessDesc" label="原因/说明" min-width="180" show-overflow-tooltip />
            <el-table-column prop="changeTime" label="变更时间" min-width="160" />
          </el-table>
          <el-pagination
            v-if="changeRecordTotal > 0"
            v-model:current-page="pageNum"
            v-model:page-size="pageSize"
            :total="changeRecordTotal"
            :page-sizes="[10, 20, 50]"
            layout="total, sizes, prev, pager, next"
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
import { Wallet } from '@element-plus/icons-vue'
import { getValueAccountTree, getValueAccountList, getValueTransactionQuery } from '@/api/customer'
import checkPermission from '@/utils/permission'

interface AccountItem {
  accountSettingId?: number
  accountSettingName?: string
  accountId?: number
  totalBalance?: number
  availableBalance?: number
  frozenBalance?: number
  pendingBalance?: number
  accountStatus?: string
  accountStatusName?: string
  createTime?: string
  updateTime?: string
}

interface ChangeRecord {
  transTypeName?: string
  transAmount?: number
  changeMethodName?: string
  businessDesc?: string | null
  changeTime?: string
}

interface AccountItem2 {
  accountId: number
  totalBalance?: number
  availableBalance?: number
  frozenBalance?: number
  pendingBalance?: number
  accountStatus?: string
  accountStatusName?: string
  createTime?: string
}

interface AccountSettingItem {
  accountSettingId: number
  accountSettingName: string
  accountList?: AccountItem2[]
}

interface AccountSettingGroup {
  loyaltyProgId: number
  progName: string
  settingList: AccountSettingItem[]
}

/** 根据 accountSettingId 快速查找 loyaltyProgId 和 accountId */
interface AccountSettingMeta {
  loyaltyProgId: number
  accountSettingId: number
  accountId: number
}

const props = defineProps<{
  customerId?: string | number
  custProgId?: string | number
  active?: boolean
}>()

const canOverview = checkPermission('API_value_account_list')
const canChangeRecord = checkPermission('API_value_transaction_query')
/** 优先选中有权限的第一个子 Tab，避免默认 overview 被隐藏后内容空白 */
const activeSubTab = ref(canOverview ? 'overview' : 'change')
const selectedAccountSettingId = ref<number>()

// 账户下拉树数据
const accountSettingTree = ref<AccountSettingGroup[]>([])
const accountTreeLoading = ref(false)
// accountSettingId -> { loyaltyProgId, accountId } 映射表
const accountSettingMetaMap = ref<Map<number, AccountSettingMeta>>(new Map())

// 账户总览数据
const accountList = ref<AccountItem[]>([])
const accountListLoading = ref(false)

// 账户变更记录数据
const changeRecordList = ref<ChangeRecord[]>([])
const changeRecordLoading = ref(false)
const changeRecordTotal = ref(0)

const pageNum = ref(1)
const pageSize = ref(10)

/** 加载账户设置树，并构建 accountSettingId -> meta 映射 */
async function loadAccountSettingTree() {
  accountTreeLoading.value = true
  try {
    const res = await getValueAccountTree({ custProgId: props.custProgId, accountOwnerId: props.customerId })
    if (res?.bizCode === 1 && Array.isArray(res.data?.loyaltyProgList)) {
      const list: AccountSettingGroup[] = res.data.loyaltyProgList
        .map((g: AccountSettingGroup) => ({
          ...g,
          settingList: (g.settingList || []).filter(
            (setting: any) => setting.accountList && setting.accountList.length > 0
          )
        }))
        .filter((g: AccountSettingGroup) => g.settingList && g.settingList.length > 0)
      accountSettingTree.value = list
      // 构建映射：accountSettingId -> { loyaltyProgId, accountId }
      const metaMap = new Map<number, AccountSettingMeta>()
      list.forEach((group) => {
        group.settingList.forEach((setting) => {
          const accountId = setting.accountList?.[0]?.accountId
          if (accountId !== undefined) {
            metaMap.set(setting.accountSettingId, {
              loyaltyProgId: group.loyaltyProgId,
              accountSettingId: setting.accountSettingId,
              accountId
            })
          }
        })
      })
      accountSettingMetaMap.value = metaMap
    }
  } finally {
    accountTreeLoading.value = false
  }
}

/** 加载账户总览列表 */
async function loadAccountList() {
  accountListLoading.value = true
  try {
    const res = await getValueAccountList({
      customerId: props.customerId,
      accountSettingId: selectedAccountSettingId.value
    })
    if (res?.bizCode === 1 && Array.isArray(res.data?.valueAccountList)) {
      accountList.value = res.data.valueAccountList
    }
  } finally {
    accountListLoading.value = false
  }
}

/** 加载账户变更记录 */
async function loadChangeRecordList() {
  changeRecordLoading.value = true
  try {
    const meta = selectedAccountSettingId.value
      ? accountSettingMetaMap.value.get(selectedAccountSettingId.value)
      : undefined
    const res = await getValueTransactionQuery({
      loyaltyProgId: meta?.loyaltyProgId,
      accountSettingId: meta?.accountSettingId,
      accountId: meta?.accountId,
      pageNum: pageNum.value,
      pageSize: pageSize.value
    })
    if (res?.bizCode === 1) {
      changeRecordList.value = Array.isArray(res.data?.records) ? res.data.records : []
      changeRecordTotal.value = res.data?.total ?? 0
    }
  } finally {
    changeRecordLoading.value = false
  }
}

/** 切换账户：有值才请求，清空则重置数据 */
function handleAccountChange(val: number | undefined) {
  if (!val) {
    accountList.value = []
    changeRecordList.value = []
    changeRecordTotal.value = 0
    pageNum.value = 1
    return
  }
  if (activeSubTab.value === 'overview') {
    loadAccountList()
  } else {
    loadChangeRecordList()
  }
}

/** 切换 Tab 时，有选中账户才加载 */
function handleTabChange(name: string | number) {
  if (!selectedAccountSettingId.value) return
  if (name === 'overview') {
    loadAccountList()
  } else {
    loadChangeRecordList()
  }
}

// 切换到本 Tab 时加载下拉树（仅首次）
watch(
  () => props.active,
  (val) => {
    if (val) {
      loadAccountSettingTree()
    }
  },
  { immediate: true }
)
</script>

<style scoped lang="scss">
.value-account-tab {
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

    .account-select {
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

  .account-grid {
    display: flex;
    flex-wrap: wrap;
    gap: 16px;
    min-height: 80px;

    .account-card {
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
        margin-bottom: 14px;

        .account-name {
          font-size: 14px;
          font-weight: 600;
          color: #303133;
        }
      }

      .card-balances {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 10px 16px;
        margin-bottom: 14px;

        .balance-item {
          display: flex;
          flex-direction: column;
          gap: 2px;

          .balance-label {
            font-size: 11px;
            color: #909399;
          }

          .balance-value {
            font-size: 18px;
            font-weight: 700;
            line-height: 1.3;

            &.primary { color: var(--el-color-primary); }
            &.success { color: var(--el-color-success); }
            &.warning { color: var(--el-color-warning); }
            &.info    { color: var(--el-color-info); }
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

  .change-table {
    .value-positive {
      color: #67c23a;
      font-weight: 500;
    }

    .value-negative {
      color: #f56c6c;
      font-weight: 500;
    }
  }

  .change-pagination {
    margin-top: 16px;
    justify-content: flex-end;
  }
}
</style>