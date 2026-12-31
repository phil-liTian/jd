<template>
  <div class="model-subscription-page">
    <FilterBar :model="filterForm" :query-loading="loading" :active-filter-count="activeFilterCount" @query="handleQuery" @reset="handleReset">
      <el-form-item label="状态" prop="status">
        <el-select v-model="filterForm.status" placeholder="请选择状态" clearable>
          <el-option v-for="o in statusOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="商场ID" prop="mallId">
        <el-select v-model="filterForm.mallId" placeholder="请输入商场ID" clearable filterable remote :remote-method="searchMalls" :loading="mallLoading" style="width: 100%">
          <el-option v-for="m in mallOptions" :key="m.mallId" :label="m.mallName" :value="m.mallId" />
        </el-select>
      </el-form-item>
      <el-form-item label="方案" prop="planId">
        <el-select v-model="filterForm.planId" placeholder="请选择方案" clearable filterable>
          <el-option v-for="p in planOptions" :key="p.id" :label="p.name" :value="p.id" />
        </el-select>
      </el-form-item>
    </FilterBar>

    <TableCard storage-key="model-subscription" :columns="columns" :data="data" :loading="loading" :page="page.pageIndex" :size="page.pageSize" :total="total" fill-height show-refresh @update:page="onPageChange" @update:size="onSizeChange" @refresh="refresh" @change="refresh">
      <template #toolbar>
        <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleCreate">订阅方案</el-button>
      </template>
      <template #default="{ isColVisible }">
        <el-table-column v-if="isColVisible('mallId')" label="商场" min-width="140" show-overflow-tooltip>
          <template #default="{ row }">[{{ (row as SubscriptionVo).mallId }}]{{ (row as SubscriptionVo).mallName }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('planId')" label="方案" width="180">
          <template #default="{ row }">
            <span
              class="plan-link"
              :class="{ 'is-clickable': (row as SubscriptionVo).planId != null }"
              :title="(row as SubscriptionVo).planId != null ? '点击跳转到识别方案' : ''"
              @click="goToPlan((row as SubscriptionVo).planId)"
            >{{ planLabel((row as SubscriptionVo).planId) }}</span>
            <span v-if="planVersion((row as SubscriptionVo).planId)" class="plan-version">v{{ planVersion((row as SubscriptionVo).planId) }}</span>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('effectiveTime')" prop="effectiveTime" label="生效时间" width="170" />
        <el-table-column v-if="isColVisible('description')" prop="description" label="描述" min-width="160" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('status')" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="(row as SubscriptionVo).status === 1 ? 'success' : 'info'" effect="light">{{ subscriptionStatusMap[(row as SubscriptionVo).status] }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('creator')" prop="creator" label="创建人" width="100" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('createTime')" prop="createTime" label="创建时间" width="160" />
        <el-table-column v-if="isColVisible('updator')" prop="updator" label="更新人" width="100" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('updateTime')" prop="updateTime" label="更新时间" width="160" />
        <el-table-column label="操作" fixed="right" width="280" align="center" class-name="action-col">
          <template #default="{ row }">
            <el-button v-if="userStore.canWriteScope && (row as SubscriptionVo).status === 1" link type="primary" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleSwitch(row as SubscriptionVo)">切换方案</el-button>
            <el-button v-if="userStore.canWriteScope && (row as SubscriptionVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleUnsubscribe(row as SubscriptionVo)">取消订阅</el-button>
            <el-button v-if="userStore.canWriteScope" link type="danger" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleDelete(row as SubscriptionVo)">删除</el-button>
            <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as SubscriptionVo)">日志</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <AppDialog v-model:visible="drawerVisible" :mode="drawerMode" :title="drawerTitle" size="small" :submit-loading="submitLoading" @confirm="handleConfirm" @open="loadOptions">
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="110px">
        <el-form-item label="商场" prop="mallId">
          <el-select v-model="detailForm.mallId" :disabled="drawerMode === 'detail'" filterable remote :remote-method="searchMalls" :loading="mallLoading" placeholder="请选择商场" style="width: 100%" @change="handleMallChange">
            <el-option v-for="m in mallOptions" :key="m.mallId" :label="m.mallName" :value="m.mallId" />
          </el-select>
        </el-form-item>
        <el-form-item label="方案" prop="planId">
          <el-select v-model="detailForm.planId" :disabled="drawerMode === 'detail'" filterable placeholder="请选择方案" style="width: 100%">
            <el-option v-for="p in planOptions" :key="p.id" :label="p.name" :value="p.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="detailForm.description" :disabled="drawerMode === 'detail'" type="textarea" :rows="3" maxlength="200" show-word-limit />
        </el-form-item>
      </el-form>
    </AppDialog>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.SUBSCRIPTION" :entity-id="logEntityId" entity-label="订阅" />

    <AppDialog v-model:visible="switchVisible" title="切换方案" size="small" mode="edit" @confirm="handleSwitchConfirm">
      <template #default>
        <div v-if="switchRow" class="current-plan">
          当前方案：<span class="current-plan-name">{{ planLabel(switchRow.planId) }}</span>
        </div>
        <div class="switch-section-label">选择方案（上线）</div>
        <div class="switch-options">
          <div
            v-for="p in switchablePlanOptions"
            :key="p.id"
            class="switch-option"
            :class="{ 'is-selected': switchPlanId === p.id }"
            @click="switchPlanId = p.id"
          >
            <span class="switch-option-dot" />
            <div class="switch-option-content">
              <div class="switch-option-top">
                <span class="switch-option-name">{{ p.name }}</span>
                <el-tag v-if="p.type === 2" size="small" type="warning" effect="light">测试</el-tag>
                <span class="switch-option-version">v{{ p.version }}</span>
              </div>
              <div v-if="p.description" class="switch-option-desc">{{ p.description }}</div>
            </div>
          </div>
        </div>
      </template>
    </AppDialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
