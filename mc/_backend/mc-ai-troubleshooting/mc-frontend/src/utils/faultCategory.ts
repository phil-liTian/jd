/**
 * 故障分类公共常量（与后端 FaultCategory 枚举的中文 label 一一对应）。
 *
 * 后端 MongoDB 持久化与 SSE/REST 序列化均使用中文 label，
 * 因此前端以中文 value 为唯一标识，不再保留历史英文 code（CONFIG_FAULT 等）。
 */

export type FaultTagType = '' | 'success' | 'warning' | 'danger' | 'info'

export interface FaultCategoryMeta {
  /** 中文 label，与后端 Mongo/SSE 一致，作为 el-select 的 value */
  value: string
  /** 表情图标前缀 */
  icon: string
  /** el-tag 类型 */
  tagType: FaultTagType
}

/** 全部分类，按识别优先级排列（与后端 FaultCategory 枚举声明顺序一致） */
export const FAULT_CATEGORIES: FaultCategoryMeta[] = [
  { value: '配置问题', icon: '⚙️', tagType: 'warning' },
  { value: '程序BUG',  icon: '🐛', tagType: 'danger'  },
  { value: '数据问题', icon: '📦', tagType: ''        },
  { value: '设计如此', icon: '📋', tagType: 'success' },
  { value: '未知分类', icon: '❓', tagType: 'info'    },
]

/** el-select 下拉选项（label === value，均为中文） */
export const FAULT_CATEGORY_OPTIONS = FAULT_CATEGORIES.map(c => ({ label: c.value, value: c.value }))

const byValue = new Map(FAULT_CATEGORIES.map(c => [c.value, c]))

/** 取纯中文 label；未知值原样返回，null/undefined 返回空串 */
export function faultLabel(cat?: string | null): string {
  if (!cat) return ''
  return byValue.has(cat) ? cat : cat
}

/** 取 el-tag 类型；未知值兜底 info */
export function faultTagType(cat?: string | null): FaultTagType {
  return byValue.get(cat ?? '')?.tagType ?? 'info'
}

/** 取「图标 + 中文」组合标签，用于故障库列表展示 */
export function faultIconLabel(cat?: string | null): string {
  const m = byValue.get(cat ?? '')
  return m ? `${m.icon} ${m.value}` : (cat ?? '')
}
