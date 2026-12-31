import { IDerivation } from "./derivation"
import { Reaction } from "./reaction"

/**
 * 全局状态 - MobX 的全局单例状态管理
 * 对应源码: source/mobx/src/core/globalstate.ts
 */
export class MobXGlobals {
  /**
   * 当前正在追踪的 derivation（reaction 或 computed）
   */
  trackingDerivation: IDerivation | null = null

  /**
   * 批量更新计数器
   * startBatch() 递增，endBatch() 递减
   * 降为 0 时执行所有 pendingReactions
   */
  inBatch: number = 0

  /**
   * 待执行的 reaction 队列
   */
  pendingReactions: Reaction[] = []

  /**
   * 是否正在执行 reactions
   * 防止 runReactions 递归调用
   */
  isRunningReactions: boolean = false
}

export const globalState: MobXGlobals = new MobXGlobals()