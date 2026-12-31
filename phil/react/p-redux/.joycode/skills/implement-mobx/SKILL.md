---
name: implement-mobx
description: "根据 source/mobx 中的 MobX 源码，指导和辅助实现 MobX 核心功能。当用户要求实现 MobX 核心代码、手写 MobX、理解 MobX 源码、或者在项目中创建 MobX 实现时，使用此 skill。包括 observable、computed、autorun、reaction、action、makeObservable、makeAutoObservable、when、flow 等核心 API 的实现。即使用户只提到 observable、computed、autorun 等单个 API，也应使用此 skill。"
metadata:
  short-description: "基于 source/mobx 源码实现 MobX 核心功能"
---

# 实现 MobX 核心功能

本 skill 指导你根据 `source/mobx/` 目录中的 MobX 源码，逐步实现 MobX 的核心内容。源码是完整的参考实现，你的目标是理解并重新实现这些核心模块。

## 项目结构

实现代码应放在 `src/mobx/` 目录下，参考源码位于 `source/mobx/src/`。

源码按以下四个层级组织：

| 层级 | 源码路径 | 职责 |
|------|----------|------|
| 工具层 | `source/mobx/src/utils/` | 全局对象、工具函数、比较器 |
| 核心层 | `source/mobx/src/core/` | 响应式算法核心：Atom、Derivation、Reaction、ComputedValue、GlobalState |
| 类型层 | `source/mobx/src/types/` | 可观察数据类型：ObservableValue、ObservableObject、ObservableArray、ObservableMap、ObservableSet |
| API 层 | `source/mobx/src/api/` | 面向用户的公共 API：observable、computed、autorun、action 等 |

## 核心模块清单

### core/ — 响应式引擎（最核心）

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| globalstate | `source/mobx/src/core/globalstate.ts` | 全局状态：trackingDerivation、inBatch、pendingReactions 等 |
| atom | `source/mobx/src/core/atom.ts` | 最小可观察单元，管理 observers 集合，reportObserved/reportChanged |
| observable | `source/mobx/src/core/observable.ts` | IObservable 接口、依赖收集/移除、变更传播算法 |
| derivation | `source/mobx/src/core/derivation.ts` | IDerivation 接口、依赖追踪(trackDerivedFunction)、shouldCompute |
| computedvalue | `source/mobx/src/core/computedvalue.ts` | 计算值：惰性求值、缓存、POSSIBLY_STALE 优化 |
| reaction | `source/mobx/src/core/reaction.ts` | 副作用反应：调度、执行、错误处理 |
| action | `source/mobx/src/core/action.ts` | 动作：批量更新(startBatch/endBatch)、状态修改保护 |
| spy | `source/mobx/src/core/spy.ts` | 调试 spy 事件系统 |

### types/ — 可观察数据结构

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| observablevalue | `source/mobx/src/types/observablevalue.ts` | ObservableValue (box)，单值包装 |
| observableobject | `source/mobx/src/types/observableobject.ts` | ObservableObjectAdministration，对象属性的响应式管理 |
| observablearray | `source/mobx/src/types/observablearray.ts` | 响应式数组，Proxy 拦截 |
| observablemap | `source/mobx/src/types/observablemap.ts` | 响应式 Map |
| observableset | `source/mobx/src/types/observableset.ts` | 响应式 Set |
| modifiers | `source/mobx/src/types/modifiers.ts` | enhancer 修饰器：deep/shallow/ref/struct |
| annotations | `source/mobx/src/types/*annotation.ts` | 各类注解处理器 |

### api/ — 公共 API

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| observable | `source/mobx/src/api/observable.ts` | observable() / observable.box/array/map/set/object |
| computed | `source/mobx/src/api/computed.ts` | computed() 工厂函数 |
| autorun | `source/mobx/src/api/autorun.ts` | autorun / reaction API |
| action | `source/mobx/src/api/action.ts` | action / runInAction API |
| when | `source/mobx/src/api/when.ts` | when() 条件触发 |
| flow | `source/mobx/src/api/flow.ts` | flow() 异步流程 |
| makeObservable | `source/mobx/src/api/makeObservable.ts` | makeObservable / makeAutoObservable |
| configure | `source/mobx/src/api/configure.ts` | 全局配置 |
| tojs | `source/mobx/src/api/tojs.ts` | toJS 深度转换 |

## 实现顺序

建议按以下顺序实现（依赖关系从底向上）：

### 第一阶段：基础设施

