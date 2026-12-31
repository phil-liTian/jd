/**
 * 内部统一导出文件
 * 对应源码: source/mobx/src/internal.ts
 *
 * 所有内部模块通过此文件统一 re-export，
 * 解决模块间的循环依赖和加载顺序问题
 */

// core/ — 响应式引擎
export { globalState, MobXGlobals } from "./core/globalstate"
export { IObservable } from "./core/observable"
export { IDerivation, trackDerivedFunction } from "./core/derivation"
export { Reaction } from "./core/reaction"
export { ComputedValue } from "./core/computedvalue"
export { startBatch, endBatch } from "./core/action"

// types/ — 可观察数据结构
export { ObservableValue } from "./types/observablevalue"

// api/ — 公共 API
export { observable } from "./api/observable"
export { computed } from "./api/computed"
export { autorun, reaction } from "./api/autorun"
export { action, runInAction } from "./api/action"