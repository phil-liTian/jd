import request_auth from "./request";

// 查询可切换账号列表（取当前登录用户手机号下所有账号）
export function GetAccountsByMobile () {
  return request_auth({
    url: '/api/pmsn/account/get/accounts/by-mobile',
  })
}

// 执行账号切换
export function SwitchAccount (data) {
  return request_auth({
    url: '/api/pmsn/account/switch',
    data,
  })
}

export function GetMenu (data) {
  return request_auth({
    url: "/api/pmsn/frame/get/menu2",
    data,
  });
}

export function GetBasic (data) {
  return request_auth({
    url: "/api/pmsn/frame/get/basic",
    data,
  });
}

export function GetPermission (data) {
  return request_auth({
    url: "/api/pmsn/frame/user/get/permission",
    data,
  });
}

//获取用户信息
export function GetUserInfo () {
  return request_auth({
    url: "/api/pmsn/account/get/curr",
  });
}