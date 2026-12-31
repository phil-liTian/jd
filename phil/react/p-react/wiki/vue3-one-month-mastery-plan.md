# Vue 3 理论精通：30 天学习计划

> 适用对象：有前端项目经验，熟悉 JavaScript/TypeScript，使用过 Vue 或 React，希望系统理解 Vue 3 核心原理的工程师。
>
> 目标：在 30 天内建立完整、可推导、可讲解的 Vue 3 理论体系。通过源码阅读、最小实验、流程图和简化实现验证结论；生产项目实战作为后续阶段。
>
> 建议投入：每天 3～5 小时，总计约 100～130 小时。
>
> 参考结构：[React 理论精通：30 天学习计划](./react-one-month-mastery-plan.md)。本计划的重点是 Vue 3 自身的响应式、编译器和运行时模型。

## 1. 一个月后的目标

完成计划后，应当能够脱离文档讲清楚：

1. `reactive`、`ref`、`computed`、`watch` 和 `watchEffect` 的职责与依赖关系。
2. Proxy 如何拦截访问，依赖如何收集、触发、清理和停止。
3. `ref` 解包、对象解构、浅层响应式与原始对象边界。
4. 一次响应式赋值如何经过依赖通知、调度队列、组件 Render 和 DOM Patch。
5. 组件实例、VNode、真实 DOM 与组件渲染 Effect 的关系。
6. `setup`、生命周期、Props、Emits、Slots 和依赖注入如何协作。
7. `nextTick` 与 Watcher 的 `pre`、`post`、`sync` 执行时机。
8. 模板如何经过解析、转换和代码生成变成 Render 函数。
9. Patch Flag、Block Tree、静态优化如何减少运行时工作。
10. 带 key 的列表 Diff 如何复用节点，并利用最长递增子序列减少移动。
11. KeepAlive、Teleport、异步组件、Suspense 与错误处理的边界。
12. SSR、Hydration、路由、状态管理如何进入整体应用架构。
13. 如何从公开 API 定位到对应源码主线，并识别不同版本的实现差异。

## 2. 每天的固定学习方法

每天按以下结构执行，避免只读源码：

| 环节 | 建议时间 | 要求 |
|---|---:|---|
| 概念预习 | 30～45 分钟 | 阅读官方指南，先列出当天必须回答的问题 |
| 源码主线 | 60～90 分钟 | 只追关键类型、入口函数和直接调用链 |
| 最小实验 | 45～60 分钟 | 用一个变量或一个条件的变化验证推断 |
| 简化实现 | 30～60 分钟 | 实现核心机制，明确与官方实现的差异 |
| 输出复盘 | 30 分钟 | 画流程、写结论、脱稿讲解 |

每天必须产生至少一种可检查产出：

- 一张调用链或数据结构图。
- 一份不超过一页的概念总结。
- 一个最小 Vue 验证案例，包含预期与实际结果。
- 一次简化实现的代码修改。
- 一段 5～10 分钟的脱稿讲解。

## 3. 阅读约束与准备工作

### 3.1 源码范围

配套调试实验室已将 Vue 官方 v3.5.24 源码准备在 `source/vue-3.5.24/`。以下路径均相对于 **Vue 官方 `vuejs/core` 仓库根目录**：

```text
packages/reactivity/src/          响应式系统
packages/runtime-core/src/        平台无关运行时
packages/runtime-dom/src/         DOM 平台适配
packages/compiler-core/src/       平台无关模板编译
packages/compiler-dom/src/        DOM 模板编译
packages/compiler-sfc/src/        单文件组件编译
packages/server-renderer/src/     服务端渲染
packages/shared/src/              公共工具与标记
```

Router 和 Pinia 属于独立仓库，不在 Vue Core 源码目录内。

使用配套实验室时固定 Vue v3.5.24、Router 4.5.1 和 Pinia 3.0.3。若自行准备环境，先选择一个稳定的 Vue 3 release tag，并记录相关依赖版本，后续源码与实验保持一致。不要把主分支实现当作所有 Vue 3 版本的共同实现。

本文中的函数名是定位线索，具体签名、文件组织和内部字段以所选 tag 为准。例如，响应式依赖管理中的 `Dep`、`Link` 或其他结构可能随版本调整。

### 3.2 实验环境

本仓库已提供配套的 [Vue 3 源码调试实验室](../source/vue-debug-lab/README.md)，参考 `source/react-debug-lab/`，包含 30 个独立页面、交互例子、SFC 编译结果和每日断点说明。运行时使用相邻 `source/vue-3.5.24/` 中的固定版本官方源码。

使用 Node.js 22 或以上，在项目根目录执行：

```bash
cd source/vue-debug-lab
npm run dev
```

默认端口为 `5174`。按当天页面的“操作与预期”先推导结果，再设置断点并运行；SSR 实验通过本地 Vite 服务完成。完整准备、修改源码和验证步骤见实验室 README。

如需另外练习简化实现，可使用下面的目录结构。

准备一个独立的 Vue 3 + TypeScript + Vite 实验项目，按天保存案例：

```text
vue3-labs/
  src/labs/day-01/
  src/labs/day-02/
  ...
  notes/
  mini-reactivity/
  mini-renderer/
```

先确认基础实验能运行，再开始追源码。除 Day 27 的整合练习外，每天尽量只验证当天主题，不引入完整业务工程。

