---
name: mp-kit-list-page
description: |
  mp_kit 项目新增列表页的完整规范。
  Use when: 在 mp_kit 项目中新建任何后台管理列表页时调用，涵盖文件创建路径、
  模板结构、API 文件、常量文件的完整流程。
license: MIT
metadata:
  author: mp_kit team
  version: "1.0.0"
---

# mp-kit 列表页生成规范

## 适用场景

在 `mp_kit` 项目中新增一个带搜索、操作栏、表格、分页的列表页。

---

## 第一步：确认需要创建的文件

每个列表页涉及三个文件：

| 文件 | 路径规则 | 说明 |
|------|----------|------|
| 页面组件 | `src/pages/<模块>/<页面>.vue` | 文件名即路由路径 |
| API 函数 | `src/api/<模块>.ts` | 如已存在则追加 |
| 业务常量 | `src/constants/<模块>.ts` | 如已存在则追加 |

> 路由由 `unplugin-vue-router` 自动生成，**禁止**手动修改 `router/index.ts`。

---

## 第二步：常量文件 `src/constants/<模块>.ts`

将所有下拉选项、状态值定义为 `as const` 对象，**禁止**在页面中硬编码数字或字符串。

```typescript
// 状态枚举
export const XxxStatus = {
  Frozen: 0,
  Active: 1,
  Expired: 2,
} as const

export type XxxStatusType = (typeof XxxStatus)[keyof typeof XxxStatus]

// 下拉选项（供 el-select 使用）
export const XxxStatusOptions = [
  { label: '全部', value: '' },
  { label: '启用', value: XxxStatus.Active },
  { label: '冻结', value: XxxStatus.Frozen },
  { label: '已过期', value: XxxStatus.Expired },
] as const
```

---

## 第三步：API 文件 `src/api/<模块>.ts`

```typescript
import request from './request'

// 请求参数类型
export interface XxxPageListParams {
  PageIndex: number
  PageSize: number
  // 搜索字段...
  SortBy?: string
  SortDirection?: string
}

// 列表项类型（按实际接口字段补充）
export interface XxxItem {
  ID: number
  Name: string
  Status: number
  StatusName: string
  StatusExt: number
  // ...
}

// 分页响应类型（后端统一格式：m=1成功，d=数据，c=总数，e=错误信息）
export interface XxxPageListResponse {
  m: number
  d: XxxItem[]
  c: number
  e?: string
}

// API 函数命名：动作 + 模块 + Api 后缀
export function getXxxPageListApi(params: XxxPageListParams): Promise<XxxPageListResponse> {
  return request.post('/api/xxx/Xxx/GetXxxPageList', params)
}
```

---

## 第四步：页面组件 `src/pages/<模块>/index.vue`

完整模板如下，按实际业务替换注释处：