1. **utils/** — 工具函数
   - `global.ts`: 获取全局对象
   - `utils.ts`: noop、getNextId、once、isPlainObject、addHiddenProp 等
   - `comparer.ts`: 值比较器（default/structural/shallow/identity）

2. **errors.ts** — 错误码与 die() 函数

3. **globalstate.ts** — MobXGlobals 单例
   - `trackingDerivation`: 当前正在追踪的 derivation
   - `inBatch`: 批量更新计数器
   - `pendingReactions`: 待执行的 reaction 队列
   - `pendingUnobservations`: 待清理的 observable 队列

### 第二阶段：响应式核心（最关键）

4. **Atom** — 最小可观察单元
   - `reportObserved()`: 将自身注册到当前 derivation 的依赖中
   - `reportChanged()`: 触发变更传播

5. **Observable 算法** (`core/observable.ts`)
   - `reportObserved`: 依赖收集入口
   - `propagateChanged` / `propagateMaybeChanged`: 变更传播
   - `addObserver` / `removeObserver`: 观察者管理

6. **Derivation 算法** (`core/derivation.ts`)
   - `trackDerivedFunction`: 执行函数并自动追踪依赖
   - `bindDependencies`: 对比新旧依赖，diff 更新
   - `shouldCompute`: 判断是否需要重新计算
   - `IDerivationState_`: NOT_TRACKING / UP_TO_DATE / POSSIBLY_STALE / STALE

7. **ComputedValue** — 计算值
   - `get()`: 惰性计算 + 缓存 + 依赖追踪
   - POSSIBLY_STALE 优化：深层依赖变化时先标记可能过期，访问时才验证

8. **Reaction** — 副作用
   - `schedule_()`: 加入 pendingReactions
   - `runReaction_()`: 执行副作用
   - `track()`: 追踪依赖并执行

9. **Action / Batch** (`core/action.ts`)
   - `startBatch()` / `endBatch()`: 批量更新，防止中间状态触发 reaction
   - `createAction` / `executeAction`: 动作包装

### 第三阶段：可观察数据类型

10. **ObservableValue** — 单值包装 (box)
    - 继承 Atom，增加 get/set 值管理
    - enhancer 增强（deep 默认递归 observable 化）

11. **ObservableObject** — 响应式对象
    - `ObservableObjectAdministration`: 管理对象的所有属性
    - 每个属性对应一个 ObservableValue 或 ComputedValue
    - Proxy 代理拦截 get/set/has/keys 等

12. **ObservableArray** — 响应式数组
    - Proxy 拦截数组操作
    - 增强原生方法（push/pop/splice 等触发通知）

13. **ObservableMap / ObservableSet** — 响应式集合

### 第四阶段：公共 API

14. **observable()** — 入口工厂
    - `observable(value)`: 自动选择合适的可观察类型
    - `observable.box/array/map/set/object`: 指定类型创建
    - `observable.ref/shallow/struct/deep`: 修饰器

15. **computed()** — 创建 ComputedValue 的工厂函数

16. **autorun / reaction** — 自动运行 / 条件反应
    - `autorun(fn)`: 创建 Reaction，立即执行并追踪
    - `reaction(data, effect)`: 数据函数 + 副作用函数

17. **action / runInAction** — 动作 API

18. **when(predicate, effect?)** — 条件触发，支持 P18. **when(predicate, efable / makeAutoObservable** — 类/对象声明式 API

20. **flow()** — generator 异步流程管理

## 核心设计模式

### 依赖追踪机制（Derivation Tracking）

MobX 的核心算法：执行函数时自动收集依赖，依赖变化时自动重新执行。

```
1. 开始追踪：globalState.trackingDerivation = derivation
2. 执行函数：函数中访问 observable.get() → 触发 reportObserved()
3. reportObserved：将 observable 加入 derivation.newObserving_
4. 结束追踪：bindDependencies() 对比新旧依赖，增删观察关系
```

参考 `source/mobx/src/core/derivation.ts` 中的 `trackDerivedFunction` 和 `bindDependencies`。

### 变更传播机制（Change Propagation）

```
observable 值改变
  → propagateChanged: 所有直接 observer 标记为 STALE
  → 如果 observer 是 ComputedValue:
      → propagateMaybeChanged: 其 observer 标记为 POSSIBLY_STALE
  → 如果 observer 是 Reaction:
      → reaction.schedule_(): 加入 pendingReactions
  → endBatch 时 runReactions()
```

### 批量更新机制（Batching）

```typescript
// 防止中间状态触发多次 reaction
function startBatch() {
  globalState.inBatch++
}

function endBatch() {
  if (--globalState.inBatch === 0) {
    runReactions() // 所有变更完成后才执行副作用
  }
}
```

### IDerivationState 四状态

这是 MobX 性能优化的关键，避免不必要的重新计算：

```
NOT_TRACKING_(-1): 未追踪，无依赖信息
UP_TO_DATE_(0):    依赖无变化，可直接使用缓存
POSSIBLY_STALE_(1): 深层依赖可能变化，需验证（ComputedValue 特有优化）
STALE_(2):         浅层依赖已变化，需重新计算
```

### Enhancer 模式

enhancer 决定了新值如何被处理：

```typescript
// deepEnhancer: 递归将值转为 observable（默认行为）
// shallowEnhancer: 只对第一层做 observable
// referenceEnhancer: 不做任何转换，保持原始引用
// refStructEnhancer: 使用 structural 比较
```

参考 `source/mobx/src/types/modifiers.ts`。

## 实现策略

根据用户需求选择合适的策略：

- **完整实现**：完整复刻所有模块，包含 Proxy 支持、完整类型系统和错误处理
- **核心实现**：实现 Atom + Derivation + Reaction + ComputedValue + ObservableValue + autorun，约 300-500 行
- **最小实现**：只实现最简响应式（observable + autorun），约 100 行
- **学习导向**：先阅读源码关键模块，添加注释讲解核心算法，再尝试自己实现

实现时先读取 `source/mobx/src/` 中对应的源文件作为参考，然后根据理解进行实现。每个模块实现前务必先阅读对应的源码文件。
