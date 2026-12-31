import { IObservable } from "./observable"
import { IDerivation, trackDerivedFunction } from "./derivation"

/**
 * Reaction - 副作用反应
 * 对应源码: source/mobx/src/core/reaction.ts
 *
 * Reaction 是 MobX 响应式系统中的"消费者"：
 * 它追踪 observable 的变化，并在变化时自动重新执行副作用函数
 */
export class Reaction implements IDerivation {
  observing = new Set<IObservable>()
  newObserving: Set<IObservable> | null = null
  private isDisposed = false
  private fn: (reaction: Reaction) => void

  constructor(fn: (reaction: Reaction) => void) {
    this.fn = fn
  }

  /**
   * track - 在追踪模式下执行函数，自动收集依赖
   * 对应源码: Reaction.track()
   */
  track(fn: () => void) {
    if (this.isDisposed) return
    trackDerivedFunction(this, fn)
  }

  /**
   * runReaction - 执行 reaction 的副作用函数
   * 对应源码: Reaction.runReaction_()
   */
  runReaction() {
    if (this.isDisposed) return
    this.fn(this)
  }

  /**
   * dispose - 销毁 reaction，清除所有依赖关系
   * 对应源码: Reaction.dispose()
   */
  dispose() {
    if (this.isDisposed) return
    this.isDisposed = true
    for (const obs of this.observing) {
      obs.observers.delete(this)
    }
    this.observing.clear()
  }
}