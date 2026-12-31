# 方案页字段数据流转拓扑展示 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在方案卡片操作区新增「流转图」按钮，点击弹出 Drawer，用 Vue Flow + dagre 渲染该方案「方案→能力域→路由模板→模型版本/字段」横向拓扑图。

**Architecture:** 域内私有 composable `useFieldFlowGraph.ts` 纯函数组装 nodes/edges（便于单测），`FieldFlowDrawer.vue` 复用全局 `AppDrawer` 外壳 + Vue Flow 渲染，`plan/index.vue` 最小侵入加按钮 + Drawer + 两个 ref。零新接口，复用现有 pageList。

**Tech Stack:** Vue 3.5 + TypeScript + Element Plus + `@vue-flow/core` + `@vue-flow/background` + `@vue-flow/mini-map` + `dagre` + Vitest

## Global Constraints

- 包管理固定 pnpm，禁止 npm/yarn
- TS 错误即构建失败，不允许 `// @ts-ignore`；`any` 只允许在 `.d.ts` 声明 remote 模块
- 域内 `components/`/`composables/` 只被本域引用，禁止跨域 import（架构基线 §2.2）
- 业务代码禁止直接 import `defHttp`，走 `apis/model/*`
- 不引入新全局 store，不持久化，数据随 Drawer 关闭释放（§3.3）
- 路径别名：`@` → `src`
- 新增依赖体积 ~80KB gzip，未超 500KB review 门槛（§7.2）
- 复用全局 `AppDrawer.vue`（`src/components/AppDrawer.vue`），不直接用 el-drawer
- Claude 不执行 git commit/push，提交由用户操作——计划中 commit 步骤改为"提示用户提交"

## File Structure

| 文件 | 责任 | 动作 |
| --- | --- | --- |
| `src/views/model/plan/composables/useFieldFlowGraph.ts` | 纯函数 `buildGraph(plan, maps)` → `{ nodes, edges, empty }`；节点/边去重 | 新建 |
| `src/views/model/plan/__tests__/useFieldFlowGraph.test.ts` | `buildGraph` 7 个用例单测 | 新建 |
| `src/views/model/plan/components/FieldFlowDrawer.vue` | AppDrawer 外壳 + Vue Flow 渲染 + loading/error/empty 状态 | 新建 |
| `src/views/model/plan/index.vue` | 操作区加「流转图」按钮 + 引入 Drawer + ref + handler | 修改 |

**类型来源**（全部来自 `src/apis/model/types.ts`，已存在，不改）：
- `PlanVo { id, name, version, routes: PlanRoute[] }`
- `PlanRoute { capabilityId?, routeId? }`
- `CapabilityVo { id, name }`
- `RouteVo { id, capabilityId, name, version, fields: RouteField[] }`
- `RouteField { fieldCode?, modelVersionId? }`
- `VersionVo { id, version, modelName, fieldCodes: VersionField[] }`
- `VersionField { code, mappingField?, outField?, saveOnly? }`
- `FieldVo { code, name, outField, mappingField? }`

**接口来源**（全部已存在，不改）：
- `loadAll` from `@/apis/model`
- `fieldPageList` from `@/apis/model/field`
- `versionPageList` from `@/apis/model/version`

---

### Task 1: 安装依赖并验证可导入

**Files:**
- Modify: `package.json`（pnpm 安装自动更新）

**Interfaces:**
- Produces: `@vue-flow/core`、`@vue-flow/background`、`@vue-flow/mini-map`、`dagre` 可在项目中 import

- [ ] **Step 1: 安装依赖**

Run:
```bash
pnpm add @vue-flow/core @vue-flow/background @vue-flow/mini-map dagre
pnpm add -D @types/dagre
```
Expected: `package.json` 新增 4 个 dependencies + 1 个 devDependency，无报错。

- [ ] **Step 2: 验证类型可导入**

Run:
```bash
pnpm typecheck
```
Expected: 退出码 0（或与改动前一致的既有错误，无新增错误）。Vue Flow 自带类型，dagre 有 `@types/dagre`。

- [ ] **Step 3: 提示用户提交**

告知用户执行：
```bash
git add package.json pnpm-lock.yaml
git commit -m "build(deps): 新增 @vue-flow/core 与 dagre 依赖"
```

---

### Task 2: `buildGraph` 纯函数与单测（TDD）

**Files:**
- Create: `src/views/model/plan/composables/useFieldFlowGraph.ts`
- Test: `src/views/model/plan/__tests__/useFieldFlowGraph.test.ts`

