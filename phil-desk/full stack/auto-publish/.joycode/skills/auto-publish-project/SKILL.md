---
name: auto-publish-project
description: |
  创建一个基于 Vite + Vue3 + Element Plus 的自动发布系统前端项目。该项目用于批量获取客户的项目列表及最新部署分支信息。触发场景：用户提到"自动发布项目"、"创建发布系统"、"批量获取分支"、"发布管理页面"、"部署管理工具"等。只要涉及到 midendpub 发布系统相关的前端页面开发，都应使用此 skill。
---

# 自动发布系统前端项目

## 概述

创建一个 Vite + Vue3 + Element Plus 项目，用于：

1. 获取客户列表并通过下拉框选择
2. 获取选中客户的所有项目列表
3. 批量并发获取每个项目的最新部署分支信息

## 项目初始化

使用 Vite 创建 Vue3 项目：

```bash
npm create vite@latest auto-publish -- --template vue
cd auto-publish
npm install
npm install element-plus axios
```

## 项目结构

```
auto-publish/
├── index.html
├── vite.config.js
├── package.json
├── src/
│   ├── main.js
│   ├── App.vue
│   ├── api/
│   │   └── index.js          # 接口封装
│   └── utils/
│       └── concurrent.js     # 并发控制工具
```

## vite.config.js 配置

必须配置代理，将 `/api` 请求代理到发布系统后端：

```javascript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'https://midendpub.mallcoo.cn',
        changeOrigin: true,
      },
    },
  },
})
```

## main.js 配置

```javascript
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import App from './App.vue'

const app = createApp(App)
app.use(ElementPlus, { locale: zhCn })
app.mount('#app')
```

## 接口封装 (src/api/index.js)

接口响应结构统一为 `{ d: { data: [] } }`，通过响应拦截器统一解包：

```javascript
import axios from 'axios'

const request = axios.create({
  baseURL: '/api',
  timeout: 30000,
})

// 响应拦截器：统一解包 { d: { data: [] } } 结构
request.interceptors.response.use(
  (response) => {
    return response.data?.d ?? response.data
  },
  (error) => {
    return Promise.reject(error)
  },
)

// 获取客户列表
export function getCustomerList() {
  return request.get('/customer', {
    params: { pageSize: 1000 },
  })
}

// 获取客户的项目列表
export function getAppList(customerId, vsVersion = 'Vue') {
  return request.get('/app', {
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 50,
      customerId,
      vsVersion,
    },
  })
}

// 获取项目的最新部署分支
export function getDeployBranch(customerId, keyword) {
  return request.get('/deployapply', {
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 10,
      customerId,
      keyword,
    },
  })
}

// 获取项目的appconfig配置
export function getAppConfig(customerId, projectId) {
  return request.get('/appconfig', {
    params: {
      customerId,
      projectId,
      forDeploy: true,
      pageSize: 0,
    },
  })
}

// 更新项目的appconfig配置
export function updateAppConfig(data) {
  return request.post('/appconfig', data)
}

// 自动发布项目
export function deployApp(data) {
  return request.post('/deployapply', data)
}
```

## 并发控制工具 (src/utils/concurrent.js)

控制并发数为 5，避免接口过载：

```javascript
/**
 * 并发控制器
 * @param {Array} tasks - 任务函数数组，每个元素是返回 Promise 的函数
 * @param {number} limit - 最大并发数
 * @param {Function} onProgress - 进度回调 (completed, total)
 * @returns {Promise<Array>} 所有任务结果
 */
export async function concurrentRun(tasks, limit = 5, onProgress) {
  const results = new Array(tasks.length)
  let currentIndex = 0
  let completedCount = 0

  async function runNext() {
    while (currentIndex < tasks.length) {
      const index = currentIndex++
      try {
        results[index] = await tasks[index]()
      } catch (error) {
        results[index] = { error }
      }
      completedCount++
      onProgress?.(completedCount, tasks.length)
    }
  }

  const workers = Array.from({ length: Math.min(limit, tasks.length) }, () => runNext())
  await Promise.all(workers)
  return results
}
```

## App.vue 核心逻辑

