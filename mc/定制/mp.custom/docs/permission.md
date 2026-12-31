# mp.custom 权限点使用规范

## 机制概述

前端权限通过 `checkPermission(name)` 函数控制操作按钮的可见性。

**流程：**
1. 用户登录后，路由守卫调用 `store.dispatch('user/getPermission')`
2. 接口 `GET /User/Basic/GetPermission` 返回当前用户的权限列表
3. 过滤保留 `SiteID === 76` 的条目，存入 `store.state.user.roles`
4. 页面中 `checkPermission('GHPETView')` 等价于 `roles.some(r => r.Name === 'GHPETView')`

---

## 使用方式

在操作按钮上加 `v-if`：

```vue
<!-- 导出按钮 -->
<el-button v-if="checkPermission('GHPETExport')" @click="handleExport">导出</el-button>

<!-- 新增按钮 -->
<el-button v-if="checkPermission('GHPETBreedManage')" @click="handleAdd">新增品种</el-button>

<!-- 表格内操作列 -->
<el-button v-if="checkPermission('GHPETBreedManage')" type="text" @click="handleEdit(row)">编辑</el-button>
<el-button v-if="checkPermission('GHPETBreedManage')" type="text" @click="handleDelete(row)">删除</el-button>
```

`checkPermission` 已挂载到 `Vue.prototype`，无需 import，直接使用。

---

## 颗粒度原则

- **列表页面本身不做路由级拦截**，路由全量注册
- **写操作按钮必须加权限**：新增、编辑、删除、导入、导出
- **只读展示不需要加权限**：列表数据、详情查看（除非业务明确要求）
- 同一功能的增删改共用一个 `MANAGE` 权限点，导出单独一个 `EXPORT` 权限点

---

## 光环集团宠物权限点清单

| 权限点 code | 描述 | 使用位置 |
|-------------|------|---------|
| `GHPETView` | 宠物-列表查看 | （预留，当前列表不隐藏） |
| `GHPETExport` | 宠物-列表导出 | `pet/list.vue` 导出按钮 |
| `GHPETBreedManage` | 宠物-品种管理 | `pet/breed.vue` 新增/编辑/删除/导入按钮 |
| `GHPETTagManage` | 宠物-标签管理 | `pet/tagConfig.vue` 新增/编辑/删除按钮 |
| `GHPETAgreementEdit` | 宠物-协议编辑 | `pet/agreement.vue` 发布更新按钮 |

权限平台：`光环集团` 分组（siteId=76，groupId=5815）

---

## 如何在权限平台操作

见 skill：`permission-management`（位于 `.claude/skills/`）
