# 策略命中趋势分析 — 实现方案

> 创建时间: 2026-07-08
> 关联 spec: [docs/spec/strategy-hit-trend-analysis.md](../spec/strategy-hit-trend-analysis.md)

> ⚠️ **本文为初版计划，落地后已演进；最新实现以 spec 为准，主要差异：**
> - 图表由「每规则组一张柱状图」改为**单张多序列折线图**（每规则组一条曲线 + 各自最大/最小值标注）
> - 时间选择由 `period`（7/15/30/90）改为 `startDate`/`endDate` 整日区间，预设收敛为 **近7/近30/自定义，最长 30 天**
> - 新增**明细下载**（`exportTrend.ts` + exceljs 动态 import 导出 .xlsx）
> - Mock 环境变量为 `VITE_APP_TREND_MOCK`（非 `VITE_APP_USE_MOCK`）——上线前已随 `buildMockData` 造数逻辑、`.env.test` 开关一并移除，详见 spec §4.11
> - `transformToChartData` 实际为 `transformToMultiSeries` + `flattenDetail`（共用 `resolveColumns`）

## Context

补全风控一期 MVP 中对接 BI/OB 展示的部分。当前 [TrendDialog.vue](src/views/strategy/list/components/TrendDialog.vue) 是 iframe 骨架（`iframeUrl` 永远不设置），需改为通过风控后端调用 OB/BI 接口获取数据，前端用 ECharts 渲染柱状图。

**调用链路**: 风控前端 → 风控后端 → OB/BI

## 现状分析

