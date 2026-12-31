import { request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: "frame/get/menu2",
    data: {
      appId: data.AppID,
    },
  });
}

export function GetBasic(data) {
  return request_auth({
    url: "frame/get/basic",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: "frame/user/get/permission",
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: "account/get/curr",
  });
}
