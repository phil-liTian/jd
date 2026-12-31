import { useQuery } from '@tanstack/react-query'
import { apiFetch } from '../lib/api'

export interface MallCooAccount {
  /** 接口原始字段，按需扩展 */
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  [key: string]: any
  userId?: string | number
  userName?: string
  realName?: string
  mobile?: string
  avatar?: string
  email?: string
}

export async function fetchMallCooAccount(): Promise<MallCooAccount> {
  return apiFetch<MallCooAccount>('/api/account/curr', {
    method: 'POST',
  })
}

export function useMallCooAccount() {
  return useQuery<MallCooAccount>({
    queryKey: ['mallcoo', 'account', 'curr'],
    queryFn: fetchMallCooAccount,
    staleTime: 5 * 60 * 1000, // 5 分钟缓存
    retry: false,
  })
}