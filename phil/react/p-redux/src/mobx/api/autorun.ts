import { Reaction } from "../core/reaction"

/**
 * autorun - 自动执行并追踪依赖
 * 对应源码: source/mobx/src/api/autorun.ts
 *
 * 当依赖的 observable 变化时自动重新执行
 */
export function autorun(fn: () => void): () => void {
  const reaction = new Reaction(function (this: Reaction) {
    this.track(fn)
  })

  // 立即执行一次以收集依赖
  reaction.runReaction()

  // 返回 dispose 函数
  return () => reaction.dispose()
}

/**
 * reaction - 数据函数 + 副作用函数
 * 对应源码: source/mobx/src/api/autorun.ts - reaction
 *
 * 当数据函数的返回值变化时，执行副作用函数
 */
export function reaction<T>(
  dataFn: () => T,
  effectFn: (data: T, prevData: T | undefined) => void
): () => void {
  let firstRun = true
  let prevData: T | undefined = undefined

  const r = new Reaction(function (this: Reaction) {
    this.track(() => {
      const data = dataFn()
      if (firstRun) {
        firstRun = false
        prevData = data
      } else {
        if (!Object.is(data, prevData)) {
          const prev = prevData
          prevData = data
          effectFn(data, prev)
        }
      }
    })
  })

  // 立即执行一次以收集依赖
  r.runReaction()

  return () => r.dispose()
}