- **TrendDialog**: 接收 `modelValue` + `strategyData`（含 `strategyId`, `strategyName`），但不接收 `appId`/`mallID`
- **父组件** [index.vue:286](src/views/strategy/list/index.vue#L286): `<TrendDialog v-model="trendDialogVisible" :strategy-data="currentStrategyData" />`
- **appId**: 来自 `useUserStoreWithOut().appId`（4=运营层, 5=项目层）
- **mallID**: `computed(() => route.query.mallID)` — 仅项目层有值

## 改动文件清单

| 文件 | 操作 | 说明 |
|------|------|------|
| `package.json` | 修改 | 添加 `echarts` 依赖 |
| `src/apis/risk/index.ts` | 修改 | 新增 `getTrendAnalysisApi` |
| `src/views/strategy/list/components/useTrendData.ts` | **新建** | 数据获取、转换、状态管理 composable |
| `src/views/strategy/list/components/TrendChart.vue` | **新建** | 单张柱状图组件（ECharts 按需引入） |
| `src/views/strategy/list/components/TrendDialog.vue` | **重写** | 替换整个 iframe 方案 |
| `src/views/strategy/list/index.vue` | 修改 | TrendDialog 新增 `appId`/`mallID` props |

## 实现步骤

### Step 1: 安装 ECharts

```bash
npm install echarts
```

### Step 2: 新增 API 函数

在 `src/apis/risk/index.ts` 末尾添加：

```typescript
// 策略命中趋势分析 — 后端统一代理 OB/BI（后端根据 session 判断走 OB/BI）
export const getTrendAnalysisApi = (data: {
  strategyId: string;
  period: number;
  mallID: string;
}) => {
  return defHttp.post({ url: `${api}/strategy/hitTrend`, data });
};
```

> 后端负责根据 appId 路由到 OB/BI、注入 APPID、收敛响应格式。前端只关心标准 `{ bizCode: 1, data: { columns, rows } }` 响应。

### Step 3: 新建 useTrendData.ts

Composable `useTrendData(mallID)` 封装：

**状态**: `loading`, `error`, `chartDataList: ChartData[]`, `selectedPeriod`（默认 7）

**ChartData 类型**: `{ groupName: string, categories: string[], values: number[], metricTitle: string }`

**时间周期选项**: 7/15/30/90 天

**fetchData(strategyId)**:
1. 调用 `getTrendAnalysisApi({ strategyId, period: selectedPeriod, mallID })`
2. 后端根据 session 判断走 OB/BI，返回标准格式 `{ bizCode: 1, data: { columns, rows } }`
3. `transformToChartData(columns, rows)` 解析二维表

**transformToChartData**: columns 中 `g_` 前缀 = 分组维度，`m_` 前缀 = 指标；rows 为二维数组。按 `g_` 字段分组，提取 `m_` 指标值 → `ChartData[]`。若 columns/rows 格式异常，抛出错误由上层 catch 展示 error 态。

**请求去重**: 使用 `requestSeq` 自增序列号，每次 fetchData 时记录当前 seq，响应返回时比对 seq，丢弃过期请求结果。

**错误处理**: try/catch + `ElMessage.error` + 设置 `error` 状态供 UI 展示

### Step 4: 新建 TrendChart.vue

单张柱状图组件，ECharts 按需引入：

```typescript
import * as echarts from 'echarts/core';
import { BarChart } from 'echarts/charts';
import { GridComponent, TooltipComponent } from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';
echarts.use([BarChart, GridComponent, TooltipComponent, CanvasRenderer]);
```

**Props**: `{ groupName, categories, values, metricTitle }`

**功能**: onMounted 初始化 + setOption → watch props 更新 → onUnmounted dispose → ResizeObserver 自适应

### Step 5: 重写 TrendDialog.vue

**Props 新增**: `mallID: string`

**弹框规格**: 宽度 1200px，内容区高度 600px（超出滚动），标题 `策略命中趋势分析 — {strategyName}`，`:close-on-click-modal="false"`

**模板结构**:
```
el-dialog
  ├── 顶部: el-radio-group (7/15/30/90天) + 策略名称
  ├── v-loading 加载态
  ├── el-result error 态 (副标题显示错误信息 + 重试按钮)
  ├── el-empty 空数据态 (description="暂无命中数据")
  └── v-for TrendChart 正常态
```

**状态管理**:
- 打开弹框 → 时间周期重置为默认 7 天，发起请求
- 关闭弹框 → 清空图表数据、错误状态
- 切换时间周期 → 保留当前 strategyId，重新请求（请求去重）
- 切换策略 → 重置为 7 天，重新请求

**脚本**: 使用 `useTrendData(mallID)` composable，打开弹框 + 切换周期时调用 `fetchData`

### Step 6: 修改 index.vue

TrendDialog 标签新增 props:

```vue
<TrendDialog
  v-model="trendDialogVisible"
  :strategy-data="currentStrategyData"
  :mall-id="mallID"
/>
```

## 待确认项

> **需要与后端对齐**

1. **接口路径** — 默认 `POST /api/risk/strategy/hitTrend`
2. **请求参数** — `{ strategyId, period, mallID }`，后端根据 session 自行判断 OB/BI
3. **响应格式** — 后端统一返回 `{ bizCode: 1, data: { columns, rows } }`

## 边界情况处理

| 场景 | 处理方式 |
|------|---------|
| 策略无规则组 | rows 为空 → `el-empty` |
| 部分规则组无数据 | 有数据渲染图表，无数据展示空画布 + 规则组名 |
| 接口超时（>30s） | `el-result` error + "请求超时，请重试" |
| 接口返回格式异常 | try-catch 捕获，`el-result` error + "数据格式异常" |
| 快速切换时间周期 | 请求序列号去重，丢弃旧请求结果 |
| 请求未完成时关闭弹框 | 不中断请求，忽略返回结果（状态已清空） |

## 依赖

| 依赖 | 用途 | 状态 |
|------|------|------|
| `echarts` | 柱状图渲染（按需引入 BarChart + Grid + Tooltip + CanvasRenderer） | **需新增** |
| `element-plus` 2.11 | Dialog / RadioGroup / Empty / Result | 已有 |

> 时间区间计算由后端完成，前端只传 `period`（数字），无需 dayjs。

## Mock 数据策略

后端接口未就绪时，前端通过环境变量 `VITE_APP_USE_MOCK` 切换 mock 模式独立自测：

- `useTrendData.ts` 的 `fetchData` 入口判断 `import.meta.env.VITE_APP_USE_MOCK`
- 开启时跳过真实请求，返回构造的 `columns`（含 `g_`/`m_` 前缀）+ `rows` 二维数组
- Mock 覆盖：多规则组、空数据、部分规则组无数据 三种场景
- 通过 `import.meta.env.DEV` 守卫，确保 mock 分支不打包进生产

## 风险缓解

| 风险 | 缓解 |
|------|------|
| 后端接口未就绪 | 前端先完成 UI + 数据转换逻辑，通过 mock 数据自测 |
| 卡片 columns 字段命名不确定 | `g_`/`m_` 前缀规则已约定，具体字段名通过常量定义，后续易改 |

## 数据流

```
点击"命中趋势分析" → 打开 TrendDialog
  → handleOpen() → fetchData(strategyId)
  → POST /api/risk/strategy/hitTrend { strategyId, period, mallID }
  → 风控后端（根据 session 判断 OB/BI）→ 收敛为标准格式返回
  → 解析 columns + rows 二维表
  → transformToChartData → ChartData[]
  → TrendChart v-for 渲染柱状图
```

## 验证

1. `npm run dev` 启动开发服务器
2. 运营层 (appId=4) 策略列表 → 点击命中趋势 → 图表渲染
3. 项目层 (appId=5) 策略列表 → 点击命中趋势 → 图表渲染
4. 切换时间周期 (7/15/30/90) → 图表重新加载
5. 空数据 / 接口报错 → empty/error 提示正常