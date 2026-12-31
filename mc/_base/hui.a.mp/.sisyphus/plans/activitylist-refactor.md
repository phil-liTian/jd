# ActivityList.njk 前后端分离改造计划

## TL;DR

> **目标**: 将 ActivityList.njk 改造成前后端分离形式，仿照 MallPromList.njk
> 
> **核心改动**: 移除内联 JavaScript 逻辑，改用外部 mallpromlist.js，统一使用动态资源路径
> 
> **文件影响**: `src/templates/Promotion/ActivityList.njk`
> 
> **依赖文件**: `src/scripts/promotion/mallpromlist.js` (已存在)
> 
> **预计耗时**: 短 (15-30分钟)

---

## Context

### 原始需求

将 `src/templates/Promotion/ActivityList.njk` 改造成前后端分离形式，仿照 `MallPromList.cshtml`。

### 现状分析

**MallPromList.njk (已改造)**:
- ✅ 使用 `window.appInit` 方式加载外部 JS
- ✅ 脚本路径: `/assets/scripts/promotion/mallpromlist.js`
- ✅ 使用 `{{ siteDomainRes }}` 替代硬编码 CDN 地址
- ✅ 模板中只有 HTML 结构，无 JavaScript 逻辑

**ActivityList.njk (当前状态)**:
- ❌ 包含约 750 行内联 JavaScript 代码
- ❌ 直接在模板中定义 `var List = { ... }`
- ❌ 使用 `$(function() { ... })` 自执行函数
- ❌ 部分 CDN 路径使用 `{{ siteDomainRes }}`，部分仍硬编码

### 差异对比

| 项目 | MallPromList.njk | ActivityList.njk | 改造后 |
|------|----------------|-----------------|---------|
| 脚本加载 | `window.appInit` | 内联 `var List = {}` | `window.appInit` |
| 资源路径 | `{{ siteDomainRes }}` | 硬编码/混合 | `{{ siteDomainRes }}` |
| JS 位置 | 外部文件 | 内联模板 | 外部文件 |
| 代码行数 | ~15 行 | ~760 行 | ~15 行 |

---

## Work Objectives

### Core Objective
移除 ActivityList.njk 中的所有内联 JavaScript 逻辑，使用与 MallPromList.njk 完全一致的加载方式。

### Concrete Deliverables
- 修改后的 `src/templates/Promotion/ActivityList.njk`

### Definition of Done
- [ ] 移除所有内联 JavaScript 代码（`$(function() { ... })` 块）
- [ ] 替换为 `window.appInit` 调用方式
- [ ] 所有 `<link>` 和 `<script>` 使用 `{{ siteDomainRes }}` 变量
- [ ] 脚本路径正确指向 `/assets/scripts/promotion/mallpromlist.js`
- [ ] 模板结构与 MallPromList.njk 完全一致

### Must Have
- 必须使用 `window.appInit` 加载方式
- 必须使用 `Tools.CreateJs` 动态加载脚本
- 必须保留所有 Modal HTML 结构（ID 不能改）
- 必须保留所有表单元素 ID

### Must NOT Have (Guardrails)
- ❌ 不能保留任何内联 JavaScript 逻辑
- ❌ 不能修改任何 Modal ID
- ❌ 不能修改任何表单元素 ID
- ❌ 不能修改表格列结构
- ❌ 不能硬编码 CDN 地址

---

## Verification Strategy

### Test Decision
- **Infrastructure exists**: NO (无测试框架)
- **User wants tests**: NO
- **Framework**: none
- **QA approach**: Manual verification only

### Manual Verification (Only)

**1. 模板渲染检查**
- 浏览器中打开 `activity-list.html`
- 验证页面正常显示，控制台无错误
- 检查 `window.appInit` 是否正确执行
- 检查 `mallpromlist.js` 是否正确加载

**2. 功能测试**
- 点击"查询"按钮，验证列表加载
- 测试分页功能
- 测试排序功能
- 测试筛选功能（分类、状态、阶段）

**3. API 验证**
- 打开浏览器开发者工具 → Network
- 检查请求 URL: `/api/promotion/list`
- 验证请求参数正确

**4. Modal 验证**
- 点击"修改排序权重"按钮，验证弹窗
- 点击"编辑"按钮，验证弹窗
- 点击"删除"按钮，验证弹窗
- 点击"导出"按钮，验证弹窗

**5. 兼容性检查**
- 浏览器控制台无 JavaScript 错误
- 所有按钮点击有响应
- 表单提交功能正常

---

## Execution Strategy

### Parallel Execution Waves

```
Wave 1 (立即执行):
└── Task 1: 修改 ActivityList.njk - 移除内联 JS，添加 window.appInit

Wave 2 (不需要，单文件任务):
无并行任务，所有修改在一个文件中完成
```

