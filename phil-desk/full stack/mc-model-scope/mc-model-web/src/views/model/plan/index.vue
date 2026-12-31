<template>
  <div class="model-plan-page">
    <!-- <FilterBar :model="filterForm" :query-loading="loading" :active-filter-count="activeFilterCount" @query="handleQuery" @reset="handleReset">
      <el-form-item label="状态" prop="status">
        <el-select v-model="filterForm.status" placeholder="请选择状态" clearable>
          <el-option v-for="o in statusOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="方案类型" prop="type">
        <el-select v-model="filterForm.type" placeholder="请选择方案类型" clearable>
          <el-option v-for="o in typeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
    </FilterBar> -->

    <div class="plan-toolbar">
      <span class="plan-toolbar__count">共 {{ total }} 条</span>
      <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleCreate">新建方案</el-button>
    </div>

    <div v-loading="loading" class="plan-cards">
      <div
        v-for="row in data"
        :key="row.id"
        :ref="(el) => setCardRef(row.id, el as HTMLElement | null)"
        class="plan-card"
        :class="[`is-status-${row.status}`, { 'is-highlight': row.id === highlightPlanId }]"
      >
        <div class="plan-card__head">
          <span class="plan-card__name" :title="row.name">{{ row.name }}</span>
          <div class="plan-card__tags">
            <el-tag v-if="row.defaultFlag" type="success" effect="light" size="small">默认</el-tag>
            <el-tag :type="modelStatusTagType[row.status]" effect="light" size="small">
              <span v-if="row.status === 1" class="status-dot" />
              {{ modelStatusMap[row.status] }}
            </el-tag>
          </div>
        </div>
        <div class="plan-card__meta">
          <span class="plan-card__chip">ID {{ row.id }}</span>
          <span class="plan-card__chip">{{ planTypeMap[row.type] }}</span>
          <span class="plan-card__chip">版本 {{ row.version }}</span>
        </div>
        <p v-if="row.description" class="plan-card__desc">{{ row.description }}</p>
        <div class="plan-card__routes">
          <div class="plan-card__routes-title">
            <span>路由编排</span>
            <span class="plan-card__routes-count">{{ row.routes?.filter((r) => r.routeId != null).length ?? 0 }}</span>
          </div>
          <div v-if="!row.routes?.some((r) => r.routeId != null)" class="plan-card__routes-empty">暂无路由编排</div>
          <ul v-else class="plan-card__routes-list">
            <li v-for="(pr, i) in row.routes" v-show="pr.routeId != null" :key="pr.capabilityId ?? i" class="plan-card__route">
              <span class="plan-card__route-cap">{{ capabilityLabel(pr.capabilityId) }}</span>
              <span class="plan-card__route-dash" />
              <span class="plan-card__route-arrow"><Icon icon="ep:arrow-right" :width="12" :height="12" /></span>
              <span class="plan-card__route-dash" />
              <span
                class="plan-card__route-name"
                :class="{ 'is-clickable': pr.routeId != null }"
                :title="pr.routeId != null ? `${routeFullLabel(pr.routeId)}（点击跳转到路由）` : ''"
                @click="pr.routeId != null && goToRoute(pr)"
              >{{ routeLabel(pr.routeId) }}</span>
              <span v-if="pr.routeId != null" class="plan-card__route-version">{{ routeVersion(pr.routeId) }}</span>
            </li>
          </ul>
        </div>
        <div class="plan-card__actions">
          <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleEdit(row)">编辑</el-button>
          <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleCopy(row)">复制</el-button>
          <el-button v-if="userStore.canWriteScope && row.status === 0" link type="success" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleOnline(row)">上线</el-button>
          <el-button v-if="userStore.canWriteScope && row.status === 1" link type="warning" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleDisable(row)">停用</el-button>
          <el-button v-if="userStore.canWriteScope && row.status === 1 && !row.defaultFlag" link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleSetDefault(row)">设默认</el-button>
          <el-button v-if="userStore.canWriteScope && row.status !== 1" link type="danger" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleDelete(row)">删除</el-button>
          <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row)">日志</el-button>
        </div>
      </div>
      <el-empty v-if="!loading && !data.length" description="暂无方案" class="plan-cards__empty" />
    </div>

    <div class="plan-pagination">
      <el-pagination
        v-model:current-page="page.pageIndex"
        v-model:page-size="page.pageSize"
        prev-text="上一页"
        next-text="下一页"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="total, prev, pager, next, sizes"
        :background="true"
        @size-change="handleSizeChange"
        @current-change="handlePageChange"
      />
    </div>

    <AppDialog v-model:visible="dialogVisible" :mode="dialogMode" :title="dialogTitle" size="900px" :submit-loading="submitLoading" :confirm-text="detailForm.id ? '保存' : '保存为草稿'" @confirm="handleConfirm" @open="loadOptions">
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="80px" label-position="top">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="方案名称" prop="name">
              <el-input v-model="detailForm.name" :disabled="dialogMode === 'detail'" placeholder="请输入方案名称" maxlength="50" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="版本号" prop="version">
              <el-input v-model="detailForm.version" :disabled="dialogMode === 'detail'" placeholder="请输入版本号" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="方案类型" prop="type">
              <el-select v-model="detailForm.type" :disabled="dialogMode === 'detail'" placeholder="请选择方案类型" style="width: 100%">
                <el-option v-for="o in typeOptions" :key="o.value" :label="`${o.value} ${o.label}`" :value="o.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="描述" prop="description">
              <el-input v-model="detailForm.description" :disabled="dialogMode === 'detail'" placeholder="请输入描述" maxlength="200" />
            </el-form-item>
          </el-col>
        </el-row>
        <div class="plan-map-label">能力域 → 路由模板</div>
        <div v-if="!detailForm.routes.length" class="plan-map-empty">暂无可编排的能力域</div>
        <div v-else class="plan-map">
          <div v-for="(pr, idx) in detailForm.routes" :key="pr.capabilityId ?? idx" class="plan-map-row">
            <span class="pr-cap">{{ capabilityLabel(pr.capabilityId) }}</span>
            <el-select v-model="pr.routeId" :disabled="dialogMode === 'detail'" filterable clearable placeholder="— 不覆盖 —" class="pr-route">
              <el-option v-for="r in routesForCapability(pr.capabilityId)" :key="r.id" :label="r.name + (r.version ? ' · ' + r.version : '')" :value="r.id" />
            </el-select>
          </div>
        </div>
      </el-form>
    </AppDialog>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.PLAN" :entity-id="logEntityId" entity-label="方案" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch, nextTick } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