### 3.3 三条停止规则

阅读源码时满足以下任一条件就先停止继续跳转：

1. 已经能够画出当前主题的输入、核心状态和输出。
2. 新跳转的函数与当天问题没有直接关系。
3. 连续阅读 20 分钟仍说不清它解决什么问题。

遇到第三种情况，退回公开 API 或最小实验重新建立问题。

### 3.4 与 React 对照时的约束

- 分别推导两套更新机制，再比较设计取舍。
- 不把 Vue 的响应式 Effect 当作 React 的 `useEffect`。
- 不把 Vue 的调度队列直接套成 Fiber、Lane 或可中断 Render。
- 不把 Composition API 当作依赖固定调用顺序的 React Hooks。
- 不把 Vue 的 VNode 和组件实例当作同一个对象。

---

## 第一周：建立响应式核心模型

第一周目标：能从一次属性读取和赋值，推导依赖如何建立、变化如何传播。

### Day 1：Vue 3 整体结构与响应式入口

#### 学习内容

- 编译器、响应式系统、运行时与 DOM 适配的边界。
- `createApp`、组件、Render 函数、VNode 与 DOM 的整体关系。
- `reactive` 和 `ref` 的使用方式与观察对象。
- 响应式更新与普通变量赋值的区别。

#### 源码入口

- `packages/reactivity/src/reactive.ts`
- `packages/reactivity/src/ref.ts`
- `packages/runtime-dom/src/index.ts`
- `packages/runtime-core/src/apiCreateApp.ts`

#### 最小实验

```ts
import { reactive, ref, watchEffect } from 'vue'

const state = reactive({ count: 0 })
const count = ref(0)

watchEffect(() => console.log('state', state.count))
watchEffect(() => console.log('ref', count.value))

state.count++
count.value++
```

先预测日志，再区分初次执行与调度后的执行。

#### 当日产出

- 画出 `模板 → Render → VNode → DOM` 与响应式更新的连接图。
- 用自己的话说明 `reactive` 和 `ref` 各自包装了什么。

#### 验收问题

- 响应式对象为什么不等于它的原始对象？
- Vue 是否必须依赖模板才能渲染？
- 组件状态变化为什么不意味着立即更新 DOM？

### Day 2：Proxy、Getter/Setter 与对象访问拦截

#### 学习内容

- `createReactiveObject` 与代理缓存。
- `get`、`set`、`has`、`deleteProperty`、`ownKeys` 的职责。
- 深层代理、嵌套对象访问与 `Reflect`。
- 新增、修改、删除属性为何需要区分。

#### 源码入口

- `packages/reactivity/src/reactive.ts`
- `packages/reactivity/src/baseHandlers.ts`

#### 最小实验

分别观察读取属性、`in`、`Object.keys`、新增属性、删除属性和嵌套对象修改。

#### 当日产出

- 画出 `对象操作 → Proxy trap → 依赖收集/通知` 对照图。
- 实现一个只支持普通对象的简化代理。

#### 验收问题

- 为什么拦截 `get/set` 还不足以覆盖全部对象操作？
- 重复 `reactive(raw)` 是否需要不断创建新代理？
- 深层响应式是否等于创建时立即遍历所有嵌套对象？

### Day 3：ReactiveEffect、track 与 trigger

#### 学习内容

- 当前活跃 Effect 与嵌套执行的恢复。
- 原始对象、属性与依赖之间的关系。
- `track` 如何建立订阅，`trigger` 如何找到订阅者。
- 调度器与立即执行的区别。
- 开发环境中的依赖调试入口。

#### 源码入口

- `packages/reactivity/src/effect.ts`
- `packages/reactivity/src/dep.ts`

#### 最小实验

用公开的 `watchEffect` 观察依赖；在独立响应式实验中用 `@vue/reactivity` 的 `effect` 对照底层执行行为。

#### 当日产出

- 画出 `target → key → dep → subscriber` 的概念图。
- 实现简化 `effect/track/trigger`，支持重复订阅去重和嵌套 Effect。

#### 验收问题

- 为什么只读取过的属性才与当前 Effect 建立联系？
- 同一属性被多个 Effect 读取时如何通知？
- 响应式通知为什么可以与实际执行分离？

### Day 4：依赖清理、分支切换与 EffectScope

#### 学习内容

- 动态分支导致依赖集合变化。
- 旧依赖如何移除，停止后的 Effect 如何处理。
- `effectScope`、`onScopeDispose` 与组件卸载。
- 同步创建与异步创建的 Watcher 生命周期归属。

#### 源码入口

- `packages/reactivity/src/effect.ts`
- `packages/reactivity/src/dep.ts`
- `packages/reactivity/src/effectScope.ts`

#### 最小实验

```ts
const state = reactive({ enabled: true, a: 1, b: 2 })
const stop = watchEffect(() => {
  console.log(state.enabled ? state.a : state.b)
})
```

切换 `enabled` 并等待本轮执行完成，再分别修改 `a/b`；最后停止监听并重复操作。

#### 当日产出

- 画出分支切换前后的依赖图。
- 给简化响应式实现增加依赖清理和停止能力。

#### 验收问题

- 为什么分支失效后仍保留订阅会造成错误或浪费？
- 组件卸载如何释放关联 Effect？
- 为什么异步回调中创建的 Watcher 需要检查归属和清理？

