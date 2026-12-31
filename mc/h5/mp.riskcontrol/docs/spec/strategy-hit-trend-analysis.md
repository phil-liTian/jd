# 策略命中趋势分析 — 需求规格说明

> 创建时间: 2026-07-08
> 需求来源: 风控一期 MVP — 补全 BI/OB 展示

## 1 背景

风控一期 MVP 中，策略管理列表页已预留"命中趋势分析"按钮，但点击后弹框为空的 iframe 骨架（`iframeUrl` 永远不设置），未实际对接数据。需要改为前端调用 OB/BI 分析接口获取数据，并用 ECharts 渲染柱状图，展示每个策略下各规则组的命中人数趋势。

## 2 用户场景

1. 运营/项目人员在策略列表页点击某条策略的"命中趋势分析"按钮
2. 弹框以单张折线图展示该策略下各规则组的每日命中人数，**每个规则组一条波动曲线**，并标注各曲线在所选时间窗口内的**最大值 / 最小值**
3. 用户可切换时间范围（近 7 天 / 近 30 天 / 自定义），图表自动刷新；**自定义区间最长 30 天**
4. 默认展示近 7 天数据
5. 可点击"下载"按钮，按当前筛选时间导出命中明细 Excel（.xlsx）

## 3 功能需求

### 3.1 接口调用

前端统一调用风控后端接口，由后端根据 appId 路由到 OB 或 BI 并处理响应格式。

| 属性 | 值 |
|------|-----|
| 接口 | POST `{api}/strategy/hitTrend` |
| 请求参数 | `{ strategyId, startDate, endDate, mallID }` — 前端只选到日期，补齐为整日区间（起始 `00:00:00` ~ 结束 `23:59:59`） |
| 响应格式 | `{ bizCode: 1, data: { columns, rows } }`；卡片不存在等异常时后端透出观星台原生 `{ m, e }`，前端错误原因优先取 `bizMsg`，其次取 `e` |

> 后端根据 session 中的 appId 自行判断走 OB 还是 BI，前端无需传 appId。

### 3.2 数据解析规则

- `columns` 中 `g_` 前缀字段为分组维度（如 `g_rule_group_name`、`g_date`），`m_` 前缀字段为指标（如 `m_hit_count`）
- `rows` 为二维数组，每行对应 columns 的定义顺序
- 前端 `transformToMultiSeries` 按「除日期外的分组列」拆分曲线、按日期对齐（缺失日期补 0）；日期列优先匹配 `g_date`/标题「日期」，命中人数列优先匹配 `m_hit_count`/标题「命中人数」，命名匹配失败时走兜底认列并在 dev 环境 `console.warn` 告警
- **命中人数口径**：同一（规则组, 日期）下用户手机号去重计数 `COUNT(DISTINCT phone)`
- 下载明细走 `flattenDetail`，与曲线共用同一套列解析，保证导出口径与图表一致（不补 0，按「日期, 规则组」升序）

### 3.3 数据源

| 业务字段 | 数据库字段 | 来源表 |
|---------|-----------|--------|
| 策略名称 | `strategy_name` | `risk_strategy_config` |
| 策略 ID | `strategy_id` | `risk_strategy_config` |
| 规则名称 | `group_name` | `risk_rule_group_config` |
| 用户手机 | `phone` | `user_rule_hit` |
| 命中时间 | `hit_time` | `user_rule_hit` |

关联关系: `risk_strategy_config.strategy_id = risk_rule_group_config.strategy_id`，`risk_rule_group_config.group_id = user_rule_hit.group_id`

### 3.4 权限控制

| 层级 | appId | 权限点 | 说明 |
|------|-------|--------|------|
| 项目层 | 5 | `PrjStrategyHitTrendView` | 菜单权限点校验 |
| 运营层 | 4 | `validateOpUserName()` | 硬编码账号白名单校验 |

