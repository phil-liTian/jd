import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getMemberCardConfig(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Common/GetMemberCardConfig',
    data,
  })
}