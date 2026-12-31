# 方案页字段数据流转动态展示

> 在方案卡片操作区新增「流转图」按钮，点击弹出独立 Drawer，用 Vue Flow + dagre 渲染该方案的「方案 → 能力域 → 路由模板 → 模型版本 → 字段」横向拓扑图，纯结构展示。

## 1. 背景与目标

当前方案卡片（`src/views/model/plan/index.vue`）只静态列出「能力域 → 路由模板」的文字映射，看不出字段层面的流转关系。需要新增一个可视化视图，把方案的完整字段链路以横向拓扑图呈现，帮助理解方案编排的全貌。

**链路定义**：方案(Plan) → 能力域(Capability) → 路由模板(Route) → 模型版本(Version) / 字段(Field)。其中版本与字段是路由模板下的并列配置，两者之间不连线（避免交叉边破坏横向分层）。

**范围约束**：
- 纯结构展示（名称为主），不引入运行数据/统计接口
- 配置态流转（编排视角），不绑定具体订单
- 复用现有 `pageList` 接口，零新接口
- 数据随 Drawer 关闭释放，不持久化、不进全局 store

## 2. 架构与边界

**域归属**：`views/model/plan/` 业务域内私有组件，遵守架构基线 §2.2 域自治。

**文件清单**（新增 4，改 1）：

```
src/views/model/plan/
├── index.vue                              # 改：操作区加「流转图」按钮 + 引入 Drawer
└── components/
    └── FieldFlowDrawer.vue                # 新：Drawer 外壳 + Vue Flow 渲染 + 空态/loading
└── composables/
    └── useFieldFlowGraph.ts               # 新：buildGraph(plan, maps) → { nodes, edges }
└── __tests__/
    └── useFieldFlowGraph.test.ts          # 新：composable 单测
```

**依赖方向**：
- `FieldFlowDrawer.vue` → 域内 `useFieldFlowGraph` + 全局 `apis/model/*` + element-plus
- `useFieldFlowGraph.ts` → 全局 `apis/model/types`（纯类型）
- 不引入新全局 store，不持久化

**新增依赖**：`@vue-flow/core`、`@vue-flow/background`、`@vue-flow/mini-map`、`dagre`。走 pnpm 安装，体积预估 ~80KB gzip，未超架构基线 §7.2 的 500KB review 门槛。

**边界约束**：
- 不在 `views/*.vue` 直接堆拓扑逻辑，组装逻辑全在 composable
- 不改 `apis/model/*` 接口层
- 不改 plan/index.vue 既有逻辑，仅最小侵入加按钮 + Drawer + 两个 ref

## 3. 数据组装

**数据源（全部复用现有 pageList，零新接口）**：

| 数据 | 来源 | 说明 |
| --- | --- | --- |
| 方案本体 | `flowPlan`（卡片行） | 已含 `routes: PlanRoute[]` |
| 能力域映射 | `capabilityOptions`（plan/index.vue 已缓存） | 透传给 Drawer |
| 路由模板映射 | `routeOptions`（plan/index.vue 已缓存） | 列表已带 `fields: RouteField[]` |
| 字段定义映射 | `fieldPageList` → `loadAll` | Drawer 内拉取，fieldCode → FieldVo |
| 模型版本映射 | `versionPageList` → `loadAll` | Drawer 内拉取，modelVersionId → VersionVo |

**`buildGraph(plan, maps): { nodes, edges }` 组装逻辑**：

1. **去重锚定 routeId**：方案 `routes` 里每个有 `routeId` 的项是一条主链路。PlanRoute 是 capabilityId↔routeId 一对一，不会重复。`buildGraph` 返回 `{ nodes, edges, empty }`，`empty` 标记空态供组件层判断。

