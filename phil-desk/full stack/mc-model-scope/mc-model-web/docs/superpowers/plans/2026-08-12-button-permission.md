# 按钮级权限对接 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 前端通过 `v-permission` 全局指令控制按钮可用性,与后端 `@CheckPermission` 权限码对齐。

**Architecture:** 基座 mp-layout 通过 `permission-loaded` 事件下发权限码数组,子应用监听后存入 user store;`v-permission` 指令读取 store 判断按钮是否 `disabled`。

**Tech Stack:** Vue 3.5 + Pinia + Element Plus + TypeScript

## Global Constraints

- 权限码格式为 `MODEL_<模块>_<操作>`,与后端 `PermissionConstant` 常量值完全一致
- 无权限时按钮设为 `disabled`(不移除 DOM),避免布局跳动
- Dashboard / Public / Test 接口无权限码,前端不做控制
- 列表查询权限码(`_LIST`)不强制前端控制(页面可见性已由菜单控制)

---

### Task 1: 权限码常量定义

**Files:**
- Create: `src/utils/constant/permission.ts`

**Interfaces:**
- Produces: `PERMISSION_CODE` 常量对象,属性值为后端权限码字符串

- [ ] **Step 1: 创建权限码常量文件**

创建 `src/utils/constant/permission.ts`:

```ts
/**
 * 按钮级权限码常量
 * 与后端 com.jd.mallcoo.mp.utils.PermissionConstant 对齐
 */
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

- [ ] **Step 2: 提交**

```bash
git add src/utils/constant/permission.ts
git commit -m "feat: 添加按钮级权限码常量定义"
```

---

### Task 2: User Store 扩展权限状态

**Files:**
- Modify: `src/store/modules/user.ts`

**Interfaces:**
- Consumes: 无
- Produces: `permissions: string[]` 状态、`setPermissions(permissions: string[])` action、`hasPermission` getter

- [ ] **Step 1: 扩展 UserState 接口**

在 `src/store/modules/user.ts` 的 `UserState` 接口中新增 `permissions` 字段:

```ts
interface UserState {
  /** 当前应用 ID */
  appId: string;
  /** 菜单列表 */
  menuList: unknown[];
  /** 当前用户权限码列表 */
  permissions: string[];
}
```

- [ ] **Step 2: 扩展 state 初始值**

在 `state()` 返回对象中新增 `permissions: []`:

```ts
state: (): UserState => ({
  appId: '5',
  menuList: [],
  permissions: [],
}),
```

- [ ] **Step 3: 新增 hasPermission getter**

在 `getters` 中新增:

```ts
getters: {
  getAppId(state): string {
    return state.appId;
  },
  getMenuList(state): unknown[] {
    return state.menuList;
  },
  hasPermission(state) {
    return (code: string) => state.permissions.includes(code);
  },
},
```

- [ ] **Step 4: 新增 setPermissions action**

在 `actions` 中新增:

```ts
actions: {
  setMenu(menuList: unknown[]) {
    this.menuList = menuList;
  },
  setAppId(appId: string) {
    this.appId = appId;
  },
  setPermissions(permissions: string[]) {
    this.permissions = permissions;
  },
},
```

- [ ] **Step 5: 提交**

```bash
git add src/store/modules/user.ts
git commit -m "feat: user store 扩展 permissions 状态和 hasPermission getter"
```

---

### Task 3: 基座 permission-loaded 事件监听

**Files:**
- Modify: `src/utils/mp-layout.ts`

**Interfaces:**
- Consumes: `useUserStoreWithOut().setPermissions` (from Task 2)
- Produces: 监听 `permission-loaded` DOM 事件,将权限码数组写入 store

- [ ] **Step 1: 在 mp-layout.ts 末尾新增 permission-loaded 事件监听**

在 `src/utils/mp-layout.ts` 文件末尾(menu-loaded 监听之后)新增:

```ts
// 监听权限加载完成事件，同步权限码到 store
document.addEventListener('permission-loaded', event => {
  const { permissions } = (event as CustomEvent<{ permissions: string[] }>).detail;

  if (Array.isArray(permissions)) {
    const userStore = useUserStoreWithOut();
    userStore.setPermissions(permissions);
  }
});
```

- [ ] **Step 2: 提交**

```bash
git add src/utils/mp-layout.ts
git commit -m "feat: 监听基座 permission-loaded 事件同步权限码"
```

---

### Task 4: v-permission 全局指令

**Files:**
- Create: `src/directives/permission.ts`
- Modify: `src/main.ts`

**Interfaces:**
- Consumes: `useUserStore().permissions` (from Task 2)
- Produces: `v-permission` 全局指令,接受 `string` 或 `string[]` 参数

- [ ] **Step 1: 创建指令文件**

创建 `src/directives/permission.ts`:

```ts
import type { Directive } from 'vue';
import { useUserStore } from '@s/modules/user';

