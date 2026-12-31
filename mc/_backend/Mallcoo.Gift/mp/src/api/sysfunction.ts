import request_auth from '@/utils/request_auth'
const api = '/api/sysfunction/'
export function updateSysfunctionRes(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'UpdateSysfunctionRes',
    data,
  })
}

export function getSysfunctionUrlByObj(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GetSysfunctionUrlByObj',
    data,
  })
}
