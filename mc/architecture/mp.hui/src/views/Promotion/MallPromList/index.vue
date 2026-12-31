<template>
  <div class="promotion-management">
    <div class="header-actions">
      <el-button v-if="hasEditPermission" type="primary" @click="handleAddPromotion"
        >新增优惠</el-button
      >
    </div>

    <JDTable
      ref="promotionTable"
      :data="promotionList"
      :columns="columns"
      :formConfig="formConfig"
      :pagination="pagination"
      @pagination-change="handlePaginationChange"
      class="promotion-table"
    >
      <template #operation="{ row }">
        <el-button type="text" size="small" @click="handleToggleStatus(row)">
          {{ row.Status === 1 ? '禁用' : '启用' }}
        </el-button>
        <el-button type="text" size="small" @click="handleEdit(row)">编辑</el-button>
        <el-button type="text" size="small" @click="handleEditRank(row)">修改权重</el-button>
        <el-button type="text" size="small" @click="handleDelete(row)">删除</el-button>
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

    <el-dialog v-model="showOldActivityTips" title="旧版本活动编辑提示" width="400px">
      <p>该活动版本过旧，继续编辑可能导致数据异常，建议创建新的活动</p>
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
  import { formConfig } from './data.config';
  import { ElMessage } from 'element-plus';
  import promotionReq, {
    type PromotionListQuery,
    type PromotionItem,
    type ChangeRankParams,
    type ChangeStatusParams,
  } from '@/apis/promotion/index';
  import checkPermission from '@/utils/checkPermission';

  const hasEditPermission = checkPermission(['PromotionEdit', 'DiscountEdit']);

  const searchForm = reactive({
    categoryID: '',
    subCategoryID: '',
    notShowInList: '',
    timeRange: [],
    name: '',
    id: '',
    status: '',
    plane: '',
  });

  const columns = ref([
    { prop: 'ID', label: '优惠ID', width: 100 },
    { prop: 'Name', label: '优惠名称', minWidth: 150 },
    { prop: 'CategoryName', label: '一级分类', width: 120 },
    { prop: 'SubCategoryName', label: '二级分类', width: 120 },
    { prop: 'NotShowInListText', label: '列表展示', width: 100 },
    { prop: 'PlaneText', label: '优惠阶段', width: 100 },
    { prop: 'Rank', label: '排序权重', width: 100 },
    { prop: 'TimeRange', label: '优惠时间', width: 180 },
    { prop: 'UpdateTime', label: '最后修改', width: 160 },
    { prop: 'StatusText', label: '状态', width: 80 },
    { prop: 'operation', label: '操作', width: 280, slot: 'operation' },
  ]);

  const promotionList = ref<(PromotionItem & { [key: string]: any })[]>([]);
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
  const showOldActivityTips = ref(false);

  const currentRow = ref<any>(null);
  const rankForm = reactive({
    rank: '0',
  });

  const categoryList = ref<any[]>([]);
  const subCategoryList = ref<any[]>([]);

  const formatPromotionData = (item: PromotionItem) => {
    return {
      ...item,
      CategoryName: categoryList.value.find(c => c.ID === item.CategoryID)?.Name || '',
      SubCategoryName: subCategoryList.value.find(c => c.ID === item.SubCategoryID)?.Name || '',
      NotShowInListText: item.NotShowInList ? '隐藏' : '展示',
      PlaneText: item.Plane === 0 ? '即将开始' : item.Plane === 1 ? '进行中' : '已结束',
      TimeRange: `${item.StartTime}<br>${item.EndTime}`,
      StatusText: item.Status === 1 ? '正常' : item.Status === 2 ? '禁用' : '草稿',
    };
  };

  const fetchPromotionList = async () => {
    try {
      const params: PromotionListQuery = {
        usedForType: 2,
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
        StartTime: searchForm.timeRange?.[0],
        EndTime: searchForm.timeRange?.[1],
      };

      // const res = await promotionReq.getPromotionList(params);
      // promotionList.value = (res.list || []).map(formatPromotionData);
      // pagination.total = res.total || 0;
    } catch (error) {
      ElMessage.error('获取优惠列表失败');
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
        2
      );
      subCategoryList.value = res.list || [];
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

  const handleAddPromotion = () => {
    console.log('新增优惠');
  };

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

  const confirmEnable = async () => {
    try {
      const params: ChangeStatusParams = {
        id: currentRow.value.ID,
        mallID: currentRow.value.MallID,
      };
      await promotionReq.changeEnabledStatus(params);
      showEnableDialog.value = false;
      ElMessage.success('启用成功');
      fetchPromotionList();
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
      fetchPromotionList();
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
      fetchPromotionList();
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
      fetchPromotionList();
    } catch (error) {
      ElMessage.error('修改权重失败');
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
    fetchPromotionList();
  };

  onMounted(() => {
    fetchPromotionList();
  });
</script>

<style scoped lang="less">
  .promotion-management {
    .header-actions {
      margin-bottom: 20px;
      display: flex;
      gap: 10px;
    }

    .promotion-table {
      background: #fff;
      border-radius: 4px;
    }
  }
</style>
