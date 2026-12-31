<!--
 * 变更日志抽屉 —— 按 entityType + entityId 查询单实体的变更历史
 * 各 CRUD 页面操作列"日志"按钮复用本组件
 * 无限滚动 + 骨架屏 + 日期范围筛选 + 自定义空状态
-->
<template>
  <AppDrawer v-model:visible="innerVisible" mode="detail" :title="drawerTitle" size="default" :footer="false" @open="handleOpen">
    <!-- 日期筛选栏 -->
    <div class="log-filter-bar">
      <el-date-picker
        v-model="filterDateRange"
        type="daterange"
        size="small"
        range-separator="~"
        start-placeholder="开始日期"
        end-placeholder="结束日期"
        value-format="YYYY-MM-DD"
        clearable
        class="filter-date"
        @change="applyFilter"
      />
      <transition name="count-fade">
        <span v-if="!loading || logs.length > 0" class="log-count">
          共 <strong>{{ totalCount }}</strong> 条
        </span>
      </transition>
    </div>

    <!-- 滚动区 -->
    <div ref="scrollContainer" class="log-scroll-body" @scroll="onScroll">
      <!-- 骨架屏 -->
      <div v-if="loading && logs.length === 0" class="skeleton-list">
        <div v-for="i in 5" :key="i" class="skeleton-item">
          <div class="skeleton-dot"></div>
          <div class="skeleton-content">
            <div class="skeleton-line short shimmer"></div>
            <div class="skeleton-line long shimmer"></div>
          </div>
        </div>
      </div>

      <!-- 日志列表 -->
      <el-timeline v-else-if="logs.length > 0" class="log-timeline">
        <el-timeline-item
          v-for="row in logs"
          :key="row.id"
          :color="changeTypeColor(row.changeType)"
        >
          <!-- 时间 + 变更类型 + 操作人（卡片外） -->
          <div class="log-card__top">
            <span class="log-card__time">{{ row.createTime }}</span>
            <el-tag :type="changeTypeTagType(row.changeType)" effect="light" size="small" round>
              {{ changeTypeMap[row.changeType] }}
            </el-tag>
            <span>{{ row.operator || '-' }}</span>
          </div>

          <!-- 卡片主体 -->
          <div class="log-card">
            <div class="log-card__head" @click="toggleExpand(row.id)">
              <el-icon class="log-card__toggle" :class="{ 'is-open': isExpanded(row.id) }">
                <ArrowDown />
              </el-icon>
              <span v-if="(row.changedFields || []).length" class="log-card__fields">
                {{ row.changedFields!.join('、') }}
              </span>
              <span v-else class="log-card__fields log-card__fields--muted">无字段差异</span>
            </div>

            <!-- 字段差异对照 -->
            <div v-show="isExpanded(row.id)" class="log-card__diff">
              <template v-if="row.changedRows.length || row.unchangedRows.length">
                <div
                  v-if="row.changedRows.length || isUnchangedShown(row.id)"
                  class="diff-header"
                >
                  <span class="diff-header__cell diff-header__cell--label">字段</span>
                  <span class="diff-header__cell">变更前</span>
                  <span class="diff-header__cell diff-header__cell--arrow" />
                  <span class="diff-header__cell">变更后</span>
                </div>

                <!-- 修改字段（默认展示） -->
                <div
                  v-for="d in row.changedRows"
                  :key="d.key"
                  class="diff-field diff-field--changed"
                >
                  <div class="diff-field__label">
                    {{ d.key }}
                    <el-tag type="danger" effect="plain" size="small" round>变更</el-tag>
                  </div>
                  <div class="diff-field__before">
                    <pre class="diff-field__val">{{ d.before || '-' }}</pre>
                  </div>
                  <div class="diff-field__arrow"><el-icon><ArrowRight /></el-icon></div>
                  <div class="diff-field__after is-changed">
                    <pre class="diff-field__val">{{ d.after || '-' }}</pre>
                  </div>
                </div>

                <!-- 未修改字段（默认折叠） -->
                <div v-if="row.unchangedRows.length" class="unchanged-toggle" @click="toggleUnchanged(row.id)">
                  <el-icon class="unchanged-toggle__icon" :class="{ 'is-open': isUnchangedShown(row.id) }">
                    <ArrowDown />
                  </el-icon>
                  <span>{{ isUnchangedShown(row.id) ? '收起未修改字段' : `展开未修改字段（${row.unchangedRows.length}）` }}</span>
                </div>
                <template v-if="isUnchangedShown(row.id)">
                  <div
                    v-for="d in row.unchangedRows"
                    :key="d.key"
                    class="diff-field"
                  >
                    <div class="diff-field__label">{{ d.key }}</div>
                    <div class="diff-field__before">
                      <pre class="diff-field__val">{{ d.before || '-' }}</pre>
                    </div>
                    <div class="diff-field__arrow"><el-icon><ArrowRight /></el-icon></div>
                    <div class="diff-field__after">
                      <pre class="diff-field__val">{{ d.after || '-' }}</pre>
                    </div>
                  </div>
                </template>
              </template>
              <div v-else class="log-card__nodiff">无字段差异快照</div>
            </div>
          </div>
        </el-timeline-item>
      </el-timeline>

      <!-- 加载更多 / 已全部 -->
      <div v-if="loading && logs.length > 0" class="loading-tip">
        <el-icon class="is-loading"><Loading /></el-icon> 加载中...
      </div>
      <div v-else-if="noMore && logs.length > 0" class="no-more-tip">已加载全部</div>

      <!-- 空状态 -->
      <div v-else-if="!loading && logs.length === 0" class="empty-state">
        <svg width="56" height="56" viewBox="0 0 56 56" fill="none" xmlns="http://www.w3.org/2000/svg">
          <rect x="8" y="8" width="40" height="40" rx="8" fill="#f5f7fa" />
          <path d="M28 18v10l6 4" stroke="#909399" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" />
          <circle cx="28" cy="28" r="11" stroke="#dcdfe6" stroke-width="2" />
          <path d="M16 42h24M20 46h16" stroke="#e4e7ed" stroke-width="2" stroke-linecap="round" />
        </svg>
        <div class="empty-title">当前时段暂无变更记录</div>
        <div class="empty-desc">尝试调整日期范围</div>
      </div>
    </div>
  </AppDrawer>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue';
