<template>
  <div class="use-channel-page">
    <el-card shadow="never">
      <h3 class="page-title">投放渠道管理</h3>
      <el-divider />

      <!-- 筛选条件 -->
      <div class="search-bar-wrapper">
        <el-form ref="formRef" class="search-bar" :model="query" inline label-width="100px">
          <el-form-item label="渠道名称" prop="name">
            <el-input v-model="query.name" placeholder="请输入渠道名称" clearable />
          </el-form-item>
          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
            <el-button type="success" @click="handleAdd">+ 新增</el-button>
          </div>
        </el-form>
      </div>

      <!-- 数据表格 -->
      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column prop="id" label="编号" width="70" align="center" />
        <el-table-column prop="name" label="渠道名称" min-width="160" show-overflow-tooltip />
        <el-table-column label="渠道类型" width="90" align="center">
          <template #default="{ row }">
            {{ CHANNEL_TYPE_MAP[(row as UseChannelItem).channelType] }}
          </template>
        </el-table-column>
        <el-table-column label="组织架构节点" min-width="160" show-overflow-tooltip>
          <template #default="{ row }">
            {{ (row as UseChannelItem).nodeIDList?.join(',') || '' }}
          </template>
        </el-table-column>
        <el-table-column prop="desc" label="描述" min-width="120" show-overflow-tooltip />
        <el-table-column prop="createName" label="创建人" width="160" show-overflow-tooltip />
        <el-table-column prop="createTime" label="创建时间" width="170" align="center" />
      </el-table>

      <!-- 分页器 -->
      <div class="table-pagination">
        <el-pagination
          v-model:current-page="query.pageIndex"
          v-model:page-size="query.pageSize"
          prev-text="上一页"
          next-text="下一页"
          :total="total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          :background="DEFAULT_PAGINATION.background"
          @size-change="handleSizeChange"
          @current-change="fetchList"
        />
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import { CHANNEL_TYPE_MAP } from './constants';
  import type { UseChannelItem } from './types';
  import { pickTenantQuery } from '@/utils/routeQuery';

  defineOptions({
    name: 'UseChannelList',
  });

  definePage({
    name: 'UseChannelList',
    meta: {
      title: '投放渠道管理',
    },
  });

  const route = useRoute();
  const router = useRouter();
  const formRef = ref();

  // 列表查询
  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<UseChannelItem[]>([]);

  const query = reactive({
    name: '',
    pageIndex: DEFAULT_PAGINATION.page,
    pageSize: DEFAULT_PAGINATION.pageSize,
  });

  async function fetchList() {
    loading.value = true;
    try {
      const res = await fetchUseChannelList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询渠道列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.pageIndex = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleReset() {
    formRef.value?.resetFields();
    query.pageIndex = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleAdd() {
    router.push({
      path: '/channel/use/Edit',
      query: { ...pickTenantQuery(route.query), id: '0' },
    });
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .use-channel-page {
    padding: 16px;

    .page-title {
      margin: 0 0 16px;
      font-size: 16px;
      font-weight: 600;
    }

    .search-bar-wrapper {
      position: relative;
      margin-bottom: 16px;

      .search-bar {
        :deep(.el-form-item) {
          margin-bottom: 0;
        }

        :deep(.el-input),
        :deep(.el-select),
        .w-full {
          width: 200px;
        }

        .search-actions {
          display: inline-block;
          margin-left: 12px;
        }
      }
    }

    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }
  }
</style>