import { Plus } from '@element-plus/icons-vue';
import { Icon } from '@iconify/vue';
import FilterBar from '@/components/FilterBar.vue';
import AppDialog from '@/components/AppDialog.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { planPageList, planSave, planOnline, planDisable, planSetDefault, planDelete, type PlanSaveReq } from '@/apis/model/plan';
import { capabilityPageList } from '@/apis/model/capability';
import { routePageList } from '@/apis/model/route';
import { modelStatusMap, modelStatusTagType, planTypeMap, ENTITY_TYPE } from '@/apis/model/types';
import type { PlanVo, PlanRoute, CapabilityVo, RouteVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelPlanList' });
definePage({ name: 'ModelPlanList', meta: { title: '识别方案编排' } });

const router = useRouter();
const userStore = useUserStore();
const currentRoute = useRoute();

// ---- 外部快捷跳转：订阅/识别记录页跳过来时按 planId 定位卡片 ----
const pendingPlanId = ref<number | null>(null);
const highlightPlanId = ref<number | null>(null);
// 卡片 DOM 引用集合：模板 :ref 回调按 id 注册，卸载时清空
const cardRefs = new Map<number, HTMLElement>();
const setCardRef = (id: number, el: HTMLElement | null) => {
  if (el) cardRefs.set(id, el);
  else cardRefs.delete(id);
};
let highlightTimer: ReturnType<typeof setTimeout> | null = null;
// 若当前页命中目标方案：滚动 + 高亮 2.4s；不命中则给出提示，避免用户干等
const tryLocatePlan = async () => {
  const target = pendingPlanId.value;
  if (target == null) return;
  await nextTick();
  const el = cardRefs.get(target);
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'center' });
    highlightPlanId.value = target;
    if (highlightTimer) clearTimeout(highlightTimer);
    highlightTimer = setTimeout(() => { highlightPlanId.value = null; }, 2400);
    pendingPlanId.value = null;
    void router.replace({ name: 'ModelPlanList', query: {} });
  } else if (data.value.length && !data.value.some((r) => r.id === target)) {
    ElMessage.warning('目标方案不在当前页，请翻页或使用搜索定位');
    pendingPlanId.value = null;
    void router.replace({ name: 'ModelPlanList', query: {} });
  }
};

