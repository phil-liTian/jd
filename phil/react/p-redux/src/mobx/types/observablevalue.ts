import { IObservable } from "../core/observable"
import { IDerivation } from "../core/derivation"
import { globalState } from "../core/globalstate"
import { Reaction } from "../core/reaction"
import { startBatch, endBatch } from "../core/action"

/**
 * ObservableValue - 可观察的单值包装
 * 对应源码: source/mobx/src/types/observablevalue.ts
 *
 * 继承 Atom 的职责（管理 observers），并增加值的 get/set 管理。
 * 是 MobX 中最基础的可观察数据类型。
 */
export class ObservableValue<T> implements IObservable {
  observers = new Set<IDerivation>()
  private value_: T

  constructor(value: T) {
    this.value_ = value
  }

  /**
   * get - 获取值，同时报告自身被观察（触发依赖收集）
   */
  get(): T {
    this.reportObserved()
    return this.value_
  }

  /**
   * set - 设置新值，若值发生变化则报告变更
   */
  set(newValue: T): void {
    if (!Object.is(this.value_, newValue)) {
      this.value_ = newValue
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
    startBatch()
    for (const observer of this.observers) {
      if (!globalState.pendingReactions.includes(observer as Reaction)) {
        globalState.pendingReactions.push(observer as Reaction)
      }
    }
    endBatch()
  }
}