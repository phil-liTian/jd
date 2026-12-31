import { request } from "@/utils/request";
// 创建开户二维码导出任务
export function exportOpenUserApi(url) {
  return request({
    url,
    method: "get",
    data: {},
  });
}

// 用户列表接口
export function getlistApi(data) {
  return request({
    url: "account/get/list",
    method: "post",
    data,
  });
}
// 商场查询
export function getCurrentMallApi() {
  return request({
    url: "platform/mall/current",
    method: "post",
  });
}
// 商户搜索接口
export function searchShopApi(data) {
  return request({
    url: "platform/shop/getByMallIds",
    method: "post",
    data,
  });
}
// 用户类型接口
export function getUserTypesApi(data) {
  return request({
    url: "account/get/usertypes",
    method: "post",
    data,
  });
}
// 更新状态接口
export function updateStatus(data) {
  return request({
    url: "account/update/status",
    method: "post",
    data,
  });
}
// 删除接口
export function deleteUser(data) {
  return request({
    url: "account/delete/",
    method: "post",
    data,
  });
}
// 令牌解绑
export function unbindAuthKey (data) {
  return request({
    url: '/account/unbindauthkey',
    method: 'post',
    data,
  })
}