// 跳转到「路由模板管理」并定位到当前方案卡片选中的路由
// 携带 capabilityId 用于切换能力域 tab，routeId 用于滚动/高亮
const goToRoute = (pr: PlanRoute) => {
  if (pr.routeId == null) return;
  router.push({
    name: 'ModelRouteList',
    query: {
      routeId: String(pr.routeId),
      ...(pr.capabilityId != null ? { capabilityId: String(pr.capabilityId) } : {}),
    },
  });
};

const statusOptions = [
  { value: 0, label: '草稿' },
  { value: 1, label: '上线' },
  { value: 2, label: '停用' },
];

const typeOptions = [
  { value: 1, label: '正式' },
  { value: 2, label: '测试' },
];

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<PlanVo>();
const filterForm = reactive<{ status?: number; type?: number }>({ status: undefined, type: undefined });
const activeFilterCount = computed(() => (filterForm.status != null ? 1 : 0) + (filterForm.type != null ? 1 : 0));

const refresh = () => fetchList(planPageList, filterForm);
const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => { filterForm.status = undefined; filterForm.type = undefined; resetCursor(); refresh(); };

// 列表数据每次变化后尝试定位一次（分页/查询都会触发）
watch(data, () => { void tryLocatePlan(); }, { flush: 'post' });

// 卡片列表独立分页
const handlePageChange = (p: number) => { onPageChange(p); refresh(); };
const handleSizeChange = (s: number) => { onSizeChange(s); refresh(); };

// ---- 跨域选项 ----
const capabilityOptions = ref<CapabilityVo[]>([]);
const routeOptions = ref<RouteVo[]>([]);
const loadOptions = async () => {
  if (!capabilityOptions.value.length) capabilityOptions.value = await loadAll(capabilityPageList);
  if (!routeOptions.value.length) routeOptions.value = await loadAll(routePageList);
  // 首次拿到能力域后同步一次路由行（新建/编辑期间）
  if (dialogVisible.value) syncRoutes();
};
// 按选中的能力域过滤可选路由模板（仅已上线可用）
const routesForCapability = (capabilityId?: number) =>
  capabilityId != null ? routeOptions.value.filter((r) => r.capabilityId === capabilityId && r.status === 1) : [];
const capabilityLabel = (id?: number) => (id != null ? capabilityOptions.value.find((c) => c.id === id)?.name ?? String(id) : '');
// 卡片「路由编排」：按 routeId 查路由模板名
const routeLabel = (id?: number) => (id != null ? routeOptions.value.find((r) => r.id === id)?.name ?? String(id) : '');
// 卡片「路由编排」：显示版本号（与卡片区字段配置格式一致）
const routeVersion = (id?: number) => {
  if (id == null) return '';
  const r = routeOptions.value.find((item) => item.id === id);
  return r ? `v${r.version}` : '';
};
const routeFullLabel = (id?: number) => {
  if (id == null) return '';
  const r = routeOptions.value.find((item) => item.id === id);
  return r ? `${r.name} · v${r.version}` : String(id);
};

