# AI 生成代码规范：表格与表单

> 本文档约束 AI 在 template-crm 项目中生成表格、表单代码时的统一约定。
> 文档定位：架构基线（`frontend-architecture.md`）管"分层/边界/选型"，本文档管"具体组件怎么写"。两者互补，不冲突。
> 技术栈：element-plus 原生组件（`el-table` + `el-pagination` + `el-form`），不依赖 `remoteApp/JD*`。
> 落地形式：纯文档约定，不抽公共封装组件。
> 强制性：所有条目默认 `[基线]`，AI 生成代码必须遵守；特殊场景需豁免时，PR 中显式说明理由。
> 适用范围：
>
> - ✅ AI 生成 `views/<domain>/*.vue` 中的列表页、表单页、详情页
> - ✅ AI 生成 `components/business/*` 中的表格/表单封装
> - ❌ 不约束纯展示组件（卡片、标签、状态徽章）
> - ❌ 不覆盖特殊场景（Dashboard 大屏表格、内嵌子表格），需豁免时在 PR 显式说明

---

## 1. 表格规范

### 1.1 分页器

- **位置**：右对齐，与表格底部右侧对齐。
- **实现**：`<el-pagination>` 外层包裹 `<div class="table-pagination">`，样式 `display: flex; justify-content: flex-end`。
- **默认 props**：
  - `layout="prev, pager, next, sizes"`（不显示总条数与跳页输入框）
  - `page-sizes="[20, 50, 100]"`
  - `default-page-size="20"`
  - `:background="true"`
- **上一页 / 下一页**：使用 `prev-text="上一页"` 和 `next-text="下一页"` 替换默认箭头图标，显示文字按钮。
- **total**：必带 `total` 字段，禁止用 `false` 隐藏总数。
- **代码模板**：

```vue
<div class="table-pagination">
  <el-pagination
    v-model:current-page="query.page"
    v-model:page-size="query.pageSize"
    prev-text="上一页"
    next-text="下一页"
    :total="total"
    :page-sizes="[20, 50, 100]"
    layout="prev, pager, next, sizes"
    :background="true"
    @size-change="handleSizeChange"
    @current-change="fetchList"
  />
</div>
```

### 1.2 操作列

- **位置**：表格**最后一列**。
- **固定方式**：`fixed="right"`（右侧固定），禁止 `fixed="left"` 或不固定。
- **列宽**：根据按钮数量按三档取值：
  - 按钮数 ≤ 2：`width="120px"`
  - 按钮数 = 3：`width="160px"`
  - 按钮数 ≥ 4：`width="180px"`
- **表头**：列名固定为「操作」，禁止「动作」「行为」等同义词。
- **对齐**：`align="center"`。

### 1.3 操作按钮折叠规则

| 按钮数 | 展示形式                            |
| ------ | ----------------------------------- |
| 1-2    | 全部平铺                            |
| 3      | 全部平铺                            |
| ≥ 4    | 前 2 个平铺 + `el-dropdown`「更多」 |

**实现要点**：

- 「更多」入口用 `el-dropdown` + `el-button` 组合，`trigger="click"`，箭头图标用 `ArrowDown`。
- 下拉项用 `el-dropdown-menu` + `el-dropdown-item`，每项带 `icon` 属性（与平铺按钮一致）。
- 危险操作（删除/停用）按下拉项 `divided` 分隔，文字红色。
- 折叠阈值抽成常量 `ACTION_COLLAPSE_THRESHOLD = 3`，放在 `src/config/constants.ts`（文件不存在时先创建），禁止在模板里硬编码 `3`。
- **常量语义**：`actions.length > ACTION_COLLAPSE_THRESHOLD` 时折叠（即按钮数 ≥ 4 时折叠，3 个全平铺）。判断时统一用 `>`，不用 `>=`，避免歧义。

### 1.4 操作列代码模板

```vue
<el-table-column label="操作" fixed="right" :width="actionColumnWidth" align="center">
  <template #default="{ row }">
    <el-button v-if="canView" link type="primary" @click="handleView(row)">查看</el-button>
    <el-button v-if="canEdit" link type="primary" @click="handleEdit(row)">编辑</el-button>
    <el-dropdown
      v-if="extraActions.length"
      trigger="click"
      @command="(cmd) => handleAction(cmd, row)"
    >
      <el-button link type="primary">
        更多<el-icon class="el-icon--right"><ArrowDown /></el-icon>
      </el-button>
      <template #dropdown>
        <el-dropdown-menu>
          <el-dropdown-item
            v-for="action in extraActions"
            :key="action.command"
            :command="action.command"
            :divided="action.danger"
          >
            {{ action.label }}
          </el-dropdown-item>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </template>
</el-table-column>
```

---

## 2. 表单规范

### 2.1 labelWidth 默认值与扩展

