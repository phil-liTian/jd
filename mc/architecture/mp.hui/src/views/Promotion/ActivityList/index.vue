<template>
  <div class="promotion-management">
    <div class="header-actions">
      <el-button v-if="hasEditPermission" type="primary" @click="handleAddActivity"
        >新增活动</el-button
      >
      <el-button v-if="hasSignFieldPermission" type="primary" @click="handleRegistrationFieldConfig"
        >报名字段配置</el-button
      >
      <el-button
        v-if="hasActivityBonusScalerEditPermission"
        type="primary"
        @click="showBonusScalerDialog = true"
        >积分金额换算比例配置</el-button
      >
      <el-button
        v-if="hasMerchantReviewPermission"
        type="primary"
        @click="handleMerchantActivityReview"
        >商户活动审核</el-button
      >
    </div>
    <div class="search-title">查询</div>
    <JDTable
      ref="activityTable"
      :columns="columns"
      :formConfig="formConfig"
      :pagination="pagination"
      :api="promotionReq.getPromotionList"
      @pagination-change="handlePaginationChange"
      @btnClick="handleTableBtnClick"
      class="activity-table"
    >
      <template #toolBar>
        活动列表 <el-button @click="handleExport">导出</el-button>
      </template>
    </JDTable>

    <el-dialog v-model="showEnableDialog" title="提示" width="400px">
      <p>
        <span>确认要启用</span><span style="color: red">{{ currentRow?.Name }}</span
        ><span>吗？</span>
      </p>
      <template #footer>
        <el-button @click="showEnableDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmEnable">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showDisableDialog" title="提示" width="400px">
      <p>
        <span>确认要禁用</span><span style="color: red">{{ currentRow?.Name }}</span
        ><span>吗？</span>
      </p>
      <template #footer>
        <el-button @click="showDisableDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmDisable">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showDeleteDialog" title="提示" width="400px">
      <p>
        <span>确认要删除</span><span style="color: red">{{ currentRow?.Name }}</span
        ><span>吗？</span>
      </p>
      <template #footer>
        <el-button @click="showDeleteDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmDelete">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showRankDialog" title="修改排序权重" width="500px">
      <el-form :model="rankForm" label-width="120px">
        <el-form-item label="排序权重">
          <el-input v-model="rankForm.rank" style="width: 90px" maxlength="5" placeholder="" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showRankDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmEditRank">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showBonusScalerDialog" title="积分金额换算比例" width="500px">
      <el-form :model="bonusScalerForm" label-width="120px">
        <el-form-item label="">
          <div style="display: flex; align-items: center; gap: 10px">
            <el-input
              v-model="bonusScalerForm.bonusScaler"
              style="width: 90px"
              maxlength="6"
              placeholder=""
            />
            <span>积分可抵现</span>
            <el-input
              v-model="bonusScalerForm.amountScaler"
              style="width: 90px"
              maxlength="8"
              placeholder=""
            />
            <span>元</span>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showBonusScalerDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmBonusScaler">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showOldActivityTips" title="旧版本活动编辑提示" width="400px">
      <p>该活动版本过旧,继续编辑可能导致数据异常,建议创建新的活动</p>
      <template #footer>
        <el-button type="primary" @click="continueEdit">继续</el-button>
        <el-button @click="showOldActivityTips = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, watch } from 'vue';
  import { JDTable } from 'remoteApp/JDTable';
  import { formConfig, tableColumns } from './data.config.tsx';
  import { ElMessage } from 'element-plus';
  import promotionReq, {
    type PromotionListQuery,
    type PromotionItem,
    type ChangeRankParams,
    type ChangeStatusParams,
    type BonusScalerParams,
  } from '@/apis/promotion/index';
  import checkPermission from '@/utils/checkPermission';

  const hasEditPermission = checkPermission(['PromotionEdit', 'DiscountEdit']);
  const hasSignFieldPermission = checkPermission(['PromotionSignFieldList']);
  const hasActivityBonusScalerEditPermission = checkPermission(['ActivityBonusScalerEdit']);
  const hasMerchantReviewPermission = checkPermission(['MerchantReview']);

  const searchForm = reactive({
    categoryID: '',
    subCategoryID: '',
    notShowInList: '',
    timeRange: [],
    name: '',
    id: '',
    status: '',
    plane: '',
    sessionType: '',
  });

  const columns = ref(tableColumns);

  const activityList = ref<(PromotionItem & { [key: string]: any })[]>([]);
  const pagination = reactive({
    currentPage: 1,
    pageSize: 10,
    total: 0,
    pageSizes: [10, 20, 50, 100],
    layout: 'total, sizes, prev, pager, next, jumper',
  });

  const showEnableDialog = ref(false);
  const showDisableDialog = ref(false);
  const showDeleteDialog = ref(false);
  const showRankDialog = ref(false);
  const showBonusScalerDialog = ref(false);
  const showOldActivityTips = ref(false);

  const currentRow = ref<any>(null);
  const rankForm = reactive({
    rank: '0',
  });
  const bonusScalerForm = reactive({
    bonusScaler: '',
    amountScaler: '',
  });

  const categoryList = ref<any[]>([]);
  const subCategoryList = ref<any[]>([]);

  const formatActivityData = (item: PromotionItem) => {
    return {
      ...item,
      CategoryName: categoryList.value.find(c => c.ID === item.CategoryID)?.Name || '',
      SubCategoryName: subCategoryList.value.find(c => c.ID === item.SubCategoryID)?.Name || '',
      NotShowInListText: item.NotShowInList ? '隐藏' : '展示',
      PlaneText: item.Plane === 0 ? '即将开始' : item.Plane === 1 ? '进行中' : '已结束',
      TimeRange: `${item.StartTime}<br>${item.EndTime}`,
      DisplayTime:
        item.ShowStartTime && item.ShowEndTime
          ? `${item.ShowStartTime}<br>${item.ShowEndTime}`
          : '-',
      NeedSignupText: item.NeedSignup ? '是' : '否',
      SessionTypeText: { 1: '单场次', 2: '多场次', 3: '周期场次' }[item.SessionType] || '-',
      NeedAuditText: item.NeedAudit ? '是' : '否',
      StatusText: item.Status === 1 ? '正常' : item.Status === 2 ? '禁用' : '草稿',
    };
  };

  const fetchActivityList = async () => {
    try {
      const params: PromotionListQuery = {
        usedForType: 1,
        MallId: 1,
        pageIndex: pagination.currentPage,
        pageSize: pagination.pageSize,
        Name: searchForm.name || undefined,
        ID: searchForm.id ? parseInt(searchForm.id) : undefined,
        CategoryID: searchForm.categoryID ? parseInt(searchForm.categoryID) : undefined,
        SubCategoryID: searchForm.subCategoryID ? parseInt(searchForm.subCategoryID) : undefined,
        NotShowInList:
          searchForm.notShowInList === 'true'
            ? true
            : searchForm.notShowInList === 'false'
              ? false
              : undefined,
        Status: searchForm.status ? parseInt(searchForm.status) : undefined,
        Plane: searchForm.plane ? parseInt(searchForm.plane) : undefined,
        SessionType: searchForm.sessionType ? parseInt(searchForm.sessionType) : undefined,
        StartTime: searchForm.timeRange?.[0],
        EndTime: searchForm.timeRange?.[1],
      };

      const res = await promotionReq.getPromotionList(params);
      activityList.value = (res.list || []).map(formatActivityData);
      pagination.total = res.total || 0;
    } catch (error) {
      ElMessage.error('获取活动列表失败');
      console.error(error);
    }
  };

  const fetchSubCategoryList = async () => {
    if (!searchForm.categoryID) {
      subCategoryList.value = [];
      return;
    }
    try {
      const res = await promotionReq.getPromotionCategoryBySubID(
        0,
        parseInt(searchForm.categoryID),
        1
      );
      subCategoryList.value = res.list || [];
    } catch (error) {
      console.error('获取二级分类失败', error);
    }
  };

  const exportActivityList = async () => {
    try {
      const params: PromotionListQuery = {
        usedForType: 1,
        MallId: 0,
        pageIndex: 1,
        pageSize: 10000,
        Name: searchForm.name || undefined,
        ID: searchForm.id ? parseInt(searchForm.id) : undefined,
        CategoryID: searchForm.categoryID ? parseInt(searchForm.categoryID) : undefined,
        SubCategoryID: searchForm.subCategoryID ? parseInt(searchForm.subCategoryID) : undefined,
        NotShowInList:
          searchForm.notShowInList === 'true'
            ? true
            : searchForm.notShowInList === 'false'
              ? false
              : undefined,
        Status: searchForm.status ? parseInt(searchForm.status) : undefined,
        Plane: searchForm.plane ? parseInt(searchForm.plane) : undefined,
        SessionType: searchForm.sessionType ? parseInt(searchForm.sessionType) : undefined,
        StartTime: searchForm.timeRange?.[0],
        EndTime: searchForm.timeRange?.[1],
      };

      const res = await promotionReq.exportActivityList(params, 0);
      if (res.success) {
        ElMessage.success('导出成功');
      } else {
        ElMessage.error(res.mess || '导出失败');
      }
    } catch (error) {
      ElMessage.error('导出失败');
      console.error(error);
    }
  };

  watch(
    () => searchForm.categoryID,
    () => {
      searchForm.subCategoryID = '';
      // fetchSubCategoryList();
    }
  );

  const handleAddActivity = () => {
    console.log('新增活动');
  };

  const handleRegistrationFieldConfig = () => {
    console.log('报名字段配置');
  };

  const handleMerchantActivityReview = () => {
    console.log('商户活动审核');
  };

  const handleExport = () => {
    exportActivityList();
  };

  const handleTableBtnClick = ({ item, row }) => {
    console.log('item', item, row);
    
    // 根据按钮的key执行对应的操作
    switch (item.key) {
      case 'edit':
        handleEdit(row);
        break;
      case 'copy':
        handleCopyActivity(row);
        break;
      case 'viewOrders':
        handleViewOrders(row);
        break;
      case 'editRank':
        handleEditRank(row);
        break;
      case 'delete':
        handleDelete(row);
        break;
      case 'toggleStatus':
        handleToggleStatus(row);
        break;
      default:
        console.warn(`未处理的按钮类型: ${item.key}`);
    }
  }

  const handleToggleStatus = (row: any) => {
    currentRow.value = row;
    if (row.Status === 1) {
      showDisableDialog.value = true;
    } else {
      showEnableDialog.value = true;
    }
  };

  const handleEdit = (row: any) => {
    currentRow.value = row;
    showOldActivityTips.value = true;
  };

  const handleEditRank = (row: any) => {
    currentRow.value = row;
    rankForm.rank = String(row.Rank || 0);
    showRankDialog.value = true;
  };

  const handleDelete = (row: any) => {
    currentRow.value = row;
    showDeleteDialog.value = true;
  };

  const handleCopyActivity = (row: any) => {
    console.log('复制记录', row);
  };

  const handleViewOrders = (row: any) => {
    console.log('查看订单', row);
  };

  const confirmEnable = async () => {
    try {
      const params: ChangeStatusParams = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
      };
      await promotionReq.changeEnabledStatus(params);
      showEnableDialog.value = false;
      ElMessage.success('启用成功');
      fetchActivityList();
    } catch (error) {
      ElMessage.error('启用失败');
      console.error(error);
    }
  };

  const confirmDisable = async () => {
    try {
      const params: ChangeStatusParams = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
      };
      await promotionReq.changeDisabledStatus(params);
      showDisableDialog.value = false;
      ElMessage.success('禁用成功');
      fetchActivityList();
    } catch (error) {
      ElMessage.error('禁用失败');
      console.error(error);
    }
  };

  const confirmDelete = async () => {
    try {
      const params: ChangeStatusParams = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
      };
      await promotionReq.deletePromotion(params);
      showDeleteDialog.value = false;
      ElMessage.success('删除成功');
      fetchActivityList();
    } catch (error) {
      ElMessage.error('删除失败');
      console.error(error);
    }
  };

  const confirmEditRank = async () => {
    try {
      const params: ChangeRankParams = {
        id: currentRow.value.ID,
        rank: parseInt(rankForm.rank) || 0,
      };
      await promotionReq.changeRank(params);
      showRankDialog.value = false;
      ElMessage.success('修改权重成功');
      fetchActivityList();
    } catch (error) {
      ElMessage.error('修改权重失败');
      console.error(error);
    }
  };

  const confirmBonusScaler = async () => {
    try {
      const params: BonusScalerParams = {
        mallId: 0,
        scaler: parseInt(bonusScalerForm.bonusScaler) || 0,
        amount: parseInt(bonusScalerForm.amountScaler) || 0,
      };
      await promotionReq.bonusScalerEdit(params);
      showBonusScalerDialog.value = false;
      ElMessage.success('配置成功');
    } catch (error) {
      ElMessage.error('配置失败');
      console.error(error);
    }
  };

  const continueEdit = () => {
    showOldActivityTips.value = false;
    console.log('继续编辑', currentRow.value);
  };

  const handlePaginationChange = (pageInfo: any) => {
    pagination.currentPage = pageInfo.currentPage;
    pagination.pageSize = pageInfo.pageSize;
    fetchActivityList();
  };

  onMounted(() => {
    // fetchActivityList();
  });
</script>

<style lang="less">
  .promotion-management {
    .header-actions {
      margin-bottom: 20px;
      display: flex;
      gap: 10px;
    }

    .search-title {
      display: flex;
      align-items: center;
      height: 40px;
      width: 100%;
      background-color: #ebebeb;
      padding: 10px;
      border-radius: 4px;
      margin-bottom: 20px;
    }

    .jd-table {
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
