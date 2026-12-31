<template>
  <div class="model-route-page">
    <PageTabs v-model="activeCapability" :tabs="capabilityTabs" />
    <div class="route-toolbar">
      <span class="route-toolbar__count">共 {{ total }} 条</span>
      <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleCreate">新建路由模板</el-button>
    </div>

    <div v-loading="loading" class="route-cards">
      <div
        v-for="row in data"
        :key="row.id"
        :ref="(el) => setCardRef(row.id, el as HTMLElement | null)"
        class="route-card"
        :class="[`is-status-${row.status}`, { 'is-highlight': row.id === highlightRouteId }]"
      >
        <div class="route-card__head">
          <span class="route-card__name" :title="row.name">{{ row.name }}</span>
          <el-tag :type="modelStatusTagType[row.status]" effect="light" size="small">
            <span v-if="row.status === 1" class="status-dot" />
            {{ modelStatusMap[row.status] }}
          </el-tag>
        </div>
        <div class="route-card__meta">
          <span class="route-card__chip">版本 {{ row.version }}</span>
          <span class="route-card__chip">{{ capabilityLabel(row.capabilityId) }}</span>
        </div>
        <p v-if="row.description" class="route-card__desc">{{ row.description }}</p>
        <div class="route-card__fields">
          <div class="route-card__fields-title">
            <span>字段配置</span>
            <span class="route-card__fields-count">{{ row.fields?.length ?? 0 }}</span>
          </div>
          <div v-if="!row.fields?.length" class="route-card__fields-empty">暂无字段配置</div>
          <ul v-else class="route-card__fields-list">
            <li v-for="(rf, i) in row.fields" :key="rf.fieldCode ?? i" class="route-card__field">
              <span class="route-card__field-name">{{ fieldLabel(rf.fieldCode) }}</span>
              <span class="route-card__field-dash" />
              <span class="route-card__field-arrow"><Icon icon="ep:arrow-right" :width="12" :height="12" /></span>
              <span class="route-card__field-dash" />
              <span
                class="route-card__field-version"
                :class="{ 'is-clickable': rf.modelVersionId != null }"
                :title="rf.modelVersionId != null ? `${versionLabel(rf.modelVersionId)}${versionNumber(rf.modelVersionId)}（点击跳转到模型版本）` : ''"
                @click="rf.modelVersionId != null && goToVersion(rf.modelVersionId)"
              ><span class="route-card__field-model">{{ versionLabel(rf.modelVersionId) }}</span><span class="version-chip">{{ versionNumber(rf.modelVersionId) }}</span></span></li>
          </ul>
        </div>
        <div class="route-card__actions">
          <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleEdit(row)">编辑</el-button>
          <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleCopy(row)">复制</el-button>
          <el-button v-if="userStore.canWriteScope && row.status === 0" link type="success" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleOnline(row)">上线</el-button>
          <el-button v-if="userStore.canWriteScope && row.status === 1" link type="warning" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleDisable(row)">停用</el-button>
          <el-button v-if="userStore.canWriteScope && row.status !== 1" link type="danger" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleDelete(row)">删除</el-button>
          <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row)">日志</el-button>
        </div>
      </div>
      <el-empty v-if="!loading && !data.length" description="暂无路由模板" class="route-cards__empty" />
    </div>

    <div class="route-pagination">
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
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="90px">
        <div class="route-form-row">
          <el-form-item label="模板名称" prop="name" class="route-form-row__name">
            <el-input v-model="detailForm.name" :disabled="dialogMode === 'detail'" placeholder="请输入名称" maxlength="50" show-word-limit />
          </el-form-item>
          <el-form-item label="版本号" prop="version" class="route-form-row__version">
            <el-input v-model="detailForm.version" :disabled="dialogMode === 'detail'" placeholder="请输入版本号" />
          </el-form-item>
        </div>
        <div class="route-map-label">字段 → 模型版本</div>
        <div v-if="!detailForm.fields.length" class="route-map-empty">请先选择能力域</div>
        <div v-else class="route-map">
          <div v-for="(rf, idx) in detailForm.fields" :key="rf.fieldCode ?? idx" class="route-map-row">
            <span class="rf-code">{{ rf.fieldCode }}</span>
            <span class="rf-name">{{ fieldLabel(rf.fieldCode) }}</span>
            <el-select v-model="rf.modelVersionId" :disabled="dialogMode === 'detail'" filterable clearable placeholder="— 未路由 —" class="rf-route">
              <el-option v-for="v in versionsForField(rf.fieldCode)" :key="v.id" :label="v.modelName + ' · ' + v.version" :value="v.id" />
            </el-select>
            <el-button v-if="dialogMode === 'edit'" link type="danger" :icon="Close" class="rf-remove" @click="detailForm.fields.splice(idx, 1)" />
          </div>
          <div v-if="dialogMode === 'edit' && addableFields.length" class="route-map-add">
            <el-select v-model="addFieldCodes" filterable clearable multiple collapse-tags collapse-tags-tooltip placeholder="选择字段添加" class="rf-add-select">
              <el-option v-for="f in addableFields" :key="f.code" :label="f.code + ' · ' + f.name" :value="f.code" />
            </el-select>
            <el-button type="primary" plain :icon="Plus" :disabled="!addFieldCodes.length" @click="handleAddField">添加字段</el-button>
          </div>
        </div>
      </el-form>
    </AppDialog>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.ROUTE" :entity-id="logEntityId" entity-label="路由模板" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted, nextTick } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
