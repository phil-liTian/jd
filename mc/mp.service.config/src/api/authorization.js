import { request_old } from "@/utils/request";

// 服务号授权 - 查询
export function queryServiceNoAuthList (data) {
  return request_old({
    url: "/api/opapp/weixin/mallGroupMpApp/getList",
    params: data,
    method: 'get',
  });
}

// 微信后台授权页面url
export function queryWeixinMpAuthorizePageUrl (data) {
  return request_old({
    url: "/api/opapp/weixin/mpApp/authUrl",
    params: data,
    method: "get"
  });
}

// 服务号授权 - 绑定
export function addServiceNoAuth (data) {
  return request_old({
    url: "/api/opapp/weixin/mallGroupMpApp/authorize",
    params: data
  });
}

// 服务号授权 - 解绑
export function delServiceNoAuth (data) {
  return request_old({
    url: "/api/opapp/weixin/mallGroupMpApp/unBind",
    params: data
  });
}

// 服务号授权 - 设置公众号自定义名称
export function setServiceNoAuthName (data) {
  return request_old({
    url: "/api/opapp/weixin/mallGroupMpApp/setCustomName",
    params: data
  });
}
