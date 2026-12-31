import { globalState } from "./globalstate"
import { Reaction } from "./reaction"

/**
 * Batch 批量更新机制
 * 对应源码: source/mobx/src/core/action.ts
 *
 * 通过 inBatch 计数器实现批量更新：
 * - startBatch: 递增计数器，暂停 reaction 执行
 * - endBatch: 递减计数器，降为 0 时执行所有 pendingReactions
 */

export function startBatch() {
  globalState.inBatch++
}

export function endBatch() {
  if (--globalState.inBatch === 0) {
    runReactions()
  }
}

/**
 * runReactions - 执行所有待处理的 reactions
 * 对应源码: source/mobx/src/core/reaction.ts - runReactions
 *
 * 使用 isRunningReactions 标记防止递归调用
 */
function runReactions() {
  if (globalState.isRunningReactions) return
  globalState.isRunningReactions = true

  const reactions = globalState.pendingReactions
  while (reactions.length > 0) {
    const reaction = reactions.shift()!
    reaction.runReaction()
  }

  globalState.isRunningReactions = false
}