import { Plus, Close } from '@element-plus/icons-vue';
import { Icon } from '@iconify/vue';
import PageTabs from '@/components/PageTabs.vue';
import AppDialog from '@/components/AppDialog.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { routePageList, routeSave, routeOnline, routeDisable, routeDelete, type RouteSaveReq } from '@/apis/model/route';
import { capabilityPageList } from '@/apis/model/capability';
import { fieldPageList } from '@/apis/model/field';
import { versionPageList } from '@/apis/model/version';
import { modelStatusMap, modelStatusTagType, ENTITY_TYPE } from '@/apis/model/types';
import type { RouteVo, RouteField, CapabilityVo, FieldVo, VersionVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelRouteList' });
definePage({ name: 'ModelRouteList', meta: { title: '路由模板管理' } });

const userStore = useUserStore();

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<RouteVo>();
const activeCapability = ref(0);

const refresh = () => fetchList(routePageList, { capabilityId: activeCapability.value || undefined });
watch(activeCapability, () => { resetCursor(); refresh(); void loadListOptions(); });

// ---- 外部快捷跳转：来自方案卡片的 routeId / capabilityId ----
const currentRoute = useRoute();
const currentRouter = useRouter();
// 记录待定位的路由 id：activeCapability 加载完 → 列表刷新完 → 滚动 + 高亮
const pendingRouteId = ref<number | null>(null);
const highlightRouteId = ref<number | null>(null);
// 卡片 DOM 引用集合：模板 :ref 回调按 id 注册，卸载时清空
const cardRefs = new Map<number, HTMLElement>();
const setCardRef = (id: number, el: HTMLElement | null) => {
  if (el) cardRefs.set(id, el);
  else cardRefs.delete(id);
};
let highlightTimer: ReturnType<typeof setTimeout> | null = null;
// 尝试定位到 pendingRouteId：若当前页可见则滚动 + 高亮，否则不做扩表搜索（不足则给出提示）
const tryLocateRoute = async () => {
  const target = pendingRouteId.value;
  if (target == null) return;
  await nextTick();
  const el = cardRefs.get(target);
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'center' });
    highlightRouteId.value = target;
    if (highlightTimer) clearTimeout(highlightTimer);
    highlightTimer = setTimeout(() => { highlightRouteId.value = null; }, 2400);
    pendingRouteId.value = null;
    // 清理 URL query，避免刷新页面后重复定位
    void currentRouter.replace({ name: 'ModelRouteList', query: {} });
  } else if (data.value.length && !data.value.some((r) => r.id === target)) {
    ElMessage.warning('目标路由不在当前页，请翻页或使用搜索定位');
    pendingRouteId.value = null;
    void currentRouter.replace({ name: 'ModelRouteList', query: {} });
  }
};
// 列表数据每次变化后触发一次定位尝试（能力域切换/翻页都会触发）
watch(data, () => { void tryLocateRoute(); }, { flush: 'post' });

