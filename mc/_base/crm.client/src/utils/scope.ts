/**
 * 业务适用范围类型工具（体系/计划绑定的业务范围）
 *
 * 后端枚举 ScopeTypeEnum：GROUP-集团 / PROJECT_GROUP-项目组 / BUSINESS_POOL-业务池 / PROJECT-单项目。
 * 历史契约未传类型时后端默认按项目组处理，前端回显同样按此兜底。
 */

import { ref } from 'vue'
import { getDeployEdition } from '@/api/scope'

export type ScopeType = 'GROUP' | 'PROJECT_GROUP' | 'BUSINESS_POOL' | 'PROJECT'

export const DEFAULT_SCOPE_TYPE: ScopeType = 'PROJECT_GROUP'

/**
 * 「业务适用范围统一设置」开关契约（忠诚度计划维度）
 * UNIFIED=统一设置（该计划下所有子体系一律跟随计划范围，子体系不得自行配置）
 * INDEPENDENT=子体系各自设置（默认）
 * 后端尚未发版时详情可能取不到该字段：取不到一律按未开启（INDEPENDENT）处理，不得报错
 */
export type ScopeUnified = 'UNIFIED' | 'INDEPENDENT'

export const SCOPE_UNIFIED: ScopeUnified = 'UNIFIED'
export const SCOPE_INDEPENDENT: ScopeUnified = 'INDEPENDENT'

/** 是否处于「业务适用范围统一设置」；空值/未知值按未开启处理 */
export function isScopeUnified(value?: string | null): boolean {
  return value === 'UNIFIED'
}

export const SCOPE_TYPE_LABELS: Record<ScopeType, string> = {
  GROUP: '集团',
  PROJECT_GROUP: '项目组',
  BUSINESS_POOL: '业务池',
  PROJECT: '单项目'
}

/** 业务池适用范围是否可见：仅基准版（含华发交付）放开。
 * 部署形态开关由后端 `envConfig/info` 统一下发（页面构建产物全环境一致），缺省不可见 */
export const businessPoolVisible = ref(false)

let deployEditionLoaded = false

/** 初始化部署形态开关（惰性单发：一次请求全局复用） */
export async function loadDeployEdition(): Promise<void> {
  if (deployEditionLoaded) {
    return
  }
  deployEditionLoaded = true
  try {
    const res = await getDeployEdition()
    businessPoolVisible.value = res?.data?.deployEdition === 'base'
  } catch (error) {
    // 接口不可用时保持保守（不可见），不阻断页面
    console.warn('查询部署形态失败，业务池适用范围入口按隐藏处理:', error)
  }
}

/** 可选范围类型（业务池仅基准版放开） */
export function getScopeTypeOptions(): { value: ScopeType; label: string }[] {
  return (Object.keys(SCOPE_TYPE_LABELS) as ScopeType[])
    .filter((type) => type !== 'BUSINESS_POOL' || businessPoolVisible.value)
    .map((type) => ({ value: type, label: SCOPE_TYPE_LABELS[type] }))
}

/** 范围类型中文名，空值按项目组兜底 */
export function scopeTypeLabel(type?: string | null): string {
  const target = (type || DEFAULT_SCOPE_TYPE) as ScopeType
  return SCOPE_TYPE_LABELS[target] || SCOPE_TYPE_LABELS[DEFAULT_SCOPE_TYPE]
}

/** 展示口径：类型标签 + 竖线 + 名称，如「项目组｜华北项目组」（竖线不与头部「标签：」的冒号叠用）；无名称为 -- */
export function formatScopeText(type?: string | null, name?: string | null): string {
  if (!name) {
    return '--'
  }
  return `${scopeTypeLabel(type)}｜${name}`
}
