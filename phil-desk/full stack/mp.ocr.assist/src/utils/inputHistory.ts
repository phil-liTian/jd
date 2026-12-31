/**
 * 输入历史记录管理工具
 * 用于缓存用户在表单中输入的历史值，支持模糊匹配和自动完成
 */

const STORAGE_PREFIX = 'receipt_input_history_'
const MAX_HISTORY_COUNT = 50 // 每个字段最多保存50条历史记录

/**
 * 获取指定字段的历史记录
 * @param fieldKey 字段key（如 'shopName', 'mallName'）
 * @returns 历史记录数组
 */
export function getInputHistory(fieldKey: string): string[] {
  try {
    const key = `${STORAGE_PREFIX}${fieldKey}`
    const data = localStorage.getItem(key)
    if (!data) return []
    const history = JSON.parse(data)
    return Array.isArray(history) ? history : []
  } catch (error) {
    console.error('获取输入历史失败:', error)
    return []
  }
}

/**
 * 保存输入历史记录
 * @param fieldKey 字段key
 * @param value 输入的值
 */
export function saveInputHistory(fieldKey: string, value: string): void {
  if (!value || !value.trim()) return // 不保存空值

  try {
    const key = `${STORAGE_PREFIX}${fieldKey}`
    let history = getInputHistory(fieldKey)
    
    // 移除重复项（不区分大小写）
    const normalizedValue = value.trim()
    history = history.filter(item => item.toLowerCase() !== normalizedValue.toLowerCase())
    
    // 将新值添加到最前面
    history.unshift(normalizedValue)
    
    // 限制历史记录数量
    if (history.length > MAX_HISTORY_COUNT) {
      history = history.slice(0, MAX_HISTORY_COUNT)
    }
    
    localStorage.setItem(key, JSON.stringify(history))
  } catch (error) {
    console.error('保存输入历史失败:', error)
  }
}

/**
 * 模糊匹配历史记录
 * @param fieldKey 字段key
 * @param query 查询字符串
 * @param maxResults 最大返回结果数，默认10
 * @returns 匹配的历史记录数组
 */
export function searchInputHistory(fieldKey: string, query: string, maxResults: number = 10): string[] {
  if (!query || !query.trim()) {
    // 如果没有查询字符串，返回最近的历史记录
    return getInputHistory(fieldKey).slice(0, maxResults)
  }

  const history = getInputHistory(fieldKey)
  const normalizedQuery = query.trim().toLowerCase()
  
  // 模糊匹配：包含查询字符串的记录
  const matched = history.filter(item => 
    item.toLowerCase().includes(normalizedQuery)
  )
  
  // 优先显示完全匹配或开头匹配的记录
  const sorted = matched.sort((a, b) => {
    const aLower = a.toLowerCase()
    const bLower = b.toLowerCase()
    
    // 完全匹配优先
    if (aLower === normalizedQuery) return -1
    if (bLower === normalizedQuery) return 1
    
    // 开头匹配优先
    if (aLower.startsWith(normalizedQuery)) return -1
    if (bLower.startsWith(normalizedQuery)) return 1
    
    return 0
  })
  
  return sorted.slice(0, maxResults)
}

/**
 * 清空指定字段的历史记录
 * @param fieldKey 字段key
 */
export function clearInputHistory(fieldKey: string): void {
  try {
    const key = `${STORAGE_PREFIX}${fieldKey}`
    localStorage.removeItem(key)
  } catch (error) {
    console.error('清空输入历史失败:', error)
  }
}
