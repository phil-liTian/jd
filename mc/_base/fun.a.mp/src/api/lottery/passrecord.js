import { request } from '@/utils/request'

export function getPageList(data) {
  return request({
    url: '/Lottery/V1/PassRecord/GetPageList',
    data,
  })
}
// export function getPassRecordApi(data) {
//   return request({
//     url: '/Lottery/V1/PassRecord/getPassRecord',
//     data,
//   })
// }
