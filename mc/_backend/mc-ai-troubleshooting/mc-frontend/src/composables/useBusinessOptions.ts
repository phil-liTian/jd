import { ref } from 'vue'
import { fetchEnabledBusinesses } from '../api'

export interface BusinessOption {
  businessCode: string
  businessName: string
}

/** 已启用业务下拉选项，单例缓存（全应用共享一次拉取） */
const options = ref<BusinessOption[]>([])
const loaded = ref(false)
let inflight: Promise<BusinessOption[]> | null = null

/**
 * 拉取已启用业务列表（isEnabled=true），缓存复用。
 * 用于所有「输入/选择业务标识」的下拉，禁止硬编码业务列表。
 */
export function useBusinessOptions() {
  const load = async () => {
    if (loaded.value) return options.value
    if (inflight) return inflight
    inflight = fetchEnabledBusinesses()
      .then((data: BusinessOption[]) => {
        options.value = Array.isArray(data) ? data : []
        loaded.value = true
        return options.value
      })
      .catch(() => { inflight = null; return [] as BusinessOption[] })
    return inflight
  }
  return { options, load }
}
