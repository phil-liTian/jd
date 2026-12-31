<template>
  <div class="page-container">
    <!-- 页面标题 -->
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>

    <div class="page-body">
      <div class="page-search-container">
        <el-form ref="formRef" :model="searchForm" label-width="auto">
          <el-row :gutter="24">
            <el-col :span="6">
              <el-form-item label="操作人名称" prop="operator">
                <el-input
                  class="wd-320"
                  v-model="searchForm.operator"
                  placeholder="请输入操作人名称"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="操作类型" prop="operationType">
                <el-select
                  class="wd-320"
                  v-model="searchForm.operationType"
                  placeholder="请选择操作类型"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in operationTypeMap"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="操作模块" prop="operationModule">
                <el-select
                  class="wd-320"
                  v-model="searchForm.operationModule"
                  placeholder="请选择操作模块"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in operationModuleMap"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="操作时间" prop="dateRange">
                <div class="wd-320">
                  <el-date-picker
                    v-model="searchForm.dateRange"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    style="width: 100%"
                    :default-time="defaultTime"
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
      <div class="page-table-container">
        <el-table :data="tableData" stripe v-loading="loading">
          <el-table-column prop="operator" label="操作人" width="140" />
          <el-table-column prop="operationType" label="操作类型" width="160">
            <template #default="scope">
              {{ operationTypeMap[scope.row.operationType] }}
            </template>
          </el-table-column>
          <el-table-column prop="operationModule" label="操作模块" width="160">
            <template #default="scope">
              {{ operationModuleMap[scope.row.operationModule] }}
            </template>
          </el-table-column>
          <el-table-column prop="targetId" label="操作对象ID" width="140" />
          <el-table-column
            prop="operationDesc"
            label="操作描述"
            show-overflow-tooltip
            min-width="140"
          />
          <!-- <el-table-column prop="ipAddress" label="IP地址" width="140" /> -->
          <el-table-column prop="createTime" label="创建时间" width="180" />
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="scope">
              <el-button link type="primary" @click="handleDetail(scope.row)">查看明细</el-button>
              <el-button link type="primary" @click="handleCompare(scope.row)">日志对比</el-button>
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

      <!-- 日志详情弹窗 -->
      <LogDetailDialog ref="logDetailDialogRef" />

      <!-- 日志对比弹窗 -->
      <LogCompareDialog ref="logCompareDialogRef" />
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, computed } from 'vue';
  import { useRoute } from 'vue-router';
  import { type FormInstance, ElMessage } from 'element-plus';
  import Pagination from '@/components/Pagination/index.vue';
  import LogDetailDialog from './components/LogDetailDialog.vue';
  import LogCompareDialog from './components/LogCompareDialog.vue';
  import { getOperationLogQueryApi } from '@/apis/risk';
  import { useUserStoreWithOut } from '@/store/modules/user';
  import { Search } from '@element-plus/icons-vue';

  const route = useRoute();

  const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)]);
  const { appId: _appId } = useUserStoreWithOut();
  const appId = ref(_appId);
  const mallID = computed(() => (route.query.mallID as string) || '');

  // 操作类型映射
  const operationTypeMap: Record<string, string> = {
    CREATE: '创建',
    UPDATE: '更新',
    DELETE: '删除',
    EXPORT: '导出',
  };

  // 运营层才显示外部调用规则
  const extendsMap = appId.value == 4 ? { EXTERNAL_CALL_RULE: '外部调用规则' } : {};

  // 操作模块映射
  const operationModuleMap: Record<string, string> = {
    STRATEGY: '策略',
    PROJECT_CONFIG: '项目基础配置',
    ...extendsMap,
    // DISPOSITION_RESULT: '处置结果',
    // RULE_GROUP: '规则组',
    // USER_PROFILE: '用户画像',
  };

  // 表单引用
  const formRef = ref<FormInstance>();
  const logDetailDialogRef = ref();
  const logCompareDialogRef = ref();

  // 搜索表单
  const searchForm = reactive({
    id: '',
    scopeId: appId.value == 5 ? mallID.value : '',
    operator: '',
    operationType: '',
    operationModule: '',
    dateRange: [] as string[],
  });

  // 分页
  const pagination = reactive({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
  });

  // 加载状态
  const loading = ref(false);

  // 表格数据
  const tableData = ref([]);

  // 初始化
  onMounted(() => {
    handleSearch();
  });

  const getList = async () => {
    try {
      loading.value = true;

      const params: any = {};
      const { dateRange, ...queryData } = searchForm;
      if (dateRange?.length > 0) {
        params.startTime = dateRange[0];
        params.endTime = dateRange[1];
      }

      const res = await getOperationLogQueryApi({
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
        ...params,
        ...queryData,
      });
      if (res?.bizCode === 1 && res?.data) {
        tableData.value = res.data.data || [];
        pagination.totalCount = res.data.totalCount || 0;
      }
    } catch (error) {
      console.error('查询失败:', error);
      ElMessage.error('查询失败，请稍后重试');
    } finally {
      loading.value = false;
    }
  };

  // 查询
  const handleSearch = () => {
    pagination.pageIndex = 1;
    getList();
  };

  // 重置
  const handleReset = () => {
    formRef.value?.resetFields();
    handleSearch();
  };

  // 分页 - 页码改变
  const doPagination = (e: any) => {
    pagination.pageIndex = e.page;
    pagination.pageSize = e.limit;
    getList();
  };

  // 查看明细
  const handleDetail = row => {
    logDetailDialogRef.value?.show(row);
  };

  // 日志对比
  const handleCompare = async row => {
    logCompareDialogRef.value?.show(row);
  };
</script>

<style lang="scss" scoped></style>