/**
 * 按钮级权限指令
 * 用法: v-permission="'MODEL_VERSION_EDIT'" 或 v-permission="['CODE_A', 'CODE_B']"
 * 无权限时按钮设为 disabled 状态
 */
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

- [ ] **Step 2: 在 main.ts 注册全局指令**

在 `src/main.ts` 中导入指令并在 `bootstrap()` 内注册。

在文件顶部导入区新增:

```ts
import { permission } from './directives/permission';
```

在 `bootstrap()` 函数中,`app.use(ElementPlus, ...)` 之后新增:

```ts
  app.use(ElementPlus, { locale: zhCn });

  // 注册按钮级权限指令
  app.directive('permission', permission);
```

- [ ] **Step 3: 提交**

```bash
git add src/directives/permission.ts src/main.ts
git commit -m "feat: 实现 v-permission 全局指令并注册"
```

---

### Task 5: 字段管理页按钮接入权限

**Files:**
- Modify: `src/views/model/field/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.FIELD_EDIT`、`PERMISSION_CODE.METADATA_LIST` (from Task 1)、`v-permission` (from Task 4)

- [ ] **Step 1: 导入权限码常量**

在 `src/views/model/field/index.vue` 的 `<script setup>` 中新增导入(放在已有 import 之后):

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给按钮加 v-permission 指令**

在 template 中给以下按钮加 `v-permission`:

第 5 行「新建字段」按钮:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.FIELD_EDIT" @click="handleCreate">新建字段</el-button>
```

第 29 行「编辑」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.FIELD_EDIT" @click="handleEdit(row as FieldVo)">编辑</el-button>
```

第 30 行「日志」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as FieldVo)">日志</el-button>
```

- [ ] **Step 3: 提交**

```bash
git add src/views/model/field/index.vue
git commit -m "feat: 字段管理页按钮接入 v-permission 权限控制"
```

---

### Task 6: 能力域管理页按钮接入权限

**Files:**
- Modify: `src/views/model/capability/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.CAPABILITY_EDIT`、`PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 导入权限码常量**

在 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给按钮加 v-permission 指令**

第 5 行「新建能力域」按钮加 `v-permission="PERMISSION_CODE.CAPABILITY_EDIT"`:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleCreate">新建能力域</el-button>
```

第 32 行「编辑」按钮加 `v-permission="PERMISSION_CODE.CAPABILITY_EDIT"`:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleEdit(row as CapabilityVo)">编辑</el-button>
```

第 33 行「停用」按钮加 `v-permission="PERMISSION_CODE.CAPABILITY_EDIT"`:
```html
<el-button v-if="(row as CapabilityVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleDisable(row as CapabilityVo)">停用</el-button>
```

第 34 行「删除」按钮加 `v-permission="PERMISSION_CODE.CAPABILITY_EDIT"`:
```html
<el-button v-if="(row as CapabilityVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleDelete(row as CapabilityVo)">删除</el-button>
```

第 35 行「日志」按钮加 `v-permission="PERMISSION_CODE.METADATA_LIST"`:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as CapabilityVo)">日志</el-button>
```

- [ ] **Step 3: 提交**

```bash
git add src/views/model/capability/index.vue
git commit -m "feat: 能力域管理页按钮接入 v-permission 权限控制"
```

---

### Task 7: 模型版本管理页按钮接入权限

**Files:**
- Modify: `src/views/model/version/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.VERSION_EDIT`、`PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 导入权限码常量**

