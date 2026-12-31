/**
 * 自动补全历史记录存储管理工具
 * 用于管理用户输入历史记录的本地存储
 */

export interface AutoCompleteStorageOptions {
  maxItems?: number // 最大存储条目数
  expireDays?: number // 过期天数，0表示永不过期
}

export class AutoCompleteStorage {
  private readonly storagePrefix = 'autocomplete_'
  private readonly defaultOptions: Required<AutoCompleteStorageOptions> = {
    maxItems: 50,
    expireDays: 30
  }

  constructor(private options: AutoCompleteStorageOptions = {}) {
    this.options = { ...this.defaultOptions, ...options }
  }

  /**
   * 获取存储键名
   */
  private getStorageKey(key: string): string {
    return `${this.storagePrefix}${key}`
  }

  /**
   * 获取历史记录
   */
  getHistory(key: string): string[] {
    try {
      const storageKey = this.getStorageKey(key)
      const stored = localStorage.getItem(storageKey)
      
      if (!stored) return []

      const data = JSON.parse(stored)
      
      // 检查数据格式
      if (!this.isValidStorageData(data)) {
        this.clearHistory(key)
        return []
      }

      // 检查是否过期
      if (this.isExpired(data.timestamp)) {
        this.clearHistory(key)
        return []
      }

      return data.items || []
    } catch (error) {
      console.warn(`获取历史记录失败 [${key}]:`, error)
      this.clearHistory(key)
      return []
    }
  }

  /**
   * 添加历史记录项
   */
  addItem(key: string, value: string): void {
    if (!value?.trim()) return

    const trimmedValue = value.trim()
    const currentHistory = this.getHistory(key)
    
    // 移除已存在的相同项
    const filteredHistory = currentHistory.filter(item => item !== trimmedValue)
    
    // 添加到开头
    const newHistory = [trimmedValue, ...filteredHistory]
    
    // 限制最大数量
    const limitedHistory = newHistory.slice(0, this.options.maxItems!)
    
    this.saveHistory(key, limitedHistory)
  }

  /**
   * 移除历史记录项
   */
  removeItem(key: string, value: string): void {
    const currentHistory = this.getHistory(key)
    const filteredHistory = currentHistory.filter(item => item !== value)
    this.saveHistory(key, filteredHistory)
  }

  /**
   * 清空历史记录
   */
  clearHistory(key: string): void {
    try {
      const storageKey = this.getStorageKey(key)
      localStorage.removeItem(storageKey)
    } catch (error) {
      console.warn(`清空历史记录失败 [${key}]:`, error)
    }
  }

  /**
   * 获取匹配的历史记录
   */
  getMatches(key: string, query: string, maxResults: number = 10): string[] {
    if (!query?.trim()) return []

    const history = this.getHistory(key)
    const lowerQuery = query.toLowerCase().trim()
    
    return history
      .filter(item => item.toLowerCase().includes(lowerQuery) && item !== query)
      .slice(0, maxResults)
  }

  /**
   * 保存历史记录
   */
  private saveHistory(key: string, items: string[]): void {
    try {
      const storageKey = this.getStorageKey(key)
      const data = {
        items,
        timestamp: Date.now(),
        version: '1.0'
      }
      localStorage.setItem(storageKey, JSON.stringify(data))
    } catch (error) {
      console.warn(`保存历史记录失败 [${key}]:`, error)
    }
  }

  /**
   * 验证存储数据格式
   */
  private isValidStorageData(data: any): boolean {
    return (
      data &&
      typeof data === 'object' &&
      Array.isArray(data.items) &&
      typeof data.timestamp === 'number' &&
      data.version
    )
  }

  /**
   * 检查数据是否过期
   */
  private isExpired(timestamp: number): boolean {
    if (this.options.expireDays === 0) return false
    
    const expireTime = timestamp + (this.options.expireDays! * 24 * 60 * 60 * 1000)
    return Date.now() > expireTime
  }

  /**
   * 获取所有存储的键
   */
  getAllKeys(): string[] {
    const keys: string[] = []
    try {
      for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i)
        if (key?.startsWith(this.storagePrefix)) {
          keys.push(key.substring(this.storagePrefix.length))
        }
      }
    } catch (error) {
      console.warn('获取存储键失败:', error)
    }
    return keys
  }

  /**
   * 清空所有自动补全历史记录
   */
  clearAllHistory(): void {
    const keys = this.getAllKeys()
    keys.forEach(key => this.clearHistory(key))
  }

  /**
   * 获取存储统计信息
   */
  getStorageStats(): { totalKeys: number; totalItems: number; storageSize: number } {
    const keys = this.getAllKeys()
    let totalItems = 0
    let storageSize = 0

    keys.forEach(key => {
      const history = this.getHistory(key)
      totalItems += history.length
      
      try {
        const storageKey = this.getStorageKey(key)
        const stored = localStorage.getItem(storageKey)
        if (stored) {
          storageSize += new Blob([stored]).size
        }
      } catch (error) {
        // 忽略计算错误
      }
    })

    return {
      totalKeys: keys.length,
      totalItems,
      storageSize
    }
  }

  /**
   * 导出历史记录数据
   */
  exportData(): Record<string, string[]> {
    const keys = this.getAllKeys()
    const exportData: Record<string, string[]> = {}
    
    keys.forEach(key => {
      exportData[key] = this.getHistory(key)
    })
    
    return exportData
  }

  /**
   * 导入历史记录数据
   */
  importData(data: Record<string, string[]>): void {
    Object.entries(data).forEach(([key, items]) => {
      if (Array.isArray(items)) {
        this.saveHistory(key, items.slice(0, this.options.maxItems!))
      }
    })
  }
}

// 创建默认实例
export const defaultAutoCompleteStorage = new AutoCompleteStorage()

// 导出便捷函数
export const autocompleteUtils = {
  /**
   * 获取历史记录
   */
  getHistory: (key: string) => defaultAutoCompleteStorage.getHistory(key),
  
  /**
   * 添加历史记录项
   */
  addItem: (key: string, value: string) => defaultAutoCompleteStorage.addItem(key, value),
  
  /**
   * 移除历史记录项
   */
  removeItem: (key: string, value: string) => defaultAutoCompleteStorage.removeItem(key, value),
  
  /**
   * 获取匹配项
   */
  getMatches: (key: string, query: string, maxResults?: number) => 
    defaultAutoCompleteStorage.getMatches(key, query, maxResults),
  
  /**
   * 清空历史记录
   */
  clearHistory: (key: string) => defaultAutoCompleteStorage.clearHistory(key),
  
  /**
   * 清空所有历史记录
   */
  clearAllHistory: () => defaultAutoCompleteStorage.clearAllHistory(),
  
  /**
   * 获取存储统计
   */
  getStats: () => defaultAutoCompleteStorage.getStorageStats()
}