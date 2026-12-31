import { request } from '@/utils/request'
// 用户机会操作记录
export function getChanceOperateList(data) {
  return request({
    url: '/Lottery/V1/ChanceOperate/GetChanceOperateList',
    data,
  })
}
export function exportChanceOperateList(data) {
  return request({
    url: '/Lottery/V1/ChanceOperate/ExportChanceOperateList',
    data,
  })
}