import { Plus } from '@element-plus/icons-vue';
import TableCard from '@/components/TableCard.vue';
import FilterBar from '@/components/FilterBar.vue';
import AppDialog from '@/components/AppDialog.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { subscriptionPageList, subscriptionSubscribe, subscriptionUnsubscribe, subscriptionSwitch, subscriptionDelete, type SubscriptionSaveReq } from '@/apis/model/subscription';
import { mallSimpleList } from '@/apis/model/public';
import { planPageList } from '@/apis/model/plan';
import { subscriptionStatusMap, ENTITY_TYPE } from '@/apis/model/types';
import type { SubscriptionVo, PlanVo, MallSimple } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelSubscriptionList' });
definePage({ name: 'ModelSubscriptionList', meta: { title: '商场订阅管理' } });

const userStore = useUserStore();

const router = useRouter();
// 点击「方案」列跳转到识别方案页并高亮定位对应卡片
const goToPlan = (planId?: number | null) => {
  if (planId == null) return;
  router.push({ name: 'ModelPlanList', query: { planId: String(planId) } });
};

const columns = [
  { key: 'mallId', label: '商场' },
  { key: 'planId', label: '方案' },
  { key: 'effectiveTime', label: '生效时间' },
  { key: 'description', label: '描述' },
  { key: 'status', label: '状态' },
  { key: 'creator', label: '创建人' },
  { key: 'createTime', label: '创建时间' },
  { key: 'updator', label: '更新人' },
  { key: 'updateTime', label: '更新时间' },
  { key: 'action', label: '操作', locked: true },
];

const statusOptions = [
  { value: 1, label: '生效' },
  { value: 0, label: '失效' },
];

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<SubscriptionVo>();
const filterForm = reactive<{ status?: number; mallId?: number; planId?: number }>({ status: undefined, mallId: undefined, planId: undefined });
const activeFilterCount = computed(() => (filterForm.status != null ? 1 : 0) + (filterForm.mallId != null ? 1 : 0) + (filterForm.planId != null ? 1 : 0));

const refresh = () => fetchList(subscriptionPageList, filterForm);
const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => { filterForm.status = undefined; filterForm.mallId = undefined; filterForm.planId = undefined; resetCursor(); refresh(); };

// ---- 方案选项 ----
const planOptions = ref<PlanVo[]>([]);
const loadPlanOptions = async () => { if (!planOptions.value.length) planOptions.value = await loadAll(planPageList); };
const onlinePlanOptions = computed(() => planOptions.value.filter((p) => p.status === 1));
const planLabel = (id: number) => planOptions.value.find((p) => p.id === id)?.name ?? String(id);
const planVersion = (id: number) => planOptions.value.find((p) => p.id === id)?.version ?? '';

// ---- 商场远程搜索（simpleList）----
const mallOptions = ref<MallSimple[]>([]);
const mallLoading = ref(false);
const searchMalls = async (keyword: string) => {
  mallLoading.value = true;
  try {
    mallOptions.value = await mallSimpleList({ searchKey: keyword });
  } finally {
    mallLoading.value = false;
  }
};

// 选中商场时联动写入 mallName（新增订阅提交时后端必填）
const handleMallChange = (mallId: number) => {
  detailForm.mallName = mallOptions.value.find((m) => m.mallId === mallId)?.mallName ?? '';
};

// 弹窗打开时预加载：方案 + 商场（空 searchKey 返回全部）
const loadOptions = async () => {
  await Promise.all([loadPlanOptions(), searchMalls('')]);
};

