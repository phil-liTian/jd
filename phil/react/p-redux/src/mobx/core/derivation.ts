import { IObservable } from "./observable"
import { globalState } from "./globalstate"

/**
 * IDerivation 接口 - 派生（computed/reaction）的基础接口
 * 对应源码: source/mobx/src/core/derivation.ts
 */
export interface IDerivation {
  /** 当前正在观察的 observable 集合 */
  observing: Set<IObservable>
  /** 本次追踪中新收集的 observable 集合 */
  newObserving: Set<IObservable> | null
  /** 执行/调度 reaction */
  runReaction(): void
}

/**
 * trackDerivedFunction - 执行函数并自动追踪依赖
 * 对应源码: source/mobx/src/core/derivation.ts - trackDerivedFunction
 *
 * 核心算法:
 * 1. 设置 globalState.trackingDerivation = derivation
 * 2. 初始化 derivation.newObserving
 * 3. 执行 fn()，其中 observable.get() 会调用 reportObserved() 注册依赖
 * 4. 调用 bindDependencies() 对比新旧依赖并更新
 */
export function trackDerivedFunction(derivation: IDerivation, fn: () => any): any {
  const prevTracking = globalState.trackingDerivation
  globalState.trackingDerivation = derivation
  derivation.newObserving = new Set()

  let result: any
  try {
    result = fn()
  } finally {
    bindDependencies(derivation)
    globalState.trackingDerivation = prevTracking
  }
  return result
}

/**
 * bindDependencies - 对比新旧依赖，diff 更新观察关系
 * 对应源码: source/mobx/src/core/derivation.ts - bindDependencies
 */
function bindDependencies(derivation: IDerivation) {
  const newObserving = derivation.newObserving!
  const oldObserving = derivation.observing

  // 移除不再依赖的 observable
  for (const obs of oldObserving) {
    if (!newObserving.has(obs)) {
      obs.observers.delete(derivation)
    }
  }

  // 添加新依赖的 observable
  for (const obs of newObserving) {
    if (!oldObserving.has(obs)) {
      obs.observers.add(derivation)
    }
  }

  derivation.observing = newObserving
  derivation.newObserving = null
}