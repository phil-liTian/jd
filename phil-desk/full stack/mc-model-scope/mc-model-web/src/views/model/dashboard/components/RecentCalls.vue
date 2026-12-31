<template>
  <div class="panel recent-calls">
    <div class="panel__head">
      <span class="panel__title">最近调用流水（近 20 条）</span>
      <div class="rc-head__right">
        <span v-if="autoRefresh" class="rc-live"><i class="rc-live__dot" />实时</span>
        <el-button size="small" link :type="autoRefresh ? 'danger' : 'primary'" @click="toggleAuto">
          {{ autoRefresh ? '暂停' : '自动刷新' }}
        </el-button>
      </div>
    </div>
    <div v-loading="loading" class="panel__body rc-body">
      <div class="rc-table">
        <div class="rc-thead">
          <span class="rc-col rc-col--time">时间</span>
          <span class="rc-col rc-col--order">订单号</span>
          <span class="rc-col rc-col--mall">商场</span>
          <span class="rc-col rc-col--plan">方案</span>
          <span class="rc-col rc-col--status">状态</span>
          <span class="rc-col rc-col--err">错误码</span>
        </div>
        <div class="rc-tbody">
          <div v-for="(row, i) in list" :key="(row.orderNo || '') + i" class="rc-row" :class="{ 'rc-row--new': i === 0 && freshTick }">
            <span class="rc-col rc-col--time">{{ fmtTime(row.createTime) }}</span>
            <span class="rc-col rc-col--order">
              <a v-if="row.orderNo" class="rc-order-link" :title="row.orderNo" @click="openDetail(row)">{{ row.orderNo }}</a>
              <span v-else>-</span>
            </span>
            <span class="rc-col rc-col--mall" :title="row.mallName || (row.mallId != null ? String(row.mallId) : '')">{{ row.mallName || row.mallId || '-' }}</span>
            <span class="rc-col rc-col--plan" :title="row.planName || (row.planId != null ? String(row.planId) : '')">{{ row.planName || row.planId || '-' }}</span>
            <span class="rc-col rc-col--status">
              <el-tag :type="statusTagType(row.status)" effect="light" size="small">{{ row.statusDesc || recognitionStatusMap[row.status ?? 0] || '-' }}</el-tag>
            </span>
            <span class="rc-col rc-col--err" :class="{ 'rc-err--fail': row.errorCode }">{{ row.errorCode || '-' }}</span>
          </div>
          <el-empty v-if="!list.length && !loading" description="暂无调用记录" :image-size="50" />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount, watch } from 'vue';
import { dashboardRecentCalls } from '@/apis/model/dashboard';
import type { RecognitionCallVo } from '@/apis/model/dashboard';
import { recognitionStatusMap } from '@/apis/model/types';

defineOptions({ name: 'DashboardRecentCalls' });

const props = defineProps<{ refreshKey: number }>();
const emit = defineEmits<{ (e: 'open-detail', row: RecognitionCallVo): void }>();

const loading = ref(false);
const list = ref<RecognitionCallVo[]>([]);
const autoRefresh = ref(true);
const freshTick = ref(false);
let timer: ReturnType<typeof setInterval> | null = null;
const POLL_MS = 10000;

const statusTagType = (s?: number): 'success' | 'danger' | 'warning' | 'info' => {
  if (s === 1) return 'success';
  if (s === 2) return 'danger';
  if (s === 3) return 'warning';
  return 'info';
};

const fmtTime = (t?: string) => {
  if (!t) return '-';
  return t.slice(11, 19);
};

const openDetail = (row: RecognitionCallVo) => {
  if (row.id != null) {
    emit('open-detail', row);
  }
};

const fetch = async () => {
  loading.value = true;
  try {
    const beforeFirst = list.value[0]?.orderNo;
    const res = await dashboardRecentCalls();
    list.value = res ?? [];
    if (autoRefresh.value && res?.length && res[0]?.orderNo && res[0].orderNo !== beforeFirst) {
      freshTick.value = true;
      setTimeout(() => { freshTick.value = false; }, 1500);
    }
  } finally {
    loading.value = false;
  }
};

const startPolling = () => {
  stopPolling();
  timer = setInterval(() => { fetch(); }, POLL_MS);
};

const stopPolling = () => {
  if (timer) { clearInterval(timer); timer = null; }
};

const toggleAuto = () => {
  autoRefresh.value = !autoRefresh.value;
  if (autoRefresh.value) { fetch(); startPolling(); } else { stopPolling(); }
};

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); startPolling(); });
onBeforeUnmount(() => { stopPolling(); });
</script>

<style scoped lang="scss">
.recent-calls {
  display: flex;
  flex-direction: column;
}
.rc-head__right {
  display: flex;
  align-items: center;
  gap: 8px;
}
.rc-live {
  display: inline-flex;
  align-items: center;
  gap: 3px;
  font-size: 11px;
  color: #67c23a;
  &__dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    background: #67c23a;
    animation: rc-blink 1.4s ease-in-out infinite;
  }
}
@keyframes rc-blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.3; }
}
.rc-body {
  flex: 1;
  min-height: 0;
}
.rc-table {
  display: flex;
  flex-direction: column;
  height: 100%;
  font-size: 11.5px;
}
.rc-thead {
  display: grid;
  grid-template-columns: 60px 1.4fr 1fr 1fr 70px 1fr;
  gap: 4px;
  padding: 0 4px 6px;
  border-bottom: 1px solid #f2f5fa;
  color: #909399;
  flex-shrink: 0;
}
.rc-tbody {
  flex: 1;
  overflow-y: auto;
  min-height: 0;
  &::-webkit-scrollbar { width: 4px; }
  &::-webkit-scrollbar-thumb { background: #dcdfe6; border-radius: 2px; }
}
.rc-row {
  display: grid;
  grid-template-columns: 60px 1.4fr 1fr 1fr 70px 1fr;
  gap: 4px;
  padding: 4px;
  border-radius: 4px;
  align-items: center;
  transition: background 0.15s ease;
  &:hover { background: #f4f6fa; }
  &--new {
    background: #f0f9eb;
    animation: rc-fade 1.5s ease;
  }
}
@keyframes rc-fade {
  0% { background: #e1f3d8; }
  100% { background: #f0f9eb; }
}
.rc-col {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: #303133;
  &--time { color: #909399; font-variant-numeric: tabular-nums; }
  &--err { color: #c0c4cc; }
  &--status { overflow: visible; }
}
.rc-order-link {
  color: #409eff;
  cursor: pointer;
  &:hover { text-decoration: underline; }
}
.rc-err--fail {
  color: #f56c6c;
  font-weight: 500;
}
</style>
