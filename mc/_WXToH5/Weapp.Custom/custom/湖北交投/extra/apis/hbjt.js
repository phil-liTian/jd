import {  hbci } from './apiConfig'
import instance from './instance'
export const getDistrictList = data => instance(`${hbci}/lbs/district/list`, data, false,  {
  noShowLoading: true,
})
export const getAreaPage = data => instance(`${hbci}/area/getAreaPage`, data, false,  {
  noShowLoading: true,
})
export const queryWeather = data => instance(`${hbci}/lbs/weather/query`, data, true,  {
  noShowLoading: true,
})
export const getHomePageRealTimeTrafficList = data => instance(`${hbci}/realTimeTraffic/getHomePageRealTimeTrafficList`, data, false,  {
  noShowLoading: true,
})

export const location = data => instance(`${hbci}/lbs/map/location`, data, true,  {
  noShowLoading: true,
})
export const getTrafficList = data => instance(`${hbci}/realTimeTraffic/getTrafficList`, data, false)

export const getTrafficListCount = data => instance(`${hbci}/realTimeTraffic/getTrafficListCount`, data, false, {
  noShowLoading: true,
})
// 获取商户列表
export const requestPostShopList = data => instance(`${hbci}/shop/getByServiceId`, data, false, {
  noShowLoading: true,
  noShowError: true,
})

// 获取地点详情
export const requestGetDetail = data => instance(`${hbci}/area/getDetail`, data, false, {
  noShowLoading: true,
})

// 获取加油站信息
export const requestPostPartnerInfo = data => instance(`${hbci}/area/queryPartnerStationInfo`, data, false, {
  noShowLoading: true,
  noShowError: true,
})

//获取充电站信息
export const requestPostStationsInfo = data => instance(`${hbci}/area/getStationsInfoPage`, data, false, {
  noShowLoading: true,
})
//获取反向服务区地点详情
export const requestPostSwitchArea = data => instance(`${hbci}/area/switchArea`, data, false, {
  noShowLoading: true,
})


// 获取景区详情
export const getScenicpotsDetail = data => instance(`${hbci}/area/getDetail`, data, false, {
  noShowLoading: true,
})