import { ArrowRight, ArrowDown, Loading } from '@element-plus/icons-vue';
import AppDrawer from './AppDrawer.vue';
import { changeLogPageList } from '@/apis/model/changeLog';
import { changeTypeMap, entityTypeMap } from '@/apis/model/types';
import type { ChangeLogVo } from '@/apis/model/types';

interface Props {
  visible: boolean;
  /** 实体类型码，见 ENTITY_TYPE */
  entityType: number;
  /** 实体 ID */
  entityId: number | null;
  /** 抽屉标题前缀，如"字段" / "能力域"，不传则用 entityTypeMap 兜底 */
  entityLabel?: string;
}

const props = defineProps<Props>();
const emit = defineEmits<{ (e: 'update:visible', val: boolean): void }>();

const innerVisible = computed({
  get: () => props.visible,
  set: (v) => emit('update:visible', v),
});

const drawerTitle = computed(
  () => `变更日志 · ${props.entityLabel || entityTypeMap[props.entityType] || ''} #${props.entityId ?? '-'}`,
);

// ---- 无限滚动列表 ----
type LogRow = ChangeLogVo & {
  changedRows: DiffRow[];
  unchangedRows: DiffRow[];
};
const logs = ref<LogRow[]>([]);
const loading = ref(false);
const noMore = ref(false);
const pageIndex = ref(1);
const totalCount = ref(0);
const PAGE_SIZE = 20;
const scrollContainer = ref<HTMLElement | null>(null);

// ---- 折叠状态：记录展开的 log id，默认全部折叠 ----
const expanded = ref<Set<number>>(new Set());
const isExpanded = (id: number) => expanded.value.has(id);
const toggleExpand = (id: number) => {
  const next = new Set(expanded.value);
  if (next.has(id)) next.delete(id);
  else next.add(id);
  expanded.value = next;
};

// 未修改字段默认折叠，按 log id 独立控制
const showUnchanged = ref<Set<number>>(new Set());
const isUnchangedShown = (id: number) => showUnchanged.value.has(id);
const toggleUnchanged = (id: number) => {
  const next = new Set(showUnchanged.value);
  if (next.has(id)) next.delete(id);
  else next.add(id);
  showUnchanged.value = next;
};

// ---- 日期筛选 ----
const defaultDateRange = (): [string, string] => {
  const fmt = (d: Date) => {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  };
  const end = new Date();
  const start = new Date();
  start.setDate(start.getDate() - 6);
  return [fmt(start), fmt(end)];
};
const filterDateRange = ref<[string, string] | null>(defaultDateRange());

const reset = () => {
  logs.value = [];
  loading.value = false;
  noMore.value = false;
  pageIndex.value = 1;
  totalCount.value = 0;
  expanded.value = new Set();
  showUnchanged.value = new Set();
};

