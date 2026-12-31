import { ref } from 'vue'
import { basicDataListByCode } from '@/api/common'

export interface IndustryOption {
  code: string
  name: string
}

/**
 * 行业类型选项 composable
 * 通过 basicDataListByCode 接口获取，code 由环境变量 VITE_BasicCode 配置
 * 提供选项列表、加载方法及 code->name 映射
 */
export function useIndustryType() {
  const industryOptions = ref<IndustryOption[]>([])
  const industryMap = ref<Record<string, string>>({})

  const loadIndustryOptions = async () => {
    const code = import.meta.env.VITE_BasicCode
    const res: any = await basicDataListByCode({ code })
    // 后端返回结构为 { m, d: { bizCode, msg, data: [...] } }，选项数组在 d.data
    const list: IndustryOption[] = res?.d?.data || []
    industryOptions.value = list
    const map: Record<string, string> = {}
    list.forEach((item) => {
      map[String(item.code)] = item.name
    })
    industryMap.value = map
  }

  // 根据 code 获取行业类型名称，未命中时回退原值
  const industryName = (code: any) => {
    if (code === null || code === undefined || code === '') return ''
    return industryMap.value[String(code)] ?? String(code)
  }

  return { industryOptions, industryMap, loadIndustryOptions, industryName }
}
