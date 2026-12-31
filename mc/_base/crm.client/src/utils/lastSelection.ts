/**
 * 浏览器 localStorage 记录用户上次选择的方案/体系ID
 * 用于四大菜单体系页面：客户方案、层级体系、值账户、权益体系
 *
 * 缓存 key 与当前集团绑定：跨集团恢复「上次选择」会串到别的集团的方案/体系，
 * 因此有 groupId 时 key 追加集团后缀隔离；无 groupId 时保持原 key 不变，
 * 兼容未接集团参数的环境。旧缓存不做迁移，读不到自然回退第一项。
 */

import { getCurrentGroupId } from '@/utils/group'

const STORAGE_PREFIX = 'crm_last_selection_'

/** localStorage key 枚举 */
export const SelectionKey = {
  /** 客户方案ID */
  CUSTOMER_PROGRAM: `${STORAGE_PREFIX}customer_program`,
  /** 层级体系ID（cascader 子节点 id） */
  TIER_SETTING: `${STORAGE_PREFIX}tier_setting`,
  /** 值账户ID（cascader 子节点 id） */
  VALUE_ACCOUNT: `${STORAGE_PREFIX}value_account`,
  /** 权益体系ID（cascader 子节点 id） */
  EQUITY_BENEFIT: `${STORAGE_PREFIX}equity_benefit`
} as const

/** 把缓存 key 绑定到当前集团：有集团参数时追加后缀，无则保持原 key */
function resolveStorageKey(key: string): string {
  const groupId = getCurrentGroupId()
  return groupId === null ? key : `${key}_g${groupId}`
}

/**
 * 保存用户上次选择的ID
 */
export function saveLastSelection(key: string, value: string | number) {
  try {
    localStorage.setItem(resolveStorageKey(key), String(value))
  } catch (e) {
    console.warn('保存上次选择失败:', e)
  }
}

/**
 * 获取用户上次选择的ID
 */
export function getLastSelection(key: string): string | null {
  try {
    return localStorage.getItem(resolveStorageKey(key))
  } catch (e) {
    console.warn('读取上次选择失败:', e)
    return null
  }
}

/**
 * 在扁平列表中查找上次选中项是否存在
 * @param key localStorage key
 * @param options 可选项列表
 * @param valueField 值字段名，默认 'value'
 * @returns 匹配的选项，未找到则返回 null
 */
export function findLastSelectedOption<T extends Record<string, any>>(
  key: string,
  options: T[],
  valueField: string = 'value'
): T | null {
  const lastValue = getLastSelection(key)
  if (!lastValue || !options.length) return null
  // 同时支持字符串和数字比较
  return options.find((item) => String(item[valueField]) === lastValue) || null
}

/**
 * 在树形列表（父子两级）中查找上次选中的子节点
 * @param key localStorage key
 * @param treeData 树形数据（含 children）
 * @param valueField 值字段名，默认 'id'
 * @param childrenField children 字段名，默认 'children'
 * @returns { parent, child } 或 null
 */
export function findLastSelectedInTree<T extends Record<string, any>>(
  key: string,
  treeData: T[],
  valueField: string = 'id',
  childrenField: string = 'children'
): { parent: T; child: T } | null {
  const lastValue = getLastSelection(key)
  if (!lastValue || !treeData.length) return null
  for (const parent of treeData) {
    const children = parent[childrenField]
    if (children && Array.isArray(children)) {
      const child = children.find((c: any) => String(c[valueField]) === lastValue)
      if (child) {
        return { parent, child }
      }
    }
  }
  return null
}