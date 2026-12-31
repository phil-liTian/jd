import { request } from '@/utils/request'

export function getGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/GlobalConfig/GetGlobalConfig',
    data,
  })
}

export function editGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/GlobalConfig/EditGlobalConfig',
    data,
  })
}

export function GetMarketingPlugInTypeList(data) {
  return request({
    url: '/Lottery/V1/GlobalConfig/GetMarketingPlugInTypeList',
    data,
  })
}

export function getWecomConfig(data) {
  return request({
    url: "/Lottery/V1/GlobalConfig/GetWecomConfig",
    data,
  })
}