### Day 5：ref、解包与响应式边界

#### 学习内容

- `RefImpl` 的读取、赋值与对象值转换。
- 模板、响应式对象、数组和集合中的 ref 解包差异。
- 普通对象解构、`toRef`、`toRefs` 与 `proxyRefs`。
- `shallowRef`、`shallowReactive`、`readonly`、`markRaw`、`toRaw`。
- 区分普通解构与编译器处理的 Props 解构。

#### 源码入口

- `packages/reactivity/src/ref.ts`
- `packages/reactivity/src/reactive.ts`
- `packages/reactivity/src/baseHandlers.ts`

#### 最小实验

对比 `const { count } = reactive(...)` 与 `toRefs(...)`；在数组、Map、模板和对象属性中分别访问 ref，记录是否需要 `.value`。

#### 当日产出

- 写一张“访问位置、是否解包、是否保持连接”的表。
- 给外部库实例和大体量不可变数据选择合适的响应式边界。

### Day 6：computed、缓存与集合响应式

#### 学习内容

- Computed 作为依赖的订阅者和被订阅者。
- 缓存失效、重新求值与依赖版本的概念。
- Getter 的纯度、可写 Computed 与循环依赖风险。
- 数组方法与 `length` 变化。
- Map/Set 的读取、遍历、增删与迭代依赖。

#### 源码入口

- `packages/reactivity/src/computed.ts`
- `packages/reactivity/src/arrayInstrumentations.ts`
- `packages/reactivity/src/collectionHandlers.ts`

#### 最小实验

给 Computed Getter 增加计数日志，比较重复读取、改变依赖和改变无关属性；再观察 `Map.get`、`Map.keys` 与 `Map.size` 对不同操作的响应。

#### 当日产出

- 画出 `源状态 → Computed → Watcher/组件` 图。
- 给简化实现增加 Computed 缓存与失效通知。

#### 验收问题

- Computed 为什么适合派生值，而 Watch 更适合执行副作用？
- 修改依赖后是否一定会立即执行 Getter？
- 为什么集合遍历需要专门的依赖处理？

### Day 7：第一周整合与闭卷验收

#### 完整复盘

不看文档画出：

```text
读取 reactive/ref
 -> 当前 Effect
 -> track / dep 订阅
 -> 分支变化与旧依赖清理
 -> 赋值与 trigger
 -> Computed 失效 / Effect 通知
 -> 执行或交给 scheduler
```

#### 闭卷讲解

每题控制在 5 分钟内：

1. Proxy 如何让一次属性读取变成订阅。
2. `ref` 与 `reactive` 如何处理对象和基础值。
3. 动态依赖为什么必须清理。
4. Computed 如何同时参与依赖的上下游。
5. 解构为什么可能丢失响应式连接。

#### 本周通过标准

- 能演示简化响应式系统，覆盖嵌套 Effect、清理、停止和 Computed。
- 能预测分支切换后的执行结果。
- 能区分底层通知、缓存失效和调度执行。
- 能说明教学实现省略了哪些集合、异常和版本细节。

---

## 第二周：组件、调度与跨组件协作

第二周目标：完整解释从组件创建到状态更新、DOM 更新和清理的过程。

### Day 8：createApp、VNode 与组件实例

#### 学习内容

- App 上下文、根 VNode、组件实例的职责。
- `h/createVNode`、VNode 的 `type/props/key/children`。
- `shapeFlag` 与节点类型分发。
- 组件实例的 `vnode/subTree/parent/appContext/scope`。

#### 源码入口

- `packages/runtime-core/src/apiCreateApp.ts`
- `packages/runtime-core/src/vnode.ts`
- `packages/runtime-core/src/component.ts`
- `packages/runtime-core/src/renderer.ts`

#### 当日产出

- 画出 `App → 根 VNode → 组件实例 → subTree → DOM`。
- 用模板和 `h()` 分别表达同一组件。

#### 验收问题

- 组件 VNode 与组件 Render 返回的子树有什么区别？
- VNode 创建时是否一定已经创建 DOM？
- 多个 App 的全局配置为什么需要隔离？

### Day 9：setup、组件代理与生命周期

#### 学习内容

- `setupComponent`、`setupStatefulComponent` 与 `handleSetupResult`。
- `setup` 返回对象与返回 Render 函数的差异。
- 组件公开代理如何访问 `setupState/data/props/ctx`。
- `currentInstance` 与生命周期注册。
- 父子组件挂载、更新和卸载的观察顺序。

#### 源码入口

- `packages/runtime-core/src/component.ts`
- `packages/runtime-core/src/componentPublicInstance.ts`
- `packages/runtime-core/src/apiLifecycle.ts`
- `packages/runtime-core/src/renderer.ts`

#### 最小实验

在父子组件中记录 `setup`、Render 和各生命周期日志；增加同步兄弟组件后重新预测顺序。异步组件另做案例，避免混用结论。

#### 当日产出

- 一张组件生命周期时间线。
- 一份 `setup` 注册时机与组件上下文说明。

### Day 10：组件渲染 Effect 与更新链路

#### 学习内容

- `mountComponent` 与 `setupRenderEffect`。
- 首次挂载和后续更新的两个分支。
- Render 中的依赖收集与 `renderComponentRoot`。
- `instance.subTree` 如何保存上一次渲染结果。
- 状态触发更新与父组件传入新 Props 的路径。

