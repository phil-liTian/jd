# 趣实现广告管理 - 数据看板开发提示词

## 任务背景
在现有的“趣实现广告管理”模块中新增“数据看板”功能。数据看板分为两个维度：
1.  **运营层**：聚合所有项目的数据，展示在现有的 `index.vue` 的“数据看板” Tab 中。
2.  **项目层**：单独的路由页面，用于查看特定项目的数据。

两者UI和逻辑高度相似，要求通过共用一个组件来实现。

## 开发步骤

### 1. 创建通用看板组件
在 `src/views/qdAd/components/` 目录下创建 `Dashboard.vue` 组件。

**功能要求：**
- **Props**:
  - `mode`: 区分模式，`'admin'` (运营层，默认) 或 `'project'` (项目层)。
  - `projectId`: 项目层模式下传入的项目ID（可选）。

- **搜索区域 (Search Filter)**:
  - **日期范围**: 日期选择器（开始日期 - 结束日期）。
  - **项目**: 下拉选择（仅 `mode='admin'` 时显示）。
  - **小程序名称**: 输入框。
  - **小程序APPID**: 输入框。
  - **广告类型**: 下拉选择（开屏广告、Banner视频、插屏 等）。
  - **广告位code**: 输入框。
  - **按钮**: 查询、重置。

- **操作区域**:
  - **导出**: 按钮，点击导出当前筛选条件下的数据。

- **数据表格 (Data Table)**:
  - **列定义**:
    - 日期
    - 项目ID / 项目名称 (仅 `mode='admin'` 时显示)
    - 小程序名称
    - 小程序APPID
    - 曝光PV
    - 曝光UV
    - 点击PV
    - 项目分成比例 (例如: 70%)
    - 项目收益 (元)
    - 点击率
    - 项目eCPM
    - 广告类型
    - 广告位code

### 2. 配置路由
修改 `src/router/modules/qdAd.js`，添加项目层看板的独立路由。

**路由配置示例**:
```javascript
{
  path: "dashboard/:projectId?", // 允许带项目ID参数
  component: () => import("@/views/qdAd/components/Dashboard.vue"), // 或者新建一个包装页面引入组件
  name: "QdAdDashboard",
  meta: { title: "项目数据看板", icon: "chart", noCache: true, activeMenu: "/a/custom/qdAd/index" },
  hidden: true // 根据需求决定是否在侧边栏显示，通常项目层详情页是隐藏的
}
```
*注：如果项目层看板是点击列表中的“查看数据”跳转进入，则建议设置为隐藏路由。*

### 3. 集成到运营层页面
修改 `src/views/qdAd/index.vue`：
- 引入 `Dashboard` 组件。
- 在 `<el-tab-pane label="数据看板" name="dashboard">` 中使用该组件。
- 传递 `mode="admin"`。

### 4. 接口对接 (模拟/预留)
- 定义获取报表数据的 API 方法（例如 `getAdReportList`）。
- 定义导出数据的 API 方法（例如 `exportAdReport`）。

## 提示词 (Prompt)
你可以使用以下提示词来生成代码：

```text
请帮我实现趣实现广告管理的数据看板功能。

需求如下：
1.  **新建通用组件** `src/views/qdAd/components/Dashboard.vue`：
    -   包含搜索栏：日期范围、项目（仅运营层显示）、小程序名称、APPID、广告类型、广告位code。
    -   包含操作栏：导出按钮。
    -   包含数据表格：展示日期、项目信息、广告数据（曝光、点击、收益等）。
    -   支持 `mode` prop 区分 'admin' (运营层) 和 'project' (项目层)。

2.  **修改路由** `src/router/modules/qdAd.js`：
    -   新增路由 `/a/custom/qdAd/dashboard`，指向项目级看板页面（可以直接复用组件或新建wrapper页面）。

3.  **修改主页** `src/views/qdAd/index.vue`：
    -   在“数据看板” Tab 中引入并使用 `Dashboard` 组件，模式为 'admin'。

请基于 Element UI 实现，保持与现有代码风格一致。