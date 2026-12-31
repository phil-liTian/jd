/**
 * 数组扩展工具方法（参考 lodash 风格）
 */

/**
 * 数组去重
 * @example uniq([1, 2, 2, 3]) => [1, 2, 3]
 */
export function uniq<T>(arr: T[]): T[] {
  return [...new Set(arr)]
}

/**
 * 根据迭代函数去重
 * @example uniqBy([{id:1},{id:2},{id:1}], item => item.id) => [{id:1},{id:2}]
 */
export function uniqBy<T>(arr: T[], iteratee: (item: T) => unknown): T[] {
  const seen = new Set()
  return arr.filter((item) => {
    const key = iteratee(item)
    if (seen.has(key)) return false
    seen.add(key)
    return true
  })
}

/**
 * 数组分块
 * @example chunk([1,2,3,4,5], 2) => [[1,2],[3,4],[5]]
 */
export function chunk<T>(arr: T[], size: number): T[][] {
  if (size <= 0) return []
  const result: T[][] = []
  for (let i = 0; i < arr.length; i += size) {
    result.push(arr.slice(i, i + size))
  }
  return result
}

/**
 * 数组扁平化（一层）
 * @example flatten([[1,2],[3,[4]]]) => [1,2,3,[4]]
 */
export function flatten<T>(arr: (T | T[])[]): T[] {
  return arr.reduce<T[]>((acc, val) => acc.concat(val), [])
}

/**
 * 数组深度扁平化
 * @example flattenDeep([1,[2,[3,[4]]]]) => [1,2,3,4]
 */
export function flattenDeep<T>(arr: unknown[]): T[] {
  return arr.reduce<T[]>((acc, val) => {
    return acc.concat(Array.isArray(val) ? flattenDeep(val) : (val as T))
  }, [])
}

/**
 * 取两个数组的交集
 * @example intersection([1,2,3], [2,3,4]) => [2,3]
 */
export function intersection<T>(arr1: T[], arr2: T[]): T[] {
  const set = new Set(arr2)
  return arr1.filter((item) => set.has(item))
}

/**
 * 取两个数组的差集（在 arr1 中但不在 arr2 中）
 * @example difference([1,2,3], [2,3,4]) => [1]
 */
export function difference<T>(arr1: T[], arr2: T[]): T[] {
  const set = new Set(arr2)
  return arr1.filter((item) => !set.has(item))
}

/**
 * 按指定 key 分组
 * @example groupBy([{age:20},{age:21},{age:20}], 'age') => {20:[...],21:[...]}
 */
export function groupBy<T>(arr: T[], iteratee: keyof T | ((item: T) => string | number)): Record<string, T[]> {
  return arr.reduce<Record<string, T[]>>((acc, item) => {
    const key = typeof iteratee === 'function' ? iteratee(item) : String(item[iteratee])
    if (!acc[key]) acc[key] = []
    acc[key].push(item)
    return acc
  }, {})
}

/**
 * 根据 key 创建映射对象
 * @example keyBy([{id:1,name:'a'},{id:2,name:'b'}], 'id') => {1:{...},2:{...}}
 */
export function keyBy<T>(arr: T[], iteratee: keyof T | ((item: T) => string | number)): Record<string, T> {
  return arr.reduce<Record<string, T>>((acc, item) => {
    const key = typeof iteratee === 'function' ? iteratee(item) : String(item[iteratee])
    acc[key] = item
    return acc
  }, {})
}

/**
 * 排序（支持多字段）
 * @example orderBy([{name:'b',age:2},{name:'a',age:1}], ['name'], ['asc']) => [{name:'a',...},{name:'b',...}]
 */
export function orderBy<T>(arr: T[], keys: (keyof T)[], orders: ('asc' | 'desc')[] = []): T[] {
  return [...arr].sort((a, b) => {
    for (let i = 0; i < keys.length; i++) {
      const key = keys[i]
      const order = orders[i] || 'asc'
      const valA = a[key]
      const valB = b[key]
      if (valA < valB) return order === 'asc' ? -1 : 1
      if (valA > valB) return order === 'asc' ? 1 : -1
    }
    return 0
  })
}

/**
 * 取数组第一个元素
 * @example first([1,2,3]) => 1
 */
export function first<T>(arr: T[]): T | undefined {
  return arr[0]
}

/**
 * 取数组最后一个元素
 * @example last([1,2,3]) => 3
 */
export function last<T>(arr: T[]): T | undefined {
  return arr[arr.length - 1]
}

/**
 * 随机打乱数组（Fisher-Yates 算法）
 * @example shuffle([1,2,3,4,5]) => [3,1,5,2,4]
 */
export function shuffle<T>(arr: T[]): T[] {
  const result = [...arr]
  for (let i = result.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1))
    ;[result[i], result[j]] = [result[j], result[i]]
  }
  return result
}

/**
 * 从数组中随机取 n 个元素
 * @example sampleSize([1,2,3,4,5], 3) => [2,5,1]
 */
export function sampleSize<T>(arr: T[], n: number): T[] {
  return shuffle(arr).slice(0, n)
}

/**
 * 移除数组中满足条件的元素（返回新数组）
 * @example compact([0, 1, false, 2, '', 3]) => [1, 2, 3]
 */
export function compact<T>(arr: T[]): NonNullable<T>[] {
  return arr.filter(Boolean) as NonNullable<T>[]
}

/**
 * 数组求和
 * @example sumBy([{v:1},{v:2},{v:3}], item => item.v) => 6
 */
export function sumBy<T>(arr: T[], iteratee: (item: T) => number): number {
  return arr.reduce((acc, item) => acc + iteratee(item), 0)
}

/**
 * 获取数组中满足条件的最大值项
 * @example maxBy([{v:1},{v:3},{v:2}], item => item.v) => {v:3}
 */
export function maxBy<T>(arr: T[], iteratee: (item: T) => number): T | undefined {
  if (arr.length === 0) return undefined
  return arr.reduce((max, item) => (iteratee(item) > iteratee(max) ? item : max))
}

/**
 * 获取数组中满足条件的最小值项
 * @example minBy([{v:1},{v:3},{v:2}], item => item.v) => {v:1}
 */
export function minBy<T>(arr: T[], iteratee: (item: T) => number): T | undefined {
  if (arr.length === 0) return undefined
  return arr.reduce((min, item) => (iteratee(item) < iteratee(min) ? item : min))
}

/**
 * 将数组转换为对象，类似 lodash 的 zipObject
 * @example zipObject(['a','b','c'], [1,2,3]) => {a:1, b:2, c:3}
 */
export function zipObject<V>(keys: string[], values: V[]): Record<string, V> {
  return keys.reduce<Record<string, V>>((acc, key, index) => {
    acc[key] = values[index]
    return acc
  }, {})
}
