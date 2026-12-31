import { request } from "@/utils/request";
// 分页查询第三方用户列表
export function getlistApi(data) {
  return request({
    url: "/thirdUser/getPageList",
    method: "post",
    data,
  });
}
export function getPartyUserApi(data) {
  return request({
    url: "third-party-user/detail",
    method: "get",
    params: data,
  });
}
// 查询第三方用户详情（激活账号表单预填）
export function getDetailApi(data) {
  return request({
    url: "/thirdUser/getDetail",
    method: "post",
    data,
  });
}
// 回写第三方用户已激活状态
export function activateApi(data) {
  return request({
    url: "/thirdUser/activate",
    method: "post",
    data,
  });
}
// 激活第三方账号（建账号 + 回写激活状态，独立鉴权 ThirdUserActivate）
export function activateAccountApi(data) {
  return request({
    url: "/thirdUser/activateAccount",
    method: "post",
    data,
  });
}