// ---- 弹窗 ----
const dialogVisible = ref(false);
const dialogMode = ref<'detail' | 'edit'>('detail');
const dialogTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

const detailForm = reactive<PlanSaveReq>({ name: '', version: '', description: '', routes: [], type: 1 });
const rules: FormRules = {
  name: [{ required: true, message: '请输入方案名称', trigger: 'blur' }],
  version: [{ required: true, message: '请输入版本号', trigger: 'blur' }],
  type: [{ required: true, message: '请选择方案类型', trigger: 'change' }],
};

const resetDetail = () => { detailForm.id = undefined; detailForm.name = ''; detailForm.version = ''; detailForm.description = ''; detailForm.routes = []; detailForm.type = 1; };

// 当前日期格式化为 YYYYMMDD，如 20260811
const formatDate = () => {
  const d = new Date();
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}${m}${day}`;
};

// 依据能力域清单重建路由行，保留已选路由模板
const syncRoutes = () => {
  const prev = new Map(detailForm.routes.map((r) => [r.capabilityId, r.routeId]));
  detailForm.routes = capabilityOptions.value.map((c) => ({ capabilityId: c.id, routeId: prev.get(c.id) }) as PlanRoute);
};

const openTitle = (row?: PlanVo) => {
  if (dialogMode.value === 'detail') return `方案详情 · ${row?.name ?? ''}`;
  if (row) return `编辑识别方案 · ${row.name}`;
  return '新建识别方案';
};

const handleEdit = (row: PlanVo) => { dialogMode.value = 'edit'; Object.assign(detailForm, { ...row, routes: row.routes?.map((r) => ({ ...r })) ?? [] }); dialogTitle.value = openTitle(row); dialogVisible.value = true; };
// 复制：填充行数据到弹窗，清除 id（角色为新建），名称追加「- 副本」
const handleCopy = (row: PlanVo) => {
  dialogMode.value = 'edit';
  Object.assign(detailForm, { ...row, routes: row.routes?.map((r) => ({ ...r })) ?? [] });
  detailForm.id = undefined;
  detailForm.name = (detailForm.name || '') + ' - 副本';
  dialogTitle.value = openTitle();
  dialogVisible.value = true;
};
const handleCreate = () => { dialogMode.value = 'edit'; resetDetail(); detailForm.version = formatDate(); syncRoutes(); dialogTitle.value = openTitle(); dialogVisible.value = true; };

const handleOnline = async (row: PlanVo) => { await ElMessageBox.confirm(`确定上线方案「${row.name}」吗？`, '上线确认', { type: 'warning' }); await planOnline(row.id); ElMessage.success('上线成功'); refresh(); };
const handleDisable = async (row: PlanVo) => { await ElMessageBox.confirm(`确定停用方案「${row.name}」吗？`, '停用确认', { type: 'warning' }); await planDisable(row.id); ElMessage.success('停用成功'); refresh(); };
const handleSetDefault = async (row: PlanVo) => { await ElMessageBox.confirm(`确定将方案「${row.name}」设为默认吗？`, '设默认确认', { type: 'warning' }); await planSetDefault(row.id); ElMessage.success('设置成功'); refresh(); };
const handleDelete = async (row: PlanVo) => { await ElMessageBox.confirm(`确定删除方案「${row.name}」吗？此操作不可恢复`, '删除确认', { type: 'error' }); await planDelete(row.id); ElMessage.success('删除成功'); refresh(); };

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    // 未选择路由的能力域不下发，避免多余空项
    const payload: PlanSaveReq = { ...detailForm, routes: detailForm.routes.filter((r) => r.routeId != null) };
    await planSave(payload);
    ElMessage.success(detailForm.id ? '保存成功' : '创建成功');
    dialogVisible.value = false;
    refresh();
  } catch (e) {
    ElMessage.error((e as Error).message || '操作失败');
  } finally {
    submitLoading.value = false;
  }
};

onMounted(async () => {
  // 加载跨域选项供卡片「路由编排」映射（弹窗打开时复用缓存）
  capabilityOptions.value = await loadAll(capabilityPageList);
  routeOptions.value = await loadAll(routePageList);
  // 解析外部快捷跳转参数：来自订阅 / 识别记录页
  const q = currentRoute.query;
  const queryPlanId = q.planId != null ? Number(q.planId) : NaN;
  if (!Number.isNaN(queryPlanId)) pendingPlanId.value = queryPlanId;
  refresh();
});

// keep-alive 缓存下 onMounted 不再重跑，靠 query 变化触发二次跳转
watch(
  () => currentRoute.query.planId,
  (pid) => {
    if (currentRoute.name !== 'ModelPlanList') return;
    if (pid == null) return;
    const n = Number(pid);
    if (Number.isNaN(n)) return;
    pendingPlanId.value = n;
    // 若列表已在页面上，直接就地尝试定位；否则等 watch(data) 兜住
    void tryLocatePlan();
  },
);

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: PlanVo) => { logEntityId.value = row.id; logVisible.value = true; };
</script>

<style scoped lang="scss">
.model-plan-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}

// 工具栏：总数 + 新建
.plan-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin: 12px 0;
}
.plan-toolbar__count {
  font-size: 13px;
  color: var(--el-text-color-secondary);
}

// 卡片网格（滚动区）
.plan-cards {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 16px;
  align-content: start;
  padding: 2px 2px 8px;
}
.plan-cards__empty {
  grid-column: 1 / -1;
  padding: 60px 0;
}

// 卡片
.plan-card {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 14px 16px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 10px;
  background: var(--el-bg-color);
  transition: box-shadow 0.2s ease, border-color 0.2s ease, transform 0.2s ease;

  // 顶部状态色条（配合右侧状态 tag，双通道表达）
  &::before {
    content: '';
    position: absolute;
    top: 0;
    left: 16px;
    right: 16px;
    height: 3px;
    border-radius: 0 0 3px 3px;
    background: transparent;
  }
  &.is-status-0::before { background: var(--el-text-color-disabled); }
  &.is-status-1::before { background: var(--el-color-success); }
  &.is-status-2::before { background: var(--el-color-warning); }

  &:hover {
    border-color: var(--el-color-primary-light-5);
    box-shadow: 0 6px 18px rgba(0, 0, 0, 0.08);
    transform: translateY(-2px);
  }

  // 外部快捷跳转命中态：短暂高亮 2.4s，方便肉眼定位
  &.is-highlight {
    border-color: var(--el-color-primary);
    box-shadow: 0 0 0 3px var(--el-color-primary-light-7);
    animation: plan-card-flash 2.4s ease-out;
  }
}
@keyframes plan-card-flash {
  0%, 60% {
    box-shadow: 0 0 0 3px var(--el-color-primary-light-5);
  }
  100% {
    box-shadow: 0 0 0 3px transparent;
  }
}
@media (prefers-reduced-motion: reduce) {
  .plan-card {
    transition: none;
    &:hover { transform: none; }
  }
}
.plan-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}
.plan-card__name {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.plan-card__tags {
  display: flex;
  align-items: center;
  gap: 4px;
  flex-shrink: 0;
}
.plan-card__meta {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;
}
.plan-card__chip {
  display: inline-flex;
  align-items: center;
  padding: 0 8px;
  line-height: 20px;
  border-radius: 4px;
  background: var(--el-fill-color-light);
  font-size: 12px;
  color: var(--el-text-color-regular);
}
// 上线状态呼吸灯（仅 status===1 渲染）
.status-dot {
  display: inline-block;
  width: 6px;
  height: 6px;
  margin-right: 4px;
  border-radius: 50%;
  background: var(--el-color-success);
  vertical-align: middle;
  animation: status-breathe 2s ease-in-out infinite;
}
@keyframes status-breathe {
  0%,
  100% {
    box-shadow: 0 0 0 0 rgba(103, 194, 58, 0.45);
  }
  50% {
    box-shadow: 0 0 0 4px rgba(103, 194, 58, 0);
  }
}
@media (prefers-reduced-motion: reduce) {
  .status-dot {
    animation: none;
  }
}
.plan-card__desc {
  margin: 0;
  font-size: 13px;
  line-height: 1.6;
  color: var(--el-text-color-regular);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
.plan-card__routes {
  border-top: 1px dashed var(--el-border-color-lighter);
  padding-top: 8px;
}
.plan-card__routes-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;
  font-weight: 600;
  color: var(--el-text-color-secondary);

  &::before {
    content: '';
    flex-shrink: 0;
    width: 3px;
    height: 12px;
    border-radius: 2px;
    background: var(--el-color-primary);
  }
}
.plan-card__routes-count {
  padding: 0 6px;
  height: 16px;
  line-height: 16px;
  border-radius: 8px;
  font-size: 11px;
  font-variant-numeric: tabular-nums;
  background: var(--el-color-primary-light-9);
  color: var(--el-color-primary);
}
.plan-card__routes-empty {
  padding: 6px 0;
  font-size: 13px;
  color: var(--el-text-color-placeholder);
}
.plan-card__routes-list {
  margin: 6px 0 0;
  padding: 0;
  list-style: none;
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.plan-card__route {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;
}
.plan-card__route-cap {
  flex-shrink: 1;
  min-width: 0;
  max-width: 40%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-weight: 500;
  color: var(--el-text-color-primary);
}
.plan-card__route-dash {
  flex: 1;
  min-width: 4px;
  border-bottom: 1px dashed var(--el-border-color);
}
.plan-card__route-arrow {
  flex-shrink: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: var(--el-color-primary);
}
.plan-card__route-name {
  flex-shrink: 0;
  max-width: 35%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: var(--el-text-color-regular);

  // 可点击态：路由已选中时点击跳转到路由模板管理
  &.is-clickable {
    cursor: pointer;
    color: var(--el-color-primary);
    transition: color 0.2s ease, text-decoration-color 0.2s ease;

    &:hover {
      text-decoration: underline;
      text-decoration-color: currentColor;
    }
  }
}
.plan-card__route-version {
  flex-shrink: 0;
  max-width: 25%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  padding: 0 6px;
  line-height: 18px;
  border-radius: 4px;
  background: var(--el-fill-color-light);
  font-size: 12px;
  font-family: 'Fira Code', monospace;
  color: var(--el-text-color-secondary);
}
.plan-card__actions {
  margin-top: auto;
  padding-top: 8px;
  border-top: 1px solid var(--el-border-color-lighter);
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 2px;
}
// 分页（右对齐）
.plan-pagination {
  display: flex;
  justify-content: flex-end;
  padding-top: 12px;
}

// 弹窗表单：能力域 → 路由模板映射区
.plan-map-label {
  margin: 4px 0 10px;
  padding-left: 4px;
  font-size: 13px;
  font-weight: 600;
  color: #303133;
}
.plan-map-empty {
  padding: 16px 0;
  color: #909399;
  font-size: 13px;
  text-align: center;
}
.plan-map {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 10px;
  max-height: 50vh;
  overflow-y: auto;
  padding-right: 4px;
}
.plan-map-row {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 10px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background: var(--el-fill-color-blank);
}
.pr-cap {
  flex-shrink: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-weight: 400;
  color: var(--el-text-color-primary);
}
.pr-route { flex: 1; min-width: 0; }
</style>
