import { request_auth, request } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url:'/pmsn/frame/get/menu2',
    data: {
      appId: data.AppID,
    },
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: window.MallcooApi.getCurr || "/pmsn/account/get/curr",
  });
}

//获取项目信息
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