在 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给工具栏和操作列按钮加 v-permission**

第 21 行「新建版本」按钮:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleCreate">新建版本</el-button>
```

第 61 行「编辑」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleEdit(row as VersionVo)">编辑</el-button>
```

第 62 行「迭代」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleIterate(row as VersionVo)">迭代</el-button>
```

第 63 行「上线」按钮:
```html
<el-button v-if="(row as VersionVo).status === 0" link type="success" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleOnline(row as VersionVo)">上线</el-button>
```

第 64 行「停用」按钮:
```html
<el-button v-if="(row as VersionVo).status === 1" link type="warning" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleDisable(row as VersionVo)">停用</el-button>
```

第 65 行「删除」按钮:
```html
<el-button v-if="(row as VersionVo).status !== 1" link type="danger" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleDelete(row as VersionVo)">删除</el-button>
```

第 66 行「测试」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleTest(row as VersionVo)">测试</el-button>
```

第 67 行「日志」按钮:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as VersionVo)">日志</el-button>
```

- [ ] **Step 3: 给弹窗内的提交按钮和测试抽屉的开始测试按钮加 v-permission**

第 212 行「提交」按钮:
```html
<el-button v-if="activeStep === maxStep && drawerMode === 'edit'" type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" :loading="submitLoading" @click="handleConfirm">提交</el-button>
```

第 325 行「开始测试」按钮:
```html
<el-button type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" :loading="testLoading" @click="handleTestSubmit">开始测试</el-button>
```

- [ ] **Step 4: 提交**

```bash
git add src/views/model/version/index.vue
git commit -m "feat: 模型版本管理页按钮接入 v-permission 权限控制"
```

---

### Task 8: 路由模板管理页按钮接入权限

**Files:**
- Modify: `src/views/model/route/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.ROUTE_EDIT`、`PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 导入权限码常量**

在 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给按钮加 v-permission**

第 6 行「新建路由模板」:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleCreate">新建路由模板</el-button>
```

第 50 行「编辑」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleEdit(row)">编辑</el-button>
```

第 51 行「复制」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleCopy(row)">复制</el-button>
```

第 52 行「上线」:
```html
<el-button v-if="row.status === 0" link type="success" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleOnline(row)">上线</el-button>
```

第 53 行「停用」:
```html
<el-button v-if="row.status === 1" link type="warning" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleDisable(row)">停用</el-button>
```

第 54 行「删除」:
```html
<el-button v-if="row.status !== 1" link type="danger" v-permission="PERMISSION_CODE.ROUTE_EDIT" @click="handleDelete(row)">删除</el-button>
```

第 55 行「日志」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row)">日志</el-button>
```

- [ ] **Step 3: 检查路由弹窗内的提交按钮**

搜索 `src/views/model/route/index.vue` 中是否有 `@click="handleConfirm"` 的提交按钮,如果有则同样加 `v-permission="PERMISSION_CODE.ROUTE_EDIT"`。

- [ ] **Step 4: 提交**

```bash
git add src/views/model/route/index.vue
git commit -m "feat: 路由模板管理页按钮接入 v-permission 权限控制"
```

---

### Task 9: 识别方案管理页按钮接入权限

**Files:**
- Modify: `src/views/model/plan/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.PLAN_EDIT`、`PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 导入权限码常量**

在 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给按钮加 v-permission**

第 18 行「新建方案」:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleCreate">新建方案</el-button>
```

第 68 行「编辑」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleEdit(row)">编辑</el-button>
```

第 69 行「复制」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleCopy(row)">复制</el-button>
```

第 70 行「上线」:
```html
<el-button v-if="row.status === 0" link type="success" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleOnline(row)">上线</el-button>
```

第 71 行「停用」:
```html
<el-button v-if="row.status === 1" link type="warning" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleDisable(row)">停用</el-button>
```

第 72 行「设默认」:
```html
<el-button v-if="row.status === 1 && !row.defaultFlag" link type="primary" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleSetDefault(row)">设默认</el-button>
```

第 73 行「删除」:
```html
<el-button v-if="row.status !== 1" link type="danger" v-permission="PERMISSION_CODE.PLAN_EDIT" @click="handleDelete(row)">删除</el-button>
```

