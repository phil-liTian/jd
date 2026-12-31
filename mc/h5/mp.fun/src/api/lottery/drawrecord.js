import { request } from '@/utils/request'

export function getPageList(data) {
  return request({
    url: '/Lottery/V1/DrawRecord/GetPageList',
    data,
  })
}

