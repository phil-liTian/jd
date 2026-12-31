<template>
  <div v-if="pageVisible" class="page-containerr">
    <!-- 头部提示 -->
    <el-alert class="alert-top" v-if="showAlert" show-icon type="primary" :closable="false">
      <template #title>
        <div class="alert-top-inner flex">
          <div class="alert-top-inner-title">
            风险等级采用近实时计算机制，计算效率受到业务数据规模、策略规则复杂度的综合影响。在多维度数据聚合与逻辑运算过程中，等级结果输出可能存在正常的处理延迟。
          </div>
          <el-button @click="handleClose" type="primary" link>我知道了</el-button>
        </div>
      </template>
    </el-alert>

    <!-- 页面标题 -->
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>

    <div class="page-body">
      <div class="page-search-container">
        <el-form ref="formRef" :model="searchForm" label-width="auto" class="search-form">
          <el-row :gutter="24">
            <el-col :span="6">
              <el-form-item label="策略ID" prop="strategyId">
                <el-input
                  class="wd-320"
                  v-model="searchForm.strategyId"
                  placeholder="请输入策略ID"
                  clearable
                /> </el-form-item
            ></el-col>
            <el-col :span="6">
              <el-form-item label="策略名称" prop="strategyName">
                <el-input
                  class="wd-320"
                  v-model="searchForm.strategyName"
                  placeholder="请输入策略名称"
                  clearable
                /> </el-form-item
            ></el-col>
            <template v-if="appId == 4">
              <el-col :span="6">
                <el-form-item label="作用域类型" prop="scopeType">
                  <el-select
                    class="wd-320"
                    v-model="searchForm.scopeType"
                    placeholder="请选择作用域类型"
                    clearable
                  >
                    <el-option
                      v-for="(label, value) in scopeTypeMap"
                      :key="value"
                      :label="label"
                      :value="value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="作用域ID" prop="scopeId">
                  <el-input
                    class="wd-320"
                    v-model="searchForm.scopeId"
                    placeholder="请输入作用域ID"
                    clearable
                  /> </el-form-item
              ></el-col>
            </template>
            <el-col :span="6"
              ><el-form-item label="策略状态" prop="status">
                <el-select class="wd-320" v-model="searchForm.status" placeholder="请选择" clearable>
                  <el-option label="启用" :value="1" />
                  <el-option label="冻结" :value="0" />
                </el-select> </el-form-item
            ></el-col>
            <el-col :span="6">
              <el-form-item label="创建人" prop="createBy">
                <el-input
                  class="wd-320"
                  v-model="searchForm.createBy"
                  placeholder="请输入创建人"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="最新更新人" prop="updateBy">
                <el-input
                  class="wd-320"
                  v-model="searchForm.updateBy"
                  placeholder="请输入最新更新人"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="创建时间" prop="creatorDateRange">
                <div class="wd-320">
                  <el-date-picker
                    v-model="searchForm.creatorDateRange"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-time="defaultTime"
                    style="width: 100%"
                    clearable
                  />
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="最近更新时间" prop="updatorDateRange">
                <div class="wd-320">
                  <el-date-picker
                    v-model="searchForm.updatorDateRange"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-time="defaultTime"
                    style="width: 100%"
                    clearable
                  />
                </div>
              </el-form-item>
            </el-col>
          </el-row>
  
          <el-form-item label=" ">
            <el-button type="primary" @click="handleSearch" :icon="Search" plain round
              >查询</el-button
            >
            <el-button @click="handleReset" round>重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="page-operator-container">
        <el-button
          v-if="
            checkPermission([
              {
                appId: '5',
                permissions: [qyPermisstion.PrjStrategyAdd],
              },
              { appId: '4', permission: null, validate: hasPermission },
            ])
          "
          type="primary"
          plain
          @click="handleAdd"
          :icon="Plus"
          >新增</el-button
        >
      </div>
      <div class="page-table-container">
        <el-table :data="tableData" stripe v-loading="loading">
          <el-table-column prop="strategyId" label="策略ID" min-width="180" />
          <el-table-column prop="strategyName" label="策略名称" min-width="180" />
          <template v-if="appId == 4">
            <el-table-column prop="scopeType" label="作用域类型" width="160">
              <template #default="scope">
                {{ scopeTypeMap[scope.row.scopeType] }}
              </template>
            </el-table-column>
            <el-table-column prop="scopeId" label="作用域ID" width="120" />
          </template>
          <el-table-column prop="status" label="策略状态" width="120">
            <template #default="scope">
              <el-tag :type="scope.row.status === 1 ? 'success' : 'danger'">
                <span v-if="scope.row.status === 1">启用</span>
                <span v-if="scope.row.status === 0">冻结</span>
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="version" label="版本号" width="80">
            <template #default="scope">
              <el-tag type="primary">v{{ scope.row.version }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="description" label="策略描述" min-width="180" />
          <el-table-column prop="createBy" label="创建人" width="180" />
          <el-table-column prop="updateBy" label="最新更新人" width="180" />
          <el-table-column prop="createTime" label="创建时间" width="180" />
          <el-table-column prop="updateTime" label="最近更新时间" width="180" />
          <el-table-column label="操作" width="280" fixed="right">
            <template #default="scope">
              <el-button
                v-if="
                  checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjStrategyEdit],
                    },
                    { appId: '4', permission: null, validate: hasPermission },
                  ])
                "
                type="primary"
                link
                @click="handleEdit(scope.row)"
                >编辑</el-button
              >
              <el-button
                type="primary"
                link
                @click="handleStatus(scope.row)"
                v-if="
                  scope.row.status === 1 &&
                  checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjStrategyFreeze],
                    },
                    { appId: '4', permission: null, validate: hasPermission },
                  ])
                "
              >
                冻结
              </el-button>
              <el-button
                v-if="
                  scope.row.status !== 1 &&
                  checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjStrategyEnable],
                    },
                    { appId: '4', permission: null, validate: hasPermission },
                  ])
                "
                type="primary"
                link
                @click="handleStatus(scope.row)"
              >
                启用
              </el-button>
              <!-- <el-button type="primary" link @click="handleDelete(scope.row)">删除</el-button> -->
              <el-button
                v-if="
                  checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjStrategyCopy],
                    },
                    { appId: '4', permission: null, validate: hasPermission },
                  ])
                "
                type="primary"
                link
                @click="handleCopy(scope.row)"
                >复制</el-button
              >
              <el-button
                v-if="
                  checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjStrategyHitTrendView],
                    },
                    { appId: '4', permission: null, validate: hasPermission },
                  ])
                "
                type="primary"
                link
                @click="handleTrend(scope.row)"
                >命中趋势分析</el-button
              >
            </template>
          </el-table-column>
        </el-table>
        <pagination
          v-model:page="pagination.pageIndex"
          v-model:limit="pagination.pageSize"
          :total="pagination.totalCount"
          @pagination="doPagination"
        />
      </div>
    </div>

    <!-- 命中趋势分析弹框 -->
    <TrendDialog v-model="trendDialogVisible" :strategy-data="currentStrategyData" :mall-id="mallID" />
  </div>