```vue
<template>
  <div class="container">
    <el-card class="header-card">
      <div class="header-row">
        <el-select v-model="selectedCustomerId" placeholder="请选择客户" filterable style="width: 300px">
          <el-option v-for="item in customerList" :key="item.id" :label="item.name" :value="item.id" />
        </el-select>
        <el-button type="primary" :loading="loading" :disabled="!selectedCustomerId" @click="handleStart"> 获取项目 </el-button>
        <el-button type="warning" :loading="configUpdating" :disabled="!appList.length" @click="handleUpdateConfig"> 更新config </el-button>
        <el-button type="danger" :loading="deploying" :disabled="!appList.length" @click="handleDeploy"> 自动发布 </el-button>
      </div>
      <el-progress v-if="loading" :percentage="progress" :format="progressFormat" style="margin-top: 12px" />
    </el-card>

    <el-card class="table-card" style="margin-top: 16px">
      <el-table ref="tableRef" :data="appList" border stripe style="width: 100%" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="projectCode" label="项目名称" min-width="200" />
        <el-table-column prop="id" label="项目ID" width="80" />
        <el-table-column label="发布分支" min-width="250">
          <template #default="{ row }">
            <span v-if="row.branchLoading">加载中...</span>
            <span v-else-if="row.branchError" style="color: #f56c6c"> 获取失败 </span>
            <span v-else>{{ row.branch || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="版本" width="150">
          <template #default="{ row }">
            <span v-if="row.branchLoading">加载中...</span>
            <span v-else-if="row.branchError" style="color: #f56c6c"> 获取��败 </span>
            <span v-else>{{ row.shortCommit || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="config版本" width="150">
          <template #default="{ row }">
            <span v-if="row.configLoading">加载中...</span>
            <span v-else-if="row.configError" style="color: #f56c6c"> 获取失败 </span>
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
      </el-table>
    </el-card>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getCustomerList, getAppList, getDeployBranch, getAppConfig, updateAppConfig, deployApp } from './api'
import { concurrentRun } from './utils/concurrent'

const customerList = ref([])
const selectedCustomerId = ref(null)
const appList = ref([])
const selectedApps = ref([])
const tableRef = ref(null)
const loading = ref(false)
const configUpdating = ref(false)
const deploying = ref(false)
const progress = ref(0)

onMounted(async () => {
  try {
    const res = await getCustomerList()
    customerList.value = res.data || []
  } catch (e) {
    ElMessage.error('获取客户列表失败')
  }
})

async function handleStart() {
  if (!selectedCustomerId.value) return

  loading.value = true
  progress.value = 0
  appList.value = []

  try {
    // 第二步：获取项目列表（Vue + Html 拼接）
    const [vueRes, htmlRes] = await Promise.all([getAppList(selectedCustomerId.value, 'Vue'), getAppList(selectedCustomerId.value, 'Html')])
    const apps = [...(vueRes.data || []), ...(htmlRes.data || [])]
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
    }))

    // 第三步：并发获取每个项目的最新分支，并发限制为5
    const tasks = appList.value.map((app, index) => {
      return async () => {
        try {
          const res = await getDeployBranch(selectedCustomerId.value, app.projectCode)
          const records = res.data || []
          const latest = records[0]
          appList.value[index].branch = latest?.branch || '无记录'
          appList.value[index].shortCommit = latest?.shortCommit || ''
          appList.value[index].deployStatus = latest?.status || ''
        } catch (e) {
          appList.value[index].branchError = true
        } finally {
          appList.value[index].branchLoading = false
        }
      }
    })

    await concurrentRun(tasks, 5, (completed, total) => {
      progress.value = Math.round((completed / total) * 50)
    })

    // 第四步：并发获取每个项目的appconfig配置，并发限制为5
    const configTasks = appList.value.map((app, index) => {
      return async () => {
        try {
          const res = await getAppConfig(selectedCustomerId.value, app.id)
          const configs = res.data || []
          appList.value[index].appConfig = configs[0] || null
          appList.value[index].configVersion = configs[0]?.version || '无配置'
        } catch (e) {
          appList.value[index].configError = true
        } finally {
          appList.value[index].configLoading = false
        }
      }
    })

    await concurrentRun(configTasks, 5, (completed, total) => {
      progress.value = 50 + Math.round((completed / total) * 50)
    })

    ElMessage.success('获取完成')
  } catch (e) {
    ElMessage.error('操作失败：' + e.message)
  } finally {
    loading.value = false
  }
}

function progressFormat(percentage) {
  return `${percentage}%`
}

function handleSelectionChange(selection) {
  selectedApps.value = selection
}

function getStatusType(status) {
  const map = { 成功: 'success', 失败: 'danger', 进行中: 'warning' }
  return map[status] || 'info'
}

async function handleUpdateConfig() {
  const appsWithConfig = selectedApps.value.filter((app) => app.appConfig)
  if (!appsWithConfig.length) {
    ElMessage.warning('没有勾选可更新的config配置')
    return
  }

  configUpdating.value = true
  progress.value = 0

  try {
    const tasks = appsWithConfig.map((app, i) => {
      return async () => {
        try {
          await updateAppConfig(app.appConfig)
          // 找到在appList中的原始索引
          const index = appList.value.findIndex((item) => item.id === app.id)
          if (index !== -1) {
            appList.value[index].appConfig.version += 1
            appList.value[index].configVersion = appList.value[index].appConfig.version
            appList.value[index].configUpdated = true
          }
        } catch (e) {
          const index = appList.value.findIndex((item) => item.id === app.id)
          if (index !== -1) {
            appList.value[index].configUpdateError = true
          }
        }
      }
    })

    await concurrentRun(tasks, 5, (completed, total) => {
      progress.value = Math.round((completed / total) * 100)
    })

    ElMessage.success('config更新完成')
  } catch (e) {
    ElMessage.error('更新失败：' + e.message)
  } finally {
    configUpdating.value = false
  }
}

// 根据当前时间计算发布时间窗口
function getOnlineTimeRegion() {
  const now = new Date()
  const begin = new Date(now.getTime() + 5 * 60 * 1000) // 当前时间+5分钟
  const end = new Date(begin.getTime() + 3 * 60 * 60 * 1000) // 开始时间+3小时
  const format = (d) => {
    const pad = (n) => String(n).padStart(2, '0')
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}:00`
  }
  return {
    deployTimeWindowType: 2,
    applyOnlineBeginTime: format(begin),
    applyOnlineEndTime: format(end),
  }
}

