import { IDerivation } from "./derivation"

/**
 * IObservable 接口 - 可观察对象的基础接口
 * 对应源码: source/mobx/src/core/observable.ts
 *
 * 所有可观察对象（Atom/ObservableValue/ComputedValue）都实现此接口
 */
export interface IObservable {
  /** 观察者集合 */
  observers: Set<IDerivation>

  /**
   * 报告自身被访问（依赖收集）
   */
  reportObserved(): void

  /**
   * 报告自身值发生变化（触发变更传播）
   */
  reportChanged(): void
}