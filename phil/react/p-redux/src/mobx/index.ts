/*
 * @Author: phil
 * @Date: 2026-05-26 21:00:36
 */
/**
 * 最简版 MobX 实现 - 公共 API 入口
 * 对应源码: source/mobx/src/mobx.ts
 *
 * 源码目录结构:
 * - core/    响应式算法核心：GlobalState、Atom、Derivation、Reaction、ComputedValue、Action
 * - types/   可观察数据类型：ObservableValue
 * - api/     面向用户的公共 API：observable、computed、autorun、reaction、action
 *
 * 核心思想:
 * 1. observable 包装值，访问时收集依赖，修改时通知观察者
 * 2. autorun/reaction 创建副作用，自动追踪依赖
 * 3. computed 惰性求值 + 缓存
 * 4. action 批量更新，避免中间状态触发多次副作用
 */

export {
  // core
  Reaction,
  ComputedValue,
  // types
  ObservableValue,
  // api
  observable,
  computed,
  autorun,
  reaction,
  action,
  runInAction,
} from "./internal"