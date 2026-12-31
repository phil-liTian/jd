import request_auth from '../utils/request.js';
import store from '../store/index.js';

// 获取菜单
export function GetMenu (data) {
  return request_auth({
    url: "/api/pmsn/frame/get/menu2",
    data,
  });
}

export function GetPermission(data) {
  const { VUE_APP_BASE_API } = store.getters;
  return request_auth({
    url: `${VUE_APP_BASE_API}/pmsn/frame/user/get/permission`,
    data,
  });
}

//获取用户信息
export function GetUserInfo() {
  return request_auth({
    url: `/api/pmsn/account/get/curr`,
  });
}

// 商场信息
export function GetBasic(data) {
  return request_auth({
    url: "/api/pmsn/frame/get/basic",
    data,
  });
}