- **默认值**：`label-width="110px"`，写在 `<el-form>` 上，整表统一。
- **扩展上限**：`140px`，用于「统一社会信用代码」「法定代表人姓名」等长 label。
- **下限**：`90px`，仅用于搜索筛选条等紧凑场景，业务表单不主动收窄。
- **扩展方式**：在单个 `<el-form-item>` 上覆盖 `label-width="140px"`，**不**改 `<el-form>` 整体默认值。

```vue
<el-form :model="form" :rules="rules" label-width="110px">
  <el-form-item label="企业名称" prop="name">
    <el-input v-model="form.name" placeholder="请输入企业名称" />
  </el-form-item>
  <!-- 长 label 单独扩展 -->
  <el-form-item label="统一社会信用代码" prop="creditCode" label-width="140px">
    <el-input v-model="form.creditCode" />
  </el-form-item>
</el-form>
```

### 2.2 表单布局

- **label 位置**：`label-position="right"`（默认值，不显式写）。
- **行内 vs 块级**：业务表单用块级（默认）；顶部筛选条用 `inline` 模式，且筛选条不适用本节 labelWidth 约定（走筛选条单独约定，见 §4 延伸）。
- **栅格**：表单宽度 > 800px 时用 `el-row` + `el-col` 分两列，单列宽度 `:span="12"`；窄表单（< 800px）单列。
- **必填星号**：默认显示（`hide-required-asterisk="false"`），不主动隐藏。

### 2.3 表单项交互约定

- **placeholder**：
  - 必填项：「请输入 + 字段名」或「请选择 + 字段名」。
  - 可选项：「请输入 + 字段名（选填）」。
- **clearable**：输入框、下拉框默认 `clearable`，禁用态除外。
- **maxlength**：文本输入框必带 `maxlength`，默认 `200`；带 `show-word-limit`。
- **rules**：必填项 `required: true`，trigger 默认 `blur`（select 用 `change`）。

### 2.4 提交与重置

- 提交按钮区位于表单底部右侧，主按钮 `type="primary"`，次按钮「取消」。
- 取消按钮触发 `emit('cancel')` 或 `router.back()`，不在表单组件内硬编码跳转。
- 重置用 `formRef.value?.resetFields()`，不手动 `Object.assign(form, initialForm)`。

---

## 3. AI 生成 checklist

每次 AI 生成涉及表格/表单的代码时，按以下清单自检，PR 描述中需附上勾选结果。

### 3.1 表格 checklist

- [ ] 分页器 `justify-content: flex-end`，layout 为 `prev, pager, next, sizes`，使用 `prev-text="上一页"` / `next-text="下一页"`
- [ ] 操作列 `fixed="right"`，列名「操作」，`align="center"`
- [ ] 操作列宽度按 §1.2 三档（120/160/180）
- [ ] 按钮数 ≥ 4 时折叠为「前 2 + 更多下拉」
- [ ] 危险操作按下拉项 `divided` 分隔
- [ ] 折叠阈值用 `ACTION_COLLAPSE_THRESHOLD` 常量，不硬编码 `3`
- [ ] `v-for` 带稳定 `:key`，不用 index

### 3.2 表单 checklist

- [ ] `<el-form>` 上有 `label-width="110px"`
- [ ] 长 label 单项扩展到 `140px`，未改整表默认值
- [ ] 文本输入框带 `maxlength` + `show-word-limit`
- [ ] 必填项 `rules` 配 `required: true`，trigger 选 `blur`/`change`
- [ ] placeholder 符合 §2.3 约定
- [ ] 取消按钮走 `emit` 或 `router.back()`，不硬编码跳转
- [ ] 重置用 `resetFields()`，不手动 assign

### 3.3 通用 checklist

- [ ] 未在 `views/*.vue` 直接堆砌 `el-table-column` ≥ 5 列（超过应评估是否抽到 `components/business/`，但本规范不强求）
- [ ] 操作列宽、折叠阈值引用常量，未在模板里裸写魔法数字

---

## 4. 延伸项（暂不约束，留扩展点）

- **筛选条规范**：顶部 `inline` 表单的 labelWidth、按钮区、栅格折叠规则，待 ≥ 2 个列表页落地后统一抽。
- **详情页规范**：描述列表（`el-descriptions`）的 label 宽度、列数、字段排版约定，待详情页场景出现后补。
- **表单跨字段校验**：如「结束时间 ≥ 开始时间」的联合校验写法约定，待复杂表单出现后补。

---

## 5. 变更约束

- 本文档变更需在 PR 中说明动机与影响面，不接受"顺手改一下"。
- 新增条目必须配套可验证的检查方式（checklist 项 / 评审要点 / 代码模板）。
- 现有默认值（`110px` / `140px` / `120-180px` / 折叠阈值 `3`）调整时，需在 PR 中列出受影响的已落地页面清单。
