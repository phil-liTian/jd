/**
 * bindActionCreators —— 把 actionCreator 绑定到 dispatch
 *
 * 用途：让组件不需要知道 dispatch 的存在，直接调用方法就能发 action
 *
 * 例如：
 *   const actions = bindActionCreators({ increment, decrement }, store.dispatch)
 *   actions.increment()  // 等价于 store.dispatch(increment())
 */
export default function bindActionCreators(
  actionCreators: Function | { [key: string]: Function },
  dispatch: Function
) {
  // 如果传入的是单个函数
  if (typeof actionCreators === 'function') {
    return (...args: any[]) => dispatch(actionCreators(...args))
  }

  // 传入的是对象 { add: addActionCreator, remove: removeActionCreator }
  const bound: { [key: string]: Function } = {}
  for (const key in actionCreators) {
    const actionCreator = actionCreators[key]
    if (typeof actionCreator === 'function') {
      bound[key] = (...args: any[]) => dispatch(actionCreator(...args))
    }
  }
  return bound
}