#### 源码入口

- `packages/runtime-core/src/renderer.ts`
- `packages/runtime-core/src/componentRenderUtils.ts`
- `packages/reactivity/src/effect.ts`

#### 最小实验

创建带两个 ref 的组件，仅在模板中使用其中一个，观察分别赋值时的 Render 日志；再让父组件修改子组件 Props。

#### 当日产出

- 画出 `状态赋值 → 依赖通知 → 组件任务 → Render → patch`。
- 解释组件更新、子组件更新和 DOM 变化的关系。

### Day 11：Scheduler、批处理与 nextTick

#### 学习内容

- `queueJob`、任务去重和刷新入口。
- 微任务刷新与父子更新顺序。
- `queuePostFlushCb` 与本轮新增任务的处理。
- `nextTick` 等待的对象和浏览器绘制的区别。
- 递归更新的来源与开发期检查。

#### 源码入口

- `packages/runtime-core/src/scheduler.ts`
- `packages/runtime-core/src/renderer.ts`

#### 最小实验

```ts
count.value++
count.value++
console.log('同步 DOM', element.textContent)
await nextTick()
console.log('刷新后 DOM', element.textContent)
```

比较同步赋值、Promise 回调和定时器中的更新；每种情况单独记录任务边界。

#### 当日产出

- 画出 `同步代码 → Promise 微任务 → Vue flush → nextTick` 时间线。
- 实现支持去重和微任务刷新的简化任务队列。

#### 验收问题

- 为什么三次赋值可能只产生一次组件更新？
- `nextTick` 是否保证浏览器已经绘制？
- 任务去重是否意味着响应式 setter 只执行一次？

### Day 12：watch、watchEffect 与异步清理

#### 学习内容

- 显式监听源与自动收集依赖。
- Getter、ref、reactive 对象和源数组的差异。
- 深度遍历、`immediate` 与 `oldValue/newValue` 的语义。
- `flush: 'pre'/'post'/'sync'` 与所属组件更新的关系。
- `watchEffect` 在异步函数首次 `await` 前收集依赖的边界。
- 清理旧请求，避免异步结果覆盖新状态。

#### 源码入口

- `packages/runtime-core/src/apiWatch.ts`
- `packages/reactivity/src/watch.ts`，若所选版本没有此文件，从 `apiWatch.ts` 继续定位。
- `packages/runtime-core/src/scheduler.ts`

#### 最小实验

同时记录 Watcher、Render、`onUpdated` 和 DOM 值；通过延迟不同的模拟请求构造竞态，并用回调提供的 `onCleanup` 清理旧任务。若研究 `onWatcherCleanup`，先核对版本与同步调用限制。

#### 当日产出

- 一张三种 flush 时机的对照表。
- 一个可复现、可修复的异步竞态案例。

### Day 13：Props、Emits、Slots 与依赖注入

#### 学习内容

- Props 归一化、默认值、只读访问与单向数据流。
- 声明 Emits 与 Attribute 透传的关系。
- Slots 作为函数的执行时机与渲染上下文。
- `provide/inject` 的查找链、默认值和响应式值传递。
- Composable 的状态归属、共享和销毁。

#### 源码入口

- `packages/runtime-core/src/componentProps.ts`
- `packages/runtime-core/src/componentEmits.ts`
- `packages/runtime-core/src/componentSlots.ts`
- `packages/runtime-core/src/apiInject.ts`

#### 最小实验

实现父子受控输入、作用域插槽和三层依赖注入；比较传入普通值与 ref，再观察插槽内响应式读取触发的更新。

#### 当日产出

- 画出 Props 向下、事件向上、插槽函数执行和注入查找的关系图。
- 给 Composable 写出状态所有者与清理责任。

### Day 14：第二周完整更新链路验收

从下面组件开始，不看文档讲完整链路：

```vue
<script setup lang="ts">
import { ref, watch, nextTick } from 'vue'

const count = ref(0)
watch(count, () => console.log('post watch'), { flush: 'post' })

async function increment() {
  count.value++
  count.value++
  await nextTick()
  console.log('DOM 已完成本轮更新')
}
</script>

<template>
  <button @click="increment">{{ count }}</button>
</template>
```

必须覆盖：

```text
DOM 事件
 -> ref setter
 -> 依赖通知
 -> 组件更新任务入队与去重
 -> 微任务刷新
 -> Render 生成新 subTree
 -> patch 更新 DOM
 -> post 回调
 -> nextTick 后续代码
```

#### 本周通过标准

- 能区分 VNode、组件实例、渲染 Effect 和 DOM。
- 能解释批处理与三种 Watcher flush 时机。
- 能追踪父子 Props 更新和事件回传。
- 能清理 Watcher 与异步任务，解释状态归属。

---

## 第三周：Renderer、Diff 与模板编译

第三周目标：理解 Vue 如何生成渲染代码、复用节点并减少运行时工作。

### Day 15：Renderer、patch 与平台适配

#### 学习内容

- `createRenderer` 与宿主操作接口。
- `patch` 如何按节点类型分发。
- Element、Text、Comment、Fragment 和 Component。
- `mountElement/patchElement/unmount` 的输入和输出。
- DOM 属性、Attribute、class、style 与事件更新。

#### 源码入口

