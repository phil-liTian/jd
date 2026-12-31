<template>
  <div class="put-in-channel-page">
    <el-card shadow="never">
      <h3 class="page-title">券发放渠道管理</h3>
      <el-divider />

      <!-- 筛选条件 -->
      <div class="search-bar-wrapper">
        <el-form ref="formRef" class="search-bar" :model="query" inline label-width="100px">
          <el-form-item label="渠道编号" prop="channelNo">
            <el-input v-model="query.channelNo" placeholder="请输入渠道编号" clearable />
          </el-form-item>
          <el-form-item label="渠道名称" prop="name">
            <el-input v-model="query.name" placeholder="请输入渠道名称" clearable />
          </el-form-item>
          <el-form-item label="状态" prop="state">
            <el-select v-model="query.state" placeholder="全部" clearable class="w-full">
              <el-option
                v-for="opt in CHANNEL_STATE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
            <el-button
              v-if="checkPermission('mpv_CV_PutInChannelEdit')"
              type="success"
              @click="handleAdd"
              >+ 新增</el-button
            >
          </div>
        </el-form>
      </div>

      <!-- 数据表格 -->
      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column prop="id" label="编号" width="70" align="center" />
        <el-table-column prop="channelNo" label="渠道编号" min-width="160" />
        <el-table-column prop="name" label="渠道名称" min-width="160" show-overflow-tooltip />
        <el-table-column label="渠道类型" width="90" align="center">
          <template #default="{ row }">
            {{ CHANNEL_TYPE_MAP[(row as PutInChannelItem).channelType] }}
          </template>
        </el-table-column>
        <el-table-column label="组织架构节点" min-width="160" show-overflow-tooltip>
          <template #default="{ row }">
            {{ (row as PutInChannelItem).nodeIDList?.join(',') || '' }}
          </template>
        </el-table-column>
        <el-table-column prop="desc" label="描述" min-width="120" show-overflow-tooltip />
        <el-table-column prop="updateName" label="最后修改人" width="160" show-overflow-tooltip />
        <el-table-column prop="updateTime" label="最后修改时间" width="170" align="center" />
        <el-table-column label="状态" width="80" align="center">
          <template #default="{ row }">
            <el-tag :type="CHANNEL_STATE_MAP[(row as PutInChannelItem).state].tagType">
              {{ CHANNEL_STATE_MAP[(row as PutInChannelItem).state].label }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150" align="center" fixed="right">
          <template #default="{ row }">
            <el-button
              v-if="checkPermission('mpv_CV_PutInChannelEdit')"
              link
              type="primary"
              @click="handleEdit(row as PutInChannelItem)"
              >编辑</el-button
            >
            <el-button
              v-if="(row as PutInChannelItem).state === 3"
              link
              type="danger"
              @click="handleToggleState(row as PutInChannelItem, 2)"
            >
              禁用
            </el-button>
            <el-button
              v-else
              link
              type="success"
              @click="handleToggleState(row as PutInChannelItem, 3)"
            >
              启用
            </el-button>
          </template>
        </el-table-column>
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
  import { CHANNEL_STATE_MAP, CHANNEL_STATE_OPTIONS, CHANNEL_TYPE_MAP } from './constants';
  import type { PutInChannelItem, PutInChannelQuery } from './types';
  import { pickTenantQuery } from '@/utils/routeQuery';
  import { checkPermission } from '@/utils/permission';

  defineOptions({
    name: 'PutInChannelList',
  });

  definePage({
    name: 'PutInChannelList',
    meta: {
      title: '券发放渠道管理',
      permission: ['mpv_CV_PutInChannelList'],
    },
  });

  const route = useRoute();
  const router = useRouter();
  const formRef = ref();

  // 列表查询
  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<PutInChannelItem[]>([]);

  const query = reactive<PutInChannelQuery>({
    channelNo: '',
    name: '',
    state: '',
    pageIndex: DEFAULT_PAGINATION.page,
    pageSize: DEFAULT_PAGINATION.pageSize,
  });

  async function fetchList() {
    loading.value = true;
    try {
      const res = await fetchPutInChannelList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch (e) {
      console.log('e', e);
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

  function handleEdit(row: PutInChannelItem) {
    router.push({
      path: '/channel/putIn/Edit',
      query: { ...pickTenantQuery(route.query), id: String(row.id) },
    });
  }

  function handleAdd() {
    router.push({
      path: '/channel/putIn/Edit',
      query: { ...pickTenantQuery(route.query), id: '0' },
    });
  }

  async function handleToggleState(row: PutInChannelItem, targetState: 2 | 3) {
    const actionLabel = targetState === 2 ? '禁用' : '启用';
    try {
      await ElMessageBox.confirm(`确定要${actionLabel}渠道「${row.name}」吗？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      });
      await postPutInChannelDisable(row.id, targetState);
      ElMessage.success(`${actionLabel}成功`);
      fetchList();
    } catch (e: unknown) {
      if (e !== 'cancel' && !(e instanceof Error && e.message === 'cancel')) {
        ElMessage.error(e instanceof Error ? e.message : `${actionLabel}失败`);
      }
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .put-in-channel-page {
    padding: 16px;

    .page-title {
      margin: 0 0 16px;
      font-size: 16px;
      font-weight: 600;
    }

    .search-bar-wrapper {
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
