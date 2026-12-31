import request from '@/utils/request_mp.js'

export function getAccountQueryCdp(data) {
  return request({
    url: '/api/pmsn/account/query/cdp',
    data: JSON.stringify(data),
    method: 'post',
  })
}
