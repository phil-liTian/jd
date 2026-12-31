import request from '@/utils/request'
import config from '@/utils/config'
import Qs from 'qs'
const sys_api = '/api'

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getSysfunctionResListApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + '/mp/Sysfunction/GetSysfunctionResList',
    data,
  })
}

//获取系统跳转功能组件得sysfuntionid
export function updateSysfunctionResApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + '/mp/Sysfunction/UpdateSysfunctionRes',
    data,
  })
}

// -----------------------------------------------------------

// 消息中心2.0
const msg2_api = '/api/msg2'
//获取小程序
export function getMiniAppListApi(data: any): Promise<unknown> {
  return request({
    url: msg2_api + '/channel/getMiniAppList',
    data,
  })
}

// -----------------------------------------------------------

// 业务二维码扫码环境
const liteapp_api = config.liteapp

// 获取项目小程序
export function getLiteAppsApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/WxMiniAppApi/GetLiteAppMalls',
    headers: {
      'Content-Type': '',
    },
    params: data,
  })
}

// 获取集团下所有项目的小程序
export function getGroupLiteAppsApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/WxMiniAppApi/GetLiteAppMalls',
    params: data,
  })
}

// 获取项目层业务数据
export function getBusinessMiniAppDataApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/ComponentApi/GetBusinessMiniAppData',
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded;charset=utf-8',
    },
    data: Qs.stringify(data, { arrayFormat: 'brackets' }),
  })
}

// 获取集团层业务数据
export function getBusinessMiniAppDataListApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/ComponentApi/GetBusinessMiniAppData',
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded;charset=utf-8',
    },
    data: Qs.stringify(data, { arrayFormat: 'brackets' }),
  })
}

//保存项目层通用码设置
export function saveCommonCodeSetApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/ComponentApi/SaveBusinessMiniAppData',
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded;charset=utf-8',
    },
    data: Qs.stringify(data, { arrayFormat: 'indices' }),
  })
}

//保存集团层通用码设置
export function saveCommonCodeSetListApi(data: any): Promise<unknown> {
  return request({
    url: liteapp_api + '/api/ComponentApi/SaveBusinessMiniAppDataList',
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded;charset=utf-8',
    },
    data: Qs.stringify(data, { arrayFormat: 'indices' }),
  })
}