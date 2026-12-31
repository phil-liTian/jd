import request from '@/utils/request'

// 获取答题详情
export function GetMiniProgramInfo(data: any): Promise<unknown> {
  return request({
    url: '/api/enterprisewx/corpKf/getMiniProgramInfo',
    params: data,
    method: 'GET',
  })
}