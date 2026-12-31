/**
 * 批量更新函数
 * React 18+ 默认启用自动批处理，这里只是一个 no-op 实现
 */
export function defaultNoopBatch(callback: () => void) {
  callback()
}