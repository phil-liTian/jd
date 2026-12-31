import request from '@/utils/request'
const sys_api = '/api/sysfunction'

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getSysfunctionResListApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + '/GetSysfunctionResList',
    data,
  })
}

//获取系统跳转功能组件得sysfuntionid
export function updateSysfunctionResApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + '/UpdateSysfunctionRes',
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