</template>

<script setup lang="ts">
  import { Plus, Search } from '@element-plus/icons-vue';
  import Cookies from 'js-cookie';
  import TrendDialog from './components/TrendDialog.vue';
  import Pagination from '@/components/Pagination/index.vue';
  import { ref, reactive, onMounted, computed } from 'vue';
  import { useRouter, useRoute } from 'vue-router';
  import { ElMessage, ElMessageBox } from 'element-plus';
  import type { FormInstance } from 'element-plus';
  import { useUserStoreWithOut } from '@/store/modules/user';
  import {
    getStrategyListApi,
    doStrategyEnableApi,
    doStrategyDisableApi,
    doStrategyDeleteApi,
  } from '@/apis/risk';

  const router = useRouter();
  const route = useRoute();

  // 表格数据项类型定义
  interface TableItem {
    strategyId: string;
    status: number;
    strategyName: string;
    scopeType: string;
    [key: string]: any;
  }

  // 搜索表单类型定义
  interface SearchForm {
    strategyId: string;
    strategyName: string;
    status: string;
    scopeType: string;
    scopeId: string;
    createBy: string;
    updateBy: string;
    creatorDateRange: any;
    updatorDateRange: any;
  }

  // 策略类型映射
  const scopeTypeMap: Record<string, string> = {
    PLATFORM: '平台级',
    // GROUP: '集团级',
    PROJECT: '项目级',
  };

  const { appId: _appId, validateOpUserName } = useUserStoreWithOut();
  const appId = ref(_appId);
  const mallID = computed(() => (route.query.mallID as string) || '');

  // 搜索表单数据
  const searchForm = reactive<SearchForm>({
    strategyId: '',
    strategyName: '',
    status: '',
    scopeType: appId.value == 5 ? 'PROJECT' : '',
    scopeId: appId.value == 5 ? mallID.value : '',
    createBy: '',
    updateBy: '',
    creatorDateRange: [],
    updatorDateRange: [],
  });

  const loading = ref(false);
  const showAlert = ref(false);
  const pageVisible = ref(false);
  const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)]);

  // 命中趋势弹框显示状态
  const trendDialogVisible = ref(false);
  const currentStrategyData = ref<TableItem | null>(null);

  // 分页参数类型
  interface Pagination {
    pageIndex: number;
    pageSize: number;
    totalCount: number;
  }

  // 表格数据
  const tableData = ref<TableItem[]>([]);

  // 分页参数
  const pagination = reactive<Pagination>({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
  });

  // 表单引用
  const formRef = ref<FormInstance>();

  // 通过账号来控制是否可编辑
  const hasPermission = computed(() => {
    return validateOpUserName();
  });

  const getList = async () => {
    try {
      loading.value = true;

      const extarQueryTime = {
        createTimeStart: searchForm.creatorDateRange?.[0] || '',
        createTimeEnd: searchForm.creatorDateRange?.[1] || '',
        updateTimeStart: searchForm.updatorDateRange?.[0] || '',
        updateTimeEnd: searchForm.updatorDateRange?.[1] || '',
      };

      // 构造查询参数
      const params = {
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
        ...searchForm,
        ...extarQueryTime,
      };

      // 调用接口获取数据
      const res = await getStrategyListApi(params);
      if (res?.bizCode === 1 && res?.data) {
        tableData.value = res.data.data || [];
        pagination.totalCount = res.data.totalCount || 0;
      }
    } catch (error) {
      console.error('搜索失败:', error);
    } finally {
      loading.value = false;
    }
  };
  // 查询
  const handleSearch = () => {
    pagination.pageIndex = 1;
    getList();
  };

  // 新增 - 跳转到详情页
  const handleAdd = () => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/strategy/edit',
      query: {
        ...queryParams,
      },
    });
  };

  // 编辑 - 跳转到详情页并传递策略ID
  const handleEdit = (row: TableItem) => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/strategy/edit',
      query: {
        strategyId: row.strategyId,
        ...queryParams,
      },
    });
  };

  const handleCopy = (row: TableItem) => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/strategy/edit',
      query: {
        copyStrategyId: row.strategyId,
        ...queryParams,
      },
    });
  };

  const handleReset = () => {
    formRef.value?.resetFields();
    handleSearch();
  };

  // 状态切换 - 启用 / 冻结
  const handleStatus = async (row: TableItem) => {
    const targetStatus = row.status === 1 ? 0 : 1;
    const statusText = targetStatus === 1 ? '启用' : '冻结';

    // 弹出确认框
    await ElMessageBox.confirm(`确定要${statusText}该策略吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).catch(() => {
      throw new Error('cancel');
    });

    try {
      loading.value = true;
      const params = {
        strategyId: row.strategyId,
      };

      // 根据目标状态调用不同的接口
      const res =
        targetStatus === 1 ? await doStrategyEnableApi(params) : await doStrategyDisableApi(params);

      if (res?.bizCode === 1) {
        row.status = targetStatus;
        ElMessage.success(`策略已成功${statusText}`);
        // 刷新列表
        handleSearch();
      } else {
        ElMessage.error(res?.bizMsg || `${statusText}失败`);
      }
    } catch (err) {
      console.error(err);
    } finally {
      loading.value = false;
    }
  };

  // 删除
  // const handleDelete = async (row: TableItem) => {
  //   await ElMessageBox.confirm('确定要删除该策略吗？删除后无法恢复。', '警告', {
  //     confirmButtonText: '确定',
  //     cancelButtonText: '取消',
  //     type: 'warning',
  //   }).catch(() => {
  //     throw new Error('cancel');
  //   });

  //   try {
  //     loading.value = true;
  //     const res = await doStrategyDeleteApi({
  //       strategyId: row.strategyId,
  //     });

  //     if (res?.bizCode === 1) {
  //       ElMessage.success('删除成功');
  //       // 刷新列表
  //       handleSearch();
  //     } else {
  //       ElMessage.error(res?.bizMsg || '删除失败');
  //     }
  //   } catch (err) {
  //     console.error(err);
  //   } finally {
  //     loading.value = false;
  //   }
  // };

  // 命中趋势分析
  const handleTrend = (row: TableItem) => {
    currentStrategyData.value = row;
    trendDialogVisible.value = true;
  };

  const handleClose = () => {
    showAlert.value = false;
    Cookies.set('riskcontrol_has_close_strategy_tip', 'true');
  };

  // 分页大小改变
  const doPagination = (e: any) => {
    pagination.pageIndex = e.page;
    pagination.pageSize = e.limit;
    getList();
  };

  onMounted(() => {
    if (appId.value == 4 && !hasPermission.value) {
      ElMessage.error('无访问权限');
      return;
    }

    if (Cookies.get('riskcontrol_has_close_strategy_tip')) {
      showAlert.value = false;
    } else {
      showAlert.value = true;
    }

    pageVisible.value = true;

    handleSearch();
  });
</script>

<style lang="scss">
  .alert-top {
    .el-alert__content {
      flex: 1;
      .alert-top-inner {
        .alert-top-inner-title {
          flex: 1;
          color: #000;
        }
      }
    }
  }
</style>
<style lang="scss" scoped></style>
