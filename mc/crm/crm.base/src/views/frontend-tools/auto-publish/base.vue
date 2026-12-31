<template>
  <div class="container">
    <el-card class="header-card">
      <div class="header-row">
        <el-select
          v-model="selectedCustomerId"
          placeholder="请选择客户"
          filterable
          :disabled="busy || tagDialogVisible"
          style="width: 300px"
          @change="handleCustomerChange"
        >
          <el-option v-for="item in customerList" :key="item.id" :label="item.name" :value="item.id" />
        </el-select>
        <el-button type="primary" :loading="loading" :disabled="!selectedCustomerId || busy || tagDialogVisible" @click="handleStart">
          获取项目
        </el-button>
        <el-button type="warning" :loading="configUpdating" :disabled="!appList.length || busy || tagDialogVisible" @click="handleUpdateConfig">
          更新config
        </el-button>
        <el-button type="danger" :loading="deploying" :disabled="!appList.length || busy || tagDialogVisible" @click="handleDeploy">
          自动发布
        </el-button>
        <el-button
          type="success"
          :loading="tagging"
          :disabled="!selectedApps.length || busy || tagDialogVisible"
          @click="handleOpenTagDialog"
        >
          打 tag 并推送
        </el-button>
      </div>
      <el-progress v-if="loading || tagging" :percentage="progress" :format="progressFormat" style="margin-top: 12px" />
    </el-card>

    <el-card class="table-card" style="margin-top: 16px">
      <el-table
        ref="tableRef"
        :data="appList"
        border
        stripe
        style="width: 100%"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="55" :selectable="() => !busy && !tagDialogVisible" />
        <el-table-column prop="projectCode" label="项目名称" min-width="200" />
        <el-table-column prop="id" label="项目ID" width="80" />
        <el-table-column label="发布分支" min-width="250">
          <template #default="{ row }">
            <span v-if="row.branchLoading">加载中...</span>
            <span v-else-if="row.branchError" style="color: #f56c6c">获取失败</span>
            <span v-else>{{ row.branch || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="版本" width="150">
          <template #default="{ row }">
            <span v-if="row.branchLoading">加载中...</span>
            <span v-else-if="row.branchError" style="color: #f56c6c">获取失败</span>
            <span v-else>{{ row.shortCommit || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="config版本" width="150">
          <template #default="{ row }">
            <span v-if="row.configLoading">加载中...</span>
            <span v-else-if="row.configError" style="color: #f56c6c">获取失败</span>
            <span v-else>{{ row.configVersion || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="部署状态" width="120">
          <template #default="{ row }">
            <el-tag v-if="row.deployStatus" :type="getStatusType(row.deployStatus)">
              {{ row.deployStatus }}
            </el-tag>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="打 tag 结果" min-width="220">
          <template #default="{ row }">
            <el-tag v-if="row.tagStatus" :type="getStatusType(row.tagStatus)">{{ row.tagStatus }}</el-tag>
            <div v-if="row.createdTag">{{ row.createdTag }}</div>
            <div v-if="row.tagError" class="tag-error">{{ row.tagError }}</div>
            <span v-if="!row.tagStatus">-</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog
      v-model="tagDialogVisible"
      title="基于当前发布版本打 tag"
      width="720px"
      :close-on-click-modal="false"
      :close-on-press-escape="!tagging"
      :show-close="!tagging"
    >
      <p>为以下 {{ tagTargets.length }} 个项目使用同一个 tag 名称，创建后自动同步到远程仓库。</p>
      <el-input
        v-model="tagName"
        placeholder="请输入统一的自定义 tag 名称，如 release/2026-12-08"
        :disabled="tagging"
        clearable
      />
      <el-table :data="tagTargets" border style="margin-top: 16px" max-height="360">
        <el-table-column prop="projectCode" label="项目名称" min-width="180" />
        <el-table-column prop="branch" label="当前发布 tag / 分支" min-width="200" />
        <el-table-column prop="shortCommit" label="发布提交" width="130" />
      </el-table>
      <template #footer>
        <el-button :disabled="tagging" @click="tagDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="tagging" @click="handleCreateTags">创建并推送</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import {
  getCustomerList,
  getAppList,
  getDeployBranch,
  getAppConfig,
  updateAppConfig,
  deployApp,
  createAppTag,
} from './api';
import type { Customer, AppItem, AppConfig, DeployParams } from './api';
import { concurrentRun } from '@utils/concurrent';
import { getTagNameError } from './tag';

interface AppRow extends AppItem {
  branch: string;
  shortCommit: string;
  appConfig: AppConfig | null;
  configVersion: string | number;
  deployStatus: string;
  branchLoading: boolean;
  branchError: boolean;
  configLoading: boolean;
  configError: boolean;
  configUpdated?: boolean;
  configUpdateError?: boolean;
  tagStatus?: string;
  createdTag?: string;
  tagError?: string;
}

const customerList = ref<Customer[]>([]);
const selectedCustomerId = ref<number | null>(null);
const appList = ref<AppRow[]>([]);
const selectedApps = ref<AppRow[]>([]);
const tableRef = ref();
const loading = ref(false);
const configUpdating = ref(false);
const deploying = ref(false);
const tagging = ref(false);
const tagDialogVisible = ref(false);
const tagName = ref('');
const tagTargets = ref<AppRow[]>([]);
const busy = computed(() => loading.value || configUpdating.value || deploying.value || tagging.value);
const progress = ref(0);

onMounted(async () => {
  try {
    const res = await getCustomerList();
    customerList.value = res.data || [];
  } catch (e) {
    ElMessage.error('获取客户列表失败');
  }
});

async function handleStart() {
  if (!selectedCustomerId.value) return;

  loading.value = true;
  progress.value = 0;
  appList.value = [];
  selectedApps.value = [];
  tagTargets.value = [];

  try {
    const cid = selectedCustomerId.value;
    const [vueRes, htmlRes] = await Promise.all([
      getAppList(cid, 'Vue'),
      getAppList(cid, 'Html'),
    ]);
    const apps = [...(vueRes?.data || []), ...(htmlRes?.data || [])];
    appList.value = apps.map((app) => ({
      ...app,
      branch: '',
      shortCommit: '',
      appConfig: null,
      configVersion: '',
      deployStatus: '',
      branchLoading: true,
      branchError: false,
      configLoading: true,
      configError: false,
    }));

    const tasks = appList.value.map((app, index) => {
      return async () => {
        try {
          const res = await getDeployBranch(cid, app.projectCode);
          const records = res?.data || [];
          const latest = records[0];
          appList.value[index].branch = latest?.branch || '';
          appList.value[index].shortCommit = latest?.shortCommit || '';
          appList.value[index].deployStatus = latest?.status || '';
        } catch (e) {
          appList.value[index].branchError = true;
        } finally {
          appList.value[index].branchLoading = false;
        }
      };
    });

    await concurrentRun(tasks, 5, (completed, total) => {
      progress.value = Math.round((completed / total) * 50);
    });

    const configTasks = appList.value.map((app, index) => {
      return async () => {
        try {
          const res = await getAppConfig(cid, app.id);
          const configs = res?.data || [];
          appList.value[index].appConfig = configs[0] || null;
          appList.value[index].configVersion = configs[0]?.version || '无配置';
        } catch (e) {
          appList.value[index].configError = true;
        } finally {
          appList.value[index].configLoading = false;
        }
      };
    });

    await concurrentRun(configTasks, 5, (completed, total) => {
      progress.value = 50 + Math.round((completed / total) * 50);
    });

    ElMessage.success('获取完成');
  } catch (e: any) {
    ElMessage.error('操作失败：' + (e?.message || e));
  } finally {
    loading.value = false;
  }
}

function progressFormat(percentage: number) {
  return `${percentage}%`;
}

function handleSelectionChange(selection: AppRow[]) {
  selectedApps.value = selection;
}

function handleCustomerChange() {
  appList.value = [];
  selectedApps.value = [];
  tagTargets.value = [];
}

function handleOpenTagDialog() {
  if (busy.value || !selectedCustomerId.value || !selectedApps.value.length) return;
  const invalidApps = selectedApps.value.filter((app) =>
    app.branchLoading || app.branchError || !app.branch || !app.shortCommit,
  );
  if (invalidApps.length) {
    ElMessage.warning(`以下项目缺少当前发布 tag 或提交，请重新获取：${invalidApps.map((app) => app.projectCode).join('、')}`);
    return;
  }
  tagTargets.value = [...selectedApps.value];
  tagName.value = '';
  tagDialogVisible.value = true;
}

async function handleCreateTags() {
  if (tagging.value || !selectedCustomerId.value || !tagTargets.value.length) return;
  const name = tagName.value.trim();
  const error = getTagNameError(name);
  if (error) {
    ElMessage.warning(error);
    return;
  }
  if (tagTargets.value.some((app) => app.branch === name)) {
    ElMessage.warning('新 tag 名称不能与当前发布 tag 相同');
    return;
  }

  const customerId = selectedCustomerId.value;
  const targets = [...tagTargets.value];
  tagging.value = true;
  progress.value = 0;
  let successCount = 0;
  try {
    await concurrentRun(targets.map((app) => async () => {
      app.tagStatus = '进行中';
      app.createdTag = '';
      app.tagError = '';
      try {
        await createAppTag({
          projectId: app.id,
          customerId,
          tagName: name,
          commitRef: app.shortCommit,
        });
        app.tagStatus = '成功';
        app.createdTag = name;
        successCount++;
      } catch (e: any) {
        app.tagStatus = '失败';
        app.tagError = e?.message || e?.e || String(e);
      }
    }), 3, (completed, total) => {
      progress.value = Math.round((completed / total) * 100);
    });
    tagDialogVisible.value = false;
    if (successCount === targets.length) {
      ElMessage.success(`全部 ${successCount} 个项目已创建 tag ${name} 并同步到远程`);
    } else {
      ElMessage.warning(`打 tag 完成：成功 ${successCount} 个，失败 ${targets.length - successCount} 个，请查看各项目失败原因`);
    }
  } finally {
    tagging.value = false;
  }
}

function getStatusType(status: string): 'success' | 'danger' | 'warning' | 'info' {
  const map: Record<string, 'success' | 'danger' | 'warning' | 'info'> = {
    成功: 'success',
    失败: 'danger',
    进行中: 'warning',
  };
  return map[status] || 'info';
}

async function handleUpdateConfig() {
  const appsWithConfig = selectedApps.value.filter((app) => app.appConfig);
  if (!appsWithConfig.length) {
    ElMessage.warning('没有勾选可更新的config配置');
    return;
  }

  configUpdating.value = true;
  progress.value = 0;

  try {
    const tasks = appsWithConfig.map((app) => {
      return async () => {
        try {
          if (!app.appConfig) return;
          await updateAppConfig(app.appConfig);
          const index = appList.value.findIndex((item) => item.id === app.id);
          if (index !== -1 && appList.value[index].appConfig) {
            appList.value[index].appConfig!.version += 1;
            appList.value[index].configVersion = appList.value[index].appConfig!.version;
            appList.value[index].configUpdated = true;
          }
        } catch (e) {
          const index = appList.value.findIndex((item) => item.id === app.id);
          if (index !== -1) {
            appList.value[index].configUpdateError = true;
          }
        }
      };
    });

    await concurrentRun(tasks, 5, (completed, total) => {
      progress.value = Math.round((completed / total) * 100);
    });

    ElMessage.success('config更新完成');
  } catch (e: any) {
    ElMessage.error('更新失败：' + (e?.message || e));
  } finally {
    configUpdating.value = false;
  }
}

function getOnlineTimeRegion() {
  const now = new Date();
  const begin = new Date(now.getTime() + 5 * 60 * 1000);
  const end = new Date(begin.getTime() + 3 * 60 * 60 * 1000);
  const format = (d: Date) => {
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}:00`;
  };
  return {
    deployTimeWindowType: 2,
    applyOnlineBeginTime: format(begin),
    applyOnlineEndTime: format(end),
  };
}

async function handleDeploy() {
  const appsReady = selectedApps.value.filter((app) => app.branch && app.appConfig);
  if (!appsReady.length) {
    ElMessage.warning('没有勾选可发布的项目（需要有分支和config数据）');
    return;
  }
  if (!selectedCustomerId.value) return;

  deploying.value = true;
  progress.value = 0;

  try {
    const cid = selectedCustomerId.value;
    const onlineTimeRegion = getOnlineTimeRegion();

    const tasks = appsReady.map((app) => {
      return async () => {
        if (!app.appConfig) return;
        const params: DeployParams = {
          environmentType: 2,
          onlineTimeRegion,
          customerId: cid,
          projectIds: [],
          projectId: app.id,
          branch: app.branch,
          commit: app.shortCommit,
          testUser: '黎田',
          testUserID: 74,
          appConfigs: [app.appConfig],
          deployDetail: '自动发布更新',
          isPackDockerOnly: false,
        };
        await deployApp(params);
      };
    });

    await concurrentRun(tasks, 3, (completed, total) => {
      progress.value = Math.round((completed / total) * 100);
    });

    ElMessage.success('自动发布完成');
  } catch (e: any) {
    ElMessage.error('发布失败：' + (e?.message || e));
  } finally {
    deploying.value = false;
  }
}
</script>

<style scoped>
.container {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}
.header-row {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}
.tag-error {
  color: #f56c6c;
  overflow-wrap: anywhere;
}
</style>
