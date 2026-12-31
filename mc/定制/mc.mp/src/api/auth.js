import { request_auth } from "@/utils/request";
const apiurl = "/api/pmsn"


export function GetMenu(data) {
  return request_auth({
    url: apiurl + "/frame/get/menu2",
    data
  });
}


export function GetBasic(data) {
  return request_auth({
    url: apiurl + "/frame/get/basic",
    data
  });
}

export function GetPermission(data) {
  return request_auth({
    url: apiurl + "/frame/user/get/permission",
    data
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: apiurl + "/account/get/curr"
  });
}

export function getGroups() {
  return request_auth({
    url: apiurl + "/organization/group/list"
  });
}
