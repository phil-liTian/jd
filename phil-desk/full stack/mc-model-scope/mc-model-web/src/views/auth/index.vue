<template>
  <div v-if="userStore.isSuperAdmin" class="auth-page">
    <div class="page-heading">
      <div>
        <h1>权限管理</h1>
      </div>
      <div class="heading-actions">
        <el-button :icon="Clock" @click="openHistoryDrawer">变更历史</el-button>
        <el-button type="primary" :icon="Plus" @click="openCreateDialog">添加权限</el-button>
      </div>
    </div>

    <el-card shadow="never" class="filter-card">
      <el-form inline @submit.prevent>
        <el-form-item label="用户名">
          <el-input
            v-model="usernameFilter"
            clearable
            placeholder="输入用户名关键字"
            @keyup.enter="handleQuery"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleQuery">查询</el-button>
          <el-button @click="resetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never">
      <el-table v-loading="loading" :data="records" row-key="id">
        <el-table-column prop="username" label="用户名" min-width="220" />
        <el-table-column label="读权限" width="120" align="center">
          <template #default="{ row }">
            <span
              class="permission-status"
              role="img"
              :aria-label="hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.READ) ? '已授权' : '未授权'"
            >
              {{ hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.READ) ? '✅' : '❌' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="写权限" width="120" align="center">
          <template #default="{ row }">
            <span
              class="permission-status"
              role="img"
              :aria-label="hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.WRITE) ? '已授权' : '未授权'"
            >
              {{ hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.WRITE) ? '✅' : '❌' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="导出权限" width="120" align="center">
          <template #default="{ row }">
            <span
              class="permission-status"
              role="img"
              :aria-label="hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.EXPORT) ? '已授权' : '未授权'"
            >
              {{ hasPermission(row.permissions, MODEL_SCOPE_PERMISSION.EXPORT) ? '✅' : '❌' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column prop="updator" label="更新人" min-width="140" />
        <el-table-column prop="updateTime" label="更新时间" width="180" />
        <el-table-column label="操作" fixed="right" width="150" align="center">
          <template #default="{ row }">
            <el-button link type="primary" @click="openEditDialog(row as ModelScopeAuthRecord)">编辑</el-button>
            <el-button link type="danger" @click="removeAuth(row as ModelScopeAuthRecord)">撤销</el-button>
          </template>
        </el-table-column>
        <template #empty><el-empty description="暂无权限用户" :image-size="72" /></template>
      </el-table>

      <div class="pagination-row">
        <el-pagination
          v-model:current-page="page.pageIndex"
          v-model:page-size="page.pageSize"
          :total="total"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @current-change="fetchList"
          @size-change="handleSizeChange"
        />
      </div>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="editingUsername ? '编辑权限' : '添加权限'" width="600px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="用户名" prop="usernameText">
          <el-input
            v-model="form.usernameText"
            type="textarea"
            :rows="3"
            :disabled="Boolean(editingUsername)"
            placeholder="支持多个用户名，可使用逗号、分号、空格或换行分隔"
          />
        </el-form-item>
        <el-form-item label="选择权限" prop="permissions">
          <el-checkbox-group v-model="form.permissions" class="permission-options">
            <el-checkbox border :value="MODEL_SCOPE_PERMISSION.READ">
              <span class="permission-name">读</span>
            </el-checkbox>
            <el-checkbox border :value="MODEL_SCOPE_PERMISSION.WRITE">
              <span class="permission-name">写</span>
            </el-checkbox>
            <el-checkbox border :value="MODEL_SCOPE_PERMISSION.EXPORT">
              <span class="permission-name">导出</span>
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submit">保存</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="historyVisible" title="权限变更历史" size="50%" destroy-on-close>
      <div class="history-filter">
        <el-input
          v-model="historyUsername"
          clearable
          placeholder="按目标用户名筛选"
          @keyup.enter="queryHistory"
        />
        <el-button type="primary" @click="queryHistory">查询</el-button>
        <el-button @click="resetHistory">重置</el-button>
      </div>
      <el-table v-loading="historyLoading" :data="historyRecords" row-key="id">
        <el-table-column prop="targetUsername" label="目标用户名" min-width="160" />
        <el-table-column label="操作" width="100">
          <template #default="{ row }">
            <el-tag :type="operationTagType(row.operationType)">
              {{ operationLabel(row.operationType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="权限变更" min-width="270">
          <template #default="{ row }">
            <div class="snapshot-change">
              <span>{{ snapshotLabel(row.beforeSnapshot) }}</span>
              <span class="change-arrow">→</span>
              <span>{{ snapshotLabel(row.afterSnapshot) }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="操作人" min-width="140">
          <template #default="{ row }">{{ row.operatorUsername || row.creator || '-' }}</template>
        </el-table-column>
        <el-table-column prop="createTime" label="操作时间" width="170" />
        <template #empty><el-empty description="暂无变更记录" :image-size="72" /></template>
      </el-table>
      <div class="pagination-row">
        <el-pagination
          v-model:current-page="historyPage.pageIndex"
          v-model:page-size="historyPage.pageSize"
          :total="historyTotal"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @current-change="fetchHistory"
          @size-change="handleHistorySizeChange"
        />
      </div>
    </el-drawer>
  </div>
  <el-result v-else icon="warning" title="无权访问" sub-title="仅超级管理员可以管理权限" />
</template>

<script setup lang="ts">
  import { onMounted, reactive, ref } from 'vue';
  import { Clock, Plus } from '@element-plus/icons-vue';
  import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
  import {
    MODEL_SCOPE_PERMISSION,
    deleteModelScopeAuth,
    getModelScopeAuthChangeLogPage,
    getModelScopeAuthPage,
    saveModelScopeAuth,
  } from '@/apis/auth';
  import type {
    ModelScopeAuthChangeLog,
    ModelScopeAuthRecord,
    ModelScopeAuthSnapshot,
    ModelScopePermission,
  } from '@/apis/auth';
  import { useUserStore } from '@s/modules/user';

  defineOptions({ name: 'ModelScopeAuthList' });
  definePage({ name: 'ModelScopeAuthList', path: '/auth', meta: { title: '权限管理' } });

  const userStore = useUserStore();
  const loading = ref(false);
  const saving = ref(false);
  const records = ref<ModelScopeAuthRecord[]>([]);
  const total = ref(0);
  const usernameFilter = ref('');
  const page = reactive({ pageIndex: 1, pageSize: 20 });
  const dialogVisible = ref(false);
  const editingUsername = ref('');
  const formRef = ref<FormInstance>();
  const form = reactive<{ usernameText: string; permissions: ModelScopePermission[] }>({
    usernameText: '',
    permissions: [],
  });
  const rules: FormRules = {
    usernameText: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
    permissions: [{
      validator: (_rule, value, callback) => {
        if (!editingUsername.value && (!Array.isArray(value) || value.length === 0)) {
          callback(new Error('请至少选择一个权限'));
          return;
        }
        callback();
      },
      trigger: 'change',
    }],
  };
  const historyVisible = ref(false);
  const historyLoading = ref(false);
  const historyUsername = ref('');
  const historyRecords = ref<ModelScopeAuthChangeLog[]>([]);
  const historyTotal = ref(0);
  const historyPage = reactive({ pageIndex: 1, pageSize: 20 });

  const parseUsernames = () =>
    [...new Set(form.usernameText.split(/[\s,，;；]+/).map(item => item.trim().toLowerCase()).filter(Boolean))];
  const hasPermission = (permissions: ModelScopePermission[] | undefined, permission: ModelScopePermission) =>
    permissions?.includes(permission) === true;

  const fetchList = async () => {
    if (!userStore.isSuperAdmin) return;
    loading.value = true;
    try {
      const result = await getModelScopeAuthPage({
        pageIndex: page.pageIndex,
        pageSize: page.pageSize,
        prePageIndex: 0,
        username: usernameFilter.value.trim() || undefined,
      });
      records.value = result.data ?? [];
      total.value = Number(result.totalCount ?? 0);
    } catch {
      ElMessage.error('权限列表加载失败');
    } finally {
      loading.value = false;
    }
  };

  const handleQuery = () => { page.pageIndex = 1; void fetchList(); };
  const resetQuery = () => { usernameFilter.value = ''; handleQuery(); };
  const handleSizeChange = () => { page.pageIndex = 1; void fetchList(); };
  const resetForm = () => {
    editingUsername.value = '';
    Object.assign(form, { usernameText: '', permissions: [] });
    formRef.value?.clearValidate();
  };
  const openCreateDialog = () => { resetForm(); dialogVisible.value = true; };
  const openEditDialog = (row: ModelScopeAuthRecord) => {
    editingUsername.value = row.username;
    Object.assign(form, { usernameText: row.username, permissions: [...row.permissions] });
    dialogVisible.value = true;
  };

  const submit = async () => {
    const valid = await formRef.value?.validate().catch(() => false);
    if (!valid) return;
    const usernames = parseUsernames();
    if (!usernames.length) {
      ElMessage.warning('请输入用户名');
      return;
    }
    saving.value = true;
    try {
      if (editingUsername.value && form.permissions.length === 0) {
        await deleteModelScopeAuth(usernames);
        ElMessage.success('权限已全部撤销');
      } else {
        await saveModelScopeAuth({ usernames, permissions: [...form.permissions] });
        ElMessage.success('权限已保存');
      }
      dialogVisible.value = false;
      await fetchList();
    } catch {
      ElMessage.error('权限保存失败');
    } finally {
      saving.value = false;
    }
  };

  const removeAuth = async (row: ModelScopeAuthRecord) => {
    try {
      await ElMessageBox.confirm(`确认撤销 ${row.username} 的全部权限吗？`, '撤销权限', { type: 'warning' });
      await deleteModelScopeAuth([row.username]);
      ElMessage.success('权限已撤销');
      await fetchList();
    } catch (error) {
      if (error !== 'cancel' && error !== 'close') ElMessage.error('撤销权限失败');
    }
  };

  const permissionLabel = (permission: ModelScopePermission) => ({ READ: '读', WRITE: '写', EXPORT: '导出' })[permission];
  const operationLabel = (type: number) => ({ 1: '授权', 2: '修改', 3: '撤销' })[type] ?? '未知';
  const operationTagType = (type: number) => type === 1 ? 'success' : type === 3 ? 'danger' : 'warning';
  const snapshotLabel = (snapshot?: ModelScopeAuthSnapshot) => {
    if (!snapshot?.permissions?.length) return '无权限';
    return snapshot.permissions.map(permissionLabel).join('、');
  };
  const fetchHistory = async () => {
    historyLoading.value = true;
    try {
      const result = await getModelScopeAuthChangeLogPage({
        pageIndex: historyPage.pageIndex,
        pageSize: historyPage.pageSize,
        prePageIndex: 0,
        username: historyUsername.value.trim() || undefined,
      });
      historyRecords.value = result.data ?? [];
      historyTotal.value = Number(result.totalCount ?? 0);
    } catch {
      ElMessage.error('变更历史加载失败');
    } finally {
      historyLoading.value = false;
    }
  };
  const openHistoryDrawer = () => { historyVisible.value = true; void fetchHistory(); };
  const queryHistory = () => { historyPage.pageIndex = 1; void fetchHistory(); };
  const resetHistory = () => { historyUsername.value = ''; queryHistory(); };
  const handleHistorySizeChange = () => { historyPage.pageIndex = 1; void fetchHistory(); };

  onMounted(fetchList);
</script>

<style scoped lang="scss">
  .auth-page { height: 100%; overflow: auto; padding: 24px; background: #f7f8fa; }
  .page-heading { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 20px; }
  .page-heading h1 { font-size: 24px; color: #1f2329; }
  .page-heading p { margin-top: 8px; color: #646a73; }
  .heading-actions { display: flex; gap: 8px; }
  .filter-card { margin-bottom: 16px; }
  .pagination-row { display: flex; justify-content: flex-end; margin-top: 20px; }
  .permission-status { font-size: 18px; line-height: 1; }
  .field-tip { color: #8f959e; font-size: 12px; }
  .permission-options { display: grid; width: 100%; gap: 10px; }
  .permission-options :deep(.el-checkbox) { width: 100%; height: auto; min-height: 54px; margin: 0; padding: 10px 16px; }
  .permission-options :deep(.el-checkbox__label) { display: flex; flex-direction: column; line-height: 1.5; }
  .permission-name { font-weight: 600; color: #1f2329; }
  .permission-desc { color: #8f959e; font-size: 12px; }
  .history-filter { display: flex; gap: 8px; margin-bottom: 16px; }
  .history-filter .el-input { width: 280px; }
  .snapshot-change { display: flex; align-items: center; gap: 8px; line-height: 1.5; }
  .change-arrow { color: #8f959e; }
</style>
