import { request } from '@/utils/request'
//分页查询中奖记录
export function getPageListApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/getPageList',
    data,
  })
}
//分页查询中奖记录
export function getSendPrizeListApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/GetSendPrizeList',
    data,
  })
}
//更新快递公司
export function updateExpressApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/UpdateExpress',
    data,
  })
}
//回库
export function backtoStoreApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/backtoStore',
    data,
  })
}
//查询操作记录
export function getOperateRecordApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/getOperateRecord',
    data,
  })
}
//查询快递公司
export function getExpressCompanyApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/getExpressCompany',
    data,
  })
}
//查询单个中奖记录
export function getByIDApi(data) {
  return request({
    url: '/Lottery/V1/winrecord/getByID',
    data,
  })
}
//获取抽奖活动下拉列表
export function getSelectListApi(data) {
  return request({
    url: '/Lottery/V1/Fortune/GetSelectList',
    data,
  })
}
//获取物流信息
export function getExpressByCode(data) {
  return request({
    url: '/Lottery/V1/winrecord/GetExpressByCode',
    data,
  })
}
