import request_auth from "@/utils/request_auth.js";
import config from "@/utils/config.js";

export function GetMenu(data) {
  console.log('GetMenu API called with data:', data);
  return request_auth({
    url: config.getMenu,
    method: 'post',
    data,
  }).then(response => {
    console.log('GetMenu API raw response:', response);
    return response;
  });
}

export function GetBasic(data) {
  return request_auth({
    url: config.getBasic,
    method: 'post',
    data,
  });
}

export function GetPermission(data) {
  return request_auth({
    url: config.getPermission,
    method: 'post',
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: config.getCurr,
    method: 'post',
  });
}
