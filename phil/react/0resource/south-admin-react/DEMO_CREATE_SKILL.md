# demo-create Skill 文档

> 路径：`.claude/skills/demo-create/`
>
> 用途：基于项目 CRUD 模板快速生成后台管理系统的标准增删改查页面代码。

---

## 概述

`demo-create` 是一个 AI 代码生成技能（Skill），为 south-admin-react 项目量身定制。它通过交互式收集业务信息，然后调用 Python 脚本一键生成完整的 CRUD 模块代码，包括 API 接口、数据模型、页面组件和国际化文件。

**核心价值**：将一个新 CRUD 模块的开发从 30-60 分钟缩减至 1-2 分钟。

---

## 目录结构

```
.claude/skills/demo-create/
├── SKILL.md                    # 技能定义文件（AI 读取的指令）
└── scripts/
    ├── generate.py             # Python 代码生成核心脚本
    ├── run.sh                  # Bash 包装脚本
    ├── config.example.json     # 配置文件示例
    └── README.md               # 脚本使用说明
```

---

## 工作原理

### 1. 触发方式

在 AI 对话中执行 `/demo-create` 命令，AI 会加载 `SKILL.md` 中的指令，进入交互式信息收集流程。

### 2. 信息收集

AI 会逐步向用户确认以下信息：

| 参数 | 说明 | 示例 |
|---|---|---|
| `moduleName` | 模块名称（PascalCase） | `Product`、`Article` |
| `apiPath` | API 路径前缀 | `/product`、`/content/article` |
| `permissionPrefix` | 权限前缀路径 | `/product` |
| `pageMode` | 页面模式 | `modal`（弹窗）或 `page`（独立页面） |
| `enableI18n` | 是否开启国际化 | `true` / `false` |
| `fatherPath` | 父路径（仅 page 模式） | `/system/user` |
| `zhTitle` / `enTitle` | 中英文标题（仅 page 模式） | `用户` / `User` |
| `fields` | 业务字段列表 | 见下方字段配置 |

### 3. 字段配置

每个字段支持以下属性：

| 属性 | 类型 | 说明 |
|---|---|---|
| `dataIndex` | string | 字段名（camelCase） |
| `label_zh` | string | 中文标签（AI 智能生成） |
| `label_en` | string | 英文标签（AI 智能生成） |
| `component` | string | 组件类型 |
| `search` | boolean | 是否出现在搜索栏 |
| `table` | boolean | 是否出现在表格列 |
| `form` | boolean | 是否出现在新增/编辑表单 |
| `required` | boolean | 是否必填 |
| `width` | number | 表格列宽度（默认 200） |

**支持的组件类型：**

- `Input` — 输入框
- `InputNumber` — 数字输入框
- `Select` — 下拉选择
- `DatePicker` — 日期选择器
- `RangePicker` — 日期范围选择
- `TextArea` — 文本域
- `Switch` — 开关
- `Upload` — 文件上传

### 4. 代码生成

收集完信息后，AI 组装 JSON 配置并调用 Python 脚本：

```bash
python3 .claude/skills/demo-create/scripts/generate.py '<config_json>'
```

脚本自动完成：
1. 创建必要目录
2. 生成所有文件
3. 运行 `prettier` 格式化
4. 输出生成进度

---

## 生成的文件

### Modal 模式（弹窗新增/编辑）

```
src/servers/{modulePath}.ts              # API 接口文件
src/pages/{modulePath}/
├── index.tsx                            # 主页面（列表 + 弹窗表单）
└── model.ts                             # 数据模型（搜索/表格/表单配置）
src/locales/zh/{modulePath}.ts           # 中文翻译（enableI18n=true）
src/locales/en/{modulePath}.ts           # 英文翻译（enableI18n=true）
```

### Page 模式（独立页面新增/编辑）

```
src/servers/{modulePath}.ts              # API 接口文件
src/pages/{modulePath}/
├── index.tsx                            # 列表页（点击跳转到操作页）
├── model.ts                             # 数据模型
└── option.tsx                           # 独立操作页（新增/编辑表单）
src/locales/zh/{modulePath}.ts           # 中文翻译（enableI18n=true）
src/locales/en/{modulePath}.ts           # 英文翻译（enableI18n=true）
```

---

## 生成代码说明

### API 文件

为模块生成标准 CRUD 接口函数：

```typescript
// src/servers/product.ts
export function getProductPage(data) { /* 分页查询 */ }
export function getProductById(id) { /* 根据ID查询 */ }
export function createProduct(data) { /* 新增 */ }
export function updateProduct(id, data) { /* 编辑 */ }
export function deleteProduct(id) { /* 删除 */ }
export function batchDeleteProduct(data) { /* 批量删除 */ }
```

### Model 文件

声明式配置搜索栏、表格列、表单字段：

