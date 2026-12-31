<template>
  <div class="merchant-list">
    <div class="search-title">商户活动审核</div>

    <JDTable
      ref="merchantTable"
      :columns="columns"
      :formConfig="formConfig"
      :pagination="pagination"
      @pagination-change="handlePaginationChange"
      @btnClick="handleTableBtnClick"
      class="merchant-table"
    >
      <template #toolBar> 商户活动审核列表 </template>
    </JDTable>

    <!-- 审核通过确认对话框 -->
    <el-dialog v-model="showApproveDialog" title="提示" width="400px">
      <p>
        <span>商户活动审核通过？</span>
      </p>
      <template #footer>
        <el-button @click="showApproveDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmApprove">确认</el-button>
      </template>
    </el-dialog>

    <!-- 驳回对话框 -->
    <el-dialog v-model="showRejectDialog" title="驳回商户活动上线申请" width="500px">
      <el-form :model="rejectForm" label-width="80px">
        <el-form-item label="驳回理由">
          <el-input
            v-model="rejectForm.reason"
            type="textarea"
            :rows="4"
            placeholder="请输入驳回理由"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showRejectDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmReject">确认</el-button>
      </template>
    </el-dialog>

    <!-- 查看驳回理由对话框 -->
    <el-dialog v-model="showViewReasonDialog" title="驳回商户活动上线申请" width="500px">
      <el-form :model="viewReasonForm" label-width="80px">
        <el-form-item label="驳回理由">
          <el-input
            v-model="viewReasonForm.reason"
            type="textarea"
            :rows="4"
            placeholder="驳回理由"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="confirmModifyReason">确认修改</el-button>
        <el-button @click="showViewReasonDialog = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, watch } from 'vue';
  import { JDTable } from 'remoteApp/JDTable';
  import { formConfig, tableColumns } from './data.config';
  import { ElMessage } from 'element-plus';
  import merchantActivityReq from '@/apis/merchantActivity';

  const searchForm = reactive({
    categoryID: '',
    subCategoryID: '',
    shopName: '',
    timeRange: [],
    name: '',
    id: '',
    examineStatus: '',
    actType: '',
    sessionType: '',
    mallID: '',
  });

  const columns = ref(tableColumns);

  const merchantList = ref<any[]>([]);
  const pagination = reactive({
    currentPage: 1,
    pageSize: 10,
    total: 0,
    pageSizes: [10, 20, 50, 100],
    layout: 'total, sizes, prev, pager, next, jumper',
  });

  const showApproveDialog = ref(false);
  const showRejectDialog = ref(false);
  const showViewReasonDialog = ref(false);

  const currentRow = ref<any>(null);
  const rejectForm = reactive({
    reason: '',
  });
  const viewReasonForm = reactive({
    reason: '',
  });

  const categoryList = ref<any[]>([]);
  const subCategoryList = ref<any[]>([]);

  const formatMerchantActivityData = (item: any) => {
    return {
      ...item,
      CategoryName: categoryList.value.find(c => c.ID === item.CategoryID)?.Name || '',
      SubCategoryName: subCategoryList.value.find(c => c.ID === item.SubCategoryID)?.Name || '',
      PlaneText:
        item.ActType === 1
          ? '即将开始'
          : item.ActType === 2
            ? '进行中'
            : item.ActType === 3
              ? '已结束'
              : '-',
      SessionTypeText: { 1: '单场次', 2: '多场次', 3: '周期场次' }[item.SessionType] || '-',
      ExamineStatusText:
        item.ExamineStatus === 0
          ? '待审核'
          : item.ExamineStatus === 1
            ? '已通过'
            : item.ExamineStatus === 2
              ? '已驳回'
              : '-',
    };
  };

  const fetchMerchantActivityList = async () => {
    try {
      const params: any = {
        MallID: searchForm.mallID ? parseInt(searchForm.mallID) : 0,
        CategoryID: searchForm.categoryID ? parseInt(searchForm.categoryID) : 0,
        SubCategoryID: searchForm.subCategoryID ? parseInt(searchForm.subCategoryID) : 0,
        ShopName: searchForm.shopName || '',
        StartTime: searchForm.timeRange?.[0] || '',
        EndTime: searchForm.timeRange?.[1] || '',
        Name: searchForm.name || '',
        ID: searchForm.id ? parseInt(searchForm.id) : 0,
        ExamineStatus:
          searchForm.examineStatus !== '' ? parseInt(searchForm.examineStatus) : undefined,
        ActType: searchForm.actType ? parseInt(searchForm.actType) : 0,
        SessionType: searchForm.sessionType ? parseInt(searchForm.sessionType) : 0,
        PageIndex: pagination.currentPage,
        PageSize: pagination.pageSize,
      };

      const res = await merchantActivityReq.getMerchantActivityList(params);
      merchantList.value = (res.list || []).map(formatMerchantActivityData);
      pagination.total = res.total || 0;
    } catch (error) {
      ElMessage.error('获取商户活动列表失败');
      console.error(error);
    }
  };

  const fetchSubCategoryList = async () => {
    if (!searchForm.categoryID) {
      subCategoryList.value = [];
      return;
    }
    try {
      subCategoryList.value = [];
    } catch (error) {
      console.error('获取二级分类失败', error);
    }
  };

  watch(
    () => searchForm.categoryID,
    () => {
      searchForm.subCategoryID = '';
      fetchSubCategoryList();
    }
  );

  const handleTableBtnClick = ({ item, row }) => {
    console.log('item', item, row);

    switch (item.key) {
      case 'approve':
        handleApprove(row);
        break;
      case 'reject':
        handleReject(row);
        break;
      case 'viewRejectReason':
        handleViewRejectReason(row);
        break;
      default:
        console.warn(`未处理的按钮类型: ${item.key}`);
    }
  };

  const handleApprove = (row: any) => {
    currentRow.value = row;
    showApproveDialog.value = true;
  };

  const handleReject = (row: any) => {
    currentRow.value = row;
    rejectForm.reason = '';
    showRejectDialog.value = true;
  };

  const handleViewRejectReason = (row: any) => {
    currentRow.value = row;
    viewReasonForm.reason = row.RejectReason || '';
    showViewReasonDialog.value = true;
  };

  const confirmApprove = async () => {
    try {
      const params = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
      };
      await merchantActivityReq.approveMerchantActivity(params);
      showApproveDialog.value = false;
      ElMessage.success('审核通过成功');
      fetchMerchantActivityList();
    } catch (error) {
      ElMessage.error('审核通过失败');
      console.error(error);
    }
  };

  const confirmReject = async () => {
    if (!rejectForm.reason.trim()) {
      ElMessage.warning('请输入驳回理由');
      return;
    }
    try {
      const params = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
        rejectReason: rejectForm.reason,
      };
      await merchantActivityReq.rejectMerchantActivity(params);
      showRejectDialog.value = false;
      ElMessage.success('驳回成功');
      fetchMerchantActivityList();
    } catch (error) {
      ElMessage.error('驳回失败');
      console.error(error);
    }
  };

  const confirmModifyReason = async () => {
    try {
      const params = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
        rejectReason: viewReasonForm.reason,
      };
      await merchantActivityReq.modifyRejectReason(params);
      showViewReasonDialog.value = false;
      ElMessage.success('修改成功');
      fetchMerchantActivityList();
    } catch (error) {
      ElMessage.error('修改失败');
      console.error(error);
    }
  };

  const handlePaginationChange = (pageInfo: any) => {
    pagination.currentPage = pageInfo.currentPage;
    pagination.pageSize = pageInfo.pageSize;
    fetchMerchantActivityList();
  };

  onMounted(() => {
    // fetchMerchantActivityList();
  });
</script>

<style lang="less">
  .merchant-list {
    .search-title {
      display: flex;
      align-items: center;
      height: 40px;
      width: 100%;
      background-color: #ebebeb;
      padding: 10px;
      border-radius: 4px;
      margin-bottom: 20px;
      font-weight: 500;
    }

    .merchant-table {
      .jd-table-tool-bar {
        display: flex;
        align-items: center;
        height: 40px;
        width: 100%;
        background-color: #ebebeb;
        padding: 10px;
        border-radius: 4px;

        .el-button {
          margin-left: 20px;
        }
      }
    }
  }
</style>
