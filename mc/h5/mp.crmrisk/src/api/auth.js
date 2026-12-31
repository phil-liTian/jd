import { request_auth, request } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: window.MallcooApi.getMenu || '/pmsn/frame/get/menu',
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: window.MallcooApi.getCurr || "/pmsn/account/get/curr",
  });
}

//获取商场信息
export function GetBasic(data) {
  return request_auth({
    url: "/pmsn/frame/get/basic",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: window.MallcooApi.getPermission || "/pmsn/frame/user/get/permission",
    data,
  });
}