第 74 行「日志」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row)">日志</el-button>
```

- [ ] **Step 3: 检查方案弹窗内的提交按钮**

搜索 `src/views/model/plan/index.vue` 中是否有 `@click="handleConfirm"` 的提交按钮,如果有则同样加 `v-permission="PERMISSION_CODE.PLAN_EDIT"`。

- [ ] **Step 4: 提交**

```bash
git add src/views/model/plan/index.vue
git commit -m "feat: 识别方案管理页按钮接入 v-permission 权限控制"
```

---

### Task 10: 商场订阅管理页按钮接入权限

**Files:**
- Modify: `src/views/model/subscription/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.SUBSCRIPTION_MANAGE`、`PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 导入权限码常量**

在 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

- [ ] **Step 2: 给按钮加 v-permission**

第 23 行「订阅方案」:
```html
<el-button type="primary" :icon="Plus" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleCreate">订阅方案</el-button>
```

第 53 行「切换方案」:
```html
<el-button v-if="(row as SubscriptionVo).status === 1" link type="primary" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleSwitch(row as SubscriptionVo)">切换方案</el-button>
```

第 54 行「取消订阅」:
```html
<el-button v-if="(row as SubscriptionVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleUnsubscribe(row as SubscriptionVo)">取消订阅</el-button>
```

第 55 行「删除」:
```html
<el-button link type="danger" v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE" @click="handleDelete(row as SubscriptionVo)">删除</el-button>
```

第 56 行「日志」:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as SubscriptionVo)">日志</el-button>
```

- [ ] **Step 3: 检查订阅弹窗内的提交按钮和切换确认按钮**

搜索 `src/views/model/subscription/index.vue` 中:
- `@click="handleConfirm"` 提交按钮 → 加 `v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE"`
- `@click="handleSwitchConfirm"` 确认切换按钮 → 加 `v-permission="PERMISSION_CODE.SUBSCRIPTION_MANAGE"`

- [ ] **Step 4: 提交**

```bash
git add src/views/model/subscription/index.vue
git commit -m "feat: 商场订阅管理页按钮接入 v-permission 权限控制"
```

---

### Task 11: 元数据页和变更日志页按钮接入权限

**Files:**
- Modify: `src/views/model/metadata/index.vue`
- Modify: `src/views/model/change-log/index.vue`

**Interfaces:**
- Consumes: `PERMISSION_CODE.METADATA_LIST`、`v-permission`

- [ ] **Step 1: 元数据页导入权限码常量并给按钮加指令**

在 `src/views/model/metadata/index.vue` 的 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

第 109 行「查看明细」按钮加 `v-permission="PERMISSION_CODE.METADATA_LIST"`:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleDetail(row as MetadataVo)">查看明细</el-button>
```

- [ ] **Step 2: 变更日志页导入权限码常量并给按钮加指令**

在 `src/views/model/change-log/index.vue` 的 `<script setup>` 中新增:

```ts
import { PERMISSION_CODE } from '@/utils/constant/permission';
```

第 42 行「查看快照」按钮加 `v-permission="PERMISSION_CODE.METADATA_LIST"`:
```html
<el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleView(row as ChangeLogVo)">查看快照</el-button>
```

- [ ] **Step 3: 提交**

```bash
git add src/views/model/metadata/index.vue src/views/model/change-log/index.vue
git commit -m "feat: 元数据页和变更日志页按钮接入 v-permission 权限控制"
```

---

### Task 12: 类型检查与构建验证

**Files:**
- 无文件修改,仅验证

- [ ] **Step 1: 运行 TypeScript 类型检查**

Run: `npx vue-tsc --noEmit`
Expected: 无类型错误。`@/` 别名已存在(指向 `src`),`@/utils/constant/permission` 可正常解析。

- [ ] **Step 2: 运行构建**

Run: `npm run build`
Expected: 构建成功无报错。

- [ ] **Step 3: 如有错误则修复,修复后提交**

```bash
git add -A
git commit -m "fix: 修复权限对接的类型/构建问题"
```

如果无错误则跳过此步。
