import { startBatch, endBatch } from "../core/action"

/**
 * action - 批量更新，多个状态修改只触发一次副作用
 * 对应源码: source/mobx/src/api/action.ts
 */
export function action<T extends (...args: any[]) => any>(fn: T): T {
  return function (this: any, ...args: any[]) {
    startBatch()
    try {
      return fn.apply(this, args)
    } finally {
      endBatch()
    }
  } as unknown as T
}

/**
 * runInAction - 立即执行的 action
 * 对应源码: source/mobx/src/api/action.ts - runInAction
 */
export function runInAction<T>(fn: () => T): T {
  startBatch()
  try {
    return fn()
  } finally {
    endBatch()
  }
}