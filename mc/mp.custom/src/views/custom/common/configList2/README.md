# configList2 - 通用配置管理模块

## 概述

`configList2` 是一套通用的动态配置管理系统，支持配置项的结构化定义、多Tab分组、拖拽排序、多种字段类型渲染，以及配置的增删改查、同步、复制粘贴等操作。

## 模块架构

```
┌─────────────────────────────────────────────────────┐
│                    index.vue                         │
│                  配置列表页（入口）                    │
│              搜索 / 新增 / 跳转编辑                   │
└──────────────────────┬──────────────────────────────┘
                       │
          ┌────────────┼────────────┐
          ▼                         ▼
┌──────────────────┐      ┌──────────────────┐
│  ConfigEdit.vue  │      │ ConfigDetail.vue  │
│  配置结构编辑页   │      │  配置值填写页      │
│  (定义有哪些字段) │      │  (填写字段值)      │
└────────┬─────────┘      └────────┬─────────┘
         │                         │
         ▼                         ▼
┌──────────────────┐      ┌──────────────────┐
│ConfigItemTable   │      │ ConfigListItem   │
│  配置项表格编辑   │      │  配置项列表渲染    │
│  (可拖拽/子项)    │      │  (表单+嵌套表格)  │
└──────────────────┘      └────────┬─────────┘
                                   │
                          ┌────────┼────────┐
                          ▼                 ▼
                  ┌──────────────┐  ┌──────────────┐
                  │FormItemRenderer│ │ LinkSelector │
                  │ 表单项渲染器   │ │  链接选择器   │
                  └──────────────┘  └──────────────┘
```

## 文件说明

### index.vue — 配置列表页

配置管理的入口页面，展示所有配置的列表，支持搜索和跳转。

**功能：**
- 按「配置键」和「配置名称」搜索配置列表
- 跳转到新增配置页（`ConfigEdit2`）
- 跳转到编辑配置页（`ConfigEdit2/:key`）
- 使用 `customTable` 组件实现分页列表

**依赖 API：** `getConfigList`

**路由路径：** `/a/custom/common/configList2`

---

### ConfigEdit.vue — 配置结构编辑页

定义配置的结构（有哪些字段、字段类型、Tab分组等），是配置的"元数据"编辑器。

**功能：**
- **基本信息**：配置Key（编辑时不可修改）、配置名称、配置描述
- **Tab管理**：新增/删除Tab，双击Tab名称可编辑，至少保留一个Tab
- **配置项管理**：通过 `ConfigItemTable` 组件在每个Tab下增删配置项
- **权限点设置**：设置访问该配置所需的权限点
- **保存配置**：表单验证后调用 `saveConfig` API
- **同步到其他商场**：输入目标商场ID，将配置结构同步过去
- **复制/粘贴配置**：将配置结构JSON复制到剪贴板，或从剪贴板粘贴覆盖当前表单
- **复制配置链接**：生成配置详情页链接并复制

**数据格式（保存时）：**
```json
{
  "tabs": [
    {
      "id": 1,
      "name": "默认配置",
      "configItems": [...]
    }
  ],
  "permissions": "..."
}
```

**兼容性：** 支持旧格式（`configItems` 数组）自动转换为新格式（`tabs` 数组）

**依赖 API：** `saveConfig`, `getConfig`

**路由路径：** `/a/custom/common/ConfigEdit2` / `/a/custom/common/ConfigEdit2/:key`

---

### ConfigDetail.vue — 配置值填写页

根据 `ConfigEdit` 定义的结构，渲染表单供用户填写实际的配置值。

**功能：**
- 按 Tab 分组显示配置项表单
- 使用 `ConfigListItem` 渲染各类型表单控件
- 保存配置值（调用 `saveValue` API）
- 重置表单
- 兼容新旧数据格式

**数据格式（保存时）：**
```json
{
  "fieldName1": "value1",
  "listField": [
    { "childKey1": "val1", "childKey2": "val2" }
  ]
}
```

**依赖 API：** `getValue`, `saveValue`

**路由路径：** `/a/custom/common/configDetail2/:key`

---

### ConfigItemTable.vue — 配置项表格编辑组件

在 `ConfigEdit` 页面中使用，以可拖拽表格形式管理配置项。

**功能：**
- **拖拽排序**：使用 `ElDraggableTable` 实现行拖拽
- **配置项编辑**：名称、Key、类型、描述
- **类型切换**：选择类型后自动处理 `children` 属性
- **选项配置弹窗**：`select` 和 `radio-group` 类型可配置选项（值、名称、预览类型、预览内容）
- **子项管理弹窗**：`list` 类型可管理子配置项（递归使用自身组件）
- **支持链接开关**：`image` 和 `input` 类型可开启链接支持

**Props：**

| 属性 | 类型 | 说明 |
|------|------|------|
| configItems | Array | 配置项数据数组 |
| configItemTypes | Array | 可选的配置项类型列表 |
| configItemRules | Object | 配置项验证规则 |

**Events：**

| 事件 | 参数 | 说明 |
|------|------|------|
| remove-item | index | 删除配置项 |
| add-item | { parentIndex, ...data } | 添加子项 |
| sort-data | { data, oldIndex, newIndex } | 拖拽排序完成 |

---

### ConfigListItem.vue — 配置项列表渲染组件

在 `ConfigDetail` 页面中使用，渲染配置项的表单控件。

**功能：**
- 遍历配置项，非 `list` 类型用 `FormItemRenderer` 渲染
- `list` 类型渲染为可拖拽的嵌套表格，支持添加/删除行
- 表格列根据子项类型动态生成
- 拖拽排序支持

**Props：**