**Interfaces:**
- Consumes: 上述 8 个类型（来自 `@/apis/model/types`）
- Produces: `buildGraph(plan, maps)` 函数 + `FlowMaps`/`FlowNode`/`FlowEdge`/`FlowNodeType` 类型导出，供 Task 3 的 Drawer 组件使用

- [ ] **Step 1: 写失败测试——完整链路用例**

Create `src/views/model/plan/__tests__/useFieldFlowGraph.test.ts`:

```typescript
import { describe, it, expect } from 'vitest';
import { buildGraph } from '../composables/useFieldFlowGraph';
import type { PlanVo, CapabilityVo, RouteVo, FieldVo, VersionVo } from '@/apis/model/types';
import type { FlowMaps } from '../composables/useFieldFlowGraph';

// 最小 fixture 工厂：BaseDTO 字段全可选，不必填
const plan = (overrides: Partial<PlanVo> = {}): PlanVo => ({
  id: 1, name: '方案A', version: 'v1', routes: [], defaultFlag: false, type: 1, status: 1,
  ...overrides,
});

const cap = (id: number, name: string): CapabilityVo => ({ id, code: String(id), name, fieldCodes: [], status: 1 });

const route = (id: number, capabilityId: number, fields: { fieldCode?: number; modelVersionId?: number }[] = []): RouteVo => ({
  id, capabilityId, name: `路由${id}`, version: 'v1', fields, status: 1,
});

const field = (code: number, name: string, outField: string): FieldVo => ({
  id: code, code, name, dataType: 'string', outField,
});

const version = (id: number, versionStr: string, modelName: string, fieldCodes: { code: number; outField?: string }[] = []): VersionVo => ({
  id, capabilityIds: [], fieldCodes, version: versionStr, modelName, apiUrl: '', status: 1,
});

const makeMaps = (overrides: Partial<FlowMaps> = {}): FlowMaps => ({
  capabilities: new Map<number, CapabilityVo>(),
  routes: new Map<number, RouteVo>(),
  fields: new Map<number, FieldVo>(),
  versions: new Map<number, VersionVo>(),
  ...overrides,
});

describe('buildGraph 完整链路', () => {
  it('2 个 routes 生成 1 plan + 2 cap + 2 route + 对应 version/field 节点与边', () => {
    const p = plan({
      routes: [
        { capabilityId: 10, routeId: 100 },
        { capabilityId: 20, routeId: 200 },
      ],
    });
    const maps = makeMaps({
      capabilities: new Map([[10, cap(10, '能力域A')], [20, cap(20, '能力域B')]]),
      routes: new Map([
        [100, route(100, 10, [{ fieldCode: 1001, modelVersionId: 500 }])],
        [200, route(200, 20, [{ fieldCode: 2002, modelVersionId: 600 }])],
      ]),
      fields: new Map([[1001, field(1001, '字段1', 'out1')], [2002, field(2002, '字段2', 'out2')]]),
      versions: new Map([[500, version(500, 'v500', '模型X')], [600, version(600, 'v600', '模型Y')]]),
    });

    const { nodes, edges, empty } = buildGraph(p, maps);

    expect(empty).toBe(false);
    // 节点：1 plan + 2 cap + 2 route + 2 version + 2 field = 9
    expect(nodes).toHaveLength(9);
    expect(nodes.filter((n) => n.type === 'plan')).toHaveLength(1);
    expect(nodes.filter((n) => n.type === 'capability')).toHaveLength(2);
    expect(nodes.filter((n) => n.type === 'route')).toHaveLength(2);
    expect(nodes.filter((n) => n.type === 'version')).toHaveLength(2);
    expect(nodes.filter((n) => n.type === 'field')).toHaveLength(2);
    // 边：2 plan→cap + 2 cap→route + 2 route→ver + 2 route→field = 8
    expect(edges).toHaveLength(8);
  });
});
```

- [ ] **Step 2: 运行测试确认失败**

Run:
```bash
pnpm test src/views/model/plan/__tests__/useFieldFlowGraph.test.ts
```
Expected: FAIL，`Cannot find module '../composables/useFieldFlowGraph'`。

- [ ] **Step 3: 写最小实现让完整链路用例通过**

Create `src/views/model/plan/composables/useFieldFlowGraph.ts`:

