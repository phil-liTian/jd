/**
 * kindOf 模块 — 获取值的精确类型描述字符串。
 *
 * 在开发环境中提供比 typeof 更详细的类型信息，
 * 用于 Redux 生成更有帮助的错误消息。
 * 在生产环境中直接使用 typeof 以提高性能。
 */

/**
 * 精简版 kindOf 实现，返回值的详细类型名称。
 * 灵感来自 https://github.com/jonschlinkert/kind-of
 *
 * 优先使用 typeof 判断基本类型，
 * 对于对象类型则通过构造函数名或 Object.prototype.toString 来精确识别。
 *
 * @param val 需要判断类型的值
 * @returns 类型的小写字符串描述
 */
export function miniKindOf(val: any): string {
  if (val === void 0) return 'undefined'
  if (val === null) return 'null'

  const type = typeof val
  switch (type) {
    case 'boolean':
    case 'string':
    case 'number':
    case 'symbol':
    case 'function': {
      return type
    }
  }

  // 对于 object 类型，进一步细分
  if (Array.isArray(val)) return 'array'
  if (isDate(val)) return 'date'
  if (isError(val)) return 'error'

  // 通过构造函数名判断特定类型
  const constructorName = ctorName(val)
  switch (constructorName) {
    case 'Symbol':
    case 'Promise':
    case 'WeakMap':
    case 'WeakSet':
    case 'Map':
    case 'Set':
      return constructorName
  }

  // 兜底方案：使用 Object.prototype.toString 获取内部 [[Class]]
  return Object.prototype.toString
    .call(val)
    .slice(8, -1)
    .toLowerCase()
    .replace(/\s/g, '')
}

/** 获取值的构造函数名称 */
function ctorName(val: any): string | null {
  return typeof val.constructor === 'function' ? val.constructor.name : null
}

/** 判断是否为 Error 类型（包括鸭子类型检测） */
function isError(val: any) {
  return (
    val instanceof Error ||
    (typeof val.message === 'string' &&
      val.constructor &&
      typeof val.constructor.stackTraceLimit === 'number')
  )
}

/** 判断是否为 Date 类型（包括鸭子类型检测） */
function isDate(val: any) {
  if (val instanceof Date) return true
  return (
    typeof val.toDateString === 'function' &&
    typeof val.getDate === 'function' &&
    typeof val.setDate === 'function'
  )
}

/**
 * 获取值的类型描述。
 *
 * - 开发环境：使用 miniKindOf 返回精确类型（如 'array', 'date', 'promise' 等）
 * - 生产环境：使用 typeof 返回基础类型（性能更好）
 *
 * @param val 需要判断类型的值
 * @returns 类型描述字符串
 */
export function kindOf(val: any) {
  let typeOfVal: string = typeof val

  if (process.env.NODE_ENV !== 'production') {
    // 开发环境使用更详细的类型检测，便于调试
    typeOfVal = miniKindOf(val)
  }

  return typeOfVal
}