const loadMore = async () => {
  if (loading.value || noMore.value || props.entityId == null) return;
  loading.value = true;
  try {
    const res = await changeLogPageList({
      entityType: props.entityType,
      entityId: props.entityId,
      pageIndex: pageIndex.value,
      pageSize: PAGE_SIZE,
      startTime: filterDateRange.value ? `${filterDateRange.value[0]} 00:00:00` : undefined,
      endTime: filterDateRange.value ? `${filterDateRange.value[1]} 23:59:59` : undefined,
    });
    const items = (res.data ?? []).map((row) => {
      const diffRows = buildDiff(row.beforeSnapshot, row.afterSnapshot);
      const changedRows = diffRows.filter((d) => d.changed);
      const unchangedRows = diffRows.filter((d) => !d.changed);
      return {
        ...row,
        changedRows,
        unchangedRows,
        changedFields: changedRows.length ? changedRows.map((d) => d.key) : row.changedFields,
      };
    });
    logs.value.push(...items);
    totalCount.value = res.totalCount ?? 0;
    if (logs.value.length >= totalCount.value) {
      noMore.value = true;
    } else {
      pageIndex.value++;
    }
  } finally {
    loading.value = false;
  }
};

const applyFilter = () => {
  reset();
  loadMore();
};

const handleOpen = () => {
  reset();
  loadMore();
};

const onScroll = () => {
  const el = scrollContainer.value;
  if (!el) return;
  if (el.scrollTop + el.clientHeight >= el.scrollHeight - 40) {
    loadMore();
  }
};

watch(
  () => props.visible,
  (val) => {
    if (!val) {
      reset();
      filterDateRange.value = defaultDateRange();
    }
  },
);

// ---- 变更类型映射 ----
const changeTypeTagType = (t: number): 'primary' | 'success' | 'warning' | 'danger' | 'info' => {
  if (t === 1) return 'success';
  if (t === 5) return 'danger';
  if (t === 3 || t === 6) return 'info';
  if (t === 4 || t === 7) return 'warning';
  return 'primary';
};

/** 变更类型 → el-timeline-item color，与 tagType 语义色对齐 */
const changeTypeColor = (t: number): string => {
  if (t === 1) return '#67c23a'; // 新增 → success 绿
  if (t === 5) return '#f56c6c'; // 删除 → danger 红
  if (t === 4 || t === 7) return '#e6a23c'; // 启用/停用 → warning 橙
  if (t === 3 || t === 6) return '#909399'; // 上线/订阅 → info 灰
  return '#409eff'; // 更新 → primary 蓝
};

// ---- 快照对照 ----
interface DiffRow {
  key: string;
  before: string;
  after: string;
  changed: boolean;
}

const parseSnapshot = (str?: string): Record<string, unknown> => {
  if (!str) return {};
  try {
    return JSON.parse(str) as Record<string, unknown>;
  } catch {
    return {};
  }
};

const stringifyVal = (v: unknown): string => {
  if (v == null) return '';
  if (typeof v === 'object') return JSON.stringify(v, null, 2);
  return String(v);
};

const buildDiff = (beforeStr?: string, afterStr?: string): DiffRow[] => {
  const before = parseSnapshot(beforeStr);
  const after = parseSnapshot(afterStr);
  const keys = Array.from(new Set([...Object.keys(before), ...Object.keys(after)]));
  return keys.map((key) => {
    const b = stringifyVal(before[key]);
    const a = stringifyVal(after[key]);
    return { key, before: b, after: a, changed: b !== a };
  });
};
</script>

<style scoped lang="scss">
/* 筛选栏 */
.log-filter-bar {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 0 16px;
  border-bottom: 1px solid #f0f2f5;
  margin-bottom: 16px;

  .filter-date {
    flex: 1;
  }

  .log-count {
    font-size: 13px;
    color: #909399;
    white-space: nowrap;
    flex-shrink: 0;

    strong {
      color: #303133;
      font-weight: 600;
    }
  }
}

.count-fade-enter-active,
.count-fade-leave-active {
  transition: opacity 0.2s ease;
}
.count-fade-enter-from,
.count-fade-leave-to {
  opacity: 0;
}

/* 滚动区 */
.log-scroll-body {
  height: calc(100vh - 220px);
  overflow-y: auto;
  padding: 0 4px;
}

/* el-timeline 时间轴 */
.log-timeline {
  padding: 4px 0 4px 4px;
}

/* 卡片外：时间 + 操作人 + ID */
.log-card__top {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px 12px;
  margin-bottom: 6px;
  font-size: 12px;
  color: #909399;
  b {
    color: #606266;
    font-weight: 500;
    margin-right: 2px;
  }
}
.log-card__time {
  font-variant-numeric: tabular-nums;
}