```typescript
import type {
  PlanVo,
  CapabilityVo,
  RouteVo,
  FieldVo,
  VersionVo,
} from '@/apis/model/types';

export type FlowNodeType = 'plan' | 'capability' | 'route' | 'version' | 'field';

export interface FlowMaps {
  capabilities: Map<number, CapabilityVo>;
  routes: Map<number, RouteVo>;
  fields: Map<number, FieldVo>;
  versions: Map<number, VersionVo>;
}

export interface FlowNode {
  id: string;
  type: FlowNodeType;
  label: string;
  /** 逻辑层级，供 dagre 分层（plan=0…field=4） */
  level: number;
}

export interface FlowEdge {
  id: string;
  source: string;
  target: string;
}

export interface FlowGraph {
  nodes: FlowNode[];
  edges: FlowEdge[];
  empty: boolean;
}

const nodeTypeLevel: Record<FlowNodeType, number> = {
  plan: 0,
  capability: 1,
  route: 2,
  version: 3,
  field: 3,
};

const edgeId = (s: string, t: string) => `${s}->${t}`;

/** 取版本级 outField，否则字段定义层 outField，否则空 */
function resolveOutField(fieldCode: number, routeFields: { fieldCode?: number; modelVersionId?: number }[], maps: FlowMaps): string {
  for (const rf of routeFields) {
    if (rf.fieldCode === fieldCode && rf.modelVersionId != null) {
      const v = maps.versions.get(rf.modelVersionId);
      const vf = v?.fieldCodes?.find((f) => f.code === fieldCode);
      if (vf?.outField) return vf.outField;
    }
  }
  return maps.fields.get(fieldCode)?.outField ?? '';
}

export function buildGraph(plan: PlanVo, maps: FlowMaps): FlowGraph {
  const nodes: FlowNode[] = [];
  const edges: FlowEdge[] = [];
  const nodeIds = new Set<string>();
  const edgeIds = new Set<string>();

  const addNode = (type: FlowNodeType, id: string, label: string) => {
    if (nodeIds.has(id)) return;
    nodeIds.add(id);
    nodes.push({ id, type, label, level: nodeTypeLevel[type] });
  };
  const addEdge = (source: string, target: string) => {
    const id = edgeId(source, target);
    if (edgeIds.has(id)) return;
    edgeIds.add(id);
    edges.push({ id, source, target });
  };

  const validRoutes = (plan.routes ?? []).filter((r) => r.routeId != null);

  if (!validRoutes.length) {
    return { nodes, edges, empty: true };
  }

  // L0 方案
  const planId = `plan-${plan.id}`;
  addNode('plan', planId, `${plan.name} · v${plan.version}`);

  for (const pr of validRoutes) {
    const capId = pr.capabilityId;
    const routeId = pr.routeId!;
    const capNodeId = `cap-${capId}`;
    const routeNodeId = `route-${routeId}`;

    // L1 能力域
    const capVo = capId != null ? maps.capabilities.get(capId) : undefined;
    addNode('capability', capNodeId, capVo?.name ?? String(capId));
    addEdge(planId, capNodeId);

    // L2 路由模板
    const routeVo = maps.routes.get(routeId);
    addNode('route', routeNodeId, routeVo ? `${routeVo.name} · v${routeVo.version}` : String(routeId));
    addEdge(capNodeId, routeNodeId);

    const routeFields = routeVo?.fields ?? [];

    // L3 模型版本（去重）
    for (const rf of routeFields) {
      if (rf.modelVersionId == null) continue;
      const verNodeId = `ver-${rf.modelVersionId}`;
      const verVo = maps.versions.get(rf.modelVersionId);
      addNode('version', verNodeId, verVo ? `${verVo.version} · ${verVo.modelName}` : String(rf.modelVersionId));
      addEdge(routeNodeId, verNodeId);
    }

    // L4 字段（去重）
    for (const rf of routeFields) {
      if (rf.fieldCode == null) continue;
      const fieldNodeId = `field-${rf.fieldCode}`;
      const fieldVo = maps.fields.get(rf.fieldCode);
      const outField = resolveOutField(rf.fieldCode, routeFields, maps);
      const labelParts = [fieldVo?.name ?? String(rf.fieldCode)];
      if (outField) labelParts.push(outField);
      addNode('field', fieldNodeId, labelParts.join(' · '));
      addEdge(routeNodeId, fieldNodeId);
    }
  }

  return { nodes, edges, empty: false };
}
```

- [ ] **Step 4: 运行测试确认通过**

Run:
```bash
pnpm test src/views/model/plan/__tests__/useFieldFlowGraph.test.ts
```
Expected: PASS（1 用例通过）。

