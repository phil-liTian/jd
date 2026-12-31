# 子项嵌套子项（list in list）支持设计

## 目标

让 `list` 类型的子项自身也能再挂 `list` 类型子项，实现任意层级的嵌套列表，**配置结构定义**和**配置值填写**两侧都要可用。

示例结构（2 层嵌套）：

```
Tab
└─ banners (list)
    ├─ title (input)
    └─ items (list)          ← 子项下再挂 list
        ├─ name (input)
        ├─ image (image)
        └─ links (list)      ← 第 3 层
            ├─ text (input)
            └─ url (link)
```

---

## 现状分析

### ✅ 结构定义侧（ConfigItemTable.vue）——已支持递归

`ConfigItemTable.vue:252-260` 的「管理子项」弹窗内递归复用了 `<config-item-table>`：

```vue
<config-item-table
  :config-items="currentSubItems"
  :config-item-types="configItemTypes"
  :config-item-rules="configItemRules"
  @remove-item="removeSubItem"
  @add-item="handleDialogAddItem"
  @sort-data="handleSubItemSort"
/>
```

子项被设为 `list` 类型时，`handleTypeChange`（`ConfigItemTable.vue:597-609`）会自动初始化 `children: []`，操作列也会出现「管理子项」按钮。所以**定义任意层级嵌套已经可用**。

#### 定义侧遗留问题（非阻塞，建议清理）

1. **`removeSubItem` 重复定义**：`ConfigItemTable.vue:582` 和 `:618` 同名方法，后者覆盖前者，第 582 行的 confirm 版本是死代码。
2. **`showConfigItems` 死代码**：`ConfigItemTable.vue:283-288` 剥离 `children` 字段，但模板未引用，未生效。
3. **`addSubItemToParent` / `handleDialogAddItem` 空操作**：`ConfigItemTable.vue:640-649` 递归组件自行处理子项，这两个方法仅 `console.log`，可删。

### ✅ 数据初始化（ConfigDetail.vue）——已递归

`ConfigDetail.vue:230-283` 的 `initFormDataRecursive` 对 `list` 类型已递归处理 `item.children`，多层嵌套数据初始化天然成立。

### ❌ 值填写侧（ConfigListItem.vue + FormItemRenderer.vue）——不支持嵌套

这是**核心缺口**：

- `ConfigListItem.vue:42-51` 顶层 `list` 渲染为可拖拽表格，列由 `item.children` 生成，每个单元格用 `FormItemRenderer` 渲染。
- `FormItemRenderer.vue` **没有 `list` 分支**，`list` 类型子项会落到 `:162` 的 `else`，直接 `{{ value[item.key] }}` 把数组当字符串显示。

结论：**子项为 `list` 时，值无法填写**。需要让 `FormItemRenderer` 能递归渲染嵌套列表。

---

## 设计方案

### 思路：抽取可复用的 `NestedListTable.vue`

把 `ConfigListItem.vue` 中「添加按钮 + 可拖拽表格 + 动态列 + 操作列」这段逻辑抽成独立组件 `NestedListTable.vue`，供两处复用：

```
ConfigListItem.vue（顶层 list）
  └─ NestedListTable.vue
        └─ 单元格 → FormItemRenderer.vue
              └─ list 类型 → NestedListTable.vue   ← 递归
```

递归闭环：`NestedListTable` 的列单元格用 `FormItemRenderer`，`FormItemRenderer` 遇 `list` 类型渲染 `NestedListTable`，自然支持任意层级。

### 新组件：NestedListTable.vue

**职责**：根据一个 `list` 类型配置项定义 `item` 和所在行数据 `rowValue`，渲染该层级的列表表格。

**Props**

| 属性 | 类型 | 说明 |
|------|------|------|
| item | Object | `list` 类型配置项定义（含 `children`、`key`、`name`） |
| value | Object | 当前行数据对象，`value[item.key]` 为本层数组 |
| isInit | Boolean | 是否初始化完成（透传给 FormItemRenderer） |
| itemPrefix | String | 字段前缀（用于 link 等场景） |
| richtextInDialog | Boolean | 富文本是否弹窗编辑（透传） |
| depth | Number | 当前嵌套深度，从 1 起；达到上限降级为弹窗编辑 |

**内部逻辑**（迁移自 `ConfigListItem.vue:17-72`）

- `getTableData()`：返回 `value[item.key]` 数组
- `addNestedListItem()`：往 `value[item.key]` push 一个新行，按 `item.children` 递归初始化（复用 `ConfigDetail.initFormDataRecursive` 的同款逻辑，建议提到工具函数）
- `removeNestedListItem(index)`：删除并提示
- `handleTableSort()`：拖拽后写回 `value[item.key]`
- `getColumnWidth(type)`：列表类型返回较大宽度（如 320），其余沿用原映射
- 列渲染：`v-for childItem in item.children`，单元格 `<FormItemRenderer :item="childItem" :value="scope.row" :mode="'table'" ... />`，当 `childItem.type === 'list'` 时 FormItemRenderer 内部回渲染 `<NestedListTable>`

**深度保护**

为避免表格嵌表格导致 UI 失控，`depth >= 3` 时改为「弹窗编辑」：单元格显示按钮 `管理子列表（N 项）`，点击打开 `el-dialog`，弹窗内用 `NestedListTable`（`depth` 重置或继续递增但仅在弹窗内展开）。这样第 3 层及更深的不在父表格里挤，UX 更可控。

