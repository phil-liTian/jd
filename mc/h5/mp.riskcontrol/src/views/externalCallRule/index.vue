<template>
  <div class="page-container">
    <!-- 页面标题 -->
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
      <div class="page-subtitle">调用外部风控规则维护</div>
    </div>

    <!-- 头部提示 -->
    <el-alert class="alert-top" show-icon type="primary" :closable="false">
      <template #title>
        <div class="alert-top-inner">
          <div class="alert-top-inner-title">调用外部规则冻结时，此场景下不调用外部风控能力</div>
          <div class="alert-top-inner-title">
            调用外部规则启用时，若未配置规则条件，此场景下始终调用外部风控能力
          </div>
          <div class="alert-top-inner-title">
            调用外部规则启用时，若配置了规则条件，则满足规则条件后，调用外部风控能力
          </div>
        </div>
      </template>
    </el-alert>

    <div class="page-body">
       <div class="page-search-container">
         <el-form ref="formRef" :model="searchForm" label-width="auto">
           <el-row :gutter="24">
             <el-col :span="6">
               <el-form-item label="业务场景" prop="businessScene">
                 <el-select
                   class="wd-320"
                   v-model="searchForm.businessScene"
                   placeholder="请选择业务场景"
                   clearable
                 >
                   <el-option
                     v-for="(label, value) in businessSceneMap"
                     :key="value"
                     :label="label"
                     :value="value"
                   />
                 </el-select>
               </el-form-item>
             </el-col>
             <el-col :span="6">
               <el-form-item label="状态" prop="status">
                 <el-select
                   class="wd-320"
                   v-model="searchForm.status"
                   placeholder="请选择状态"
                   clearable
                 >
                   <el-option label="启用" :value="1" />
                   <el-option label="冻结" :value="0" />
                 </el-select>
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
                appId: '4',
                permissions: [qyPermisstion.OpExternalRiskRuleEdit],
              },
            ])
          "
          type="primary"
          plain
          @click="handleAddRule"
          :icon="Plus"
        >
          新增规则
        </el-button>
      </div>
      <div class="page-table-container">
        <el-table
          :data="tableData"
          stripe
          class="risk-table"
          v-loading="loading"
          style="width: 100%; max-width: 1600px"
        >
          <el-table-column prop="businessScene" label="业务场景" min-width="200">
            <template #default="scope">
              {{ businessSceneMap[scope.row.businessScene] }}
            </template>
          </el-table-column>
          <el-table-column prop="securityLevel" label="业务安全等级" width="120">
            <template #default="scope">
              {{ securityLevelMap[scope.row.securityLevel] }}
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态" width="100">
            <template #default="scope">
              <el-tag :type="scope.row.status === 1 ? 'success' : 'danger'">
                {{ scope.row.status === 1 ? '启用' : '冻结' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createBy" label="创建人" width="180"> </el-table-column>
          <el-table-column prop="updateBy" label="更新人" width="180"> </el-table-column>
          <el-table-column prop="createTime" label="创建时间" width="180"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="180"> </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="scope">
              <el-button
                type="primary"
                link
                @click="handleEditRule(scope.row)"
                v-if="
                  checkPermission([
                    {
                      appId: '4',
                      permissions: [qyPermisstion.OpExternalRiskRuleEdit],
                    },
                  ])
                "
                >编辑</el-button
              >
              <el-button
                v-if="
                  scope.row.status === 1 &&
                  checkPermission([
                    {
                      appId: '4',
                      permissions: [qyPermisstion.OpExternalRiskRuleFreeze],
                    },
                  ])
                "
                type="primary"
                link
                @click="handleStatus(scope.row)"
              >
                冻结
              </el-button>
              <el-button
                v-if="
                  scope.row.status !== 1 &&
                  checkPermission([
                    {
                      appId: '4',
                      permissions: [qyPermisstion.OpExternalRiskRuleEnable],
                    },
                  ])
                "
                type="primary"
                link
                @click="handleStatus(scope.row)"
              >
                启用
              </el-button>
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
  </div>

  <!-- 新增/编辑外部调用规则弹窗 -->
  <CallRuleSettingDialog v-model="showDialog" :edit-data="editData" @save="handleSave" />
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted } from 'vue';
  import { type FormInstance, ElMessage, ElMessageBox } from 'element-plus';
  import Pagination from '@/components/Pagination/index.vue';
  import { Search, Plus } from '@element-plus/icons-vue';
  import CallRuleSettingDialog from './components/CallRuleSettingDialog.vue';
  import {
    getExternalCallRuleListApi,
    doExternalCallRuleCreateApi,
    doExternalCallRuleUpdateApi,
    doExternalCallRuleEnableApi,
    doExternalCallRuleDisableApi,
  } from '@/apis/risk';

  // 表格数据类型定义
  interface RiskItem {
    id: number;
    businessScene: string;
    securityLevel: string;
    ruleName: string;
    callConditions: string;
    externalAbilities: string;
    status: number;
    createBy: string;
    updateBy: string;
    createTime: string;
    updateTime: string;
  }

  enum Scene {
    LOGIN_SMS_CODE = 'LOGIN_SMS_CODE',
    LOGIN_ONE_CLICK = 'LOGIN_ONE_CLICK',
    LOGIN_SILENT = 'LOGIN_SILENT',
    REGISTER = 'REGISTER',
    TICKET_SUBMITTED = 'TICKET_SUBMITTED',
    CONFIRM_PAY_WITH_BENEFIT = 'CONFIRM_PAY_WITH_BENEFIT',
  }

  enum SecurityLevel {
    LOW = 'low',
    MEDIUM = 'medium',
    HIGH = 'high',
  }

  const businessSceneMap: Record<string, string> = {
    [Scene.LOGIN_SMS_CODE]: '登录（验证码）',
    [Scene.LOGIN_ONE_CLICK]: '登录（一键授权/联名卡）',
    [Scene.LOGIN_SILENT]: '登录（静默自动登录）',
    [Scene.REGISTER]: '注册',
    [Scene.TICKET_SUBMITTED]: '票据提交',
    [Scene.CONFIRM_PAY_WITH_BENEFIT]: '确认付款（使用权益）',
  };

  const securityLevelMap: Record<string, string> = {
    [SecurityLevel.LOW]: '低',
    [SecurityLevel.MEDIUM]: '中',
    [SecurityLevel.HIGH]: '高',
  };

  // 表单引用
  const formRef = ref<FormInstance>();

  // 搜索表单
  const searchForm = reactive({
    businessType: '',
    businessScene: '',
    status: '',
  });

  const editData = ref<RiskItem | null>(null);
  const showDialog = ref(false);

  // 分页
  const pagination = reactive({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
  });

  // 加载状态
  const loading = ref(false);

  // 表格数据
  const tableData = ref<RiskItem[]>([]);

  // 初始化
  onMounted(() => {
    handleSearch();
  });

  const getList = async () => {
    try {
      loading.value = true;
      const params = {
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
        businessType: searchForm.businessType,
        businessScene: searchForm.businessScene,
        status: searchForm.status,
      };

      const res = await getExternalCallRuleListApi(params);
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

  const doPagination = (e: any) => {
    pagination.pageIndex = e.page;
    pagination.pageSize = e.limit;
    getList();
  };

  // 编辑规则操作
  const handleEditRule = (row: RiskItem) => {
    editData.value = row;
    showDialog.value = true;
  };

  // 新增规则操作
  const handleAddRule = () => {
    editData.value = null;
    showDialog.value = true;
  };

  // 状态切换 - 启用 / 冻结
  const handleStatus = async (row: RiskItem) => {
    const targetStatus = row.status === 1 ? 0 : 1;
    const statusText = targetStatus === 1 ? '启用' : '冻结';

    await ElMessageBox.confirm(`确定要${statusText}该规则吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).catch(() => {
      throw new Error('cancel');
    });

    try {
      loading.value = true;
      const params = {
        id: row.id,
      };
      const res =
        targetStatus === 1
          ? await doExternalCallRuleEnableApi(params)
          : await doExternalCallRuleDisableApi(params);

      if (res?.bizCode === 1) {
        ElMessage.success(`规则已成功${statusText}`);
        handleSearch();
      } else {
        ElMessage.error(res?.message || `${statusText}失败`);
      }
    } catch (err) {
      console.error(err);
    } finally {
      loading.value = false;
    }
  };

  // 保存成功回调
  const handleSave = async (data: any) => {
    if (loading.value) return;
    try {
      loading.value = true;

      // 根据是否有 id 判断是新增还是更新
      const api = data.id ? doExternalCallRuleUpdateApi : doExternalCallRuleCreateApi;
      const res = await api(data);

      if (res?.bizCode === 1) {
        ElMessage.success(data.id ? '更新规则成功' : '新增规则成功');
        handleSearch();
      } else {
        ElMessage.error(res?.message || '保存失败');
      }
    } catch (error) {
      console.error('保存失败:', error);
      ElMessage.error('保存失败，请稍后重试');
    } finally {
      loading.value = false;
    }
  };
</script>

<style lang="scss">
  .alert-top {
    align-items: flex-start;
    border-radius: 0;
    .el-alert__content {
      flex: 1;
      .alert-top-inner {
        .alert-top-inner-title {
          flex: 1;
          line-height: 1.4;
          color: #000;
        }
      }
    }
  }
</style>
<style lang="scss" scoped>
  .search-form {
  }

  .risk-table {
    width: 100%;

    :deep(.el-table__cell) {
      text-align: center;
    }

    .operator-text {
      font-size: 14px;
      color: #606266;
      margin-top: 4px;
    }
  }
</style>