// 跳转到「模型版本管理」并定位到指定 modelVersionId
// 携带 modelName / capabilityId 用于缩小列表过滤范围，尽量让目标行落到第一页
const goToVersion = (modelVersionId: number) => {
  const v = listVersionOptions.value.find((item) => item.id === modelVersionId);
  const query: Record<string, string> = { versionId: String(modelVersionId) };
  if (v?.modelName) query.modelName = v.modelName;
  if (activeCapability.value) query.capabilityId = String(activeCapability.value);
  currentRouter.push({ name: 'ModelVersionList', query });
};

// 卡片列表独立分页
const handlePageChange = (p: number) => { onPageChange(p); refresh(); };
const handleSizeChange = (s: number) => { onSizeChange(s); refresh(); };

// ---- 跨域选项 ----
const capabilityOptions = ref<CapabilityVo[]>([]);
const fieldOptions = ref<FieldVo[]>([]);
const versionOptions = ref<VersionVo[]>([]);
// 能力域图标映射：以 code 精确对表为主，name 关键字兜底，最后回退到通用堆叠图标
const CAPABILITY_ICON_BY_CODE: Record<string, string> = {
  ai_recognition: 'ri:sparkling-2-line',        // AI识别
  category_recognition: 'ri:price-tag-3-line',  // 分类
  image_forensics: 'ri:search-eye-line',        // 图像取证
  scanner_recognition: 'ri:scan-2-line',        // 扫描仪识别
  image_retrieval: 'ri:gallery-line',           // 图像检索
  embeddings: 'ri:function-line',               // Embeddings
  rotation: 'ri:anticlockwise-2-line',          // 转角
  ai_generated_detection: 'ri:shield-star-line', // 大模型防伪
};
const CAPABILITY_ICON_FALLBACK_RULES: Array<{ match: RegExp; icon: string }> = [
  { match: /AI识别/i, icon: 'ri:sparkling-2-line' },
  { match: /分类/, icon: 'ri:price-tag-3-line' },
  { match: /取证|forensic/i, icon: 'ri:search-eye-line' },
  { match: /扫描|scanner/i, icon: 'ri:scan-2-line' },
  { match: /检索|retrieval/i, icon: 'ri:image-search-line' },
  { match: /embedding/i, icon: 'ri:function-line' },
  { match: /转角|旋转|rotation/i, icon: 'ri:anticlockwise-2-line' },
  { match: /防伪|generated|伪造/i, icon: 'ri:shield-star-line' },
];
const resolveCapabilityIcon = (cap: CapabilityVo): string => {
  const code = (cap.code || '').toLowerCase();
  if (CAPABILITY_ICON_BY_CODE[code]) return CAPABILITY_ICON_BY_CODE[code];
  const hay = `${cap.name || ''} ${cap.code || ''}`;
  for (const rule of CAPABILITY_ICON_FALLBACK_RULES) {
    if (rule.match.test(hay)) return rule.icon;
  }
  return 'ri:stack-line';
};
// 能力域分类 tabs：各能力域（无「全部」）
const capabilityTabs = computed(() =>
  capabilityOptions.value.map((c) => ({ value: c.id, label: c.name, icon: resolveCapabilityIcon(c) })),
);
// 按当前能力域查询可路由的模型版本（不再全量加载），同能力域复用缓存
const versionLoadedCapId = ref<number | null>(null);
const loadVersionOptions = async () => {
  const capId = detailForm.capabilityId;
  if (!capId) { versionOptions.value = []; versionLoadedCapId.value = null; return; }
  if (versionLoadedCapId.value === capId) return;
  versionOptions.value = await loadAll((req) => versionPageList({ ...req, capabilityId: capId }));
  versionLoadedCapId.value = capId;
};
const loadOptions = async () => {
  if (!capabilityOptions.value.length) capabilityOptions.value = await loadAll(capabilityPageList);
  if (!fieldOptions.value.length) fieldOptions.value = await loadAll(fieldPageList);
  await loadVersionOptions();
};
const capabilityLabel = (id: number) => capabilityOptions.value.find((c) => c.id === id)?.name ?? String(id);
const fieldLabel = (code?: number) => (code != null ? fieldOptions.value.find((f) => f.code === code)?.name ?? String(code) : '');
// 某字段可路由到的模型版本：同时命中能力域与字段
const versionsForField = (fieldCode?: number) =>
  versionOptions.value.filter(
    (v) =>
      (detailForm.capabilityId == null || v.capabilityIds?.includes(detailForm.capabilityId)) &&
      (fieldCode == null || v.fieldCodes?.some((vf) => vf.code === fieldCode)),
  );

