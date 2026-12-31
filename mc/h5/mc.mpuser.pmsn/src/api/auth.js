import { request_auth } from "@/utils/request";

export function GetMenu(data) {
  return request_auth({
    url: window.MallcooApi.getMenu || "frame/get/menu",
    data,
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