| 属性 | 类型 | 说明 |
|------|------|------|
| configItems | Array | 配置项定义数组 |
| formData | Object | 表单数据对象（双向绑定） |
| itemPrefix | String | 字段前缀（Tab key） |
| isInit | Boolean | 是否初始化完成 |

---

### FormItemRenderer.vue — 表单项渲染器

根据配置项类型渲染对应的表单控件，是核心的渲染组件。

**支持的配置项类型：**

| 类型值 | 控件 | 说明 |
|--------|------|------|
| `input` | el-input | 文本输入，可选链接支持 |
| `image` | custom-upload | 图片上传，可选链接支持，自动获取图片宽高 |
| `richtext` | QuillEditor | 富文本编辑，table模式下弹窗编辑 |
| `datetime` | el-date-picker | 日期时间选择 |
| `color` | el-color-picker + el-input | 颜色选择，可手动输入色值 |
| `select` | el-select | 下拉选择，选中后显示选项预览 |
| `radio-group` | el-radio-group | 单选按钮组，选中后显示选项预览 |
| `link` | LinkSelector | 链接选择 |
| `list` | — | 列表类型（由 ConfigListItem 处理） |
| `category-article` | el-cascader | 文章分类选择（懒加载，可多选） |
| `category-activity` | el-cascader | 活动分类选择（可多选） |
| `category-promotion` | el-cascader | 优惠分类选择（可多选） |
| `category-tuan` | el-cascader | 团购分类选择（可多选） |
| `category-gift` | el-cascader | 积分换礼分类选择（可多选） |

**Props：**

| 属性 | 类型 | 说明 |
|------|------|------|
| item | Object | 配置项定义对象 |
| value | Object | 值对象（v-model绑定） |
| isInit | Boolean | 是否初始化完成 |
| size | String | 控件尺寸 |
| mode | String | 渲染模式：`form` / `table` |
| itemPrefix | String | 字段前缀 |
| rowIndex | Number | 表格行索引 |
| richtextInDialog | Boolean | 富文本是否在弹窗中编辑 |

---

### LinkSelector.vue — 链接选择器

封装了 `custom-system` 组件的链接选择器，支持弹窗选择链接。

**功能：**
- 未选择时显示按钮，点击打开链接选择弹窗
- 已选择后显示链接文本，可点击编辑
- 通过 `custom-system` 组件获取链接数据

**Props：**

| 属性 | 类型 | 说明 |
|------|------|------|
| value | String/Object | 链接值（支持v-model） |
| size | String | 控件尺寸 |
| placeholder | String | 占位文本 |
| isInit | Boolean | 是否初始化完成 |

## 配置项数据结构

### 配置项定义（ConfigItem）

```typescript
interface ConfigItem {
  id: number
  name: string           // 配置项名称
  key: string            // 配置项Key（字段标识）
  type: string           // 类型：input|image|richtext|datetime|color|link|list|select|radio-group|category-*
  description: string    // 描述信息
  supportLink: boolean   // 是否支持链接（image/input类型可用）
  multiple?: boolean      // 是否多选（category-* 分类类型可用）
  required?: boolean     // 是否必填
  hidden?: boolean        // 是否隐藏（填值界面不渲染、不参与必填校验，结构定义仍保留）
  options?: Option[]     // 选项列表（select/radio-group类型）
  children?: ConfigItem[] // 子配置项（list类型）
}

interface Option {
  value: string          // 选项值
  name: string           // 选项名称
  previewType: string    // 预览类型：none|image|text
  previewContent: string // 预览内容
}
```

### 分类选择（category-*）

分类类型（`category-article` / `category-activity` / `category-promotion` / `category-tuan` / `category-gift`）使用 `el-cascader` 渲染：

- **单选模式**（默认）：值为 `"父id|子id"` 字符串
- **多选模式**（开启 `multiple`）：值为 `["父id|子id", ...]` 字符串数组，每项为一条选中路径

在 `ConfigEdit` 配置项表格中勾选「多选」开关即可启用多选；旧的单值字符串会自动包裹为数组以兼容。

### 完整配置数据结构

```typescript
interface ConfigData {
  key: string            // 配置Key
  keyName: string        // 配置名称
  keyDescription: string // 配置描述
  configItemsJson: string // JSON字符串，结构为 { tabs: Tab[], permissions: string }
  configValuesJson: string // JSON字符串，结构为 { fieldName: value, ... }
  permissionPoint: string // 权限点
}

interface Tab {
  id: number
  name: string
  key?: string
  configItems: ConfigItem[]
}
```

## 外部依赖

| 依赖 | 来源 | 用途 |
|------|------|------|
| `customTableV2` | `@/components/customTableV2` | 分页列表组件 |
| `ElDraggableTable` | `@/components/ElDraggableTable` | 可拖拽表格组件 |
| `customUpload` | `@/components/customUpload` | 图片上传组件 |
| `QuillEditor` | `@/components/QuillEditor` | 富文本编辑器 |
| `customSystem` | `@/components/custom-system` | 链接选择系统组件 |
| `OptionPreview` | `@/components/OptionPreview` | 选项预览组件 |
| `handleClipboard` | `@/utils/clipboard` | 剪贴板工具 |
| `formatImgUrl` | `@/utils` | 图片URL格式化 |
| `getConfigList/saveConfig/getConfig/getValue/saveValue` | `@/api/customPage/customPageApi` | 配置相关API |

## 路由配置

| 路径 | 组件 | 说明 |
|------|------|------|
| `/a/custom/common/configList2` | index.vue | 配置列表 |
| `/a/custom/common/ConfigEdit2` | ConfigEdit.vue | 新增配置 |
| `/a/custom/common/ConfigEdit2/:key` | ConfigEdit.vue | 编辑配置 |
| `/a/custom/common/configDetail2/:key` | ConfigDetail.vue | 配置详情（填值） |