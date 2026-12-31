/**
 * 判断一个值是否为"纯对象"（plain object）。
 *
 * 纯对象是指通过 `{}` 字面量或 `new Object()` 或 `Object.create(null)` 创建的对象。
 * 非纯对象包括：类实例、数组、Date、RegExp 等。
 *
 * 实现原理：
 * 1. 首先排除非对象类型和 null
 * 2. 沿原型链向上查找到最顶层的原型（即 Object.prototype 或 null）
 * 3. 比较目标对象的直接原型是否就是最顶层原型
 *    - 如果是，说明它只经过一层原型（Object.prototype）或没有原型（Object.create(null)）
 *    - 这正是纯对象的特征
 *
 * 这个函数在 Redux 中用于验证 action 是否为纯对象，
 * 因为 Redux 要求 action 必须是纯对象以确保可序列化。
 *
 * @param obj 需要检查的对象
 * @returns 如果参数是纯对象则返回 true
 */
export default function isPlainObject(obj: any): obj is object {
  if (typeof obj !== 'object' || obj === null) return false

  // 向上遍历原型链直到顶部
  let proto = obj
  while (Object.getPrototypeOf(proto) !== null) {
    proto = Object.getPrototypeOf(proto)
  }

  // 对象的原型要么是最顶层原型（Object.prototype），要么是 null（Object.create(null)）
  return (
    Object.getPrototypeOf(obj) === proto || Object.getPrototypeOf(obj) === null
  )
}