// ---- 卡片「字段配置」映射（独立于弹窗懒加载，按当前能力域加载版本）----
const listVersionOptions = ref<VersionVo[]>([]);
const versionLabel = (id?: number) => {
  if (id == null) return '';
  const v = listVersionOptions.value.find((item) => item.id === id);
  return v ? `${v.modelName} ` : String(id);
};
const versionNumber = (id?: number) => {
  if (id == null) return '';
  const v = listVersionOptions.value.find((item) => item.id === id);
  return v ? `v${v.version}` : '';
};
const loadListOptions = async () => {
  if (!fieldOptions.value.length) fieldOptions.value = await loadAll(fieldPageList);
  const capId = activeCapability.value;
  listVersionOptions.value = capId ? await loadAll((req) => versionPageList({ ...req, capabilityId: capId })) : [];
};

// ---- 弹窗 ----
const dialogVisible = ref(false);
const dialogMode = ref<'detail' | 'edit'>('detail');
const dialogTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

const detailForm = reactive<RouteSaveReq>({ capabilityId: undefined, name: '', version: '', description: '', fields: [] });
// 待添加字段 code：编辑模式下从该能力域未选字段中挑选追加
const addFieldCodes = ref<number[]>([]);
const addableFields = computed(() => {
  const cap = capabilityOptions.value.find((c) => c.id === detailForm.capabilityId);
  const codes = new Set(cap?.fieldCodes ?? []);
  return fieldOptions.value.filter((f) => codes.has(f.code) && !detailForm.fields.some((rf) => rf.fieldCode === f.code));
});
const handleAddField = () => {
  if (!addFieldCodes.value.length) return;
  detailForm.fields.push(...addFieldCodes.value.map((code) => ({ fieldCode: code, modelVersionId: undefined }) as RouteField));
  addFieldCodes.value = [];
};
const rules: FormRules = {
  name: [{ required: true, message: '请输入路由模板名称', trigger: 'blur' }],
  version: [{ required: true, message: '请输入版本号', trigger: 'blur' }],
};

const resetDetail = () => { detailForm.id = undefined; detailForm.capabilityId = undefined; detailForm.name = ''; detailForm.version = ''; detailForm.description = ''; detailForm.fields = []; addFieldCodes.value = []; };

