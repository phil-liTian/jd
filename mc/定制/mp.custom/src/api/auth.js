import { request_auth } from "@/utils/request";

const baseUrl = process.env.VUE_APP_Auth
export function GetMenu(data) {
  return request_auth({
    url: baseUrl + '/Frame/Menu/GetMenu',
    data,
  })
}

export function GetBasic(data) {
  return request_auth({
    url: baseUrl + '/Frame/Basic/GetBasic',
    data,
  })
}

export function GetPermission(data) {
  return request_auth({
    url: baseUrl + '/User/Basic/GetPermission',
    data,
  })
}


//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: baseUrl + '/User/Basic/GetCurrentUser',
  })
}
