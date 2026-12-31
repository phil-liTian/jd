import instance from './instance'
const baseUrl = 'api/customv3'

// type 字段：1-写字楼，2-酒店
export const getCertStatus = data =>
  instance(`${baseUrl}/HTKJ/Certification/CertStatus`, data, false, {
    mallIdKey: 'MallID',
  })

// 酒店认证申请
export const hotelApply = data =>
  instance(`${baseUrl}/HTKJ/Certification/HotelApply`, data, true, {
    mallIdKey: 'MallID',
  })

// 写字楼认证申请
export const officeApply = data =>
  instance(`${baseUrl}/HTKJ/Certification/OfficeApply`, data, true, {
    mallIdKey: 'MallID',
  })