- `packages/runtime-core/src/renderer.ts`
- `packages/runtime-dom/src/nodeOps.ts`
- `packages/runtime-dom/src/patchProp.ts`
- `packages/runtime-dom/src/modules/`

#### 当日产出

- 实现支持元素、文本、属性更新与卸载的简化 Renderer。
- 画出平台无关 Patch 与 DOM 操作的边界。

#### 验收问题

- Fragment 为什么不能直接当成一个普通 DOM 元素？
- Renderer 如何在不同宿主平台复用核心算法？
- VNode 类型改变时为什么需要重新处理节点？

### Day 16：列表 Diff、key 与最长递增子序列

#### 学习内容

- 无 key 与有 key 子节点的处理路径。
- `patchKeyedChildren` 的首尾同步。
- 中间区间的新旧节点映射。
- `newIndexToOldIndexMap` 与移动判断。
- 最长递增子序列如何确定可保留相对位置的节点。
- 倒序插入、移动与 anchor。

#### 源码入口

- `packages/runtime-core/src/renderer.ts`：`patchKeyedChildren`、`getSequence`

#### 最小实验

给带输入框的列表分别使用稳定 ID 和索引 key，执行头部插入、删除、反转和局部换位；记录组件身份、DOM 复用和输入值。

#### 当日产出

- 手推 `A B C D E → A C B F E` 的匹配与移动过程。
- 给简化 Renderer 增加有 key 列表更新。

#### 验收问题

- key 为什么表达节点身份，而不是单纯消除警告？
- 最长递增子序列解决哪一阶段的问题？
- 为什么移动需要结合下一节点确定插入锚点？

### Day 17：模板解析与 AST

#### 学习内容

- 模板文本、AST、Render 代码与 VNode 的区别。
- Element、Text、Interpolation 和指令节点。
- 表达式与模板结构的分工。
- 编译错误定位与源码位置信息。

#### 源码入口

- `packages/compiler-core/src/parser.ts`
- `packages/compiler-core/src/ast.ts`
- `packages/compiler-dom/src/index.ts`

#### 最小实验

使用匹配版本的编译工具查看 `<div :class="cls">{{ message }}</div>` 的 AST；逐步加入 `v-if/v-for/@click`，比较结构变化。

#### 当日产出

- 手画一棵模板 AST。
- 写出每种语法由哪类节点表示。

### Day 18：Transform、指令转换与代码生成

#### 学习内容

- AST 遍历、进入与退出转换。
- `transformElement` 与表达式转换。
- `v-if/v-for/v-on/v-model` 的转换职责。
- Helper 收集、Codegen 节点与 `generate`。
- DOM 专属编译与平台无关编译的边界。

#### 源码入口

- `packages/compiler-core/src/transform.ts`
- `packages/compiler-core/src/codegen.ts`
- `packages/compiler-core/src/transforms/`
- `packages/compiler-dom/src/transforms/`

#### 当日产出

- 画出 `模板 → Parse → Transform → Codegen → Render`。
- 对照生成代码解释条件分支、列表和事件处理函数。

#### 验收问题

- 为什么解析结束后仍需 Transform？
- 模板编译如何把部分判断从运行时提前到构建时？
- 编译器生成的 Helper 与运行时如何对接？

### Day 19：Patch Flag、Block Tree 与静态优化

#### 学习内容

- `patchFlag` 与 `shapeFlag` 的区别。
- 文本、class、style、动态 Props 的更新提示。
- `openBlock/createElementBlock` 与 `dynamicChildren`。
- 稳定结构和动态结构的不同处理。
- 静态提升、缓存和静态内容优化，以所选版本输出为准。
- 手写 Render 与编译模板的优化信息差异。

#### 源码入口

- `packages/shared/src/patchFlags.ts`
- `packages/shared/src/shapeFlags.ts`
- `packages/runtime-core/src/vnode.ts`
- `packages/runtime-core/src/renderer.ts`：`patchBlockChildren`
- `packages/compiler-core/src/transforms/`

#### 最小实验

构造“多层静态结构 + 一个动态文本”，比较模板生成代码与手写 `h()`；加入条件分支和动态 Props，观察标记变化。

#### 当日产出

- 画出 VNode Tree 与 Block 动态子节点集合。
- 说明每个优化减少了哪类遍历或比较。

#### 验收问题

- Block Tree 是否等于删除了所有静态 VNode？
- Patch Flag 能否完全替代节点类型与 key 判断？
- 为什么编译器与运行时需要共同设计？

### Day 20：SFC、script setup 与组件 v-model

#### 学习内容

- SFC 的解析、Script、Template 和 Style 编译职责。
- `<script setup>` 如何生成组件 Setup。
- `defineProps/defineEmits/defineExpose` 的编译宏角色。
- Props 解构的编译处理及版本边界。
- `defineModel` 与 Props/更新事件协议，先核对所选版本支持情况。
- Scoped CSS 的编译边界。

#### 源码入口

- `packages/compiler-sfc/src/parse.ts`
- `packages/compiler-sfc/src/compileScript.ts`
- `packages/compiler-sfc/src/compileTemplate.ts`
- `packages/compiler-sfc/src/compileStyle.ts`
- `packages/compiler-sfc/src/script/`

#### 最小实验

把一个 `<script setup>` 组件还原成显式 `setup(props, context)`；比较原生输入框与自定义组件的 `v-model` 生成结果。

