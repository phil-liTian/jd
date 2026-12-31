import { request } from '@/utils/request'
export function delLottery(data) {
    return request({
      url: '/Lottery/V1/Lottery/DelLottery',
      data,
    })
  }
  
  export function updateShelfStatus(data) {
    return request({
      url: '/Lottery/V1/Lottery/UpdateShelfStatus',
      data,
    })
  }
  
  export function getPageList(data) {
    return request({
      url: '/Lottery/V1/Lottery/GetPageList',
      data,
    })
  }