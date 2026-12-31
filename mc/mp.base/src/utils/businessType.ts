/*
 * @Author: phil
 * @Date: 2026-11-24 20:47:07
 */
import { ref, computed } from 'vue'
import { getBasicDataByCode } from '@/api/project'

interface BusinessTypeItem {
  id: number
  code: string
  name: string
  parentId?: number
  sortNum?: number
  desc?: string
  status?: number
}

// 项目业态字典 code（对应 api/home/basicData/getList/byCode 的入参）
const BUSINESS_TYPE_CODE = 1000

// 模块级缓存，多个组件共用同一份数据，只请求一次
// businessTypeMap 以 id 为 key（后端 projectBusinessType 存的是字典项 id，而非 code）
const businessTypeMap = ref<Record<string, string>>({})
const loaded = ref(false)
let pending: Promise<void> | null = null

function loadBusinessType(): Promise<void> {
  if (loaded.value) {
    return Promise.resolve()
  }
  if (pending) {
    return pending
  }
  pending = (async () => {
    try {
      const res: any = await getBasicDataByCode({ code: BUSINESS_TYPE_CODE })
      if (res && res.m == 1) {
        const list: BusinessTypeItem[] = res?.d?.data || []
        const next: Record<string, string> = {}
        list.forEach((item) => {
          // wanxuefeng3 说应该用 code 作为 key，而不是 id，说错了！！！
          // next[item.code] = item.name
          next[item.id] = item.name
        })
        businessTypeMap.value = next
        loaded.value = true
      }
    } finally {
      pending = null
    }
  })()
  return pending
}

export function useBusinessType() {
  // { '740': '商业', '738': '不动产', ... }，key 为字典项 id
  const businessTypeMapRef = computed(() => businessTypeMap.value)
  // [{ id: 740, label: '商业' }, ...]，value 用 id
  const businessTypeOptions = computed(() =>
    Object.entries(businessTypeMap.value).map(([key, label]) => ({
      id: parseInt(key, 10),
      label,
    }))
  )
  return {
    businessTypeMap: businessTypeMapRef,
    businessTypeOptions,
    loadBusinessType,
  }
}