#### 当日产出

- 一份编译宏、运行时 API、组件通信协议的对照表。
- 一个支持受控值与更新事件的自定义输入组件。

### Day 21：第三周整合与闭卷验收

#### 完整讲解

```text
SFC
 -> Script/Template/Style 编译
 -> Render 函数与优化标记
 -> 组件渲染 Effect
 -> 新 VNode / Block
 -> patch 分发
 -> Props 或列表 Diff
 -> DOM 操作
```

#### 本周通过标准

- 能阅读常见模板生成的 Render 代码。
- 能手推有 key 列表更新及节点移动。
- 能区分模板 AST、VNode Tree 与 Block 动态子节点。
- 能解释静态优化与动态更新提示分别减少什么工作。
- 能演示简化 Renderer，并说明与官方 Fragment、指令和组件行为的差距。

---

## 第四周：高级机制、应用架构与体系整合

第四周目标：把核心理论用于缓存、异步 UI、性能和服务端场景，完成知识闭环。

### Day 22：KeepAlive、Teleport 与 Transition

#### 学习内容

- KeepAlive 的缓存身份、激活、停用与真正卸载。
- `include/exclude/max` 与缓存淘汰。
- 停用组件中的 Watcher、计时器与资源管理。
- Teleport 的逻辑组件树与实际 DOM 位置。
- Transition 的进入、离开钩子与 DOM 移除时机。

#### 源码入口

- `packages/runtime-core/src/components/KeepAlive.ts`
- `packages/runtime-core/src/components/Teleport.ts`
- `packages/runtime-core/src/components/BaseTransition.ts`
- `packages/runtime-dom/src/components/Transition.ts`

#### 最小实验

切换两个缓存页面，记录状态与生命周期；把弹窗 Teleport 到页面外层，验证注入关系与原生事件传播路径。

#### 当日产出

- 一张“逻辑树、DOM 树、缓存存储位置”图。
- 一份页面停用后资源暂停与恢复策略。

### Day 23：异步组件、Suspense 与错误处理

#### 学习内容

- `defineAsyncComponent` 的加载、延迟、超时、错误和重试。
- 异步 Setup 与 Suspense 依赖收集。
- 主内容、fallback、pending 与恢复过程。
- `onErrorCaptured` 和 `app.config.errorHandler` 的传播边界。
- Vue 管理的异步调用与普通未接管 Promise 错误的区别。
- Suspense 的实验性状态与所选版本限制。

#### 源码入口

- `packages/runtime-core/src/apiAsyncComponent.ts`
- `packages/runtime-core/src/components/Suspense.ts`
- `packages/runtime-core/src/errorHandling.ts`

#### 最小实验

模拟加载成功、失败、超时和重试；用异步 Setup 验证 fallback；分别抛出 Render 错误、事件错误和独立 Promise 错误，记录捕获结果。

#### 当日产出

- 画出异步组件与 Suspense 的加载、展示和恢复流程。
- 写出错误来源、接管方式和处理责任的表。

### Day 24：性能模型与定位方法

#### 学习内容

- 依赖通知、组件 Render、VNode Diff 和 DOM 更新的成本区别。
- Props 稳定性、Computed、浅层状态与大列表虚拟化。
- `v-once/v-memo` 的使用边界与正确性要求。
- 不稳定 key、深度 Watch、重复订阅和昂贵计算。
- Vue Devtools 与浏览器 Performance 的配合。

#### 源码入口

- `packages/runtime-core/src/componentRenderUtils.ts`
- `packages/runtime-core/src/renderer.ts`
- `packages/runtime-core/src/helpers/withMemo.ts`
- `packages/compiler-core/src/transforms/vMemo.ts`

#### 最小实验

为同一列表设计三种方案：每个子项接收当前选中 ID、接收稳定的 `active` 值、只渲染可见区间。记录 Render 次数与操作耗时，说明收益来自哪一层。

#### 当日产出

- 一份包含基线、改动、测量结果和代价的性能报告。
- 解释一次卡顿如何区分脚本执行、布局和绘制成本。

### Day 25：SSR 与 Hydration

#### 学习内容

- 服务端输出 HTML 与客户端建立交互状态的职责。
- `createSSRApp`、`renderToString` 与 Hydration 入口。
- SSR 编译与客户端模板编译的输出差异。
- 服务端请求之间的状态隔离。
- 随机数、时间、无效 HTML 与浏览器 API 引发的问题。
- Teleport、异步内容和数据预取的 SSR 边界。

#### 源码入口

- `packages/server-renderer/src/render.ts`
- `packages/server-renderer/src/renderToString.ts`
- `packages/runtime-core/src/hydration.ts`
- `packages/runtime-dom/src/index.ts`
- `packages/compiler-ssr/src/`

#### 最小实验

完成一次简单服务端渲染与客户端 Hydration；刻意改变首屏数据制造 mismatch；再模拟两个请求，检查共享可变状态是否泄漏。

#### 当日产出

- 画出 `请求 → 独立应用状态 → HTML → 客户端状态 → Hydration`。
- 写出 mismatch 的复现原因与修复办法。

#### 验收问题

- 为什么 Hydration 不只是为 HTML 绑定事件？
- 为什么服务端模块级可变单例可能跨请求污染？
- 为什么客户端首次渲染数据需要与服务端对应？

