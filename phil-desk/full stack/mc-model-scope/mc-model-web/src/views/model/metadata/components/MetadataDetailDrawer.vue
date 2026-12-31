<template>
  <AppDrawer v-model:visible="innerVisible" mode="detail" :title="title" size="1100px">
    <template v-if="summary">
      <div class="detail-cards">
        <!-- hero 头部 -->
        <div class="detail-hero">
          <div class="detail-hero__left">
            <div class="detail-hero__meta">
              <span v-if="!isFromEvalCenter"><b>商场</b> {{ mallLabel(summary.mallId) }}</span>
              <span v-if="!isFromEvalCenter && summary.planId != null">
                <b>方案</b> {{ planMap[summary.planId ?? 0]?.name ?? summary.planId ?? '-' }}<template v-if="summary.planVersion"> · {{ summary.planVersion }}</template>
              </span>
              <span v-if="summary.sourceType != null"><b>来源</b> {{ sourceTypeMap[summary.sourceType] }}</span>
              <span v-if="heroCreateTime"><b>识别时间</b> {{ formatTime(heroCreateTime) }}</span>
            </div>
          </div>
          <div class="detail-hero__right">
            <el-tag v-if="summary.status != null" :type="recognitionStatusTagType[summary.status]" effect="light" size="small" round>{{ recognitionStatusMap[summary.status] }}</el-tag>
          </div>
        </div>

        <div class="detail-layout" v-loading="fieldLoading">
          <!-- 左栏：原始图片 -->
          <aside class="detail-left">
            <div class="detail-photo">
              <div class="detail-photo__body">
                <InlineImageViewer v-if="summary.imageUrl" :src="summary.imageUrl" />
              </div>
              <el-empty v-if="!summary.imageUrl" description="暂无图片" :image-size="80" />
            </div>
          </aside>

          <!-- 右栏：按能力域分组的卡片 -->
          <div class="detail-main">
            <div v-if="!fieldGroups.length && !fieldLoading" class="groups-empty">暂无字段数据</div>
            <section v-for="group in fieldGroups" :key="group.routeId" class="detail-section">
              <div class="detail-section-title detail-section-title--clickable" @click="toggleCollapse(group.routeId)">
                <el-icon class="collapse-icon" :class="{ 'is-open': !collapsedSet.has(group.routeId) }"><ArrowRight /></el-icon>
                <span class="capability-badge" :class="`tone-${group.tone}`">{{ group.capabilityName || '能力域' }}</span>
                <span v-if="group.routeName" class="route-name">{{ group.routeName }}<template v-if="group.routeVersion">-{{ group.routeVersion }}</template></span>
                <span v-if="group.createTime" class="group-time">{{ formatTime(group.createTime) }}</span>
              </div>

              <div v-show="!collapsedSet.has(group.routeId)" class="detail-grid detail-grid--2col">
                <div v-for="field in group.fields" :key="field.id" class="detail-field" :class="{ 'detail-field--full': isLongField(field) }">
                  <div class="detail-field__head">
                    <span class="detail-field__label">{{ field.fieldCode }} · {{ fieldCodeMap[field.fieldCode]?.name ?? field.fieldCode }}</span>
                    <span class="detail-field__sub">{{ versionMap[field.modelVersionId]?.modelName ?? field.modelVersionId }} · v{{ versionMap[field.modelVersionId]?.version ?? '-' }}</span>
                  </div>
                  <span class="detail-field__value">
                    <template v-if="isFieldFailed(field.status)">
                      <el-tag type="danger" effect="light" size="small">失败</el-tag>
                      <span v-if="field.errorCode" class="field-error">{{ field.errorCode }}</span>
                    </template>
                    <template v-else>
                      <span class="field-raw">{{ field.value ?? '-' }}</span>
                      <span v-if="field.cleanValue && field.cleanValue !== field.value" class="field-clean">
                        <el-icon class="field-clean__arrow"><Right /></el-icon>{{ field.cleanValue }}
                      </span>
                    </template>
                  </span>
                </div>
              </div>
            </section>
          </div>
        </div>
      </div>
    </template>
  </AppDrawer>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue';
