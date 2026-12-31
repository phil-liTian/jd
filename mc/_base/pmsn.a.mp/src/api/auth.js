import { request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: "frame/get/menu2",
    data: {
      appId: data.AppID,
    },
  });
}

export function getCurrentUser(data) {
  return request_auth({
    url: window.MallcooApi.getCurr || "account/get/curr",
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: window.MallcooApi.getPermission || "frame/user/get/permission",
    data,
  });
}

export function GetAuthIndex(params) {
  return request_auth({
    url: "auth/index",
    method: "get",
    params,
  });
}