- [ ] **Step 5: 追加剩余 6 个用例**

Append to `src/views/model/plan/__tests__/useFieldFlowGraph.test.ts`（在现有 import 与 `makeMaps` 之后追加 describe 块）:

```typescript
describe('buildGraph 去重', () => {
  it('两个路由引用同一 modelVersionId → L3 只 1 个版本节点，2 条 route→ver 边', () => {
    const p = plan({
      routes: [
        { capabilityId: 10, routeId: 100 },
        { capabilityId: 20, routeId: 200 },
      ],
    });
    const maps = makeMaps({
      capabilities: new Map([[10, cap(10, 'A')], [20, cap(20, 'B')]]),
      routes: new Map([
        [100, route(100, 10, [{ fieldCode: 1, modelVersionId: 500 }])],
        [200, route(200, 20, [{ fieldCode: 2, modelVersionId: 500 }])], // 同版本 500
      ]),
      fields: new Map([[1, field(1, 'f1', 'o1')], [2, field(2, 'f2', 'o2')]]),
      versions: new Map([[500, version(500, 'v500', 'M')]]),
    });
    const { nodes, edges } = buildGraph(p, maps);
    expect(nodes.filter((n) => n.type === 'version')).toHaveLength(1);
    expect(edges.filter((e) => e.source === 'route-100' && e.target === 'ver-500')).toHaveLength(1);
    expect(edges.filter((e) => e.source === 'route-200' && e.target === 'ver-500')).toHaveLength(1);
  });

  it('两个路由含同一 fieldCode → L4 只 1 个字段节点，2 条 route→field 边', () => {
    const p = plan({
      routes: [
        { capabilityId: 10, routeId: 100 },
        { capabilityId: 20, routeId: 200 },
      ],
    });
    const maps = makeMaps({
      capabilities: new Map([[10, cap(10, 'A')], [20, cap(20, 'B')]]),
      routes: new Map([
        [100, route(100, 10, [{ fieldCode: 777, modelVersionId: 500 }])],
        [200, route(200, 20, [{ fieldCode: 777, modelVersionId: 600 }])], // 同字段 777
      ]),
      fields: new Map([[777, field(777, '共享字段', 'out777')]]),
      versions: new Map([[500, version(500, 'v500', 'M')], [600, version(600, 'v600', 'N')]]),
    });
    const { nodes, edges } = buildGraph(p, maps);
    expect(nodes.filter((n) => n.type === 'field')).toHaveLength(1);
    expect(edges.filter((e) => e.target === 'field-777')).toHaveLength(2);
  });
});

describe('buildGraph 版本级 outField 覆盖', () => {
  it('VersionField.outField 优先于 FieldVo.outField', () => {
    const p = plan({ routes: [{ capabilityId: 10, routeId: 100 }] });
    const maps = makeMaps({
      capabilities: new Map([[10, cap(10, 'A')]]),
      routes: new Map([[100, route(100, 10, [{ fieldCode: 1, modelVersionId: 500 }])]]),
      fields: new Map([[1, field(1, 'f1', 'fieldLevelOut')]]),
      versions: new Map([[500, version(500, 'v500', 'M', [{ code: 1, outField: 'versionLevelOut' }])]]),
    });
    const { nodes } = buildGraph(p, maps);
    const fieldNode = nodes.find((n) => n.type === 'field');
    expect(fieldNode?.label).toContain('versionLevelOut');
    expect(fieldNode?.label).not.toContain('fieldLevelOut');
  });
});

describe('buildGraph 空态', () => {
  it('routes 为空 → empty=true', () => {
    const p = plan({ routes: [] });
    expect(buildGraph(p, makeMaps()).empty).toBe(true);
  });
  it('routes 全无 routeId → empty=true', () => {
    const p = plan({ routes: [{ capabilityId: 10 }, { capabilityId: 20 }] });
    expect(buildGraph(p, makeMaps()).empty).toBe(true);
  });
});

describe('buildGraph 兜底与 optional', () => {
  it('maps 缺 id → label 退化为 String(id)，不抛错', () => {
    const p = plan({ routes: [{ capabilityId: 99, routeId: 999 }] });
    const { nodes } = buildGraph(p, makeMaps()); // maps 全空
    const capNode = nodes.find((n) => n.type === 'capability');
    const routeNode = nodes.find((n) => n.type === 'route');
    expect(capNode?.label).toBe('99');
    expect(routeNode?.label).toBe('999');
  });
  it('RouteField 的 modelVersionId/fieldCode 为 null → 跳过对应边与节点', () => {
    const p = plan({ routes: [{ capabilityId: 10, routeId: 100 }] });
    const maps = makeMaps({
      capabilities: new Map([[10, cap(10, 'A')]]),
      routes: new Map([[100, route(100, 10, [{ fieldCode: 1, modelVersionId: undefined }, { fieldCode: undefined, modelVersionId: 500 }])]]),
      fields: new Map([[1, field(1, 'f1', 'o1')]]),
      versions: new Map([[500, version(500, 'v500', 'M')]]),
    });
    const { nodes, edges } = buildGraph(p, maps);
    // fieldCode=1 但 modelVersionId=undefined → 只生成 field 节点，不生成 version 节点（因为该 rf 无 modelVersionId）
    // modelVersionId=500 但 fieldCode=undefined → 只生成 version 节点，不生成 field 节点
    expect(nodes.filter((n) => n.type === 'field')).toHaveLength(1);
    expect(nodes.filter((n) => n.type === 'version')).toHaveLength(1);
    expect(edges.filter((e) => e.target === 'field-1')).toHaveLength(1);
    expect(edges.filter((e) => e.target === 'ver-500')).toHaveLength(1);
  });
});
```

