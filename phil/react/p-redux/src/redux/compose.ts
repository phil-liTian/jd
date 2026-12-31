/**
 * compose(f, g, h)(...args) === f(g(h(...args)))
 * 从右到左组合函数
 */
export default function compose(...funcs: Function[]) {
  // 没有函数 → 返回恒等函数（原样返回参数）
  if (funcs.length === 0) return <T>(arg: T) => arg

  // 只有一个函数 → 直接返回它
  if (funcs.length === 1) return funcs[0]

  // 多个函数 → reduce 串联
  // 例如 [f, g, h] → 先合并 f+g 得到 (...args) => f(g(...args))
  //                  → 再合并 fg+h 得到 (...args) => f(g(h(...args)))
  return funcs.reduce(
    (a, b) =>
      (...args: any) =>
        a(b(...args))
  )
}