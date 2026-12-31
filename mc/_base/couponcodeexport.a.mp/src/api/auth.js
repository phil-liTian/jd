import { request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: "/pmsn/frame/get/menu2",
    data: {
      appId: data.AppID,
    },
  });
}

export function GetBasic(data) {
  return request_auth({
    url: "/pmsn/frame/get/basic",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: "/pmsn/frame/user/get/permission",
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: "/pmsn/account/get/curr",
  });
}