import AppDrawer from '@/components/AppDrawer.vue';
import InlineImageViewer from '@/components/InlineImageViewer.vue';
import { loadAll } from '@/apis/model';
import { metadataFieldDetail, type MetadataFieldVo, type CapabilitySnapshot } from '@/apis/model/metadata';
import { planPageList } from '@/apis/model/plan';
import { routePageList } from '@/apis/model/route';
import { fieldPageList } from '@/apis/model/field';
import { versionPageList } from '@/apis/model/version';
import { capabilityPageList } from '@/apis/model/capability';
import { mallSimpleList } from '@/apis/model/public';
import { recognitionStatusMap, recognitionStatusTagType, RECOGNITION_STATUS } from '@/apis/model/types';
import type { PlanVo, RouteVo, FieldVo, VersionVo, CapabilityVo, MallSimple } from '@/apis/model/types';
import { ArrowRight, Right } from '@element-plus/icons-vue';

defineOptions({ name: 'MetadataDetailDrawer' });

/**
 * 抽屉摘要入参：兼容 MetadataVo（元数据页）与 RecognitionCallVo（看板）。
 * 看板场景缺 imageUrl/planVersion 时自动隐藏对应展示。
 */
interface DetailSummary {
  id: number;
  orderNo?: string;
  mallId?: number;
  planId?: number;
  planVersion?: string;
  status?: number;
  errorCode?: string;
  sourceType?: number;
  imageUrl?: string;
  /** 能力域快照：与列表一致，优先用于能力域名称展示 */
  capabilitySnapshots?: CapabilitySnapshot[];
}

const props = defineProps<{
  visible: boolean;
  summary: DetailSummary | null;
}>();
const emit = defineEmits<{ (e: 'update:visible', v: boolean): void }>();

const innerVisible = computed({
  get: () => props.visible,
  set: (v) => emit('update:visible', v),
});

const title = computed(() => `字段明细 · 订单 ${props.summary?.orderNo ?? '-'}`);

// ---- 枚举映射 ----
const sourceTypeMap: Record<number, string> = {1: 'AI小票', 2: '评估中心', 3: '模型测试'};

// 评估中心/模型测试来源：无商场/方案概念，hero 区域隐藏对应字段
const isFromEvalCenter = computed(() => [2, 3].includes(props.summary?.sourceType ?? 0));

// ---- 参考数据映射表（首次打开后加载一次，复用） ----
const planMap = reactive<Record<number, PlanVo>>({});
const routeMap = reactive<Record<number, RouteVo>>({});
const fieldCodeMap = reactive<Record<number, FieldVo>>({});
const versionMap = reactive<Record<number, VersionVo>>({});
const capabilityMap = reactive<Record<number, CapabilityVo>>({});
const mallMap = reactive<Record<number, string>>({});
const mapsLoaded = ref(false);

const mallLabel = (mallId?: number) => {
  if (mallId == null) return '-';
  const name = mallMap[mallId];
  return name ? `[${mallId}]${name}` : String(mallId);
};

const loadMaps = async () => {
  if (mapsLoaded.value) return;
  const [plans, routes, fields, versions, capabilities, malls] = await Promise.all([
    loadAll(planPageList),
    loadAll(routePageList),
    loadAll(fieldPageList),
    loadAll(versionPageList),
    loadAll(capabilityPageList),
    mallSimpleList({ searchKey: '' }),
  ]);
  plans.forEach((p: PlanVo) => { planMap[p.id] = p; });
  routes.forEach((r: RouteVo) => { routeMap[r.id] = r; });
  fields.forEach((f: FieldVo) => { fieldCodeMap[f.code] = f; });
  versions.forEach((v: VersionVo) => { versionMap[v.id] = v; });
  capabilities.forEach((c: CapabilityVo) => { capabilityMap[c.id] = c; });
  malls.forEach((m: MallSimple) => { mallMap[m.mallId] = m.mallName; });
  mapsLoaded.value = true;
};

onMounted(loadMaps);

// ---- 字段明细 ----
const fieldData = ref<MetadataFieldVo[]>([]);
const fieldLoading = ref(false);

const loadDetail = async (id: number) => {
  fieldLoading.value = true;
  collapsedSet.value = new Set();
  try {
    fieldData.value = await metadataFieldDetail(id);
  } finally {
    fieldLoading.value = false;
  }
};

