/*
 * @Author: phil
 * @Date: 2026-05-25 17:28:51
 */
/**
 * Redux 内部保留的私有 action 类型。
 *
 * 这些 action types 用于 Redux 内部初始化和 reducer 替换等操作。
 * - INIT: 在 createStore 时触发，用于让每个 reducer 返回初始状态
 * - REPLACE: 在 replaceReducer 时触发，用于让新 reducer 重新计算状态
 * - PROBE_UNKNOWN_ACTION: 用于检测 reducer 是否对未知 action 正确返回当前状态
 *
 * 注意：不要在你的应用代码中直接引用这些 action 类型。
 * 对于任何未知的 action，你的 reducer 必须返回当前 state。
 * 如果当前 state 是 undefined，必须返回初始 state。
 */

/**
 * 生成随机字符串，确保每次 Redux 实例的 action type 唯一
 * 防止不同 Redux 实例间的 action 类型冲突
 */
const randomString = () =>
  Math.random().toString(36).substring(7).split('.').join('.')

const ActionTypes = {
  /** store 创建时的初始化 action */
  INIT: `@@redux/INIT${randomString()}`,
  /** replaceReducer 时的替换 action */
  REPLACE: `@@redux/REPLACE${randomString()}`,
  /** 探测 reducer 对未知 action 的处理（每次生成新的，避免被意外匹配） */
  PROBE_UNKNOWN_ACTION: () => `@@redux/PROBE_UNKNOWN_ACTION${randomString()}`
}

export default ActionTypes