async function handleDeploy() {
  const appsReady = selectedApps.value.filter((app) => app.branch && app.appConfig)
  if (!appsReady.length) {
    ElMessage.warning('没有勾选可发布的项目（需要有分支和config数据）')
    return
  }

  deploying.value = true
  progress.value = 0

  try {
    const onlineTimeRegion = getOnlineTimeRegion()

    const tasks = appsReady.map((app) => {
      return async () => {
        const params = {
          environmentType: 2,
          onlineTimeRegion,
          customerId: selectedCustomerId.value,
          projectIds: [],
          projectId: app.id,
          branch: app.branch,
          commit: app.shortCommit,
          testUser: '李洋洋',
          testUserID: 74,
          appConfigs: [app.appConfig],
          deployDetail: '自动发布更新',
          isPackDockerOnly: false,
        }
        await deployApp(params)
      }
    })

    await concurrentRun(tasks, 3, (completed, total) => {
      progress.value = Math.round((completed / total) * 100)
    })

    ElMessage.success('自动发布完成')
  } catch (e) {
    ElMessage.error('发布失败：' + e.message)
  } finally {
    deploying.value = false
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
}
</style>
```

## 注意事项

- 接口响应结构统一为 `{ d: { data: [] } }`，已在响应拦截器中解包到 `d` 层，业务代码直接取 `.data` 即可
- 并发数固定为 5，防止接口过载
- 客户列表接口 pageSize 设为 1000 一次性获取
- 项目列表接口固定 `vsVersion=Vue` 筛选 Vue 项目
- 获取分支失败时不中断整体流程，单条标记为失败
- 进度条实时展示批量请求进度
