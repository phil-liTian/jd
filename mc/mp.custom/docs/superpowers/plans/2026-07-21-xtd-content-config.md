# XTD 内容管理页面 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在 `src/views/custom/xtd/contentConfig/` 下新增「内容管理」页面，实现一级内容分类 + 二级分类列表的增删改查（新增/编辑合并为弹窗）。

**Architecture:** 复用 xtd 模块既有结构（`mg-box` 布局 + `el-table` + `Pagination` + `customUpload`）。4 个 CRUD 接口追加到 `src/api/xtd-api.js`，列表页内置 `el-dialog` 做新增/编辑，二级分类通过独立选择弹窗（接口预留）。

**Tech Stack:** Vue 2 / Element UI / Vuex(mapGetters) / Axios(已封装 `request`) / SCSS(全局 `mg-box`)

## Global Constraints

- **返回结构**：统一项目惯用 `{ m, e, d: { bizCode, msg, data } }`。成功判断 `res.d && res.d.bizCode === 1`，取值 `res.d.data`。**禁止** `res.d.data || res.d` fallback。GetList 内层统一 `{ totalCount, data }`（用户后续改后端对齐；前端按此取数）。
- **MallID**：不手传，由 [request_fn.js:93](src/utils/request_fn.js#L93) 拦截器自动注入 POST 请求。
- **mallId（页面侧）**：从 `this.$route.query.mallid` 取（用户明确：mallId 会在每个页面的 query 里）。
- **禁止改公共层**：不动 `src/utils/`、`src/layout/`、`src/components/` 已有组件、`src/store/`、`vue.config.js`、`package.json`。
- **样式**：优先 Tailwind 工具类；`el-table` 设 `style="width: 100%"`；`<style scoped>` 仅用于覆盖 Element UI 内部样式。`mg-box` 已含 `min-height: calc(100vh - 80px)`。
- **无单测**：项目无测试运行器。不引入 lint 验证步骤（用户要求）。验证 = 浏览器手动验证清单。
- **Git Policy**：不自动 commit。每个任务的 commit 步骤改为 stage + 展示 diff + 等用户确认后再提交。

## File Structure

| 文件 | 责任 | 动作 |
| --- | --- | --- |
| `src/api/xtd-api.js` | 追加 4 个 ContentConfig 接口 | Modify（文件末尾追加） |
| `src/router/modules/xtd.js` | 注册列表页路由 | Modify（主 xtd children 内追加 1 条） |
| `src/views/custom/xtd/contentConfig/components/selectSecondCategory.vue` | 二级分类选择弹窗（接口预留） | Create |
| `src/views/custom/xtd/contentConfig/contentConfigList.vue` | 列表页 + 新增/编辑弹窗 + Modules 动态列表 | Create |

---

### Task 1: 追加 ContentConfig API 定义

**Files:**
- Modify: `src/api/xtd-api.js`（文件末尾，`updateAuditRecord` 之后追加）

**Interfaces:**
- Produces: `saveContentConfig(data)`、`getContentConfigList(data)`、`getContentConfig(data)`、`deleteContentConfig(data)`，均返回 `request({...})` 的 Promise。

- [ ] **Step 1: 在 `src/api/xtd-api.js` 末尾追加 4 个接口**

在文件最后（`updateAuditRecord` 函数之后，`;` 之后）追加：

```javascript

// XTD 内容管理 - 内容配置 CRUD
export function saveContentConfig(data) {
    return request({
        url: baseUrl + "/XTD/ContentConfig/Save",
        data,
    });
}

export function getContentConfigList(data) {
    return request({
        url: baseUrl + "/XTD/ContentConfig/GetList",
        data,
    });
}

export function getContentConfig(data) {
    return request({
        url: baseUrl + "/XTD/ContentConfig/Get",
        data,
    });
}

export function deleteContentConfig(data) {
    return request({
        url: baseUrl + "/XTD/ContentConfig/Delete",
        data,
    });
}
```

- [ ] **Step 2: stage 并展示 diff，等用户确认提交**

```bash
git add src/api/xtd-api.js
git diff --cached src/api/xtd-api.js
```

向用户展示 diff 与建议提交信息，等用户说「commit」后再执行 `git commit`。提交信息建议：`feat(xtd): 新增内容配置 CRUD 接口定义`。

---

### Task 2: 注册列表页路由

**Files:**
- Modify: `src/router/modules/xtd.js`（主 `xtd` 数组第一个 `children` 数组末尾，`inviteNewRecord` 之后追加）

**Interfaces:**
- Consumes: Task 4 产出的 `src/views/custom/xtd/contentConfig/contentConfigList.vue`。
- Produces: 路由 `name: "XTDContentConfigList"`，path `contentConfigList`。

- [ ] **Step 1: 在 `src/router/modules/xtd.js` 主 xtd children 末尾追加路由**

定位第一个 `children` 数组的最后一个元素（`inviteNewRecord` 那条），在其后追加：

```javascript
      {
        path: "contentConfigList",
        component: () => import("@/views/custom/xtd/contentConfig/contentConfigList.vue"),
        name: "XTDContentConfigList",
        meta: { title: "内容管理", icon: "custom", affix: true, mall: true }
      },
```

注意：追加在 `inviteNewRecord` 对象的 `,` 之后、children 数组 `]` 之前。

- [ ] **Step 2: stage 并展示 diff，等用户确认提交**

```bash
git add src/router/modules/xtd.js
git diff --cached src/router/modules/xtd.js
```
建议提交信息：`feat(xtd): 注册内容管理页面路由`。

---

### Task 3: 二级分类选择弹窗组件（接口预留）

**Files:**
- Create: `src/views/custom/xtd/contentConfig/components/selectSecondCategory.vue`

**Interfaces:**
- Props: `value`（Array，已选 `{id,name}` 列表，用于去重回显）、`visible`（Boolean，控制显隐）。
- Events: `@OK`（回传 `[{id,name}]` 选中列表）、`@Close`（关闭）。
- 内部预留 `getSecondCategoryList` 调用位置（接口未定，返回空数组占位）。

- [ ] **Step 1: 创建 `selectSecondCategory.vue`**

```vue
<template>
  <el-dialog
    title="选择二级分类"
    :visible.sync="dialogVisible"
    width="600px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-table
      ref="categoryTable"
      v-loading="loading"
      :data="tableData"
      style="width: 100%"
      max-height="400"
      @selection-change="handleSelectionChange"
    >
      <el-table-column type="selection" width="55" :selectable="selectable"></el-table-column>
      <el-table-column prop="id" label="ID" width="120"></el-table-column>
      <el-table-column prop="name" label="二级分类名称"></el-table-column>
    </el-table>
    <span slot="footer" class="dialog-footer">
      <el-button @click="handleClose">取 消</el-button>
      <el-button type="primary" @click="handleConfirm">确 定</el-button>
    </span>
  </el-dialog>
</template>

<script>
export default {
  name: "SelectSecondCategory",
  props: {
    value: {
      type: Array,
      default: () => []
    },
    visible: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      loading: false,
      tableData: [],
      selected: []
    };
  },
  computed: {
    dialogVisible: {
      get() {
        return this.visible;
      },
      set(val) {
        this.$emit("update:visible", val);
      }
    }
  },
  watch: {
    visible(val) {
      if (val) {
        this.getList();
      }
    }
  },
  methods: {
    // 接口未定，预留位置：替换为真实接口调用后，data 字段名按接口返回对齐（需含 id、name）
    getList() {
      this.loading = true;
      try {
        // TODO: 接口确认后替换为 getSecondCategoryList({ MallID }) 调用
        // 示例结构：
        //   getSecondCategoryList({}).then(res => {
        //     if (res.d && res.d.bizCode === 1) {
        //       this.tableData = res.d.data || [];
        //       this.$nextTick(() => this.toggleSelectedRows());
        //     }
        //   }).finally(() => { this.loading = false; });
        this.tableData = [];
        this.$nextTick(() => this.toggleSelectedRows());
      } finally {
        this.loading = false;
      }
    },
    toggleSelectedRows() {
      const selectedIds = (this.value || []).map(x => x.id);
      this.tableData.forEach(row => {
        if (selectedIds.includes(row.id)) {
          this.$refs.categoryTable.toggleRowSelection(row, true);
        }
      });
    },
    selectable(row) {
      // 已在父组件 Modules 列表里的，禁止再次勾选
      const exists = (this.value || []).some(x => x.id === row.id);
      return !exists;
    },
    handleSelectionChange(val) {
      this.selected = val;
    },
    handleConfirm() {
      this.$emit("OK", this.selected.map(x => ({ id: x.id, name: x.name })));
      this.dialogVisible = false;
    },
    handleClose() {
      this.dialogVisible = false;
      this.$emit("Close");
    }
  }
};
</script>
```

- [ ] **Step 2: stage 并展示 diff，等用户确认提交**

```bash
git add src/views/custom/xtd/contentConfig/components/selectSecondCategory.vue
git diff --cached src/views/custom/xtd/contentConfig/components/selectSecondCategory.vue
```
建议提交信息：`feat(xtd): 新增二级分类选择弹窗组件（接口预留）`。

---

### Task 4: 列表页骨架（查询 + 表格 + 分页 + 删除 + 启用/禁用）

**Files:**
- Create: `src/views/custom/xtd/contentConfig/contentConfigList.vue`

**Interfaces:**
- Consumes: Task 1 的 `getContentConfigList`、`deleteContentConfig`、`saveContentConfig`；`mapGetters(["mallId"])`。
- Produces: 列表页基础结构；Task 5 在同文件追加新增/编辑弹窗。本任务先实现：查询、表格渲染、分页、删除、启用/禁用（通过 `saveContentConfig` 切换 Status）。`openAddDialog` / `editRow` 方法先留空壳，Task 5 填充。
- 注意：`mallId` 只用 `computed` 的 `mapGetters(["mallId"])`，**不要**在 `data()` 里再声明同名字段（会冲突）。

- [ ] **Step 1: 创建 `contentConfigList.vue`（骨架版，含弹窗外壳占位）**

```vue
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 查询区 -->
        <div class="mg-search-box">
          <el-form ref="searchForm" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="一级分类名称">
                  <el-input v-model="searchData.FirstName" clearable placeholder="请输入名称"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                    <el-option label="启用" :value="1"></el-option>
                    <el-option label="禁用" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <!-- 操作区 -->
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="openAddDialog">新增内容配置</el-button>
        </div>
        <!-- 表格 -->
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" stripe style="width: 100%">
            <el-table-column prop="ID" label="ID" width="80" align="center"></el-table-column>
            <el-table-column prop="Rank" label="排序" width="80" align="center"></el-table-column>
            <el-table-column prop="FirstName" label="一级分类名称" min-width="150"></el-table-column>
            <el-table-column label="一级图片" width="100">
              <template slot-scope="{ row }">
                <el-image
                  v-if="row.FirstImage"
                  :src="formatImgUrl(row.FirstImage)"
                  style="width: 60px; height: 60px"
                  fit="cover"
                ></el-image>
              </template>
            </el-table-column>
            <el-table-column label="展示形式" width="120">
              <template slot-scope="{ row }">
                {{ displayTypeEnum[row.DisplayType] || '-' }}
              </template>
            </el-table-column>
            <el-table-column label="二级分类" width="100">
              <template slot-scope="{ row }">
                {{ (row.Modules || []).length + ' 个' }}
              </template>
            </el-table-column>
            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                <span :class="row.Status === 1 ? 'text-green-500' : 'text-gray-400'">
                  {{ statusEnum[row.Status] }}
                </span>
              </template>
            </el-table-column>
            <el-table-column label="修改人/修改时间" width="200">
              <template slot-scope="{ row }">
                {{ `${row.Updator || '-'}/${row.UpdateTime ? $moment(row.UpdateTime).format('YYYY-MM-DD HH:mm:ss') : '-'}` }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editRow(row)">编辑</el-button>
                <el-button type="text" size="small" v-if="row.Status === 0" @click="toggleStatus(row, 1)">启用</el-button>
                <el-button type="text" size="small" v-if="row.Status === 1" @click="toggleStatus(row, 0)">禁用</el-button>
                <el-button type="text" size="small" @click="deleteRow(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <!-- 分页 -->
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  getContentConfigList,
  deleteContentConfig,
  saveContentConfig
} from "@/api/xtd-api";

export default {
  name: "XTDContentConfigList",
  components: { Pagination },
  data() {
    return {
      searchData: {
        FirstName: "",
        Status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      displayTypeEnum: {
        1: "图文列表",
        2: "图标网格",
        3: "大图轮播"
      },
      statusEnum: {
        1: "启用",
        0: "禁用",
        "-1": "删除"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.table.pageSize = 10;
      }
      this.table.listLoading = true;
      const params = {
        FirstName: this.searchData.FirstName,
        Status: this.searchData.Status,
        PageIndex: this.table.pageIndex,
        PageSize: this.table.pageSize
      };
      getContentConfigList(params)
        .then(response => {
          if (response.m === 1 && response.d && response.d.bizCode === 1) {
            const data = response.d.data || {};
            this.tableData = data.data || [];
            this.table.total = data.totalCount || 0;
          } else {
            this.$message.error((response.d && response.d.msg) || response.e || "网络异常，请稍后重试");
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        })
        .finally(() => {
          this.table.listLoading = false;
        });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    openAddDialog() {
      // Task 5 填充
    },
    editRow(row) {
      // Task 5 填充
    },
    toggleStatus(row, status) {
      const action = status === 1 ? "启用" : "禁用";
      this.$confirm(`将对【${row.FirstName}】执行${action}操作, 是否确认?`, action, {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          saveContentConfig({ ID: row.ID, FirstName: row.FirstName, Status: status })
            .then(res => {
              if (res.m === 1 && res.d && res.d.bizCode === 1) {
                this.$message.success(`${action}成功!`);
                this.getList(1);
              } else {
                this.$message.error((res.d && res.d.msg) || res.e || "网络异常，请稍后重试");
              }
            })
            .catch(() => {
              this.$message.error("网络异常，请稍后重试");
            });
        })
        .catch(() => {});
    },
    deleteRow(row) {
      this.$confirm(`将对【${row.FirstName}】执行删除操作, 是否确认?`, "删除", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteContentConfig({ id: row.ID })
            .then(res => {
              if (res.m === 1 && res.d && res.d.bizCode === 1) {
                this.$message.success("删除成功!");
                this.getList(1);
              } else {
                this.$message.error((res.d && res.d.msg) || res.e || "网络异常，请稍后重试");
              }
            })
            .catch(() => {
              this.$message.error("网络异常，请稍后重试");
            });
        })
        .catch(() => {});
    }
  }
};
</script>
```

> `mallId` 仅在 `computed` 中通过 `mapGetters(["mallId"])` 暴露，**不要**在 `data()` 声明同名字段。它来自 store，用于后续路由跳转传参（本页跳转走弹窗，暂不直接用到，但保持与其他 xtd 页面一致）。

- [ ] **Step 2: stage 并展示 diff，等用户确认提交**

```bash
git add src/views/custom/xtd/contentConfig/contentConfigList.vue
git diff --cached src/views/custom/xtd/contentConfig/contentConfigList.vue
```
建议提交信息：`feat(xtd): 新增内容管理列表页（查询/表格/分页/状态切换/删除）`。

---

### Task 5: 列表页新增/编辑弹窗 + Modules 动态列表 + 保存

**Files:**
- Modify: `src/views/custom/xtd/contentConfig/contentConfigList.vue`（在 Task 4 基础上追加弹窗）

**Interfaces:**
- Consumes: Task 1 的 `saveContentConfig`、`getContentConfig`；Task 3 的 `selectSecondCategory` 组件；`customUpload`、`formatImgUrl`。
- Produces: 完整可用的内容管理页。

**关键实现点：**
- `customUpload` 通过 `v-model`（object）+ `fKey` 写回 `value[fKey]=res.path`。一级图片绑 `dialogForm`（对象），`fKey="FirstImage"`。
- Modules 每行图片：每行需独立 object 挂 `Image` 字段，所以 Modules 元素本身就是 `{Id, Name, Image}` 对象，`customUpload` 的 `v-model` 直接绑该行对象、`fKey="Image"`。
- 编辑回填：打开编辑弹窗时调 `getContentConfig({ id })` 取详情填 `dialogForm`（含 Modules）。

- [ ] **Step 1: 在 template 末尾（`mg-box` div 内最后、`</div>` 闭合前）追加新增/编辑弹窗**

在 `contentConfigList.vue` 的 template 中，最外层 `<div class="app-container">` 内、`</div>` 之前追加：

```vue
    <!-- 新增/编辑弹窗 -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="780px"
      :close-on-click-modal="false"
      @close="resetDialogForm"
    >
      <el-form ref="dialogForm" :model="dialogForm" :rules="dialogRules" label-width="120px">
        <el-form-item label="一级分类名称" prop="FirstName">
          <el-input v-model="dialogForm.FirstName" placeholder="请输入一级分类名称" class="w-96"></el-input>
        </el-form-item>
        <el-form-item label="一级图片" prop="FirstImage">
          <custom-upload
            :height="200"
            :width="200"
            :check="false"
            :ShowSty="{ width: 120, height: 120 }"
            fKey="FirstImage"
            v-model="dialogForm"
          ></custom-upload>
          <div class="text-xs text-gray-400 mt-1">建议尺寸 200x200</div>
        </el-form-item>
        <el-form-item label="展示形式" prop="DisplayType">
          <el-select v-model="dialogForm.DisplayType" placeholder="请选择" clearable class="w-48">
            <el-option
              v-for="(label, val) in displayTypeEnum"
              :key="val"
              :label="label"
              :value="Number(val)"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="排序" prop="Rank">
          <el-input v-model="dialogForm.Rank" type="number" placeholder="数字，升序" class="w-48"></el-input>
        </el-form-item>
        <el-form-item label="二级分类">
          <div class="mb-2">
            <el-button size="small" type="primary" plain @click="openSecondCategoryDialog">添加二级分类</el-button>
          </div>
          <el-table :data="dialogForm.Modules" border style="width: 100%">
            <el-table-column prop="Name" label="名称" min-width="150"></el-table-column>
            <el-table-column label="图片（选填）" width="180">
              <template slot-scope="{ row }">
                <custom-upload
                  :height="120"
                  :width="120"
                  :check="false"
                  :ShowSty="{ width: 80, height: 80 }"
                  fKey="Image"
                  v-model="row"
                ></custom-upload>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="80">
              <template slot-scope="{ $index }">
                <el-button type="text" size="small" @click="removeModule($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" :loading="submitting" @click="submitDialog">保 存</el-button>
      </span>
    </el-dialog>
    <!-- 二级分类选择弹窗 -->
    <select-second-category
      :visible.sync="secondCategoryVisible"
      :value="dialogForm.Modules"
      @OK="onSecondCategorySelected"
    ></select-second-category>
```

- [ ] **Step 2: 在 script 追加 import 与 components、data、methods**

在 `<script>` 的 import 区追加（`customUpload` 与 `selectSecondCategory`）：

```javascript
import customUpload from "@/components/customUpload";
import selectSecondCategory from "./components/selectSecondCategory.vue";
import { getContentConfig, saveContentConfig } from "@/api/xtd-api";
```

（注意：`saveContentConfig` 在 Task 4 已 import，这里若已存在则不重复 import；`getContentConfig` 是新增。合并后 import 块为：）

```javascript
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import selectSecondCategory from "./components/selectSecondCategory.vue";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  getContentConfigList,
  getContentConfig,
  deleteContentConfig,
  saveContentConfig
} from "@/api/xtd-api";
```

`components` 注册：

```javascript
  components: { Pagination, customUpload, selectSecondCategory },
```

`data()` 追加（在 `statusEnum` 之后）：

```javascript
      dialogVisible: false,
      dialogTitle: "新增内容配置",
      submitting: false,
      secondCategoryVisible: false,
      dialogForm: {
        ID: 0,
        FirstName: "",
        FirstImage: "",
        DisplayType: null,
        Rank: "",
        Status: 1,
        Modules: []
      },
      dialogRules: {
        FirstName: [{ required: true, message: "请输入一级分类名称", trigger: "blur" }]
      }
```

methods 中替换 Task 4 的 `openAddDialog` / `editRow` 空壳，并新增弹窗相关方法：

```javascript
    openAddDialog() {
      this.dialogTitle = "新增内容配置";
      this.dialogForm = {
        ID: 0,
        FirstName: "",
        FirstImage: "",
        DisplayType: null,
        Rank: "",
        Status: 1,
        Modules: []
      };
      this.dialogVisible = true;
    },
    editRow(row) {
      this.dialogTitle = "编辑内容配置";
      this.dialogForm = {
        ID: row.ID,
        FirstName: row.FirstName,
        FirstImage: row.FirstImage,
        DisplayType: row.DisplayType,
        Rank: row.Rank,
        Status: row.Status,
        Modules: []
      };
      this.dialogVisible = true;
      this.fetchDetail(row.ID);
    },
    fetchDetail(id) {
      getContentConfig({ id })
        .then(res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1 && res.d.data) {
            const d = res.d.data;
            this.dialogForm.FirstName = d.FirstName;
            this.dialogForm.FirstImage = d.FirstImage;
            this.dialogForm.DisplayType = d.DisplayType;
            this.dialogForm.Rank = d.Rank;
            this.dialogForm.Status = d.Status;
            this.dialogForm.Modules = (d.Modules || []).map(m => ({
              Id: m.Id,
              Name: m.Name,
              Image: m.Image || ""
            }));
          } else {
            this.$message.error((res.d && res.d.msg) || res.e || "获取详情失败");
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        });
    },
    openSecondCategoryDialog() {
      this.secondCategoryVisible = true;
    },
    onSecondCategorySelected(list) {
      const existIds = (this.dialogForm.Modules || []).map(m => m.Id);
      list.forEach(item => {
        if (!existIds.includes(item.id)) {
          this.dialogForm.Modules.push({ Id: item.id, Name: item.name, Image: "" });
        }
      });
    },
    removeModule(index) {
      this.dialogForm.Modules.splice(index, 1);
    },
    resetDialogForm() {
      if (this.$refs.dialogForm) {
        this.$refs.dialogForm.clearValidate();
      }
    },
    submitDialog() {
      this.$refs.dialogForm.validate(valid => {
        if (!valid) return;
        this.submitting = true;
        const payload = {
          ID: this.dialogForm.ID,
          FirstName: this.dialogForm.FirstName,
          FirstImage: this.dialogForm.FirstImage,
          DisplayType: this.dialogForm.DisplayType,
          Rank: this.dialogForm.Rank,
          Status: this.dialogForm.Status,
          Modules: (this.dialogForm.Modules || []).map(m => ({
            Id: m.Id,
            Name: m.Name,
            Image: m.Image || ""
          }))
        };
        saveContentConfig(payload)
          .then(res => {
            if (res.m === 1 && res.d && res.d.bizCode === 1) {
              this.$message.success("保存成功");
              this.dialogVisible = false;
              this.getList(1);
            } else {
              this.$message.error((res.d && res.d.msg) || res.e || "保存失败");
            }
          })
          .catch(() => {
            this.$message.error("网络异常，请稍后重试");
          })
          .finally(() => {
            this.submitting = false;
          });
      });
    }
```

- [ ] **Step 3: stage 并展示 diff，等用户确认提交**

```bash
git add src/views/custom/xtd/contentConfig/contentConfigList.vue
git diff --cached src/views/custom/xtd/contentConfig/contentConfigList.vue
```
建议提交信息：`feat(xtd): 内容管理新增/编辑弹窗与二级分类动态列表`。

---

## 完整手动验证清单（全部任务完成后）

- [ ] 路由 `/a/custom/xtd/contentConfigList?mallid=xxx` 可访问，菜单显示「内容管理」。
- [ ] 查询：按名称模糊 + 状态筛选生效；分页切换正常。
- [ ] 新增：必填校验、图片上传、展示形式下拉、排序、二级分类添加/删除/图片上传、保存成功后列表刷新。
- [ ] 编辑：详情回填（含 Modules 各行图片）、修改后保存成功。
- [ ] 启用/禁用：二次确认 + `Save` 切换 Status，列表状态更新。
- [ ] 删除：二次确认 + `Delete`，列表移除。
- [ ] 所有接口请求体均含 `MallID`（拦截器注入，非页面手传）。

## 后置项（已在设计文档记录，非本计划范围）

1. 二级分类查询接口确认后，替换 `selectSecondCategory.vue` 中 `getList` 的占位逻辑。
2. `DisplayType` 枚举取值含义待产品确认后调整。
3. 后端返回结构对齐 `{totalCount, data}` + `{m,e,d:{bizCode,msg,data}}`。
