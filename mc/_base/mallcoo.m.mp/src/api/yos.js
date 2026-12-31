import { request_base } from '@/utils/request'

//获取APP用户最近列表
export function getRecentList(data) {
  return request_base({
    url: process.env.VUE_APP_M_API + '/api/distribution/agent/order/recentList',
    data,
  })
}

//获取C端小程序用户最近列表
export function getUserOrders(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + '/api/shopping/CustomOrder/GetUserOrders',
    data,
  })
}

//获取C端小程序用户最近列表
export function updateReceiveAddress(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + '/api/shopping/CustomOrder/UpdateReceiveAddress',
    data,
  })
}

//获取MP用户信息
export function getUserInfo(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + '/api/pmsn/account/get/curr',
    data,
  })
}

//获取MP用户信息
export function getChildren(data) {
  return request_base({
    url: process.env.VUE_APP_M_API + `/api/shopping/Region/GetChildren?parentID=${data.parentID}&type=1`,
  })
}

//获取定制酒标信息
export function getCustomizeInfo(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + `/api/shopping/CustomOrder/GetCustomizeInfo`,
    data,
  })
}

//更新定制酒标信息
export function updateCustomizeInfo(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + `/api/shopping/CustomOrder/UpdateCustomizeInfo`,
    data,
  })
}

// 获取生成的寄语图片
export function getH5Sreenshot(data) {
  return request_base({
    url: process.env.VUE_APP_M_API + `/api/dawn/puppeteer/h5screenshot`,
    data,
  })
}

// 获取图片列表
export function getWineLabel(data) {
  return request_base({
    url: process.env.VUE_APP_M_API + `/api/shopping/CustomActivity/GetWineLabel`,
    data,
    headers: {
      'Content-Type': 'text/plain;charset=UTF-8',
    },
  })
}
