import { request } from '@/utils/request'

export function getPageListApi(data) {
  return request({
    url: '/Store/V1/prizeorder/getpagelist',
    data,
  })
}

//运营层
export function mallGetPageListApi(data) {
  return request({
    url: '/Store/V1/prizeorder/mallGetPageList',
    data,
  })
}

//


export function groupPayOffPriceTotalApi(data) {
    return request({
      url: '/Store/V1/prizeorder/groupPayOffPriceTotal',
      data,
    })
  }
  