- [ ] **Step 6: 运行全部用例确认通过**

Run:
```bash
pnpm test src/views/model/plan/__tests__/useFieldFlowGraph.test.ts
```
Expected: PASS（7 个 it 全通过）。

- [ ] **Step 7: typecheck 确认无类型错误**

Run:
```bash
pnpm typecheck
```
Expected: 退出码 0（或无新增错误）。

- [ ] **Step 8: 提示用户提交**

告知用户执行：
```bash
git add src/views/model/plan/composables/useFieldFlowGraph.ts src/views/model/plan/__tests__/useFieldFlowGraph.test.ts
git commit -m "feat(components): 新增方案字段流转拓扑 buildGraph 纯函数与单测"
```

---

### Task 3: `FieldFlowDrawer.vue` 组件

**Files:**
- Create: `src/views/model/plan/components/FieldFlowDrawer.vue`

**Interfaces:**
- Consumes: `buildGraph`/`FlowMaps`/`FlowNode`/`FlowEdge` from `../composables/useFieldFlowGraph`（Task 2 产出）；`AppDrawer` from `@/components/AppDrawer.vue`；`loadAll` from `@/apis/model`；`fieldPageList`/`versionPageList`
- Produces: `FieldFlowDrawer` 组件，props `{ visible: boolean; plan: PlanVo | null; cachedMaps: { capabilities: CapabilityVo[]; routes: RouteVo[] } }`，emit `update:visible`，供 Task 4 使用

- [ ] **Step 1: 创建组件**

Create `src/views/model/plan/components/FieldFlowDrawer.vue`:

