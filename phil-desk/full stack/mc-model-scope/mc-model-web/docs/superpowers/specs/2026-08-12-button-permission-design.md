# 按钮级权限对接设计

## 背景

mc-model-web 子应用目前完全没有前端权限控制:无权限指令、无权限工具函数、user store 无权限字段、路由守卫不鉴权。后端 Controller 通过自定义注解 `@CheckPermission` + 权限码常量(`PermissionConstant`)做接口级鉴权,但前端按钮裸露,任何能进入页面的用户都能操作所有按钮。

本设计落地按钮级权限:前端拿到当前用户权限码列表,通过 `v-permission` 全局指令控制按钮可用性,与后端权限码对齐。

## 后端权限码

权限码定义在 `com.jd.mallcoo.mp.utils.PermissionConstant`,格式为 `MODEL_<模块>_<操作>`,共 12 个:

| 权限码 | 模块 | 覆盖操作 |
|---|---|---|
| `MODEL_FIELD_LIST` | 字段 | 列表查询 |
| `MODEL_FIELD_EDIT` | 字段 | 新建/编辑 |
| `MODEL_CAPABILITY_LIST` | 能力域 | 列表查询 |
| `MODEL_CAPABILITY_EDIT` | 能力域 | 新建/编辑/停用/删除 |
| `MODEL_VERSION_LIST` | 版本 | 列表查询 |
| `MODEL_VERSION_EDIT` | 版本 | 新建/迭代/编辑/上线/停用/删除/测试 |
| `MODEL_ROUTE_LIST` | 路由模板 | 列表查询 |
| `MODEL_ROUTE_EDIT` | 路由模板 | 新建/编辑/复制/上线/停用/删除 |
| `MODEL_PLAN_LIST` | 方案 | 列表查询 |
| `MODEL_PLAN_EDIT` | 方案 | 新建/编辑/复制/上线/停用/设默认/删除 |
| `MODEL_SUBSCRIPTION_MANAGE` | 订阅 | 订阅/切换/取消/删除/列表 |
| `MODEL_METADATA_LIST` | 元数据 | 列表查询/查看明细/变更日志 |

Dashboard、Public、Test 接口后端无权限码,不做前端控制。

## 权限获取方式

子应用通过基座 mp-layout 事件下发获取权限码列表。基座在 `menu-loaded` 之外,派发 `permission-loaded` 自定义事件,携带当前用户权限码数组。子应用监听后存入 user store。

这与现有菜单同步模式(`menu-loaded` → `setMenu`)一致,子应用无需自行请求鉴权接口。

## 技术方案

采用方案 A:全局指令 `v-permission`。无权限时按钮设为 `disabled`(而非移除 DOM),避免布局跳动,对 `el-button` 自动渲染禁用样式。

### 组件结构

```
src/utils/constant/permission.ts   # 权限码常量(与后端对齐)
src/directives/permission.ts       # v-permission 全局指令
src/store/modules/user.ts          # 扩展:permissions 状态
src/utils/mp-layout.ts             # 扩展:监听 permission-loaded 事件
src/main.ts                        # 注册全局指令
```

### 数据流

```
基座 mp-layout
  └─ 派发 permission-loaded 事件 { permissions: string[] }
     └─ mp-layout.ts 监听
        └─ userStore.setPermissions(permissions)
           └─ v-permission 指令读取 userStore.permissions
              └─ 比对按钮权限码 → 无权限则 disabled
```

### 1. 权限码常量

`src/utils/constant/permission.ts`:

