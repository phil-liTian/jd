import { request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: "/api/auth/Frame/Menu/GetMenu",
    data,
  });
}

export function GetBasic(data) {
  return request_auth({
    url: "/api/auth/Frame/Basic/GetBasic",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: "/api/auth/User/Basic/GetPermission",
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: "/api/auth/User/Basic/GetCurrentUser",
  });
}