```vue
<template>
  <AppDrawer :visible="visible" :title="`字段流转 · ${plan?.name ?? '-'}`" size="large" :footer="false" :loading="false" @update:visible="(v) => emit('update:visible', v)">
    <div v-if="error" class="flow-state">
      <el-empty description="加载字段/版本数据失败">
        <el-button @click="loadMapsAndBuild">重试</el-button>
      </el-empty>
    </div>
    <el-empty v-else-if="empty" description="该方案暂无路由编排" />
    <div v-else v-loading="loading" class="flow-canvas">
      <VueFlow :nodes="vfNodes" :edges="vfEdges" :fit-view-on-init="true">
        <Background />
        <MiniMap />
        <template #node-plan="p"><FlowChip v-bind="p" tone="plan" /></template>
        <template #node-capability="p"><FlowChip v-bind="p" tone="capability" /></template>
        <template #node-route="p"><FlowChip v-bind="p" tone="route" /></template>
        <template #node-version="p"><FlowChip v-bind="p" tone="version" /></template>
        <template #node-field="p"><FlowChip v-bind="p" tone="field" /></template>
      </VueFlow>
    </div>
  </AppDrawer>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';
import { VueFlow } from '@vue-flow/core';
import { Background } from '@vue-flow/background';
import { MiniMap } from '@vue-flow/mini-map';
import { ElMessage } from 'element-plus';
import AppDrawer from '@/components/AppDrawer.vue';
import { loadAll } from '@/apis/model';
import { fieldPageList } from '@/apis/model/field';
import { versionPageList } from '@/apis/model/version';
import { buildGraph, type FlowMaps, type FlowNode, type FlowEdge } from '../composables/useFieldFlowGraph';
import type { PlanVo, CapabilityVo, RouteVo, FieldVo, VersionVo } from '@/apis/model/types';
import type { Node as VFNode, Edge as VFEdge } from '@vue-flow/core';

defineOptions({ name: 'FieldFlowDrawer' });

const props = defineProps<{
  visible: boolean;
  plan: PlanVo | null;
  cachedMaps: { capabilities: CapabilityVo[]; routes: RouteVo[] };
}>();
const emit = defineEmits<{ (e: 'update:visible', v: boolean): void }>();

const loading = ref(false);
const error = ref(false);
const empty = ref(false);
const vfNodes = ref<VFNode[]>([]);
const vfEdges = ref<VFEdge[]>([]);

// Drawer 内缓存的字段/版本映射
const fieldsMap = ref<Map<number, FieldVo>>(new Map());
const versionsMap = ref<Map<number, VersionVo>>(new Map());
const mapsLoaded = ref(false);

const loadMapsAndBuild = async () => {
  if (!props.plan) return;
  loading.value = true;
  error.value = false;
  try {
    if (!mapsLoaded.value) {
      const [fields, versions] = await Promise.all([
        loadAll(fieldPageList),
        loadAll(versionPageList),
      ]);
      fieldsMap.value = new Map(fields.map((f) => [f.code, f]));
      versionsMap.value = new Map(versions.map((v) => [v.id, v]));
      mapsLoaded.value = true;
    }
    const maps: FlowMaps = {
      capabilities: new Map(props.cachedMaps.capabilities.map((c) => [c.id, c])),
      routes: new Map(props.cachedMaps.routes.map((r) => [r.id, r])),
      fields: fieldsMap.value,
      versions: versionsMap.value,
    };
    const { nodes, edges, empty: isEmpty } = buildGraph(props.plan, maps);
    empty.value = isEmpty;
    if (!isEmpty) {
      vfNodes.value = nodes.map((n: FlowNode) => ({
        id: n.id,
        type: n.type,
        label: n.label,
        position: { x: n.level * 220, y: 0 }, // dagre 会重排，初始占位
      }));
      vfEdges.value = edges.map((e: FlowEdge) => ({
        id: e.id,
        source: e.source,
        target: e.target,
      }));
    }
  } catch (e) {
    error.value = true;
    ElMessage.error('加载字段/版本数据失败');
  } finally {
    loading.value = false;
  }
};

watch(
  () => [props.visible, props.plan?.id] as const,
  ([vis]) => {
    if (vis) loadMapsAndBuild();
  },
  { immediate: true },
);
</script>

<script lang="ts">
// 内联子组件：按层级 tone 分色
import { defineComponent, h } from 'vue';

const toneClass: Record<string, string> = {
  plan: 'flow-chip--plan',
  capability: 'flow-chip--capability',
  route: 'flow-chip--route',
  version: 'flow-chip--version',
  field: 'flow-chip--field',
};

export const FlowChip = defineComponent({
  name: 'FlowChip',
  props: {
    label: { type: String, default: '' },
    tone: { type: String, required: true },
  },
  setup(p) {
    return () =>
      h('div', { class: ['flow-chip', toneClass[p.tone] ?? ''] }, p.label);
  },
});
</script>

<style scoped lang="scss">
@import '@vue-flow/core/dist/style.css';
@import '@vue-flow/core/dist/theme-default.css';
@import '@vue-flow/mini-map/dist/style.css';

.flow-canvas {
  width: 100%;
  height: 100%;
  min-height: 480px;
}
.flow-state {
  padding: 60px 0;
}
:deep(.flow-chip) {
  padding: 6px 12px;
  border-radius: 6px;
  font-size: 12px;
  border: 1px solid var(--el-border-color);
  background: var(--el-bg-color);
  white-space: nowrap;
  &--plan { border-color: var(--el-color-primary); color: var(--el-color-primary); font-weight: 600; }
  &--capability { border-color: var(--el-color-success); color: var(--el-color-success); }
  &--route { border-color: var(--el-color-warning); color: var(--el-color-warning); }
  &--version { border-color: var(--el-color-info); color: var(--el-color-info); }
  &--field { font-family: 'Fira Code', monospace; }
}
</style>
```