2. **节点生成**（5 层，dagre `rankdir: LR`）：
   - **L0 方案**：1 个，`id: plan-${plan.id}`，label = 方案名+版本
   - **L1 能力域**：每个 `routes[].capabilityId` 一个，`id: cap-${capabilityId}`，label = 能力域名
   - **L2 路由模板**：每个 `routes[].routeId` 一个，`id: route-${routeId}`，label = 路由名+版本号
   - **L3 模型版本**：从 L2 路由的 `fields[].modelVersionId` 去重汇总，每个 modelVersionId 一个，`id: ver-${modelVersionId}`，label = 版本号+模型名
   - **L4 字段**：从 L2 路由的 `fields[].fieldCode` 去重汇总，每个 fieldCode 一个，`id: field-${fieldCode}`，label = 字段名+outField。优先用版本级 `VersionField.outField/mappingField` 覆盖字段定义层（版本级冗余优先，见 types.ts:166 注释）

3. **边生成**（有向 source→target）：
   - `plan → cap`：方案到每个能力域
   - `cap → route`：能力域到其路由模板
   - `route → ver`：路由模板 fields 里每个 `modelVersionId` 连一条（同路由多字段指向同版本时去重为一条）
   - `route → field`：路由模板 fields 里每个 `fieldCode` 连一条
   - **不画 ver↔field 边**：版本与字段是路由模板下的并列配置，强行连会产生交叉边

4. **空态**：方案无 routes、或 routes 都无 routeId → 显示空态文案「该方案暂无路由编排」，不渲染图。

**去重规则**：routeId、modelVersionId、fieldCode 三类 id 在各自层级全局去重。

## 4. 组件结构

### `useFieldFlowGraph.ts`

```ts
export type FlowNodeType = 'plan' | 'capability' | 'route' | 'version' | 'field';

export interface FlowMaps {
  capabilities: Map<number, CapabilityVo>;
  routes: Map<number, RouteVo>;
  fields: Map<number, FieldVo>;        // key=fieldCode
  versions: Map<number, VersionVo>;    // key=modelVersionId
}

export function buildGraph(
  plan: PlanVo,
  maps: FlowMaps,
): { nodes: FlowNode[]; edges: FlowEdge[]; empty: boolean }
```

纯函数，无副作用，输入 plan+maps 输出 nodes/edges，便于单测。内含节点去重 + 边去重逻辑。

### `FieldFlowDrawer.vue`

```vue
<el-drawer v-model="visible" :title="`字段流转 · ${plan?.name}`" size="80%" direction="rtl">
  <div v-loading="loading" class="flow-canvas">
    <el-empty v-if="error" description="加载字段/版本数据失败">
      <el-button @click="loadMaps">重试</el-button>
    </el-empty>
    <el-empty v-else-if="empty" description="该方案暂无路由编排" />
    <VueFlow v-else :nodes="nodes" :edges="edges" :fit-view-on-init="true">
      <Background />
      <MiniMap />
      <template #node-plan="props"><FlowNode type="plan" v-bind="props" /></template>
      <template #node-capability="props"><FlowNode type="capability" v-bind="props" /></template>
      <!-- route/version/field 同构 -->
    </VueFlow>
  </div>
</el-drawer>
```

- props: `visible`/`plan`/`cachedMaps`，emit: `update:visible`
- 内联子组件 `FlowNode`（按 type 渲染不同样式 chip）
- `watch(plan)` 触发 `loadMaps()` → `buildGraph()` → 赋值 `nodes`/`edges`
- fields/versions 在 Drawer 内 `loadAll` 拉取并缓存到本组件 ref；capabilities/routes 用 `cachedMaps` 透传

### `plan/index.vue` 改动（最小侵入）

```vue
<el-button link type="primary" @click="handleFlow(row)">流转图</el-button>
...
<FieldFlowDrawer
  v-model:visible="flowVisible"
  :plan="flowPlan"
  :cached-maps="{ capabilities: capabilityOptions, routes: routeOptions }"
/>
```

新增 `flowVisible`/`flowPlan` ref + `handleFlow(row)` handler。

### 节点样式分色

| 层 | 颜色 |
| --- | --- |
| plan | 主色 `--el-color-primary` |
| capability | success 绿 |
| route | warning 橙 |
| version | info 灰蓝 |
| field | 默认色 + 等宽字体显示 outField |

