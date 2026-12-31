import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getExpressCompanys(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'ExpressCompany/GetExpressCompanys',
    data,
  })
}