> 说明：Vue Flow 的节点 `type` 与 `FlowNodeType` 同名，slot 名 `#node-plan` 对应 type=`plan`。dagre 自动布局在 Task 4 接入；此处先用 `level*220` 占位 x，Vue Flow 的 `fit-view-on-init` 会适配视图。`@import` Vue Flow 的 CSS 需确认路径，若 vite 报错改为 `import '@vue-flow/core/dist/style.css'` 在 `<script setup>` 顶部。

- [ ] **Step 2: typecheck 确认无类型错误**

Run:
```bash
pnpm typecheck
```
Expected: 退出码 0（或无新增错误）。若 Vue Flow CSS `@import` 报错，移到 `<script setup>` 顶部 `import`。

- [ ] **Step 3: lint 检查**

Run:
```bash
pnpm lint src/views/model/plan/components/FieldFlowDrawer.vue
```
Expected: 无 error（warning 可接受）。

- [ ] **Step 4: 提示用户提交**

告知用户执行：
```bash
git add src/views/model/plan/components/FieldFlowDrawer.vue
git commit -m "feat(components): 新增方案字段流转拓扑 FieldFlowDrawer 组件"
```

---

### Task 4: 接入 dagre 自动布局

**Files:**
- Modify: `src/views/model/plan/components/FieldFlowDrawer.vue`

**Interfaces:**
- Consumes: `dagre` from npm
- Produces: Drawer 内节点由 dagre `rankdir: LR` 自动定位

- [ ] **Step 1: 引入 dagre 并替换占位定位**

在 `src/views/model/plan/components/FieldFlowDrawer.vue` 的 `<script setup>` 顶部追加 import：

```typescript
import dagre from 'dagre';
```

将 `loadMapsAndBuild` 内节点赋值段替换为（用 dagre 计算位置）：

```typescript
    const { nodes, edges, empty: isEmpty } = buildGraph(props.plan, maps);
    empty.value = isEmpty;
    if (!isEmpty) {
      const g = new dagre.graphlib.Graph();
      g.setGraph({ rankdir: 'LR', nodesep: 40, ranksep: 120 });
      g.setDefaultEdgeLabel(() => ({}));
      const chipW = 160;
      const chipH = 40;
      nodes.forEach((n: FlowNode) => g.setNode(n.id, { width: chipW, height: chipH }));
      edges.forEach((e: FlowEdge) => g.setEdge(e.source, e.target));
      dagre.layout(g);
      vfNodes.value = nodes.map((n: FlowNode) => {
        const pos = g.node(n.id);
        return {
          id: n.id,
          type: n.type,
          label: n.label,
          position: { x: pos.x - chipW / 2, y: pos.y - chipH / 2 },
        };
      });
      vfEdges.value = edges.map((e: FlowEdge) => ({
        id: e.id,
        source: e.source,
        target: e.target,
      }));
    }
```

- [ ] **Step 2: typecheck**

Run:
```bash
pnpm typecheck
```
Expected: 退出码 0（或无新增错误）。

- [ ] **Step 3: 提示用户提交**

告知用户执行：
```bash
git add src/views/model/plan/components/FieldFlowDrawer.vue
git commit -m "feat(components): 字段流转拓扑接入 dagre 自动布局"
```

---

### Task 5: 接入 plan/index.vue

**Files:**
- Modify: `src/views/model/plan/index.vue`（操作区加按钮 + 引入 Drawer + ref + handler）

**Interfaces:**
- Consumes: `FieldFlowDrawer` from `./components/FieldFlowDrawer.vue`（Task 3 产出）
- Produces: 方案卡片操作区出现「流转图」按钮，点击弹出 Drawer

- [ ] **Step 1: 模板——操作区加按钮**

在 `src/views/model/plan/index.vue` 第 63 行 `<el-button link type="primary" @click="handleLog(row)">日志</el-button>` 之后追加：

```vue
          <el-button link type="primary" @click="handleFlow(row)">流转图</el-button>
```

- [ ] **Step 2: 模板——Drawer 挂载**

在 `src/views/model/plan/index.vue` 第 125 行 `<ChangeLogDrawer ... />` 之后追加：

```vue
    <FieldFlowDrawer
      v-model:visible="flowVisible"
      :plan="flowPlan"
      :cached-maps="{ capabilities: capabilityOptions, routes: routeOptions }"
    />
```

- [ ] **Step 3: script——import 组件**

在 `src/views/model/plan/index.vue` 第 136 行 `import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';` 之后追加：

```typescript
import FieldFlowDrawer from './components/FieldFlowDrawer.vue';
```