## 5. 交互与错误处理

**交互**：
- 打开：点「流转图」→ Drawer 打开 → loading → maps 加载完 → dagre 布局 → `fit-view-on-init` 自动适配
- 画布：Vue Flow 自带缩放（滚轮）、拖拽平移、节点可拖动重排
- 关闭：关闭 Drawer 时 `nodes`/`edges`/`maps` ref 置空释放内存
- 重新打开同一方案：maps 已缓存则复用；切换方案则重新 `buildGraph`

**状态层级**：
```
loading=true                 → v-loading 遮罩
loading=false, error=true    → el-empty「加载失败」+ 重试按钮
loading=false, empty=true    → el-empty「该方案暂无路由编排」
loading=false, empty=false   → VueFlow 渲染
```
`empty` 判定：`buildGraph` 返回 `empty=true`，或 routes 全无 routeId。

**错误处理**：
- `loadAll(fieldPageList/versionPageList)` 失败 → catch → `ElMessage.error` + `error=true` + 重试按钮
- capability/route 缓存为空时 Drawer 内兜底再 `loadAll`
- `buildGraph` 内 `maps.get(id)` 取不到 → label 退化为 `String(id)`，不抛错（与现有 MetadataDetailDrawer 兜底风格一致）
- 路由模板 `fields` 为空 → 该 route 节点孤立，正常渲染

**边界情况**：
- 方案 routes 为空 → empty 态
- 同一 modelVersionId 被多个路由引用 → L3 一个节点，多边汇聚
- 同一 fieldCode 被多个路由引用 → L4 一个节点，多边汇聚
- `modelVersionId`/`fieldCode` 为 null → 跳过该边，不生成对应节点

**性能**：典型方案 3-5 能力域 × 每路由 5-15 字段 ≈ <100 节点，dagre + Vue Flow 无压力。Drawer `size="80%"` 保证画布，窄屏 `fit-view` 自动适配。

## 6. 测试

按架构基线 §10.3，核心可测点是 `buildGraph` 纯函数。Vue Flow 画布渲染属 §10.4/§10.5 `[延伸]`，本阶段不覆盖。

**单测文件**：`src/views/model/plan/__tests__/useFieldFlowGraph.test.ts`

**覆盖用例**：

1. **完整链路**：plan 含 2 个 routes → 断言节点数（1 plan + 2 cap + 2 route + version/field）+ 边数（plan→cap、cap→route、route→ver、route→field 各自数量）
2. **版本去重**：两个路由引用同一 modelVersionId → L3 只 1 个版本节点，2 条 route→ver 边汇聚
3. **字段去重**：两个路由含同一 fieldCode → L4 只 1 个字段节点，2 条 route→field 边汇聚
4. **版本级 outField 覆盖**：VersionVo.fieldCodes 配了 outField，FieldVo 也有 → label 用版本级
5. **空态**：routes 为空 / 全无 routeId → `empty=true`
6. **兜底退化**：maps 缺某 id → label 退化为 `String(id)`，不抛错
7. **optional 缺失**：RouteField 的 modelVersionId/fieldCode 为 null → 跳过对应边与节点

**测试数据**：手写最小 fixture（不依赖接口），断言 nodes/edges 结构。

**覆盖率**：composable 纯函数，目标 ≥80%。不测 Vue Flow 画布交互、不测实际 HTTP（`loadAll` 已有测）。

## 7. 落地清单

- [ ] pnpm 安装 `@vue-flow/core` `@vue-flow/background` `@vue-flow/mini-map` `dagre`
- [ ] 新建 `composables/useFieldFlowGraph.ts` + 单测
- [ ] 新建 `components/FieldFlowDrawer.vue`
- [ ] 改 `plan/index.vue`：加按钮 + Drawer + ref + handler
- [ ] `pnpm typecheck` + `pnpm test` 通过
- [ ] dev 起服务，浏览器验证拓扑图渲染、空态、错误重试
