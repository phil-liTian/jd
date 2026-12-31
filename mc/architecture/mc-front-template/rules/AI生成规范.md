# AI生成代码规范 (305)

## 规则来源

本规范的主源在 `@../docs/architecture/ai-code-conventions.md`，此处仅为 joycode 规则入口。
若 `@` 引用未生效，请直接读取项目根 `docs/architecture/ai-code-conventions.md` 文件内容。

## 适用范围

- AI 生成 `views/<domain>/*.vue` 中的列表页、表单页、详情页
- AI 生成 `components/business/*` 中的表格/表单封装

## 核心约束速查

### 表格

- 分页器右对齐（`justify-content: flex-end`），layout 含 `total, sizes, jumper`
- 操作列 `fixed="right"`，列名「操作」，`align="center"`
- 操作列宽度三档：按钮 ≤2 用 `120px`，=3 用 `160px`，≥4 用 `180px`
- 按钮数 ≥ 4 时折叠为「前 2 平铺 + el-dropdown 更多」
- 折叠阈值用常量 `ACTION_COLLAPSE_THRESHOLD = 3`，放 `src/config/constants.ts`
- 危险操作按下拉项 `divided` 分隔

### 表单

- `label-width="110px"` 写在 `<el-form>` 上
- 长 label 单项扩展到 `140px`，不改整表默认值
- 文本输入框带 `maxlength`（默认 `200`）+ `show-word-limit`
- 必填项 `rules` 配 `required: true`，trigger 用 `blur`（select 用 `change`）
- placeholder：必填「请输入+字段名」，可选项「请输入+字段名（选填）」
- 重置用 `formRef.value?.resetFields()`，不手动 assign

完整规则、代码模板与 AI 自检 checklist 见主源文件。