```ts
export const PERMISSION_CODE = {
  FIELD_LIST: 'MODEL_FIELD_LIST',
  FIELD_EDIT: 'MODEL_FIELD_EDIT',
  CAPABILITY_LIST: 'MODEL_CAPABILITY_LIST',
  CAPABILITY_EDIT: 'MODEL_CAPABILITY_EDIT',
  VERSION_LIST: 'MODEL_VERSION_LIST',
  VERSION_EDIT: 'MODEL_VERSION_EDIT',
  ROUTE_LIST: 'MODEL_ROUTE_LIST',
  ROUTE_EDIT: 'MODEL_ROUTE_EDIT',
  PLAN_LIST: 'MODEL_PLAN_LIST',
  PLAN_EDIT: 'MODEL_PLAN_EDIT',
  SUBSCRIPTION_MANAGE: 'MODEL_SUBSCRIPTION_MANAGE',
  METADATA_LIST: 'MODEL_METADATA_LIST',
} as const;
```

### 2. User Store 扩展

`src/store/modules/user.ts` 新增:
- `permissions: string[]` 状态,初始 `[]`
- `setPermissions(permissions: string[])` action
- `hasPermission: (state) => (code: string) => boolean` getter

### 3. 基座事件监听扩展

`src/utils/mp-layout.ts` 新增 `permission-loaded` 事件监听:

```ts
window.addEventListener('permission-loaded', (e: CustomEvent) => {
  const { permissions } = e.detail;
  if (Array.isArray(permissions)) {
    userStore.setPermissions(permissions);
  }
});
```

### 4. v-permission 指令

`src/directives/permission.ts`:

```ts
import type { Directive } from 'vue';
import { useUserStore } from '@s/modules/user';

export const permission: Directive<HTMLElement, string | string[]> = {
  mounted(el, binding) {
    const userStore = useUserStore();
    const codes = Array.isArray(binding.value) ? binding.value : [binding.value];
    const hasPermission = codes.some(code => userStore.permissions.includes(code));
    if (!hasPermission) {
      el.setAttribute('disabled', 'disabled');
      el.classList.add('is-disabled');
      el.style.pointerEvents = 'none';
    }
  },
};
```

### 5. main.ts 注册

```ts
import { permission } from './directives/permission';
app.directive('permission', permission);
```

## 按钮权限码映射

| 页面 | 按钮 | 权限码 |
|---|---|---|
| 字段 `field/index.vue` | 新建字段、编辑、提交保存 | `MODEL_FIELD_EDIT` |
| 能力域 `capability/index.vue` | 新建能力域、编辑、提交保存、停用、删除 | `MODEL_CAPABILITY_EDIT` |
| 版本 `version/index.vue` | 新建版本、迭代、编辑、提交、上线、停用、删除、开始测试 | `MODEL_VERSION_EDIT` |
| 路由模板 `route/index.vue` | 新建路由模板、编辑、复制、提交、上线、停用、删除 | `MODEL_ROUTE_EDIT` |
| 方案 `plan/index.vue` | 新建方案、编辑、复制、提交、上线、停用、设默认、删除 | `MODEL_PLAN_EDIT` |
| 订阅 `subscription/index.vue` | 订阅方案、提交订阅、切换方案、确认切换、取消订阅、删除 | `MODEL_SUBSCRIPTION_MANAGE` |
| 元数据 `metadata/index.vue` | 查看明细 | `MODEL_METADATA_LIST` |
| 变更日志 `change-log/index.vue` | 查看快照 | `MODEL_METADATA_LIST` |
| 各页"日志"按钮 | 日志 | `MODEL_METADATA_LIST` |
| 看板 `dashboard/index.vue` | 刷新 | 无(后端无权限码,不控制) |

## 不纳入范围

- Dashboard / Public / Test 接口后端无权限码,前端不做控制
- 路由守卫暂不加权限校验(基座已控制菜单可见性,页面级守卫属于延伸)
- 列表查询接口(`_LIST` 权限码)不强制前端控制(页面本身已由菜单控制可见性)

## 待基座配合

基座 mp-layout 需在用户权限加载完成后派发 `permission-loaded` 事件:

```ts
window.dispatchEvent(new CustomEvent('permission-loaded', {
  detail: { permissions: ['MODEL_VERSION_EDIT', 'MODEL_FIELD_LIST', ...] }
}));
```

权限码数组元素为字符串,与 `PermissionConstant` 中定义的值一致。