### FormItemRenderer.vue 改动

新增 `list` 分支：

```vue
<div v-else-if="item.type === 'list'" class="nested-list-cell">
  <nested-list-table
    :item="item"
    :value="value"
    :is-init="isInit"
    :item-prefix="itemPrefix"
    :richtext-in-dialog="richtextInDialog"
    :depth="depth + 1"
  />
</div>
```

新增 prop `depth: { type: Number, default: 1 }`。

### ConfigListItem.vue 改动

顶层 `list` 分支改为复用 `NestedListTable`：

```vue
<el-form-item v-else-if="item.type === 'list'" :label="item.name" ...>
  <nested-list-table
    :item="item"
    :value="formData"
    :is-init="isInit"
    :item-prefix="itemPrefix"
    richtext-in-dialog
    :depth="1"
  />
  <div class="item-description" v-if="item.description">{{ item.description }}</div>
</el-form-item>
```

注意：`value` 传 `formData`（整个 values 对象），因为 `formData[item.key]` 才是数组——与原 `getTableData(item.key)` 语义一致。

### 公共逻辑抽取

`ConfigDetail.vue:230-283` 的 `initFormDataRecursive` 和 `ConfigListItem.vue:195-203` 的 `initNestedFormData` 逻辑重复，且 `NestedListTable.addNestedListItem` 也要用同款递归初始化。建议抽到 `configList2/utils.js`：

```js
// 根据 configItems 定义，把已有值 configValues 合并到 targetData
export function initFormDataRecursive(configItems, configValues, targetData) { ... }

// 给一行数据按 children 定义初始化空字段
export function initRowData(childrenConfig, rowData) { ... }
```

`ConfigDetail`、`NestedListTable` 都引用，避免三处副本漂移。

---

## 数据流

**保存的配置值 JSON**（`configValuesJson`）示例：

```json
{
  "banners": [
    {
      "id": 1,
      "title": "首页 banner",
      "items": [
        {
          "id": 1,
          "name": "活动 A",
          "image": "xxx.jpg?width=200&height=100",
          "links": [
            { "id": 1, "text": "详情", "url": "..." }
          ]
        }
      ]
    }
  ]
}
```

每一层都是 `数组 + 行对象`，行对象里的 `list` 字段又是数组，天然递归。`saveValue` 直接 `JSON.stringify(formData.values)` 即可，**后端无需改动**（`configValuesJson` 是透传字符串）。

---

## 边界与约束

| 场景 | 处理 |
|------|------|
| 嵌套 ≥ 3 层 | `NestedListTable` 改弹窗模式，避免表格嵌表格过深 |
| `list` 子项无 `children` | 渲染空表 + 「请先在结构编辑中添加子项」提示 |
| 行 `id` 重复 | 各层独立按本数组 `maxId+1` 生成，层间不冲突 |
| 拖拽排序 | 各层 `el-draggable-table` 独立 `@sort-data`，仅写回本层 `value[item.key]` |
| 富文本深层嵌套 | `richtextInDialog` 透传到所有层，保持弹窗编辑 |
| `supportLink` | 仅 `image`/`input` 可用，`list` 类型忽略 |
| 旧数据无嵌套 | `initFormDataRecursive` 已递归，向后兼容 |
| 列宽 | `list` 类型列宽给 320+，单元格内 `overflow: auto` |

---

## 实施步骤（文件级）

1. **新建 `NestedListTable.vue`**：迁移 `ConfigListItem.vue:17-72` 的列表表格逻辑，加 `depth` prop 与深度保护弹窗。
2. **新建 `configList2/utils.js`**：抽 `initFormDataRecursive` / `initRowData`，`ConfigDetail.vue` 改为引用。
3. **改 `FormItemRenderer.vue`**：新增 `list` 分支调用 `NestedListTable`，新增 `depth` prop。
4. **改 `ConfigListItem.vue`**：顶层 `list` 分支改为 `<NestedListTable>`，删除内联表格代码。
5. **清理 `ConfigItemTable.vue`**：删重复的 `removeSubItem`、`showConfigItems`、空方法（可选，单独提交）。
6. **校验**：每改一个 `.vue`/`.js` 文件后跑 `npx vue-cli-service lint` 或 `node --check` 等价校验。

---

## 验证清单

- [ ] 结构定义：在 ConfigEdit 中创建 2 层嵌套 list（banners→items），能正常添加/删除/排序子项，保存后重新打开结构一致
- [ ] 值填写：在 ConfigDetail 中为 2 层嵌套 list 添加行、填值、删除行、拖拽排序，保存后重新加载值一致
- [ ] 3 层嵌套：第 3 层以弹窗形式编辑，不破坏父表格布局
- [ ] 数据兼容：旧的单层 list 配置加载、保存正常
- [ ] 复制/粘贴配置：嵌套结构 JSON 完整保留，粘贴后 ID 重建正确
- [ ] 各类型子项（input/image/richtext/datetime/color/link/select/radio-group/list）在嵌套表格单元格内均能正常渲染
- [ ] 图片上传：嵌套场景下宽高拼接 `?width=&height=` 与现有格式一致（注意当前 working copy 已统一为 `?width=&height=` 格式）
