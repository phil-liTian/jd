import { ComputedValue } from "../core/computedvalue"

/**
 * computed - 创建计算值
 * 对应源码: source/mobx/src/api/computed.ts
 */
export function computed<T>(fn: () => T): { get: () => T } {
  const comp = new ComputedValue(fn)
  return {
    get: () => comp.get(),
  }
}