```vue
<template>
  <div class="app-container">
    <div class="mg-box">

      <!-- 标题栏 -->
      <div class="mg-tit-bar">【页面中文标题】</div>

      <!-- 搜索区 -->
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="100px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="状态：" prop="Status">
                <el-select v-model="searchForm.Status" placeholder="全部" style="width: 240px">
                  <el-option
                    v-for="opt in XxxStatusOptions"
                    :key="String(opt.value)"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="名称、编号" />
              </el-form-item>
            </el-col>
            <!-- 按需增减搜索字段，每行最多 3 个 el-col span=8 -->
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询
            </el-button>
          </el-form-item>
        </el-form>
      </div>

      <!-- 操作按钮区 -->
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>&nbsp;&nbsp;新增
        </el-button>
        <el-button plain type="primary" @click="handleRefresh">
          <el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新
        </el-button>
        <el-button plain type="primary" @click="handleExport">
          <el-icon><Download /></el-icon>&nbsp;&nbsp;导出
        </el-button>
        <el-button plain type="primary" @click="handleBatchUpdateStatus(1)">
          <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量启用
        </el-button>
        <el-button plain type="primary" @click="handleBatchUpdateStatus(0)">
          <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量冻结
        </el-button>
        <!-- 根据业务保留需要的按钮，不需要的删除即可 -->
      </div>

      <!-- 表格区 -->
      <div class="mg-result-box">
        <el-table
          :data="tableData.list"
          v-loading="tableData.loading"
          stripe
          @sort-change="handleSortChange"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="55" />
          <el-table-column prop="ID" label="编号" width="80" />
          <el-table-column prop="Name" label="名称" min-width="160" show-overflow-tooltip />
          <!-- 按需增加列 -->
          <el-table-column label="状态" width="90" fixed="right">
            <template #default="{ row }">
              <el-tag :class="getStatusExtCss(row.StatusExt)" style="color: #fff; border-style: none">
                {{ row.StatusName }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="160">
            <template #default="{ row }">
              <el-button link type="primary" size="small" @click="handleEdit(row)">
                <el-icon><Edit /></el-icon>&nbsp;&nbsp;编辑
              </el-button>
              <!-- 按需增加行内操作按钮 -->
            </template>
          </el-table-column>
        </el-table>
      </div>

      <!-- 分页区 -->
      <div class="mg-pagination-box">
        <el-pagination
          v-model:current-page="tableData.pageIndex"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @change="getData"
        />
      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
// definePage 必须在 script 顶部
definePage({
  meta: {
    title: '【页面中文标题】',
    icon: '【ElementPlus 图标名】',
    permission: '【模块】:list',
    requiresAuth: true,
  },
})

import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getXxxPageListApi } from '@/api/xxx'
import { XxxStatusOptions } from '@/constants/xxx'

// 搜索表单
const searchForm = reactive({
  Status: '' as number | string,
  Keyword: '',
  SortBy: '',
  SortDirection: '',
  // 按接口要求增减字段
})

// 表格分页状态（统一用 reactive 聚合）
const tableData = reactive({
  list: [] as any[],
  loading: false,
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

// 获取列表数据
async function getData() {
  tableData.loading = true
  const res = await getXxxPageListApi({
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  }).finally(() => {
    tableData.loading = false
  })
  if (res.m === 1) {
    tableData.list = res.d ?? []
    tableData.total = res.c ?? 0
  } else {
    ElMessage.error(res.e || '请求失败')
    tableData.list = []
    tableData.total = 0
  }
}

// 查询：重置到第一页
function handleSearch() {
  tableData.pageIndex = 1
  getData()
}

// 刷新：回到第一页第一条
function handleRefresh() {
  tableData.pageIndex = 1
  tableData.pageSize = 10
  getData()
}

function handleAdd() {
  // TODO: 跳转新增页或打开弹窗
}

function handleEdit(row: any) {
  // TODO: 跳转编辑页或打开弹窗
}

function handleExport() {
  // TODO: 导出
}

// 多选批量操作
const batchIds = ref<{ ID: number; Name: string }[]>([])

function handleSelectionChange(val: any[]) {
  batchIds.value = val.map((item) => ({ ID: item.ID, Name: item.Name }))
}

function handleBatchUpdateStatus(status: number) {
  if (!batchIds.value.length) {
    ElMessage.error('请选择数据')
    return
  }
  const message = status === 1 ? '确认要启用当前选中数据吗？' : '确认要冻结当前选中数据吗？'
  ElMessageBox.confirm(message, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      // TODO: 调用批量更新接口，成功后 getData()
    })
    .catch(() => {})
}

// 表格排序
function handleSortChange({ prop, order }: { prop: string | null; order: string | null }) {
  searchForm.SortBy = prop ?? ''
  searchForm.SortDirection = order === 'descending' ? 'desc' : order === 'ascending' ? 'asc' : ''
  tableData.pageIndex = 1
  getData()
}

// 状态标签样式（配合全局 label-* CSS）
function getStatusExtCss(statusExt: number) {
  if (statusExt === 0) return 'label-warning'
  if (statusExt > 0) return 'label-success'
  return 'label-danger'
}

onMounted(getData)
</script>
```

---

## 关键约束

1. `definePage()` 必须是 script 中第一行，声明 `meta.title`、`meta.permission`、`meta.requiresAuth`
2. 不需要写 `<style scoped>`，`mg-*` 结构类和 `label-*` 状态色已在 `src/styles/common.scss` 全局定义
3. API 函数命名必须加 `Api` 后缀（`getXxxPageListApi`）
4. 状态值/选项从 `@/constants/<模块>.ts` 导入，页面中不出现硬编码数字
5. 后端响应格式统一为 `{ m: 1, d: [], c: 0, e?: '' }`，`m===1` 为成功
6. 不需要的操作按钮直接删除，不要注释掉留着
