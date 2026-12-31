<template>
  <div class="panel model-stat">
    <div class="panel__head">
      <span class="panel__title">模型维度（近 7 天调用 Top20）</span>
      <el-tag v-if="loading" type="info" size="small" effect="plain">加载中</el-tag>
    </div>
    <div v-loading="loading" class="panel__body model-body">
      <el-table :data="data?.topByCalls ?? []" size="small" height="100%" stripe>
        <el-table-column type="index" label="#" width="40" />
        <el-table-column prop="modelName" label="模型" min-width="130" show-overflow-tooltip>
          <template #default="{ row }">{{ row.modelName || row.versionId }}</template>
        </el-table-column>
        <el-table-column prop="version" label="版本号" min-width="120" show-overflow-tooltip>
          <template #default="{ row }">{{ row.version || row.versionId }}</template>
        </el-table-column>
        <el-table-column prop="apiClientTypeDesc" label="协议" width="130" show-overflow-tooltip />
        <el-table-column prop="callCount" label="调用" width="70" align="right" sortable />
        <el-table-column prop="failCount" label="失败" width="70" align="right" />
        <el-table-column label="失败率" width="80" align="right">
          <template #default="{ row }">
            <span :class="{ 'fail-high': (row.failRatio ?? 0) * 100 >= 10 }">{{ failPct(row.failRatio) }}%</span>
          </template>
        </el-table-column>
        <el-table-column label="失败码 Top5" min-width="140" show-overflow-tooltip>
          <template #default="{ row }">
            <span v-for="e in (row.errorCodeTop5 ?? [])" :key="e.key" class="err-chip">{{ e.key }}({{ e.count }})</span>
            <span v-if="!(row.errorCodeTop5?.length)" class="muted">-</span>
          </template>
        </el-table-column>
        <el-table-column prop="routeRefCount" label="路由引用" width="80" align="center" />
        <el-table-column prop="planRefCount" label="方案引用" width="80" align="center" />
      </el-table>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue';
import { dashboardModelStat } from '@/apis/model/dashboard';
import type { ModelStatVo } from '@/apis/model/dashboard';

defineOptions({ name: 'DashboardModelStat' });

const props = defineProps<{ refreshKey: number }>();

const loading = ref(false);
const data = ref<ModelStatVo | null>(null);

const failPct = (r: number) => ((r ?? 0) * 100).toFixed(1);

const fetch = async () => {
  loading.value = true;
  try {
    data.value = await dashboardModelStat();
  } finally {
    loading.value = false;
  }
};

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); });
</script>

<style scoped lang="scss">
.model-stat {
  display: flex;
  flex-direction: column;
}
.model-body {
  flex: 1;
  min-height: 0;
  :deep(.el-table) {
    --el-table-border-color: #eef1f6;
    --el-table-header-bg-color: #f7f9fc;
    --el-table-row-hover-bg-color: #f4f6fa;
    th.el-table__cell {
      font-weight: 600;
      color: #606266;
    }
    .el-table__row:hover > td {
      background: var(--el-table-row-hover-bg-color) !important;
    }
  }
}
.fail-high {
  display: inline-block;
  padding: 1px 6px;
  border-radius: 4px;
  font-size: 11px;
  font-weight: 600;
  color: #fff;
  background: #f56c6c;
  font-variant-numeric: tabular-nums;
}
.err-chip {
  display: inline-block;
  font-size: 10px;
  color: #f56c6c;
  background: #fef0f0;
  border: 1px solid #fde2e2;
  border-radius: 3px;
  padding: 0 4px;
  margin-right: 3px;
  font-variant-numeric: tabular-nums;
}
.muted {
  color: #c0c4cc;
}
</style>