- [ ] **Step 4: script——ref 与 handler**

在 `src/views/model/plan/index.vue` 第 278-280 行 `logVisible`/`logEntityId`/`handleLog` 区块之后追加：

```typescript
// ---- 字段流转图 ----
const flowVisible = ref(false);
const flowPlan = ref<PlanVo | null>(null);
const handleFlow = (row: PlanVo) => { flowPlan.value = row; flowVisible.value = true; };
```

- [ ] **Step 5: typecheck**

Run:
```bash
pnpm typecheck
```
Expected: 退出码 0（或无新增错误）。

- [ ] **Step 6: lint**

Run:
```bash
pnpm lint src/views/model/plan/index.vue
```
Expected: 无 error。

- [ ] **Step 7: 提示用户提交**

告知用户执行：
```bash
git add src/views/model/plan/index.vue
git commit -m "feat(projects): 方案卡片操作区新增字段流转图入口"
```

---

### Task 6: 浏览器验证

**Files:**
- 无文件改动，仅运行验证

- [ ] **Step 1: 启动 dev server**

Run:
```bash
pnpm dev
```
Expected: Vite 启动，访问 `https://f.mp-midend-t.mallcoo.net:8888/a/coupon/model/plan`（按项目 CLAUDE.md 的 dev 域名）。

- [ ] **Step 2: 验证拓扑图渲染**

在浏览器：找一条有路由编排的方案卡片 → 点「流转图」→ Drawer 打开 → 横向拓扑图渲染：方案→能力域→路由模板→版本/字段，节点按层分色，连线箭头正确，`fit-view` 自动适配。

- [ ] **Step 3: 验证空态**

找一条无路由编排（routes 为空或全无 routeId）的方案 → 点「流转图」→ 显示「该方案暂无路由编排」。

- [ ] **Step 4: 验证错误重试**

（若可模拟接口失败）断网或 mock fieldPageList 失败 → 点「流转图」→ 显示「加载字段/版本数据失败」+ 重试按钮 → 恢复网络点重试 → 正常渲染。

- [ ] **Step 5: 验证画布交互**

鼠标滚轮缩放、拖拽平移画布、拖动节点重排——Vue Flow 自带能力，确认可用。

- [ ] **Step 6: 验证关闭释放**

关闭 Drawer 再打开同一方案 → 不重复请求（mapsLoaded 缓存）；打开另一方案 → 重新 buildGraph。

- [ ] **Step 7: 全量回归**

Run:
```bash
pnpm typecheck && pnpm test && pnpm lint
```
Expected: 全部通过。

---

## Self-Review

**1. Spec coverage:**
- §2 架构与边界 → Task 1-5 文件结构与依赖方向一致 ✅
- §3 数据组装 → Task 2 `buildGraph` 实现去重/边生成/空态/版本级覆盖 ✅
- §4 组件结构 → Task 3 FieldFlowDrawer + FlowChip + AppDrawer ✅
- §4 节点分色 → Task 3 FlowChip toneClass 5 色 ✅
- §5 交互与错误处理 → Task 3 loading/error/empty 三态 + 重试 + 关闭释放 ✅
- §5 dagre 布局 → Task 4 接入 ✅
- §5 接入 plan/index.vue → Task 5 ✅
- §6 测试 7 用例 → Task 2 Step 1+5 ✅
- §7 落地清单 → Task 1-6 全覆盖 ✅

**2. Placeholder scan:** 无 TBD/TODO，所有代码块完整。Task 6 Step 4 的"若可模拟接口失败"是验证条件说明，非实现占位。

**3. Type consistency:** `FlowMaps`/`FlowNode`/`FlowEdge`/`FlowNodeType` 在 Task 2 定义，Task 3/4 消费，签名一致。`buildGraph` 返回 `FlowGraph { nodes, edges, empty }`，Task 3 解构 `{ nodes, edges, empty: isEmpty }` 一致。`FieldFlowDrawer` props 在 Task 3 定义、Task 5 消费一致。

**风险点（实现时注意）：**
1. Vue Flow CSS `@import` 路径——Task 3 Step 2 已标注 fallback 改 `import`。
2. dagre `@types/dagre` 是否齐全——Task 1 已装 devDep。
3. `routePageList` 列表是否真带 `fields`——spec 已与用户确认"列表已带 fields"；若运行时发现为空，需在 FieldFlowDrawer 内对每个 routeId 调详情（当前计划不涉及，因用户已确认）。
