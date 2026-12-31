/*
 * @Author: phil
 * @Date: 2026-05-25 18:15:38
 */
import compose from './compose'

/**
 * applyMiddleware —— 中间件机制，增强 dispatch
 *
 * 中间件的洋葱模型：
 *   middleware 签名：(store) => (next) => (action) => { ... }
 *                    ↑ {getState, dispatch}
 *                              ↑ 下一个中间件（或原始 dispatch）
 *                                        ↑ 被 dispatch 的 action
 *
 * 整体流程：
 *   1. 用原始 createStore 创建 store
 *   2. 把所有中间件用 compose 串联起来，包裹原始 dispatch
 *   3. 返回 dispatch 被替换后的 store
 */
export type Middleware = (api: { getState: Function; dispatch: Function }) =>
  (next: Function) => (action: any) => any

export default function applyMiddleware(...middlewares: Middleware[]) {
  // 返回一个 enhancer（enhancer 签名：createStore => createStore）
  return (createStore: Function) => (reducer: any, preloadedState?: any) => {
    // 第一步：用原始 createStore 创建基础 store
    const store = createStore(reducer, preloadedState)

    // 临时 dispatch：在中间件构建阶段如果调用 dispatch 会报错
    let dispatch: Function = () => {
      throw new Error('不允许在构建中间件时 dispatch')
    }

    // 第二步：给每个中间件注入 { getState, dispatch }
    const middlewareAPI = {
      getState: store.getState,
      dispatch: (action: any) => dispatch(action) // 闭包引用，构建完成后指向增强版 dispatch
    }
    // 每个中间件调用后得到 (next) => (action) => ... 形式的函数
    const chain = middlewares.map(mw => mw(middlewareAPI))

    // 第三步：compose 把 chain 串联起来，最内层的 next 是原始 store.dispatch
    dispatch = compose(...chain)(store.dispatch)

    // 返回增强后的 store（只有 dispatch 被替换了）
    return { ...store, dispatch }
  }
}