/* 卡片 */
.log-card {
  margin-bottom: 4px;
  padding: 14px 18px;
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.03);
  transition: border-color 0.15s ease, box-shadow 0.15s ease, transform 0.15s ease;
  &:hover {
    border-color: #c6e2ff;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
    transform: translateY(-1px);
  }
}

.log-card__head {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;
  cursor: pointer;
  user-select: none;
  &:hover .log-card__toggle {
    color: var(--el-color-primary);
  }
}
.log-card__toggle {
  font-size: 13px;
  color: var(--el-text-color-placeholder);
  transition: transform 0.2s ease, color 0.2s ease;
  &.is-open {
    transform: rotate(180deg);
  }
}
.log-card__fields {
  font-size: 13px;
  color: #303133;
  font-weight: 500;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  &--muted {
    color: var(--el-text-color-placeholder);
    font-weight: 400;
  }
}

/* 字段差异对照（统一列头 + 网格对齐） */
.log-card__diff {
  margin-top: 12px;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

/* 未修改字段折叠开关 */
.unchanged-toggle {
  display: flex;
  align-items: center;
  gap: 4px;
  padding: 4px 12px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
  cursor: pointer;
  user-select: none;
  &:hover {
    color: var(--el-color-primary);
    .unchanged-toggle__icon {
      color: var(--el-color-primary);
    }
  }
  &__icon {
    font-size: 12px;
    transition: transform 0.2s ease, color 0.2s ease;
    &.is-open {
      transform: rotate(180deg);
    }
  }
}

.diff-header {
  display: grid;
  grid-template-columns: 160px 1fr 28px 1fr;
  gap: 8px;
  padding: 0 12px;
  font-size: 11px;
  font-weight: 600;
  color: #909399;
}
.diff-header__cell {
  align-self: center;
  &--label {
    color: #909399;
  }
  &--arrow {
    text-align: center;
  }
}

.diff-field {
  display: grid;
  grid-template-columns: 160px 1fr 28px 1fr;
  gap: 8px;
  align-items: center;
  padding: 10px 12px;
  background: var(--el-fill-color-lighter);
  border-radius: 8px;
  border: 1px solid var(--el-border-color-lighter);
  transition: background-color 0.15s ease, border-color 0.15s ease;

  &--changed {
    background: var(--el-color-danger-light-9);
    border-color: var(--el-color-danger-light-7);
  }
}

.diff-field__label {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  font-weight: 600;
  color: #303133;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.diff-field__before,
.diff-field__after {
  min-width: 0;
  padding: 6px 10px;
  background: #fff;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 6px;
}
.diff-field__after.is-changed {
  border-color: var(--el-color-danger-light-5);
  background: var(--el-color-danger-light-9);
}

.diff-field__val {
  margin: 0;
  font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
  line-height: 1.6;
  color: #303133;
  white-space: pre-wrap;
  word-break: break-all;
}

.diff-field__arrow {
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--el-text-color-placeholder);
  font-size: 16px;
}

.log-card__nodiff {
  margin-top: 10px;
  font-size: 12px;
  color: var(--el-text-color-placeholder);
  text-align: center;
  padding: 8px 0;
}

/* 骨架屏 */
.skeleton-list {
  display: flex;
  flex-direction: column;
  gap: 24px;
  padding: 8px 0;
}

.skeleton-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
}

.skeleton-dot {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  background: #ebeef5;
  flex-shrink: 0;
  margin-top: 4px;
}

.skeleton-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.skeleton-line {
  height: 12px;
  border-radius: 4px;
  background: linear-gradient(90deg, #f5f7fa 25%, #ebeef5 50%, #f5f7fa 75%);
  background-size: 200% 100%;

  &.short {
    width: 45%;
  }
  &.long {
    width: 80%;
  }
}

@keyframes shimmer {
  0% {
    background-position: 200% 0;
  }
  100% {
    background-position: -200% 0;
  }
}

@media (prefers-reduced-motion: no-preference) {
  .shimmer {
    animation: shimmer 1.5s infinite linear;
  }
}

/* 空状态 */
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 60px 0 40px;
  gap: 10px;

  .empty-title {
    font-size: 14px;
    color: #606266;
    font-weight: 500;
  }

  .empty-desc {
    font-size: 12px;
    color: #909399;
  }
}

/* 底部提示 */
.loading-tip,
.no-more-tip {
  text-align: center;
  font-size: 13px;
  color: #909399;
  padding: 16px 0;
}

@media (prefers-reduced-motion: reduce) {
  .log-card {
    transition: none;
    &:hover {
      transform: none;
    }
  }
}
</style>
