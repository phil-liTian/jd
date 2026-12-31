<template>
  <div class="model-metadata-page">
    <FilterBar
      :model="filterForm"
      :query-loading="loading"
      :active-filter-count="activeFilterCount"
      :collapse-rows="2"
      @query="handleQuery"
      @reset="handleReset"
    >
      <el-form-item label="订单号" prop="orderNo">
        <el-input v-model="filterForm.orderNo" placeholder="输入订单号" clearable />
      </el-form-item>
      <el-form-item label="来源类型" prop="sourceType">
        <el-select v-model="filterForm.sourceType" placeholder="全部" clearable>
          <el-option v-for="[k, v] in sourceTypeEntries" :key="k" :label="v" :value="Number(k)" />
        </el-select>
      </el-form-item>
      <el-form-item label="商场ID" prop="mallId">
        <el-select v-model="filterForm.mallId" placeholder="请选择商场" clearable filterable remote :remote-method="searchMalls" :loading="mallLoading" style="width: 100%">
          <el-option v-for="m in mallOptions" :key="m.mallId" :label="m.mallName" :value="m.mallId" />
        </el-select>
      </el-form-item>
      <el-form-item label="方案" prop="planId">
        <el-select v-model="filterForm.planId" placeholder="全部" clearable filterable>
          <el-option v-for="p in planOptions" :key="p.value" :label="p.label" :value="p.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="路由模板" prop="routeId">
        <el-select v-model="filterForm.routeId" placeholder="全部" clearable filterable>
          <el-option v-for="r in routeOptions" :key="r.value" :label="r.label" :value="r.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="识别状态" prop="status">
        <el-select v-model="filterForm.status" placeholder="全部" clearable>
          <el-option v-for="[k, v] in statusEntries" :key="k" :label="v" :value="Number(k)" />
        </el-select>
      </el-form-item>
      <el-form-item label="创建时间" prop="dateRange">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          unlink-panels
          value-format="YYYY-MM-DD HH:mm:ss"
        />
      </el-form-item>
    </FilterBar>

    <TableCard
      title="识别记录"
      storage-key="model-metadata"
      :columns="columns"
      :data="data"
      :loading="loading"
      :page="page.pageIndex"
      :size="page.pageSize"
      :total="total"
      fill-height
      show-refresh
      @update:page="onPageChange"
      @update:size="onSizeChange"
      @change="refresh"
      @refresh="refresh"
    >
      <template #default="{ isColVisible }">
       <el-table-column v-if="isColVisible('orderNo')" prop="orderNo" label="订单号" min-width="150" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('sourceType')" label="来源类型" width="100">
          <template #default="{ row }">{{ sourceTypeMap[(row as MetadataVo).sourceType] }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('mallId')" label="商场" min-width="120" show-overflow-tooltip>
          <template #default="{ row }">{{ mallLabel((row as MetadataVo).mallId) }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('planId')" label="方案" min-width="100">
          <template #default="{ row }">
            <span
              class="plan-link"
              :class="{ 'is-clickable': (row as MetadataVo).planId != null }"
              :title="(row as MetadataVo).planId != null ? '点击跳转到识别方案' : ''"
              @click="goToPlan((row as MetadataVo).planId)"
            >{{ planLabel((row as MetadataVo).planId) }}</span>
            <span v-if="(row as MetadataVo).planVersion" class="plan-version">v{{ (row as MetadataVo).planVersion }}</span>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('capability')" label="能力域" min-width="200">
          <template #default="{ row }">
            <div class="capability-tags">
              <el-tag v-for="name in capabilityLabels(row as MetadataVo)" :key="name" size="small" effect="plain">{{ name }}</el-tag>
            </div>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('status')" label="识别状态" width="100">
          <template #default="{ row }">
            <el-tag
              :type="recognitionStatusTagType[(row as MetadataVo).status]"
              effect="light"
              size="small"
            >
              {{ recognitionStatusMap[(row as MetadataVo).status] }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('errorCode')" prop="errorCode" label="错误码" width="120" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('createTime')" prop="createTime" label="创建时间" width="200" />
        <el-table-column label="操作" fixed="right" min-width="100" align="center">
          <template #default="{ row }">
            <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleDetail(row as MetadataVo)">查看明细</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <!-- 识别元数据三层明细抽屉（独立组件，复用于看板） -->
    <MetadataDetailDrawer v-model:visible="drawerVisible" :summary="drawerSummary" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import TableCard from '@/components/TableCard.vue';
import FilterBar from '@/components/FilterBar.vue';
import MetadataDetailDrawer from './components/MetadataDetailDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { metadataPageList, type MetadataVo } from '@/apis/model/metadata';
import { planPageList } from '@/apis/model/plan';
import { routePageList } from '@/apis/model/route';
import { fieldPageList } from '@/apis/model/field';
import { versionPageList } from '@/apis/model/version';
import { capabilityPageList } from '@/apis/model/capability';
import { mallSimpleList } from '@/apis/model/public';
import { recognitionStatusMap, recognitionStatusTagType } from '@/apis/model/types';
import type { PlanVo, RouteVo, FieldVo, VersionVo, CapabilityVo, MallSimple } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';

defineOptions({ name: 'ModelMetadataList' });
definePage({ name: 'ModelMetadataList', meta: { title: '识别记录' } });

const route = useRoute();
const router = useRouter();
// 点击「方案」列跳转到识别方案页并高亮定位对应卡片
const goToPlan = (planId?: number | null) => {
  if (planId == null) return;
  router.push({ name: 'ModelPlanList', query: { planId: String(planId) } });
};

// ---- 表格列定义 ----
const columns = [
  { key: 'id', label: 'ID' },
  { key: 'orderNo', label: '订单号' },
  { key: 'sourceType', label: '来源类型' },
  { key: 'mallId', label: '商场' },
  { key: 'planId', label: '方案' },
  { key: 'capability', label: '能力域' },
  { key: 'status', label: '识别状态' },
  { key: 'errorCode', label: '错误码' },
  { key: 'createTime', label: '创建时间' },
  { key: 'action', label: '操作', locked: true },
];

// ---- 枚举映射 ----
const sourceTypeMap: Record<number, string> = { 1: 'AI小票', 2: '评估中心', 3: '模型测试' };
const sourceTypeEntries = Object.entries(sourceTypeMap);
const statusEntries = Object.entries(recognitionStatusMap);

// ---- 下拉选项（动态加载） ----
const planOptions = ref<{ value: number; label: string }[]>([]);
const routeOptions = ref<{ value: number; label: string }[]>([]);

// ---- 参考数据映射表（用于字段明细名称展示） ----
const planMap = ref<Record<number, PlanVo>>({});
const routeMap = ref<Record<number, RouteVo>>({});
const fieldCodeMap = ref<Record<number, FieldVo>>({});
const versionMap = ref<Record<number, VersionVo>>({});
const capabilityMap = ref<Record<number, CapabilityVo>>({});
const mallMap = ref<Record<number, string>>({});
// 商场远程搜索下拉选项（simpleList）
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

const mallLabel = (mallId: number) => {
  if (!mallId) return '-';
  const name = mallMap.value[mallId];
  return name ? `[${mallId}]${name}` : String(mallId);
};
const planLabel = (planId: number) => {
  if (!planId) return '-';
  return planMap.value[planId]?.name ?? String(planId);
};

// 能力域标签：从 capabilitySnapshots 去重提取能力域名称
const capabilityLabels = (row: MetadataVo) => {
  const ids = [...new Set((row.capabilitySnapshots ?? []).map((s) => s.capabilityId))];
  return ids.map((id) => capabilityMap.value[id]?.name ?? String(id));
};

onMounted(async () => {
  const [plans, routes, fields, versions, capabilities, malls] = await Promise.all([
    loadAll(planPageList),
    loadAll(routePageList),
    loadAll(fieldPageList),
    loadAll(versionPageList),
    loadAll(capabilityPageList),
    mallSimpleList({ searchKey: '' }),
  ]);
  planOptions.value = plans.map((p: PlanVo) => ({ value: p.id, label: `${p.id} · ${p.name}` }));
  routeOptions.value = routes.map((r: RouteVo) => ({ value: r.id, label: `${r.id} · ${r.name}` }));
  // 构建 ID → 对象映射表
  plans.forEach((p: PlanVo) => { planMap.value[p.id] = p; });
  routes.forEach((r: RouteVo) => { routeMap.value[r.id] = r; });
  fields.forEach((f: FieldVo) => { fieldCodeMap.value[f.code] = f; });
  versions.forEach((v: VersionVo) => { versionMap.value[v.id] = v; });
  capabilities.forEach((c: CapabilityVo) => { capabilityMap.value[c.id] = c; });
  malls.forEach((m: MallSimple) => { mallMap.value[m.mallId] = m.mallName; });
  mallOptions.value = malls;
  // 支持从看板最近流水跳转携带订单号预填查询
  const qOrderNo = route.query.orderNo;
  if (qOrderNo && typeof qOrderNo === 'string') {
    filterForm.orderNo = qOrderNo;
  }
  refresh();
});

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<MetadataVo>(20);

const filterForm = reactive<{
  orderNo?: string;
  mallId?: number;
  sourceType?: number;
  status?: number;
  planId?: number;
  routeId?: number;
}>({
  orderNo: undefined,
  mallId: undefined,
  sourceType: undefined,
  status: undefined,
  planId: undefined,
  routeId: undefined,
});

const fmtDate = (d: Date) => `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
// 创建时间默认最近一周
const end = new Date();
const start = new Date();
start.setDate(start.getDate() - 6);
const dateRange = ref<[string, string] | null>([`${fmtDate(start)} 00:00:00`, `${fmtDate(end)} 23:59:59`]);
const activeFilterCount = computed(() =>
  (filterForm.orderNo ? 1 : 0) +
  (filterForm.mallId != null ? 1 : 0) +
  (filterForm.sourceType != null ? 1 : 0) +
  (filterForm.status != null ? 1 : 0) +
  (filterForm.planId != null ? 1 : 0) +
  (filterForm.routeId != null ? 1 : 0) +
  (dateRange.value ? 1 : 0)
);

const refresh = () =>
  fetchList(metadataPageList, {
    ...filterForm,
    startTime: dateRange.value?.[0],
    endTime: dateRange.value?.[1],
  });

const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => {
  filterForm.orderNo = undefined;
  filterForm.mallId = undefined;
  filterForm.sourceType = undefined;
  filterForm.status = undefined;
  filterForm.planId = undefined;
  filterForm.routeId = undefined;
  // 重置后回到最近一周默认范围
  const e = new Date();
  const s = new Date();
  s.setDate(s.getDate() - 6);
  dateRange.value = [`${fmtDate(s)} 00:00:00`, `${fmtDate(e)} 23:59:59`];
  resetCursor();
  refresh();
};

// ---- 字段明细抽屉（逻辑由 MetadataDetailDrawer 组件自治） ----
const drawerVisible = ref(false);
const drawerSummary = ref<MetadataVo | null>(null);

const handleDetail = (row: MetadataVo) => {
  drawerSummary.value = row;
  drawerVisible.value = true;
};
</script>

<style scoped lang="scss">
.model-metadata-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}
.capability-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
}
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
