/**
 * Observable Symbol 兼容模块。
 *
 * 提供 Symbol.observable 的 polyfill。
 * - 如果环境原生支持 Symbol.observable，则直接使用
 * - 否则降级为字符串 '@@observable' 作为属性键
 *
 * 这个符号用于 Redux store 实现 Observable 互操作协议（tc39 proposal-observable），
 * 使得 Redux store 可以被 RxJS 等响应式库订阅。
 */
declare global {
  interface SymbolConstructor {
    readonly observable: symbol
  }
}

const $$observable = (() =>
  (typeof Symbol === 'function' && Symbol.observable) || '@@observable')()

export default $$observable