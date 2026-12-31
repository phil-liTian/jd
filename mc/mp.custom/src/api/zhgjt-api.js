import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

// 分页获取加油消费记录
export function getFuelConsumptionRecordPageList(data) {
  return request({
    url: baseUrl+'/ZHGJT/GetFuelConsumptionRecordPageList',
    method: 'post',
    data
  })
}

// 导出加油消费记录
export function exportFuelConsumptionRecord(data) {
  return request({
    url: baseUrl+'/ZHGJT/ExportFuelConsumptionRecord',
    method: 'post',
    data
  })
}

// 分页获取充值记录
export function getRechargeRecordPageList(data) {
  return request({
    url: baseUrl+'/ZHGJT/GetRechargeRecordPageList',
    method: 'post',
    data
  })
}

// 导出充值记录
export function exportRechargeRecord(data) {
  return request({
    url: baseUrl+'/ZHGJT/ExportRechargeRecord',
    method: 'post',
    data
  })
}