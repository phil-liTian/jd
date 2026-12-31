import request from '@/utils/request'
const api = '/api/pms'

export function getOperateScanInfo(data: any): Promise<unknown> {
  return request({
    url: api + '/operateInfo/getscan',
    data,
  })
}