// 当前日期格式化为 YYYYMMDD，如 20260811
const formatDate = () => {
  const d = new Date();
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}${m}${day}`;
};

// 依据能力域字段清单重建字段行，保留已选模型版本
const syncFields = () => {
  const cap = capabilityOptions.value.find((c) => c.id === detailForm.capabilityId);
  const codes = cap?.fieldCodes ?? [];
  const prev = new Map(detailForm.fields.map((f) => [f.fieldCode, f.modelVersionId]));
  detailForm.fields = codes.map((code) => ({ fieldCode: code, modelVersionId: prev.get(code) }) as RouteField);
};

const openTitle = (row?: RouteVo) => {
  const cap = capabilityLabel((row ?? detailForm).capabilityId as number);
  if (dialogMode.value === 'detail') return `路由模板详情 · ${cap}`;
  if (row) return `编辑路由模板 · ${cap}`;
  return `新建路由模板 · ${cap}`;
};

const handleEdit = (row: RouteVo) => { dialogMode.value = 'edit'; Object.assign(detailForm, { ...row, fields: row.fields?.map((f) => ({ ...f })) ?? [] }); dialogTitle.value = openTitle(row); dialogVisible.value = true; };
// 复制：填充行数据到弹窗，清除 id（角色为新建），名称追加「- 副本」
const handleCopy = (row: RouteVo) => {
  dialogMode.value = 'edit';
  Object.assign(detailForm, { ...row, fields: row.fields?.map((f) => ({ ...f })) ?? [] });
  detailForm.id = undefined;
  detailForm.name = (detailForm.name || '') + ' - 副本';
  dialogTitle.value = openTitle();
  dialogVisible.value = true;
};
const handleCreate = () => {
  dialogMode.value = 'edit';
  resetDetail();
  // 默认版本号取当前日期，如 20260811
  detailForm.version = formatDate();
  // 能力域取自当前分类 tab
  detailForm.capabilityId = activeCapability.value;
  syncFields();
  dialogTitle.value = openTitle();
  dialogVisible.value = true;
};

const handleOnline = async (row: RouteVo) => { await ElMessageBox.confirm(`确定上线路由模板「${row.name}」吗？`, '上线确认', { type: 'warning' }); await routeOnline(row.id); ElMessage.success('上线成功'); refresh(); };
const handleDisable = async (row: RouteVo) => { await ElMessageBox.confirm(`确定停用路由模板「${row.name}」吗？`, '停用确认', { type: 'warning' }); await routeDisable(row.id); ElMessage.success('停用成功'); refresh(); };
const handleDelete = async (row: RouteVo) => { await ElMessageBox.confirm(`确定删除路由模板「${row.name}」吗？此操作不可恢复`, '删除确认', { type: 'error' }); await routeDelete(row.id); ElMessage.success('删除成功'); refresh(); };

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    await routeSave(detailForm);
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
  capabilityOptions.value = await loadAll(capabilityPageList);
  // 解析外部快捷跳转参数：来自方案卡片的路由链接
  const q = currentRoute.query;
  const queryRouteId = q.routeId != null ? Number(q.routeId) : NaN;
  const queryCapId = q.capabilityId != null ? Number(q.capabilityId) : NaN;
  if (!Number.isNaN(queryRouteId)) pendingRouteId.value = queryRouteId;
  // 优先使用 query 中的能力域，其次默认第一个能力域（无「全部」）
  const targetCapId = !Number.isNaN(queryCapId) && capabilityOptions.value.some((c) => c.id === queryCapId)
    ? queryCapId
    : capabilityOptions.value[0]?.id;
  if (targetCapId != null) activeCapability.value = targetCapId;
  else refresh();
});

// 已被 keep-alive 缓存的路由页再次导航过来时，onMounted 不会再触发；
// 通过 watch(query) 兜住"从方案卡片二次跳转"场景。
watch(
  () => [currentRoute.query.routeId, currentRoute.query.capabilityId] as const,
  async ([rid, cid]) => {
    // 页面尚未激活（比如后台预取路由更新）或无跳转参数时跳过
    if (currentRoute.name !== 'ModelRouteList') return;
    if (rid == null && cid == null) return;
    if (!capabilityOptions.value.length) capabilityOptions.value = await loadAll(capabilityPageList);
    const queryRouteId = rid != null ? Number(rid) : NaN;
    const queryCapId = cid != null ? Number(cid) : NaN;
    if (!Number.isNaN(queryRouteId)) pendingRouteId.value = queryRouteId;
    const targetCapId = !Number.isNaN(queryCapId) && capabilityOptions.value.some((c) => c.id === queryCapId)
      ? queryCapId
      : undefined;
    if (targetCapId != null && targetCapId !== activeCapability.value) {
      // 切能力域会触发 watch(activeCapability) → refresh → watch(data) → tryLocateRoute
      activeCapability.value = targetCapId;
    } else {
      // 目标能力域已激活（或未提供），直接就地定位已渲染的卡片
      void tryLocateRoute();
    }
  },
);

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: RouteVo) => { logEntityId.value = row.id; logVisible.value = true; };
</script>

<style scoped lang="scss">
.model-route-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}

// 工具栏：总数 + 新建
.route-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}
.route-toolbar__count {
  font-size: 13px;
  color: var(--el-text-color-secondary);
}

// 卡片网格（滚动区）
.route-cards {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 16px;
  align-content: start;
  padding: 2px 2px 8px;
}
.route-cards__empty {
  grid-column: 1 / -1;
  padding: 60px 0;
}

// 卡片
.route-card {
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
    animation: route-card-flash 2.4s ease-out;
  }
}
@keyframes route-card-flash {
  0%,
  60% {
    box-shadow: 0 0 0 3px var(--el-color-primary-light-5);
  }
  100% {
    box-shadow: 0 0 0 3px var(--el-color-primary-light-9);
  }
}
@media (prefers-reduced-motion: reduce) {
  .route-card {
    transition: none;
    &:hover { transform: none; }
  }
}
.route-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}
.route-card__name {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.route-card__meta {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;
}
.route-card__chip {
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
.route-card__desc {
  margin: 0;
  font-size: 13px;
  line-height: 1.6;
  color: var(--el-text-color-regular);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
.route-card__fields {
  border-top: 1px dashed var(--el-border-color-lighter);
  padding-top: 8px;
}
.route-card__fields-title {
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
.route-card__fields-count {
  padding: 0 6px;
  height: 16px;
  line-height: 16px;
  border-radius: 8px;
  font-size: 11px;
  font-variant-numeric: tabular-nums;
  background: var(--el-color-primary-light-9);
  color: var(--el-color-primary);
}
.route-card__fields-empty {
  padding: 6px 0;
  font-size: 13px;
  color: var(--el-text-color-placeholder);
}
.route-card__fields-list {
  margin: 6px 0 0;
  padding: 0;
  list-style: none;
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.route-card__field {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;
}
.route-card__field-name {
  flex-shrink: 1;
  min-width: 0;
  max-width: 45%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: var(--el-text-color-primary);
  font-weight: 500;
}
.route-card__field-arrow {
  flex-shrink: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: var(--el-color-primary);
}
.route-card__field-dash {
  flex: 1;
  min-width: 4px;
  border-bottom: 1px dashed var(--el-border-color);
}
// 字段配置 → 模型版本号
.route-card__field-version {
  display: inline;

  // 可点击态：路由到模型版本管理页并定位对应版本；只把模型名染成主色，版本号保持原灰色
  &.is-clickable {
    cursor: pointer;
    transition: color 0.2s ease;

    .route-card__field-model {
      color: var(--el-color-primary);
    }
    &:hover .route-card__field-model {
      text-decoration: underline;
    }
  }
}
// 模型名（灰色，与识别方案一致）
.route-card__field-model {
  color: var(--el-text-color-regular);
  font-size: 12px;
}
// 版本号灰色背景胶囊，不加粗
.version-chip {
  display: inline-flex;
  align-items: center;
  padding: 0 6px;
  line-height: 18px;
  border-radius: 4px;
  background: var(--el-fill-color-light);
  font-size: 12px;
  font-family: 'Fira Code', monospace;
  color: var(--el-text-color-secondary);
}
.route-card__field-empty {
  font-style: italic;
  color: var(--el-text-color-placeholder);
}
.route-card__actions {
  margin-top: auto;
  padding-top: 8px;
  border-top: 1px solid var(--el-border-color-lighter);
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 2px;
}
// 分页（右对齐）
.route-pagination {
  display: flex;
  justify-content: flex-end;
  padding-top: 12px;
}

// 弹窗表单：字段 → 模型版本映射区
.route-map-label {
  margin: 4px 0 10px;
  padding-left: 4px;
  font-size: 13px;
  font-weight: 600;
  color: #303133;
}
.route-map-empty {
  padding: 16px 0;
  color: #909399;
  font-size: 13px;
  text-align: center;
}
.route-form-row {
  display: flex;
  gap: 16px;
}
.route-form-row__name {
  flex: 1;
  min-width: 0;
}
.route-form-row__version {
  flex: 0 0 240px;
}
.route-map {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 10px;
  max-height: 50vh;
  overflow-y: auto;
  padding-right: 4px;
}
.route-map-row {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 10px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background: var(--el-fill-color-blank);
}
.rf-code {
  flex-shrink: 0;
  min-width: 28px;
  font-weight: 600;
  color: var(--el-color-primary);
}
.rf-name {
  flex-shrink: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: #303133;
}
.rf-route { flex: 1; min-width: 0; }
.rf-remove {
  flex-shrink: 0;
  padding: 4px;
}
.route-map-add {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 10px;
  border: 1px dashed var(--el-border-color);
  border-radius: 8px;
  background: var(--el-fill-color-light);
}
.rf-add-select {
  flex: 1;
  min-width: 0;
}
</style>