// ---- 抽屉 ----
const drawerVisible = ref(false);
const drawerMode = ref<'detail' | 'edit'>('detail');
const drawerTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

const detailForm = reactive<SubscriptionSaveReq>({ mallId: undefined, mallName: undefined, planId: undefined, description: '' });
const rules: FormRules = {
  mallId: [{ required: true, message: '请选择商场', trigger: 'change' }],
  planId: [{ required: true, message: '请选择方案', trigger: 'change' }],
};

const resetDetail = () => { detailForm.mallId = undefined; detailForm.mallName = undefined; detailForm.planId = undefined; detailForm.description = ''; };

const handleCreate = () => { drawerMode.value = 'edit'; drawerTitle.value = '订阅方案'; resetDetail(); drawerVisible.value = true; };

const handleUnsubscribe = async (row: SubscriptionVo) => {
  await ElMessageBox.confirm(`确定取消商场「${row.mallName || row.mallId}」的订阅吗？`, '取消订阅确认', { type: 'warning' });
  await subscriptionUnsubscribe(row.mallId);
  ElMessage.success('取消订阅成功');
  refresh();
};

const handleDelete = async (row: SubscriptionVo) => {
  await ElMessageBox.confirm(`确定删除商场「${row.mallName || row.mallId}」的订阅记录吗？此操作不可恢复`, '删除确认', { type: 'error' });
  await subscriptionDelete(row.id);
  ElMessage.success('删除成功');
  refresh();
};

const handleSwitch = (row: SubscriptionVo) => {
  switchPlanId.value = undefined;
  switchRow.value = row;
  switchVisible.value = true;
  loadPlanOptions();
};

const switchVisible = ref(false);
const switchPlanId = ref<number | undefined>(undefined);
const switchRow = ref<SubscriptionVo | null>(null);
// 切换方案时过滤掉当前方案
const switchablePlanOptions = computed(() =>
  onlinePlanOptions.value.filter((p) => p.id !== switchRow.value?.planId)
);
const handleSwitchConfirm = async () => {
  if (switchPlanId.value == null) { ElMessage.warning('请选择方案'); return; }
  if (!switchRow.value) return;
  const row = switchRow.value;
  await subscriptionSwitch({ mallId: row.mallId, mallName: row.mallName ?? '', planId: switchPlanId.value });
  ElMessage.success('切换订阅成功');
  switchVisible.value = false;
  refresh();
};

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    await subscriptionSubscribe(detailForm);
    ElMessage.success('订阅成功');
    drawerVisible.value = false;
    refresh();
  } catch (e) {
    ElMessage.error((e as Error).message || '操作失败');
  } finally {
    submitLoading.value = false;
  }
};

onMounted(() => { refresh(); loadPlanOptions(); });

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: SubscriptionVo) => { logEntityId.value = row.id; logVisible.value = true; };
</script>

<style scoped lang="scss">
.model-subscription-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}
:deep(.action-col .cell) { white-space: nowrap; }
.switch-plan-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 8px 0;
  .el-radio {
    align-items: flex-start;
    white-space: normal;
  }
  .plan-name { font-size: 14px; font-weight: 500; }
  .plan-desc { font-size: 12px; color: var(--el-text-color-secondary); margin-left: 4px; }
}
.switch-options {
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 4px 0;
}
.switch-option {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s;
  &:hover {
    border-color: var(--el-color-primary-light-3);
    background: var(--el-color-primary-light-9);
  }
  &.is-selected {
    border-color: var(--el-color-primary);
    background: var(--el-color-primary-light-9);
  }
}
.switch-option-dot {
  flex-shrink: 0;
  width: 16px;
  height: 16px;
  border-radius: 50%;
  border: 2px solid var(--el-border-color);
  transition: all 0.2s;
  .switch-option.is-selected & {
    border-color: var(--el-color-primary);
    border-width: 5px;
  }
}
.switch-option-content { min-width: 0; }
.switch-option-meta { display: flex; align-items: center; gap: 8px; margin-top: 2px; }
.switch-option-top { display: flex; align-items: center; gap: 8px; }
.current-plan { font-size: 14px; color: var(--el-text-color-primary); margin-bottom: 12px; }
.current-plan-name { font-weight: 500; color: var(--el-color-primary); }
.switch-section-label { font-size: 13px; color: var(--el-text-color-secondary); margin-bottom: 8px; }
// 方案版本号（与识别记录一致）
.plan-version {
  margin-left: 4px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
// 方案名可点击跳转到识别方案页；仅方案名染主色，版本号保持灰色
.plan-link.is-clickable {
  color: var(--el-color-primary);
  cursor: pointer;
  transition: color 0.2s ease;
  &:hover { text-decoration: underline; }
}
</style>
