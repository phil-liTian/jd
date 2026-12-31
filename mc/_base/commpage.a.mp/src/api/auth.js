import { request_sys as request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: "/api/auth/Frame/Menu/GetMenu",
    data,
  });
}

export function GetBasic(data) {
  return request_auth({
    url: "/api/pmsn/frame/get/basic",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: "/api/pmsn/frame/user/get/permission",
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: "api//api/pmsn/account/get/curr",
  });
}
