<template>
  <div class="mp-send-detail">
    <el-card shadow="never">
      <div class="header">
        <span>后台发券详情</span>
        <div>
          <el-button @click="router.back()">返回列表</el-button
          ><el-button
            v-if="checkPermission('mpv_CV_MPPutInCouponInfoExport')"
            type="primary"
            @click="handleExport"
            >导出</el-button
          >
        </div>
      </div>
      <el-form class="search-bar" :model="query" label-width="110px" inline>
        <el-form-item label="用户ID"
          ><el-input
            v-model="query.userId"
            maxlength="20"
            placeholder="请输入用户ID（选填）"
            clearable
        /></el-form-item>
        <el-form-item label="会员卡号"
          ><el-input
            v-model="query.userCard"
            maxlength="50"
            placeholder="请输入会员卡号（选填）"
            clearable
        /></el-form-item>
        <el-form-item label="手机号"
          ><el-input
            v-model="query.userPhone"
            maxlength="20"
            placeholder="请输入手机号（选填）"
            clearable
        /></el-form-item>
        <el-form-item label="异常用户"
          ><el-select
            v-model="query.isException"
            placeholder="全部"
            clearable
            class="filter-control"
            ><el-option label="是" :value="true" /><el-option
              label="否"
              :value="false" /></el-select
        ></el-form-item>
        <el-form-item label="发券状态"
          ><el-select v-model="query.sendStatus" placeholder="全部" clearable class="filter-control"
            ><el-option label="成功" :value="true" /><el-option
              label="失败"
              :value="false" /></el-select
        ></el-form-item>
        <div class="search-actions">
          <el-button type="primary" @click="handleSearch">查询</el-button
          ><el-button @click="handleReset">重置</el-button>
        </div>
      </el-form>
    </el-card>
    <el-card shadow="never" class="table-card">
      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column prop="userID" label="用户ID" width="110" />
        <el-table-column prop="nickName" label="昵称" width="120" />
        <el-table-column prop="phoneNumber" label="手机号" width="140" />
        <el-table-column prop="cardNumber" label="会员卡号" width="150" />
        <el-table-column label="异常用户" width="100" align="center"
          ><template #default="{ row }">{{ row.isEnable ? '否' : '是' }}</template></el-table-column
        >
        <el-table-column label="发券状态" width="100" align="center"
          ><template #default="{ row }"
            ><el-tag :type="row.isSuccess ? 'success' : 'danger'">{{
              row.isSuccess ? '成功' : '失败'
            }}</el-tag></template
          ></el-table-column
        >
        <el-table-column prop="desc" label="描述" min-width="240" show-overflow-tooltip />
      </el-table>
      <div class="table-pagination">
        <el-pagination
          v-model:current-page="query.pageIndex"
          v-model:page-size="query.pageSize"
          prev-text="上一页"
          next-text="下一页"
          :total="total"
          :page-sizes="[20, 50, 100]"
          layout="prev, pager, next, sizes"
          :background="true"
          @size-change="handleSizeChange"
          @current-change="fetchList"
        />
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import type { MpSendDetail } from '@/types/mpSend';
  import { checkPermission } from '@/utils/permission';

  defineOptions({ name: 'MpSendDetail' });
  definePage({
    name: 'MpSendDetail',
    path: '/mpSend/Detail',
    meta: { title: '后台发券详情', permission: ['mpv_CV_MPPutInCouponInfoView'] },
  });
  const route = useRoute();
  const router = useRouter();
  const taskId = Number(route.query.id);
  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<MpSendDetail[]>([]);
  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    userId: '',
    userCard: '',
    userPhone: '',
    isException: undefined as boolean | undefined,
    sendStatus: undefined as boolean | undefined,
  });
  async function fetchList() {
    loading.value = true;
    try {
      const res = await listMpSendDetails({
        pageIndex: query.pageIndex,
        pageSize: query.pageSize,
        MPPICRID: taskId,
      });
      tableData.value = res.list.filter(
        item =>
          (!query.userId || String(item.userID).includes(query.userId)) &&
          (!query.userCard || item.cardNumber.includes(query.userCard)) &&
          (!query.userPhone || item.phoneNumber.includes(query.userPhone)) &&
          (query.isException === undefined || query.isException === !item.isEnable) &&
          (query.sendStatus === undefined || query.sendStatus === item.isSuccess)
      );
      total.value = res.total;
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '查询发券详情失败');
    } finally {
      loading.value = false;
    }
  }
  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }
  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }
  function handleReset() {
    Object.assign(query, {
      pageIndex: 1,
      pageSize: 20,
      userId: '',
      userCard: '',
      userPhone: '',
      isException: undefined,
      sendStatus: undefined,
    });
    fetchList();
  }
  async function handleExport() {
    try {
      await exportMpSendDetails({
        MPPICRID: taskId,
        UserID: query.userId ? Number(query.userId) : undefined,
        UserCard: query.userCard || undefined,
        UserPhone: query.userPhone || undefined,
        IsException: query.isException,
        SendStatus: query.sendStatus,
      });
      ElMessage.success('导出任务已提交');
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '导出失败');
    }
  }
  onMounted(fetchList);
</script>

<style scoped lang="less">
  .mp-send-detail {
    padding: 16px;
    .header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 16px;
      font-size: 18px;
      font-weight: 600;
    }
    .filter-control {
      width: 180px;
    }
    .search-actions {
      display: flex;
      gap: 8px;
      margin-top: 8px;
    }
    .table-card {
      margin-top: 12px;
    }
    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }
  }
</style>