### Day 26：Vue Router、Pinia 与应用状态归属

#### 学习内容

- 路由匹配、导航守卫、异步页面和 RouterView。
- 路由变化如何进入响应式组件更新。
- 局部状态、Composable 共享状态、Store 与 URL 状态。
- Pinia 的 State、Getter、Action 与 `storeToRefs`。
- 请求状态、权限状态和 SSR Store 隔离。

#### 源码入口

- `vuejs/router` 仓库：搜索 `createRouter`、`RouterView` 与导航流程。
- `vuejs/pinia` 仓库：搜索 `createPinia`、`defineStore`、`storeToRefs`。

#### 最小实验

构造列表与详情路由，把可分享的筛选条件放入 URL；用 Store 保存跨页业务状态，解释每份状态的所有者和失效时机。

#### 当日产出

- 一张页面、路由、Store、请求层的关系图。
- 一份状态归属与清理规则说明。

### Day 27：综合案例与理论反推

#### 场景

实现一个最小搜索页面，包含：

- 输入关键词并发起请求。
- 清理过期请求，处理加载、失败与空结果。
- 使用稳定 key 渲染列表。
- 通过路由进入详情并保留查询条件。
- 使用 KeepAlive 保留列表页面状态。
- 用 Teleport 展示详情弹窗。
- 通过 Props/Emits 或注入传递必要数据。

#### 要求

- 每个行为至少关联一个核心机制。
- 请求去抖与任务取消单独说明，不归因于 Vue 自动批处理。
- 验证快速输入、返回页面、关闭弹窗和卸载后的行为。
- 不扩展登录、权限后台或完整设计系统。

#### 当日产出

- 一个能运行的综合案例。
- 一份“用户操作 → 响应式变化 → 调度 → 渲染 → 清理”说明。

### Day 28：完整架构串联

从“用户修改关键词，异步结果返回并更新列表”出发画出完整流程，必须包含：

- 模板与 SFC 编译后的 Render 入口。
- DOM 事件与组件通信。
- ref/reactive、Computed 与 Watcher 的依赖关系。
- 调度去重、微任务与 flush 时机。
- 组件 Render、Block 与 Patch Flag。
- keyed Diff、节点复用和 DOM 移动。
- 请求竞态、错误处理与资源清理。
- 路由、缓存和 Store 的状态归属。

#### 当日产出

- 一张分层清晰的 Vue 3 完整运行架构图。
- 一篇不超过 2000 字的更新链路说明。
- 一张 Vue 与 React 在依赖追踪、组件更新和编译优化上的对照表。

### Day 29：源码定位闭卷考试

不预先打开文件，完成以下定位任务：

1. 从 `reactive` 找到代理创建与 Getter。
2. 从 `ref.value` 找到订阅与通知。
3. 从 `computed` 找到缓存和失效处理。
4. 从 `watch` 找到源处理、清理和调度配置。
5. 从 `createApp().mount()` 找到根组件创建。
6. 从组件状态更新找到 `setupRenderEffect` 和任务队列。
7. 从 Render 返回值找到 `patchElement`。
8. 从列表变化找到 `patchKeyedChildren` 和最长递增子序列。
9. 从模板插值找到解析、转换和代码生成。
10. 从 Block 找到动态子节点收集与 `patchBlockChildren`。
11. 从 KeepAlive 找到缓存、激活和停用。
12. 从 `createSSRApp` 找到 Hydration 入口。

#### 要求

- 每条路径记录关键文件、函数、输入、核心状态和输出。
- 不要求记住行号。
- 限制单条路径在 10 分钟内，超时记录卡点。
- 定位错误时记录错误心智模型，再用实验纠正。

### Day 30：最终理论考核与后续计划

#### 第一部分：90 分钟闭卷输出

画出 Vue 3 完整运行架构，至少包含：

```text
SFC / Template / Compiler
Render / VNode / Block / Patch Flag
App / Component Instance / Props / Slots
Reactive / Ref / Dep / Effect / Computed
Watch / Scheduler / nextTick
Renderer / Keyed Diff / DOM
Lifecycle / EffectScope / Cleanup
KeepAlive / Teleport / Async Component / Suspense
Router / Pinia
SSR / Hydration
```

#### 第二部分：口述考核

每题 5 分钟：

1. 一次点击更新 DOM 的完整链路。
2. 响应式依赖如何建立、清理和通知。
3. Computed 与 Watch 为什么需要不同的执行模型。
4. 组件 Setup 与 Render 各在什么时候执行。
5. `nextTick` 和三种 Watcher flush 时机如何协作。
6. 编译器如何给运行时提供优化信息。
7. keyed Diff 如何减少节点移动。
8. SSR 页面如何成为可交互的客户端应用。

#### 第三部分：反向推导

看到以下现象，分别列出可能原因、区分原因的实验和修复办法。每项尽量覆盖三个方向，避免套用同一答案：

- 解构后页面不更新。
- Watcher 重复执行或陷入更新循环。
- 异步请求旧结果覆盖新结果。
- 列表排序后输入内容或组件状态错位。
- 大列表更新卡顿。
- KeepAlive 页面停用后仍执行任务。
- Teleport 后点击传播与预期不同。
- Hydration mismatch。

#### 最终通过标准

