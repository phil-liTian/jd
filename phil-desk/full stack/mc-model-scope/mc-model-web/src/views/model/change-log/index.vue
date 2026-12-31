<template>
  <div class="model-changelog-page">
    <FilterBar :model="filterForm" :query-loading="loading" :active-filter-count="activeFilterCount" @query="handleQuery" @reset="handleReset">
      <el-form-item label="实体类型" prop="entityType">
        <el-select v-model="filterForm.entityType" placeholder="请选择实体类型" clearable>
          <el-option v-for="o in entityTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="变更类型" prop="changeType">
        <el-select v-model="filterForm.changeType" placeholder="请选择变更类型" clearable>
          <el-option v-for="o in changeTypeOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item label="实体ID" prop="entityId">
        <el-input v-model.number="filterForm.entityId" placeholder="请输入实体ID" clearable />
      </el-form-item>
      <el-form-item label="变更时间" prop="dateRange" class="is-date-span2">
        <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" unlink-panels value-format="YYYY-MM-DD HH:mm:ss" />
      </el-form-item>
    </FilterBar>

    <TableCard title="变更日志" storage-key="model-change-log" :columns="columns" :data="data" :loading="loading" :page="page.pageIndex" :size="page.pageSize" :total="total" fill-height show-refresh @update:page="onPageChange" @update:size="onSizeChange" @refresh="refresh">
      <template #default="{ isColVisible }">
        <el-table-column v-if="isColVisible('id')" prop="id" label="ID" width="80" />
        <el-table-column v-if="isColVisible('entityType')" label="实体类型" width="100">
          <template #default="{ row }">{{ entityTypeMap[(row as ChangeLogVo).entityType] }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('entityId')" prop="entityId" label="实体ID" width="100" />
        <el-table-column v-if="isColVisible('changeType')" label="变更类型" width="100">
          <template #default="{ row }">
            <el-tag :type="changeTypeTagType((row as ChangeLogVo).changeType)" effect="light" size="small">{{ changeTypeMap[(row as ChangeLogVo).changeType] }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('changedFields')" label="变更字段" min-width="200" show-overflow-tooltip>
          <template #default="{ row }">{{ ((row as ChangeLogVo).changedFields || []).join('、') }}</template>
        </el-table-column>
        <el-table-column v-if="isColVisible('operator')" prop="operator" label="操作人" width="100" />
        <el-table-column v-if="isColVisible('creator')" prop="creator" label="创建人" width="100" />
        <el-table-column v-if="isColVisible('createTime')" prop="createTime" label="创建时间" width="170" />
        <el-table-column label="操作" fixed="right" width="80" align="center">
          <template #default="{ row }">
            <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleView(row as ChangeLogVo)">查看快照</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <AppDrawer v-model:visible="drawerVisible" mode="detail" :title="drawerTitle" size="large">
      <el-descriptions :column="2" border>
        <el-descriptions-item label="实体类型">{{ entityTypeMap[currentLog.entityType as number] }}</el-descriptions-item>
        <el-descriptions-item label="实体ID">{{ currentLog.entityId }}</el-descriptions-item>
        <el-descriptions-item label="变更类型">{{ changeTypeMap[currentLog.changeType as number] }}</el-descriptions-item>
        <el-descriptions-item label="操作人">{{ currentLog.operator }}</el-descriptions-item>
        <el-descriptions-item label="变更字段" :span="2">{{ (currentLog.changedFields || []).join('、') }}</el-descriptions-item>
      </el-descriptions>
      <el-tabs v-model="activeTab" class="mt12">
        <el-tab-pane label="变更前快照" name="before">
          <pre class="snapshot-json">{{ formatJson(currentLog.beforeSnapshot) }}</pre>
        </el-tab-pane>
        <el-tab-pane label="变更后快照" name="after">
          <pre class="snapshot-json">{{ formatJson(currentLog.afterSnapshot) }}</pre>
        </el-tab-pane>
      </el-tabs>
    </AppDrawer>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue';
import TableCard from '@/components/TableCard.vue';
import FilterBar from '@/components/FilterBar.vue';
import AppDrawer from '@/components/AppDrawer.vue';
import { useModelPage } from '@/apis/model';
import { changeLogPageList } from '@/apis/model/changeLog';
import { entityTypeMap, changeTypeMap } from '@/apis/model/types';
import type { ChangeLogVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';

defineOptions({ name: 'ModelChangeLogList' });
definePage({ name: 'ModelChangeLogList', meta: { title: '变更日志' } });

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'entityType', label: '实体类型' },
  { key: 'entityId', label: '实体ID' },
  { key: 'changeType', label: '变更类型' },
  { key: 'changedFields', label: '变更字段' },
  { key: 'operator', label: '操作人' },
  { key: 'creator', label: '创建人' },
  { key: 'createTime', label: '创建时间' },
  { key: 'action', label: '操作', locked: true },
];

const entityTypeOptions = Object.entries(entityTypeMap).map(([v, label]) => ({ value: Number(v), label }));
const changeTypeOptions = Object.entries(changeTypeMap).map(([v, label]) => ({ value: Number(v), label }));

const changeTypeTagType = (t: number): 'success' | 'warning' | 'danger' | 'info' => {
  if (t === 1) return 'success';
  if (t === 5) return 'danger';
  if (t === 3 || t === 6) return 'info';
  if (t === 4 || t === 7) return 'warning';
  return 'info';
};

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<ChangeLogVo>();
const filterForm = reactive<{ entityType?: number; entityId?: number; changeType?: number }>({ entityType: undefined, entityId: undefined, changeType: undefined });
const dateRange = ref<[string, string] | null>(null);
const activeFilterCount = computed(() => (filterForm.entityType != null ? 1 : 0) + (filterForm.changeType != null ? 1 : 0) + (filterForm.entityId != null ? 1 : 0) + (dateRange.value ? 1 : 0));

const refresh = () => fetchList(changeLogPageList, { ...filterForm, startTime: dateRange.value?.[0], endTime: dateRange.value?.[1] });
const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => { filterForm.entityType = undefined; filterForm.entityId = undefined; filterForm.changeType = undefined; dateRange.value = null; resetCursor(); refresh(); };

// ---- 快照查看 ----
const drawerVisible = ref(false);
const drawerTitle = ref('');
const activeTab = ref('before');
const currentLog = reactive<Partial<ChangeLogVo>>({});

const handleView = (row: ChangeLogVo) => {
  drawerTitle.value = `变更日志 · ${row.id}`;
  Object.assign(currentLog, row);
  activeTab.value = 'before';
  drawerVisible.value = true;
};

const formatJson = (str?: string): string => {
  if (!str) return '(无)';
  try { return JSON.stringify(JSON.parse(str), null, 2); } catch { return str; }
};

onMounted(() => { refresh(); });
</script>

<style scoped lang="scss">
.model-changelog-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}
.mt12 { margin-top: 12px; }
.snapshot-json {
  padding: 12px;
  margin: 0;
  max-height: 400px;
  overflow: auto;
  background: #f5f7fa;
  border-radius: 4px;
  font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
  line-height: 1.6;
  color: #303133;
  white-space: pre-wrap;
  word-break: break-all;
}
</style>