> 权限逻辑已存在于 [index.vue:258-271](src/views/strategy/list/index.vue#L258-L271)，本次不改动。

### 3.5 时间范围约束

- 预设：近 7 天 / 近 30 天 / 自定义；**去掉更长预设，最多支持 30 天**
- 自定义区间：点选首个日期后，第二次可选范围被限制在 ±29 天的 30 天窗口内，且禁选未来日期，跨度天然 ≤ 30 天
- 约束目的：导出为聚合数据（规则组 × 天），30 天硬上限使行数有明确上界（数百行级），从源头规避大范围下的响应体积、exceljs 主线程卡顿与内存占用问题，无需额外阈值保护或后端流式导出

### 3.6 明细下载

- 弹框工具栏「下载」按钮，按当前筛选时间导出命中明细 `.xlsx`
- 表头对齐 BI 明细文档：`事件发生时间` / `规则名称` / `用户命中策略规则的手机号的计数(不同)`
- 数据来源：前端已加载的明细行（`detailRows`），无需后端；生产卡片就绪后自动导出真实数据
- 文件名：`策略命中明细_{策略名}_{起}_{止}.xlsx`（过滤非法字符）
- 加载中 / 出错 / 无数据时按钮禁用，导出失败 toast 提示
- 实现：`exportTrend.ts` 用 exceljs 动态 import 生成，仅点击时加载

## 4 技术方案

### 4.1 文件变更

| 文件 | 操作 | 说明 |
|------|------|------|
| `package.json` | 修改 | 添加 `echarts`、`exceljs` |
| `src/apis/risk/index.ts` | 修改 | 新增 `getTrendAnalysisApi` |
| `src/views/strategy/list/components/useTrendData.ts` | 新建 | composable（数据获取 + `transformToMultiSeries` + `flattenDetail`） |
| `src/views/strategy/list/components/TrendChart.vue` | 新建 | 多序列折线图组件 |
| `src/views/strategy/list/components/exportTrend.ts` | 新建 | 明细 .xlsx 导出（exceljs 动态 import） |
| `src/views/strategy/list/components/TrendDialog.vue` | 重写 | 替换 iframe，含时间范围选择 + 下载按钮 |
| `src/views/strategy/list/index.vue` | 修改 | 新增 props |

### 4.2 组件树

```
TrendDialog (el-dialog)
  ├── 工具栏: el-select (时间范围 7/30/自定义) + el-date-picker (自定义, ≤30天) + el-button (下载)
  ├── v-loading (加载态)
  ├── el-result (错误态)
  ├── el-empty (空数据态)
  └── TrendChart (单张多序列折线图)
```

### 4.3 数据流

```
handleTrend(row) → 打开 TrendDialog
  → useTrendData.fetchData(strategyId)
  → POST /api/risk/strategy/hitTrend { strategyId, period, appId, mallID }
  → 风控后端 → OB/BI → 收敛为标准格式返回
  → 解析 columns + rows 二维表
  → transformToChartData → ChartData[]
  → TrendChart v-for 渲染
```

### 4.4 调用链路

```
风控前端 ──POST──→ 风控后端 ──→ OB (appId=4) / BI (appId=5)
                    │
                    ├── 根据 appId 选择 OB/BI
                    ├── 注入对应 APPID
                    ├── 拼装 injection 参数
                    └── 收敛响应格式 → { bizCode: 1, data: { columns, rows } }
```

### 4.4 弹框规格

| 属性 | 值 |
|------|-----|
| 宽度 | 1000px |
| 内容区最小高度 | 480px |
| 标题 | `策略命中趋势分析`（右侧附策略名） |
| 关闭方式 | 点击遮罩不关闭（`:close-on-click-modal="false"`） |

### 4.5 状态管理

| 场景 | 行为 |
|------|------|
| 打开弹框 | 时间周期重置为默认 7 天，发起请求 |
| 关闭弹框 | 清空图表数据、错误状态 |
| 切换时间周期 | 保留当前 strategyId，重新请求 |
| 重新打开同一策略 | 重置为 7 天，重新请求 |
| 重新打开不同策略 | 重置为 7 天，重新请求 |

### 4.6 图表视觉规格

| 属性 | 规格 |
|------|------|
| 图表类型 | 折线图（LineChart），单张图内**每个规则组一条平滑曲线** |
| X 轴 | 日期（`categories`），如 `["07-01", "07-02", ...]`，各曲线共用 |
| Y 轴 | 命中人数（整数） |
| 图例 | 顶部可滚动图例（`type: 'scroll'`），规则组多时可切换单独查看 |
| 极值标注 | 每条曲线用 `markPoint` 标注所选时间窗口内的最大值 / 最小值，颜色跟随曲线 |
| Tooltip | 触发模式 `axis`，列出当日各规则组命中人数（按值降序） |
| 颜色 | 12 色循环调色板，按曲线序号取用 |
| 空数据 | 展示 `el-empty`「暂无命中数据」 |
| 自适应 | 容器 resize 时图表自动重绘 |

### 4.7 状态展示

| 状态 | 展示内容 |
|------|---------|
| 加载中 | `v-loading` 遮罩，覆盖整个图表区域 |
| 错误 | `el-result` type="error"，副标题显示错误信息，底部"重试"按钮 |
| 空数据 | `el-empty` description="暂无命中数据" |
| 正常 | `v-for` 渲染 TrendChart 组件列表 |

### 4.8 边界情况处理

| 场景 | 处理方式 |
|------|---------|
| 策略无规则组 | 返回空 rows，展示 `el-empty` |
| 部分规则组无数据 | 有数据的规则组正常渲染图表，无数据的规则组展示空画布 + 规则组名 |
| 接口超时（>30s） | 展示 `el-result` error 态 + "请求超时，请重试" |
| 接口返回格式异常（columns/rows 缺失或格式不对） | try-catch 捕获，展示 `el-result` error 态 + "数据格式异常" |
| 用户在请求未完成时关闭弹框 | 不中断请求，但忽略返回结果（不更新已清空的状态） |
| 快速切换时间周期 | 使用请求序列号或 AbortController 丢弃旧请求结果 |

### 4.9 依赖项

| 依赖 | 版本 | 用途 | 状态 |
|------|------|------|------|
| `echarts` | 最新 | 折线图渲染（按需引入 LineChart + Grid + Tooltip + Legend + MarkPoint） | 已落地 |
| `exceljs` | 最新 | 下载明细生成 .xlsx（**动态 import 按需加载**，独立 chunk 不影响首屏） | 已落地 |
| `dayjs` | — | 前端计算近 N 天区间、补齐整日边界 | 已有 |
| `element-plus` | 2.11 | Dialog、Select、DatePicker、Button、Empty、Result | 已有 |
| `@element-plus/icons-vue` | — | 图标 | 已有 |

### 4.10 风险点

| 风险 | 影响 | 缓解措施 |
|------|------|---------|
| OB/BI 卡片未创建 | 后端接口不可用，前端无法联调 | 前端先完成 UI + 数据转换逻辑；联调期临时 mock 能力已随上线移除 |
| 后端接口未定义 | 前端无法确定请求/响应格式 | 与后端对齐接口路径、参数和响应格式（见 §5） |
| 卡片 columns 字段命名不确定 | 数据解析逻辑需调整 | `g_`/`m_` 前缀规则已约定，具体字段名通过配置常量定义，后续易修改 |

### 4.11 Mock 数据策略

> 已移除：联调期前端通过环境变量 `VITE_APP_TREND_MOCK` 切换 mock 模式自测 UI 与数据转换逻辑，上线前已连同 `buildMockData` 造数逻辑、`.env.test` 开关一并删除。生产/测试环境均走真实 `getTrendAnalysisApi` 请求。

## 5 待确认

1. **后端接口路径** — 默认 `POST /api/risk/strategy/hitTrend`，需与后端对齐
2. **请求参数** — 前端传 `{ strategyId, period, mallID }`，后端根据 session 自行判断 OB/BI
3. **响应格式** — 后端统一返回 `{ bizCode: 1, data: { columns, rows } }` 标准格式

## 6 验收标准

- [ ] 运营层策略 → 点击命中趋势 → 多规则组折线图正常渲染，每条曲线标注最大/最小值
- [ ] 项目层策略 → 点击命中趋势 → 多规则组折线图正常渲染
- [ ] 切换 近7天 / 近30天 / 自定义 → 图表重新加载；自定义区间跨度不超过 30 天
- [ ] 点击下载 → 导出 .xlsx，表头与列内容符合 §3.6
- [ ] 空数据 → 显示 empty 提示
- [ ] 接口异常（含卡片不存在）→ 显示 error 提示 + 重试按钮，错误原因透出真实信息