### Dependency Matrix

| Task | Depends On | Blocks | Can Parallelize With |
|------|------------|--------|---------------------|
| 1 | None | None | - (单任务) |

---

## TODOs

- [ ] 1. 修改 ActivityList.njk - 移除内联 JavaScript 逻辑

  **What to do**:
  - 删除 `{% block scripts %}` 中所有 `$(function() { var List = { ... }; List.init(); });` 代码
  - 保留 `{% block scripts %}` 的开始和结束标签
  - 保留所有 `<link>` 和 `<script src=` 标签

  **Must NOT do**:
  - 不要删除任何 Modal HTML 结构
  - 不要修改任何 Modal ID
  - 不要修改任何表单元素 ID
  - 不要修改表格结构

  **Recommended Agent Profile**:
  > 编辑模板文件，精确控制 HTML/Jinja2 语法
  - **Category**: `unspecified-low`
    - Reason: 模板编辑，精确控制 HTML/Jinja2 语法
  - **Skills**: []
    - 直接编辑，无需特殊技能

  **Parallelization**:
  - **Can Run In Parallel**: NO
  - **Parallel Group**: Sequential
  - **Blocks**: None (最终任务)
  - **Blocked By**: None

  **References** (CRITICAL):

  **Pattern References** (existing code to follow):
  - `src/templates/Promotion/MallPromList.njk:380-393` - window.appInit 加载模式（参考）

  **API/Type References** (contracts to implement against):
  - `layout.njk:74-81` - window.appInit 调用时机（参考）

  **Documentation References** (specs and requirements):
  - 用户需求: "仿照 MallPromList.njk 将 ActivityList.njk 前后端分离"

  **External References** (libraries and frameworks):
  - 无外部依赖

  **WHY Each Reference Matters** (explain the relevance):
  - MallPromList.njk: 参考正确的加载模式和资源路径写法
  - layout.njk: 确认 window.appInit 被正确调用

  **Acceptance Criteria**:

  > 必须手动验证执行结果

  **Manual Execution Verification**:

  *在浏览器中打开生成的页面:*

  - [ ] 访问: `http://localhost:5173/activity-list.html`
  - [ ] 检查浏览器控制台 → Console，确认无错误信息
  - [ ] 检查 Network 标签，确认 `mallpromlist.js` 已加载
  - [ ] 检查页面是否正常显示（加载中...）
  - [ ] 检查 `window.appInit` 是否在控制台输出（如果有的话）
  - [ ] 点击"查询"按钮，观察 Network 请求
  - [ ] 验证请求 URL: `/api/promotion/list` (或代理后的实际 URL)
  - [ ] 验证请求参数包含: `mallID`, `usedForType`, `page`, `pageSize` 等
  - [ ] 验证表格是否能正确渲染数据
  - [ ] 点击表头排序，验证功能正常
  - [ ] 点击"修改排序权重"，验证弹窗出现
  - [ ] 点击任意行的"状态"标签，验证启用/禁用弹窗出现

  **Evidence Required**:
  - [ ] 浏览器控制台截图（显示无错误）
  - [ ] Network 请求截图（显示 API 调用）
  - [ ] 页面加载后完整页面截图

  **Commit**: NO

---

## Commit Strategy

无需提交，仅修改模板文件。

---

## Success Criteria

### Verification Commands

```bash
# 构建静态页面（如果需要）
npm run build:static

# 或直接在开发服务器访问
npm run dev
```

### Final Checklist
- [ ] 所有内联 JavaScript 已移除
- [ ] 使用 `window.appInit` 加载方式
- [ ] 所有资源路径使用 `{{ siteDomainRes }}`
- [ ] 脚本路径正确
- [ ] Modal ID 未改动
- [ ] 表单元素 ID 未改动
- [ ] 页面能正常加载
- [ ] JavaScript 无错误
- [ ] 功能测试通过

---

## 附加说明

### mallpromlist.js 中的 List 对象

`mallpromlist.js` 已包含完整的 List 对象实现，包括：
- `init()` - 初始化
- `loadData()` - 加载数据
- `renderTable()` - 渲染表格
- `renderPagination()` - 渲染分页
- `toggleSort()` - 排序
- `updateStatus()` - 更新状态
- `showChangeRank()` - 显示修改权重弹窗
- 等等...

ActivityList.njk 中的内联实现与 mallpromlist.js 中的实现基本一致，因此可以直接替换。

### 动态资源路径

`{{ siteDomainRes }}` 是全局变量，根据环境自动设置：
- 开发环境: `http://localhost:5173/assets`
- 生产环境: 实际 CDN 地址

使用此变量可以确保资源路径正确，无需硬编码。
