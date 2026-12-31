import { IObservable } from "./observable"
import { IDerivation, trackDerivedFunction } from "./derivation"
import { globalState } from "./globalstate"
import { Reaction } from "./reaction"

/**
 * ComputedValue - 计算值
 * 对应源码: source/mobx/src/core/computedvalue.ts
 *
 * ComputedValue 既是 Observable（可以被其他 derivation 观察），
 * 也是 Derivation（它自身依赖其他 observable）。
 *
 * 核心特性：
 * - 惰性求值：只在被访问时才计算
 * - 缓存：值未变化时直接返回缓存
 * - 自动追踪：自动收集计算函数中的依赖
 */
export class ComputedValue<T> implements IObservable, IDerivation {
  observers = new Set<IDerivation>()
  observing = new Set<IObservable>()
  newObserving: Set<IObservable> | null = null

  private value_: T | undefined = undefined
  private isDirty = true
  private isComputing = false
  private fn: () => T

  constructor(fn: () => T) {
    this.fn = fn
  }

  /**
   * get - 获取计算值
   * 先报告自身被观察（依赖收集），再惰性计算
   */
  get(): T {
    this.reportObserved()

    if (this.isDirty) {
      this.compute()
    }
    return this.value_!
  }

  /**
   * compute - 重新计算值
   * 在追踪模式下执行计算函数，自动收集依赖
   */
  private compute() {
    if (this.isComputing) {
      throw new Error("Cycle detected in computed value")
    }
    this.isComputing = true
    const oldValue = this.value_

    trackDerivedFunction(this, () => {
      this.value_ = this.fn()
    })
    this.isDirty = false
    this.isComputing = false

    // 如果值变了，通知下游观察者
    if (!Object.is(oldValue, this.value_)) {
      this.reportChanged()
    }
  }

  reportObserved() {
    const derivation = globalState.trackingDerivation
    if (derivation) {
      derivation.newObserving!.add(this)
    }
  }

  reportChanged() {
    for (const observer of this.observers) {
      if (!globalState.pendingReactions.includes(observer as Reaction)) {
        globalState.pendingReactions.push(observer as Reaction)
      }
    }
  }

  /**
   * runReaction - 作为 Derivation 被通知上游变化时：标记自身为 dirty
   * 对应源码中的 propagateMaybeChanged / POSSIBLY_STALE 优化
   */
  runReaction() {
    this.isDirty = true
    if (this.observers.size > 0) {
      this.reportChanged()
    }
  }
}