// 抽屉打开时加载字段明细（映射表并行加载，首次打开触发）
watch(
  () => [props.visible, props.summary?.id] as const,
  ([vis, id]) => {
    if (vis && id != null) {
      loadMaps();
      loadDetail(id);
    }
  },
  { immediate: true },
);

// ---- 能力域卡片折叠（默认全部展开） ----
const collapsedSet = ref<Set<number>>(new Set());
const toggleCollapse = (routeId: number) => {
  const next = new Set(collapsedSet.value);
  if (next.has(routeId)) next.delete(routeId);
  else next.add(routeId);
  collapsedSet.value = next;
};

// ---- 按 routeId 分组（保持后端返回顺序） ----
interface FieldGroup {
  routeId: number;
  capabilityName: string;
  routeName: string;
  routeVersion: string;
  tone: number;
  createTime?: string;
  fields: MetadataFieldVo[];
}

const fieldGroups = computed<FieldGroup[]>(() => {
  // 订单主表自带能力域快照，优先用它映射 routeId → capabilityId（与列表一致，避免依赖 routeMap 反查）
  const snapshotByRoute = new Map<number, CapabilitySnapshot>();
  (props.summary?.capabilitySnapshots ?? []).forEach((s) => snapshotByRoute.set(s.routeId, s));
  const order: number[] = [];
  const bucket: Record<number, MetadataFieldVo[]> = {};
  fieldData.value.forEach((f) => {
    let list = bucket[f.routeId];
    if (!list) {
      list = [];
      bucket[f.routeId] = list;
      order.push(f.routeId);
    }
    list.push(f);
  });
  return order.map((routeId, i) => {
    const snapshot = snapshotByRoute.get(routeId);
    const route = routeMap[routeId];
    const capabilityId = snapshot?.capabilityId ?? route?.capabilityId;
    const capabilityName = capabilityId != null ? (capabilityMap[capabilityId]?.name ?? '') : '';
    const groupFields = bucket[routeId] ?? [];
    return {
      routeId,
      capabilityName,
      routeName: route?.name ?? '',
      routeVersion: snapshot?.routeVersion ?? route?.version ?? '',
      tone: i % 6,
      createTime: groupFields.find((f) => f.createTime)?.createTime,
      fields: groupFields,
    };
  });
});

const heroCreateTime = computed(() => fieldData.value.find((f) => f.createTime)?.createTime);

const formatTime = (t?: string) => (t ? t.replace('T', ' ').slice(0, 19) : '-');

const isFieldFailed = (status: number) => status === RECOGNITION_STATUS.FAILED;

// 长文本字段（如扫描仪全文本）跨整行展示，避免挤在两列网格的一列里
const isLongField = (field: MetadataFieldVo) => (field.value?.length ?? 0) > 40;
</script>

<style scoped lang="scss">
.detail-cards {
  display: flex;
  flex-direction: column;
  gap: 14px;
  height: 100%;
}

/* hero 头部固定不滚动 */
.detail-hero {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding: 14px 18px;
  background: linear-gradient(135deg, #f0f7ff 0%, #fff 100%);
  border: 1px solid #d9ecff;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
  &__left {
    display: flex;
    flex-direction: column;
    gap: 6px;
    min-width: 0;
  }
  &__meta {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 6px 12px;
    font-size: 12px;
    color: #909399;
    b {
      color: #606266;
      font-weight: 500;
      margin-right: 2px;
    }
  }
  &__right {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    justify-content: flex-end;
    gap: 8px;
    flex-shrink: 0;
  }
}

/* 左右布局：左栏固定不滚动，右栏能力域列表自行滚动 */
.detail-layout {
  flex: 1;
  min-height: 0;
  display: flex;
  gap: 16px;
  align-items: stretch;
}

.detail-left {
  flex: 0 0 420px;
  width: 420px;
  display: flex;
}

.detail-photo {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: var(--el-fill-color-light);
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  overflow: hidden;
  min-height: 0;
  .el-empty {
    flex: 1;
  }
}

.detail-photo__body {
  position: relative;
  flex: 1;
  min-height: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;

  /* InlineImageViewer 撑满容器，图片在其内部 contain 居中 */
  :deep(.inline-image-viewer) {
    width: 100%;
    height: 100%;
  }
}

.detail-main {
  flex: 1 1 0;
  min-width: 0;
  min-height: 0;
  display: flex;
  flex-direction: column;
  gap: 14px;
  overflow-y: auto;
}

.groups-empty {
  padding: 48px 0;
  text-align: center;
  font-size: 13px;
  color: #c0c4cc;
}

/* 信息卡片 */
.detail-section {
  margin-bottom: 0;
  padding: 16px 18px;
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.03);
  transition:
    border-color 0.15s ease,
    box-shadow 0.15s ease,
    transform 0.15s ease;
  &:hover {
    border-color: #c6e2ff;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
    transform: translateY(-1px);
  }
}

