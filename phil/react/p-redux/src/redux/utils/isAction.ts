/*
 * @Author: phil
 * @Date: 2026-05-25 17:30:09
 */
import isPlainObject from './isPlainObject'

/**
 * 判断一个值是否为合法的 Redux action。
 *
 * 一个合法的 Redux action 必须满足：
 * 1. 是一个纯对象（plain object）
 * 2. 包含 `type` 属性
 * 3. `type` 属性的值为字符串类型
 *
 * Redux 要求所有 dispatch 的 action 都必须是纯对象并包含 type 字段，
 * 这是 Redux 设计约定的核心之一，确保 action 是可序列化、可预测的。
 *
 * @param action 需要检查的值
 * @returns 如果值是合法的 Redux action 则返回 true
 */
export default function isAction(action: unknown): action is { type: string } {
  return (
    isPlainObject(action) &&
    'type' in action &&
    typeof (action as Record<'type', unknown>).type === 'string'
  )
}