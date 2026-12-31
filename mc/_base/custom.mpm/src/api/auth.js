import { request_auth } from "@/utils/request";
// import config from "@/utils/config";

const baseUrl = '/api/pmsn'
export function GetMenu(data) {
  return request_auth({
    url: baseUrl + '/frame/get/menu2',
    data: {
      appId: data.AppID,
    },
  })
}

export function GetBasic(data) {
  return request_auth({
    url: baseUrl + '/frame/get/basic',
    data,
  })
}

export function GetPermission(data) {
  return request_auth({
    url: baseUrl + '/frame/user/get/permission',
    data,
  })
}


//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: baseUrl + '/account/get/curr',
  })
}