.detail-section-title {
  font-size: 12px;
  font-weight: 600;
  color: var(--el-color-primary);
  letter-spacing: 0.06em;
  margin-bottom: 14px;
  padding-left: 8px;
  border-left: 3px solid var(--el-color-primary);
  line-height: 1.2;
  &--clickable {
    display: flex;
    align-items: center;
    gap: 8px;
    cursor: pointer;
    user-select: none;
    &:hover {
      opacity: 0.85;
    }
  }
}

.collapse-icon {
  flex: none;
  font-size: 13px;
  color: var(--el-color-primary);
  transition: transform 0.2s ease;
  &.is-open {
    transform: rotate(90deg);
  }
}

.capability-badge {
  flex: none;
  padding: 3px 11px;
  font-size: 12px;
  font-weight: 600;
  border-radius: 12px;
  border: 1px solid transparent;

  // 配色对齐看板配置概览：能力域/方案/路由/版本/字段/订阅
  &.tone-0 { color: #409eff; background: rgba(64, 158, 255, 0.1); border-color: rgba(64, 158, 255, 0.3); }
  &.tone-1 { color: #67c23a; background: rgba(103, 194, 58, 0.1); border-color: rgba(103, 194, 58, 0.3); }
  &.tone-2 { color: #e6a23c; background: rgba(230, 162, 60, 0.1); border-color: rgba(230, 162, 60, 0.3); }
  &.tone-3 { color: #7c5cff; background: rgba(124, 92, 255, 0.1); border-color: rgba(124, 92, 255, 0.3); }
  &.tone-4 { color: #1e40af; background: rgba(30, 64, 175, 0.1); border-color: rgba(30, 64, 175, 0.3); }
  &.tone-5 { color: #13c2c2; background: rgba(19, 194, 194, 0.1); border-color: rgba(19, 194, 194, 0.3); }
}

.route-name {
  font-size: 13px;
  color: #303133;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.group-time {
  margin-left: auto;
  flex-shrink: 0;
  font-size: 12px;
  color: #909399;
  font-variant-numeric: tabular-nums;
}

/* 字段网格 */
.detail-grid {
  display: grid;
  gap: 12px 16px;
  &--2col {
    grid-template-columns: 1fr 1fr;
  }
}

/* 单个字段 */
.detail-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
  min-width: 0;
  padding: 10px 12px;
  background: var(--el-fill-color-lighter);
  border-radius: 8px;
  border: 1px solid var(--el-border-color-lighter);
  /* 长文本字段跨整行 */
  &--full {
    grid-column: 1 / -1;
  }
  &__head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
    min-width: 0;
  }
  &__label {
    font-size: 11px;
    color: #909399;
    line-height: 1.4;
    font-variant-numeric: tabular-nums;
    min-width: 0;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  &__value {
    font-size: 13px;
    color: #303133;
    line-height: 1.5;
    word-break: break-all;
    display: flex;
    align-items: center;
    gap: 8px;
    min-height: 22px;
  }
  &__sub {
    flex-shrink: 0;
    font-size: 11px;
    color: #97a0ab;
    font-variant-numeric: tabular-nums;
    text-align: right;
    white-space: nowrap;
  }
}

.field-error {
  font-size: 12px;
  color: var(--el-color-danger);
}

/* 清洗值：原始值右侧展示清洗后结果 */
.field-clean {
  display: inline-flex;
  align-items: center;
  gap: 3px;
  padding: 1px 8px;
  font-size: 12px;
  color: var(--el-color-success);
  background: rgba(103, 194, 58, 0.1);
  border-radius: 4px;
  &__arrow {
    font-size: 12px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .detail-section,
  .collapse-icon {
    transition: none;
  }
}
</style>
