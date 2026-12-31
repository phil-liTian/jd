import { request_base } from "@/utils/request"

// 获取小票识别内容
export function getReceiptIdentifyContent(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/getReceiptIdentifyContent",
    data,
  })
}

// 获取配置检查结果
export function getCheckResult(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/getCheckResult",
    data,
  })
}

// 获取配置检查结果
export function getMallCheckResult(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/getMallCheckResult",
    data,
  })
}

// 拍照识别
export function photoIdentify(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/photoIdentify",
    data,
  })
}

// 一键复检
export function oneClickRecheck(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/oneClickRecheck",
    data,
  })
}

// 编辑商户识别配置
export function updateShopConfig(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/updateShopConfig",
    data,
  })
}

// 获取商户列表
export function getConfigList(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/getList",
    data,
  })
}

// 获取商场配置
export function getMallConfig(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/mallConfig/getMallConfig",
    data,
  })
}

// 获取商户配置详情信息
export function getByShopId(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/getByShopId",
    data,
  })
}

// 获取待配置数量
export function getUnCheckShopQuantity(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/getUnCheckShopQuantity",
    data,
  })
}

// 重置商户配置
export function resetMgShopConfig(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/resetMgShopConfig",
    data,
  })
}

// // 获取商户列表
// export function getPageList(data) {
//   return request_base({
//     url: process.env.VUE_APP_MP_API + '/api/home/shop/getPageList',
//     data,
//   })
// }

// 获取图片旋转角度
export function getPhotoRotateAngle(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/identify/getPhotoRotateAngle",
    data,
  })
}

export function getOperateRecords(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/getOperateRecords",
    data,
  })
}

export function updateOperateRecords(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/updateOperateRecords",
    data,
  })
}

// 编辑、删除多票样数据
export function updateMultipleTicketConfig(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/updateMultipleTicketConfig",
    data,
  })
}

// 获取多票样配置详情
export function getMultipleTicketConfig(data) {
  return request_base({
    url: process.env.VUE_APP_MP_API + "/api/photobonus/mg/shopConfig/getMultipleTicketConfig",
    data,
  })
}
