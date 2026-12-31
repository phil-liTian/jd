<template>
  <el-card>
    <h3>下载中心</h3>
    <el-divider />
    <el-form ref="formRef" :model="query" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="导出类型" prop="exportTaskType">
            <el-select v-model="query.exportTaskType" placeholder="请选择导出类型" clearable>
              <el-option
                v-for="opt in EXPORT_TASK_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="导出状态" prop="status">
            <el-select v-model="query.status" placeholder="请选择导出状态" clearable>
              <el-option
                v-for="opt in EXPORT_STATUS_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导出时间">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
    </el-form>

    <el-divider />

    <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
      <el-table-column prop="id" label="id" width="90" align="center" />
      <el-table-column label="用户" min-width="120" show-overflow-tooltip>
        <template #default="{ row }">
          {{ (row as DownloadCenterItem).userName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="导出数据类型" min-width="160" show-overflow-tooltip>
        <template #default="{ row }">
          {{
            (row as DownloadCenterItem).exportTaskTypeDesc ||
            EXPORT_TASK_TYPE_LABEL[(row as DownloadCenterItem).exportTaskType] ||
            '-'
          }}
        </template>
      </el-table-column>
      <el-table-column label="导出状态" width="120" align="center">
        <template #default="{ row }">
          <el-tag
            v-if="(row as DownloadCenterItem).status"
            :type="EXPORT_STATUS_TAG[(row as DownloadCenterItem).status] || 'info'"
          >
            {{
              (row as DownloadCenterItem).statusDesc ||
              EXPORT_STATUS_LABEL[(row as DownloadCenterItem).status] ||
              '-'
            }}
          </el-tag>
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column prop="desc" label="描述" min-width="160" show-overflow-tooltip />
      <el-table-column label="导出时间" min-width="170">
        <template #default="{ row }">
          {{ (row as DownloadCenterItem).exportInTime || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="操作" fixed="right" width="120" align="center">
        <template #default="{ row }">
          <el-button
            v-if="(row as DownloadCenterItem).status === EXPORT_STATUS_SUCCESS"
            type="primary"
            link
            :loading="downloadingId === (row as DownloadCenterItem).id"
            @click="handleDownload(row as DownloadCenterItem)"
          >
            下载
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="table-pagination">
      <el-pagination
        v-model:current-page="query.page"
        v-model:page-size="query.pageSize"
        prev-text="上一页"
        next-text="下一页"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="prev, pager, next, sizes"
        :background="DEFAULT_PAGINATION.background"
        @size-change="handleSizeChange"
        @current-change="fetchList"
      />
    </div>
  </el-card>
</template>

<script setup lang="ts">
  import { Search, RefreshLeft } from '@element-plus/icons-vue';
  import type { FormInstance } from 'element-plus';
  import { downloadExportFile, fetchDownloadCenterList } from '@a/downloadCenter';
  import {
    EXPORT_STATUS_OPTIONS,
    EXPORT_STATUS_LABEL,
    EXPORT_STATUS_TAG,
    EXPORT_STATUS_SUCCESS,
    EXPORT_TASK_TYPE_OPTIONS,
    EXPORT_TASK_TYPE_LABEL,
  } from './constants';
  import type { DownloadCenterItem, DownloadCenterQuery } from './types';

  defineOptions({ name: 'DownloadCenterList' });
  definePage({
    name: 'DownloadCenterList',
    meta: { title: '下载中心' },
  });

  const formRef = ref<FormInstance>();
  const loading = ref(false);
  const downloadingId = ref<number | null>(null);
  const total = ref(0);
  const tableData = ref<DownloadCenterItem[]>([]);
  const dateRange = ref<[string, string] | null>(null);

  const query = reactive<DownloadCenterQuery>({
    exportTaskType: '',
    status: '',
    exportTimeBegin: '',
    exportTimeEnd: '',
    page: DEFAULT_PAGINATION.page,
    pageSize: 20,
  });

  function syncDateRangeToQuery() {
    query.exportTimeBegin = dateRange.value?.[0] ?? '';
    query.exportTimeEnd = dateRange.value?.[1] ?? '';
  }

  async function fetchList() {
    loading.value = true;
    syncDateRangeToQuery();
    try {
      const res = await fetchDownloadCenterList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询下载列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleReset() {
    formRef.value?.resetFields();
    dateRange.value = null;
    query.exportTimeBegin = '';
    query.exportTimeEnd = '';
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleSizeChange() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  async function handleDownload(row: DownloadCenterItem) {
    downloadingId.value = row.id;
    try {
      await downloadExportFile(row.id);
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '下载失败');
    } finally {
      downloadingId.value = null;
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }
</style>
