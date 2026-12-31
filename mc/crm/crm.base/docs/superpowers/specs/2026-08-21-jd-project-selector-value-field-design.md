# jd-project-selector 支持指定绑定值字段（id / businessId）

## 背景与动机

当前 `jd-project-selector` 组件在不同 `selectorType` 下硬编码使用不同的 ID 字段：

- `selectorType === 'projectGroup'` → 绑定 `project.id`
- `selectorType === 'project' | 'organization'` → 绑定 `item.businessId`

这导致：

1. 使用方无法切换绑定字段。例如某些业务方接口入参只收 `businessId`，而他们调用的 `projectGroup` 选择器只能回吐 `id`，需要手动字段转换。
2. 组件内部 `id` / `businessId` 硬编码散落在主组件和两个子组件（`pool-selector`、`common-selector`）中，修改语义需要多处改动。

本设计引入一个 `valueField` prop，让使用方按需指定绑定 `id` 或 `businessId`，同时保持现有调用方零破坏。

## 目标

1. 使用方可通过 `valueField="id" | "businessId"` 指定 v-model 绑定的字段。
2. 现有所有调用方不传 `valueField` 时，行为与当前完全一致（零破坏）。
3. 组件内部 `id` / `businessId` 硬编码统一收敛到 `valueField`，便于后续维护。

## 非目标

- 不改变 `confirm` 事件的回传结构（仍回传完整 `Project` 对象，调用方自行取字段）。
- 不改变 `modelValue: number` / `modelValueList: number[]` 的 prop 类型（`id` 和 `businessId` 都是 number）。
- 不修改后端接口或 `BusinessPoolDetail` 类型（`projectGroup` 接口确实只有 `id`，没有 `businessId`，这一约束由默认值规则兜底）。
- 不做运行时字段探测（例如自动判断数据里有没有 `businessId`），显式优先 + 按 `selectorType` 推导默认。

## 设计

### 新增 prop：`valueField`

```ts
valueField: {
  type: String as () => 'id' | 'businessId',
  default: undefined
}
```

### 默认值规则（computed 解析）

主组件内新增 computed：

```ts
const resolvedValueField = computed<'id' | 'businessId'>(() => {
  if (props.valueField) return props.valueField;
  return props.selectorType === 'projectGroup' ? 'id' : 'businessId';
});
```

规则：

- 显式传 `valueField` 时，一律以显式值为准。
- 未传时：
  - `projectGroup` → `'id'`（对应接口 `BusinessPoolDetail` 只有 `id` 字段）
  - `project` / `organization` → `'businessId'`（保持现状）

这样所有现有调用方无需任何改动；需要切换字段时一行 prop 搞定。

### 影响范围

`valueField` 需要在三个组件中生效：

#### 1. `jd-project-selector.vue`（主组件）

- 新增 `valueField` prop 与 `resolvedValueField` computed。
- `syncConfirmedItems`：匹配键从硬编码 `businessId` 改为 `resolvedValueField`。
  - 单选：`sourceList.find(p => p[resolvedValueField] === selectedProjectId.value)`
  - 多选：`sourceList.filter(p => selectedProjectIds.value.includes(p[resolvedValueField]))`
- `selectedProject` / `selectedItems`：filter / find 改用 `resolvedValueField`。
- `handleTriggerRemove`：`confirmedItems` 过滤改用 `resolvedValueField`。
- 将 `resolvedValueField` 作为 prop 传给 `pool-selector` 和 `common-selector`。

#### 2. `pool-selector.vue`

- 新增 `valueField` prop（必填，不设默认）。
- `el-radio` / `el-checkbox` 的 `:value` / `:label` 从硬编码 `project.id` 改为 `project[valueField]`。
- `selectedProject` / `selectedItems` 计算属性的匹配键改用 `valueField`。
- `removeItem` 接收的 ID 语义跟随 `valueField`。

#### 3. `common-selector.vue`

- 新增 `valueField` prop（必填，不设默认）。
- `selectedProjectIds.includes(item.businessId)` → `selectedProjectIds.includes(item[valueField])`。
- `el-radio` / `el-checkbox` 的 `:value` 从硬编码 `item.businessId` 改为 `item[valueField]`。
- `handleCheckboxChange` 接收的 ID 语义跟随 `valueField`。
- `removeItem` 同理。

### 子组件间传递

主组件将 `resolvedValueField` 传给 `pool-selector` 和 `common-selector`：

```vue
<PoolSelector :value-field="resolvedValueField" ... />
<CommonSelector :value-field="resolvedValueField" ... />
```

子组件的 `valueField` prop **不设默认值**（必填），避免子组件各自推导默认导致与主组件不一致。

### 保留项

- `Project` interface 已同时含 `id` 和 `businessId`，无需改类型定义。
- `getProjectListByIds` 接口入参 `ids` 仍按调用方传入的 `modelValue` / `modelValueList` 原样传入。字段含义由调用方负责：如果调用方用 `valueField="businessId"`，那么 `modelValue` 传的就是 `businessId`，接口能否按 `businessId` 查询需要调用方自行确认。本组件只负责"绑定哪个字段"的一致性，不负责接口语义转换。
- `readme.md` 需补充 `valueField` prop 文档与示例。

## 测试策略

在 `src/views/demo/` 下补充一个 demo 页面（沿用 `demo-accompany` 约定），验证：

1. `projectGroup` 单选 + 不传 `valueField` → 反显正确（使用 `id`）。
2. `projectGroup` 多选 + `valueField="id"` → 反显正确。
3. `project` 单选 + 不传 `valueField` → 反显正确（使用 `businessId`）。
4. `project` 多选 + `valueField="id"` → 反显正确（切换到 `id`）。
5. `organization` 多选 + 不传 `valueField` → 反显正确。
6. trigger 插槽的 `remove` 在两种 `valueField` 下都能正确移除。

边界（由 demo 手测）：

- 切换 `selectorType` 后 `valueField` 默认值自动跟随。
- 弹窗关闭 / 重开流程中 `confirmedItems` 不被反向清空（现有逻辑保留）。

## 破坏面

- 现有调用方零破坏：不传 `valueField` 时默认值规则与当前行为完全一致。
- 子组件 `pool-selector` / `common-selector` 新增必填 prop `valueField` —— 这两个子组件目前只在 `jd-project-selector` 内部使用，没有外部直接调用，因此不会破坏外部代码。

## 变更文件清单

1. `src/components/jd-business/jd-project-selector/jd-project-selector.vue` — 新增 prop、computed、改造匹配逻辑、向子组件传 prop。
2. `src/components/jd-business/jd-project-selector/pool-selector.vue` — 新增 prop、改造 radio/checkbox 取值。
3. `src/components/jd-business/jd-project-selector/common-selector.vue` — 新增 prop、改造 radio/checkbox 取值。
4. `src/components/jd-business/jd-project-selector/readme.md` — 补充 `valueField` 文档与示例。
5. `src/views/demo/` 下新增 demo 页面（若 `demo-accompany` skill 要求，则同步注册 demo 菜单）。
