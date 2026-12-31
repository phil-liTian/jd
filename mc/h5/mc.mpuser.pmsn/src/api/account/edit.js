import { request } from "@/utils/request";

// 查询编辑用户
export function getUserApi(data) {
  return request({
    url: "account/get",
    method: "post",
    data
  });
}

// 查询当前用户有权的用户类型接口
export function getUserTypesApi() {
  return request({
    url: "account/get/usertypes/option",
    method: "post",
  });
}

// 商场查询接口
export function getMallApi() {
  return request({
    url: "platform/mall/current",
    method: "post"
  });
}
// 商户搜索接口
export function getShopApi(data) {
  return request({
    url: "platform/shop/getByMallIds",
    method: "post",
    data,
  });
}
// 角色加载接口
export function loaddingRoleApi(data) {
  return request({
    url: "account/role/loading",
    method: "post",
    data,
  });
}
// 用户新增接口
export function addApi(data) {
  return request({
    url: "account/add",
    method: "post",
    data,
  });
}
// 用户修改接口
export function updateApi(data) {
  return request({
    url: "account/update",
    method: "post",
    data,
  });
}
// 批量开户接口
export function batchAddApi(data) {
  return request({
    url: "account/add/batch",
    method: "post",
    data,
  });
}
// 隐私字段接口
export function getSensitiveFieldList(data) {
  return request({
    url: "/account/getSensitiveFieldList",
    method: "post",
    data,
  });
}
