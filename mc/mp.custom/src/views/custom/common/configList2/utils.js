/**
 * configList2 公共工具函数
 * 提供 configItems 定义与配置值之间的递归初始化逻辑，供 ConfigDetail / NestedListTable 复用
 */

/**
 * 根据配置项定义，把已保存的配置值合并到 targetData（递归处理 list 嵌套）
 * @param {Array} configItems 配置项定义数组
 * @param {Object} configValues 已保存的配置值对象
 * @param {Object} targetData 目标数据对象（写入到该对象的字段上）
 */
export function initFormDataRecursive(configItems, configValues, targetData) {
  if (!configItems || !configItems.length) return
  configValues = configValues || {}
  configItems.forEach(item => {
    if (!item || !item.key) return
    if (item.type === 'list') {
      if (configValues[item.key] && Array.isArray(configValues[item.key])) {
        targetData[item.key] = configValues[item.key].map((listItem, i) => {
          const newItem = { ...listItem, id: i + 1 }
          if (item.children && item.children.length > 0) {
            initFormDataRecursive(item.children, listItem, newItem)
          }
          return newItem
        })
      } else {
        targetData[item.key] = []
        if (item.defaultValue && Array.isArray(item.defaultValue)) {
          targetData[item.key] = item.defaultValue.map((defaultItem, i) => {
            const newItem = { ...defaultItem, id: i + 1 }
            if (item.children && item.children.length > 0) {
              initFormDataRecursive(item.children, defaultItem, newItem)
            }
            return newItem
          })
        } else if (item.initWithDefaultItem && item.children && item.children.length > 0) {
          const defaultItem = { id: 1 }
          initFormDataRecursive(item.children, {}, defaultItem)
          targetData[item.key] = [defaultItem]
        }
      }
    } else if (item.type === 'group') {
      // 字段组合：数据存储为单个对象，递归初始化 children 各字段
      if (configValues[item.key] && typeof configValues[item.key] === 'object' && !Array.isArray(configValues[item.key])) {
        targetData[item.key] = { ...configValues[item.key] }
        if (item.children && item.children.length > 0) {
          initFormDataRecursive(item.children, configValues[item.key], targetData[item.key])
        }
      } else {
        targetData[item.key] = {}
        if (item.children && item.children.length > 0) {
          initFormDataRecursive(item.children, {}, targetData[item.key])
        }
      }
    } else {
      if (item.multiple) {
        // 多选类型存为数组：兼容旧的单值字符串（"1|2" 包裹为 ["1|2"]）
        const saved = configValues[item.key]
        if (Array.isArray(saved)) {
          targetData[item.key] = saved
        } else if (saved != null && saved !== '') {
          targetData[item.key] = [String(saved)]
        } else {
          targetData[item.key] = []
        }
      } else {
        targetData[item.key] = configValues[item.key] || ''
      }
      if (item.supportLink) {
        targetData[`${item.key}Link`] = configValues[`${item.key}Link`] || ''
      }
    }
  })
}

/**
 * 根据子项定义，为一行新数据初始化空字段（浅层，每层 addRow 时调用）
 * list 字段初始化为 []，其余为 ''，supportLink 字段追加 {key}Link
 * @param {Array} childrenConfig 子项定义数组
 * @param {Object} rowData 行数据对象（就地写入）
 */
export function initRowData(childrenConfig, rowData) {
  if (!childrenConfig || !childrenConfig.length) return
  childrenConfig.forEach(item => {
    if (!item || !item.key) return
    if (item.type === 'list') {
      rowData[item.key] = []
    } else if (item.type === 'group') {
      rowData[item.key] = {}
      if (item.children && item.children.length > 0) {
        initRowData(item.children, rowData[item.key])
      }
    } else {
      rowData[item.key] = item.multiple ? [] : ''
    }
    if (item.supportLink) {
      rowData[`${item.key}Link`] = ''
    }
  })
}

/**
 * 计算某层列表数据中下一个自增 id
 * @param {Array} list 当前列表数组
 * @returns {number}
 */
export function nextId(list) {
  if (!Array.isArray(list) || list.length === 0) return 1
  return Math.max(...list.map(item => Number(item.id) || 0)) + 1
}