```typescript
// src/pages/product/model.ts
export const searchList = (t: TFunction): BaseSearchList[] => [/* 搜索字段 */];
export const tableColumns = (t: TFunction, optionRender): TableColumn[] => [/* 表格列 */];
export const createList = (t: TFunction): BaseFormList[] => [/* 表单字段 */];
```

### Page 文件

完整的 CRUD 页面组件，包含：
- 权限控制（`checkPermission`）
- 分页列表
- 搜索功能
- 新增/编辑弹窗或路由跳转
- 删除确认
- KeepAlive 激活刷新（`useEffectOnActive`）
- 国际化支持

### 国际化文件

```typescript
// src/locales/zh/product.ts
export default {
  name: '产品名称',
  code: '产品编码',
  price: '价格',
};

// src/locales/en/product.ts
export default {
  name: 'Product Name',
  code: 'Product Code',
  price: 'Price',
};
```

---

## 使用示例

### 示例 1：产品管理模块（弹窗模式）

**输入配置：**

```json
{
  "module_name": "Product",
  "api_path": "/product",
  "permission_prefix": "/product",
  "page_mode": "modal",
  "enable_i18n": true,
  "fields": [
    { "dataIndex": "name", "label_zh": "产品名称", "label_en": "Product Name", "component": "Input", "search": true, "table": true, "form": true, "required": true },
    { "dataIndex": "code", "label_zh": "产品编码", "label_en": "Product Code", "component": "Input", "search": true, "table": true, "form": true, "required": true },
    { "dataIndex": "price", "label_zh": "价格", "label_en": "Price", "component": "InputNumber", "search": false, "table": true, "form": true, "required": true, "width": 120 },
    { "dataIndex": "status", "label_zh": "状态", "label_en": "Status", "component": "Switch", "search": false, "table": true, "form": true, "required": false, "width": 100 }
  ]
}
```

**生成文件：**
- `src/servers/product.ts`
- `src/pages/product/model.ts`
- `src/pages/product/index.tsx`
- `src/locales/zh/product.ts`
- `src/locales/en/product.ts`

### 示例 2：文章管理模块（独立页面模式）

**输入配置：**

```json
{
  "module_name": "Article",
  "api_path": "/content/article",
  "permission_prefix": "/content/article",
  "page_mode": "page",
  "enable_i18n": false,
  "fields": [
    { "dataIndex": "title", "label_zh": "标题", "label_en": "Title", "component": "Input", "search": true, "table": true, "form": true, "required": true },
    { "dataIndex": "content", "label_zh": "内容", "label_en": "Content", "component": "TextArea", "search": false, "table": false, "form": true, "required": false },
    { "dataIndex": "author", "label_zh": "作者", "label_en": "Author", "component": "Input", "search": true, "table": true, "form": true, "required": true }
  ]
}
```

**生成文件：**
- `src/servers/article.ts`
- `src/pages/article/model.ts`
- `src/pages/article/index.tsx`
- `src/pages/article/option.tsx`（独立页面模式额外生成）

---

## 与 VSCode 代码片段的关系

该 Skill 是 `.vscode/south.code-snippets` 中代码片段的 **AI 增强版**：

| 对比项 | VSCode 代码片段 | demo-create Skill |
|---|---|---|
| 触发方式 | 手动输入 `demoPage` 等前缀 | 对话式 `/demo-create` |
| 自定义程度 | 需手动替换 `XXX` 占位符 | AI 自动填充所有业务信息 |
| 文件生成 | 一个片段对应一个文件 | 一次生成全部文件 |
| 字段配置 | 手动逐个编写 | 声明式配置自动生成 |
| 国际化 | 手动创建翻译文件 | 自动生成中英文翻译 |
| 格式化 | 需手动运行 prettier | 自动格式化 |

---

## 技术实现细节

### Python 脚本（generate.py）

- **`CodeGenerator` 类**：核心生成器，负责组装各个文件的代码内容
- **`generate_api_file()`**：生成 API 接口代码
- **`generate_model_file()`**：生成搜索/表格/表单的声明式配置
- **`generate_page_file()`**：生成完整的页面组件代码
- **`generate_i18n_files()`**：生成国际化翻译文件
- **`write_files()`**：创建目录、写入文件、运行 prettier

### 依赖要求

- Python 3.6+
- Node.js（用于 `npx prettier` 格式化）

---

## 注意事项

1. 生成的文件会**覆盖**已存在的同名文件，使用前请确认
2. 字段的中英文标签由 AI 根据业务语境智能生成，同一字段名在不同模块中会生成不同的翻译
3. 生成的代码遵循项目既有的代码风格和组件使用规范
4. 路由会通过 Vite glob 自动注册，无需手动配置
5. 权限需要在后端和菜单配置中添加对应条目才能生效