- 能脱稿讲解核心流程，而不是背诵函数名。
- 能从公开 API 定位源码主线。
- 能解释数据结构和编译优化的设计目的。
- 能用最小实验验证更新时机、身份复用和清理行为。
- 能区分稳定 API、版本特性、实验性能力与教学简化。
- 综合案例不存在已知请求竞态、身份错位和资源未清理问题。

---

## 4. 每周成果清单

### 第一周

- [ ] Vue 编译器、响应式与运行时关系图。
- [ ] Proxy 操作与依赖通知对照表。
- [ ] 动态依赖清理图。
- [ ] ref 解包与解构实验。
- [ ] 简化响应式实现，包含停止和 Computed。

### 第二周

- [ ] VNode、组件实例、subTree 与 DOM 关系图。
- [ ] 生命周期与父子更新时间线。
- [ ] 状态赋值到 DOM 更新流程图。
- [ ] Scheduler、Watcher flush 与 nextTick 对照图。
- [ ] 异步请求竞态与清理案例。
- [ ] Props、Emits、Slots 与注入关系图。

### 第三周

- [ ] 简化 Renderer 与 keyed Diff 实现。
- [ ] 最长递增子序列手推记录。
- [ ] 模板 Parse、Transform、Codegen 流程图。
- [ ] VNode Tree 与 Block 动态子节点图。
- [ ] SFC 编译宏与 v-model 协议对照表。

### 第四周

- [ ] KeepAlive、Teleport 与逻辑树关系图。
- [ ] 异步组件和 Suspense 恢复流程图。
- [ ] 一份有测量依据的性能报告。
- [ ] SSR/Hydration 与请求状态隔离实验。
- [ ] 路由、Store 与状态归属图。
- [ ] 综合搜索案例。
- [ ] Vue 3 完整运行架构图与闭卷考核记录。

## 5. 每日记录模板

每天完成后复制以下模板：

````md
## Day N：主题

### 今天解决的问题

-

### 实验与源码版本

- Vue / Router / Pinia：
- Vue Core tag：

### 核心数据结构

-

### 关键调用链

```text

```

### 最小实验

- 操作：
- 预期：
- 实际：
- 结论：

### 我能脱稿回答的问题

-

### 仍然不确定的问题

-

### 明天开始前需要复习

-
````

## 6. 时间不足时的优先级

如果某天只能学习 1～2 小时，按以下顺序保留：

1. 明确当天必须回答的三个问题。
2. 阅读核心类型和主入口。
3. 完成一个最小实验。
4. 画主流程图并脱稿复述。
5. 暂缓边缘分支、兼容逻辑、DEV 检查和大规模业务扩展。

优先补齐 Day 2～6、Day 10～12、Day 15～19 的核心链路。周末验收未通过时，先复习对应模型，再继续后续主题。

不要取消输出复盘。少读一些源码，也比读完却无法复述更有效。

## 7. 理论精通的边界

完成这个月计划，可以达到较强的 Vue 3 理论水平和源码主线理解，但需要区分：

- 能解释机制，不等于处理过所有生产边界。
- 能读懂源码，不等于能直接设计大型团队架构。
- 能优化实验案例，不等于完成真实线上性能治理。
- 理解 SSR/Hydration，不等于具备完整 Nuxt 开发和服务端运维经验。
- 使用 Router 和 Pinia，不等于精通复杂权限、数据缓存和多端状态同步。

一个月后的合理定位是：

> 已建立系统的 Vue 3 理论体系，能够独立阅读核心源码、推导主要运行行为，并具备进入复杂业务、性能治理和 SSR 实战阶段的基础。

后续建议按实际需要安排 4～8 周实战：复杂表单与列表、组件库封装、路由权限、请求缓存、性能分析、SSR 应用和自动化验证。

## 8. 配套阅读资源

以下为官方站点与仓库入口，阅读时以所选版本对应的文档和源码为准：

| 资源 | 阅读重点 | 地址 |
|---|---|---|
| Vue 官方指南 | 响应式基础、Computed、Watcher、组件和生命周期 | `https://vuejs.org/guide/` |
| Vue 深入响应式系统 | 依赖追踪、调试与外部状态系统 | `https://vuejs.org/guide/extras/reactivity-in-depth.html` |
| Vue 渲染机制 | VNode、编译与运行时优化 | `https://vuejs.org/guide/extras/rendering-mechanism.html` |
| Vue 性能指南 | 更新成本、大列表和响应式边界 | `https://vuejs.org/guide/best-practices/performance.html` |
| Vue SSR 指南 | 请求状态隔离与 Hydration | `https://vuejs.org/guide/scaling-up/ssr.html` |
| Vue Suspense 指南 | 异步依赖、展示行为与实验性说明 | `https://vuejs.org/guide/built-ins/suspense.html` |
| Vue Core 仓库 | 核心源码与对应测试 | `https://github.com/vuejs/core` |
| Vue SFC Playground | 检查模板和 SFC 的编译输出 | `https://play.vuejs.org/` |
| Vue Router 官方文档 | 导航、守卫与路由组件 | `https://router.vuejs.org/` |
| Pinia 官方文档 | State、Getter、Action 与 SSR | `https://pinia.vuejs.org/` |

遇到文档与实际行为不一致时，记录版本、构造最小复现，并查看对应源码测试；不要根据单篇二手文章修改整个心智模型。
