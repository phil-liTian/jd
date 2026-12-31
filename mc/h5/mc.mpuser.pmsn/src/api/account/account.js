import { request } from "@/utils/request";

export function getCurrentUserApi() {
  return request({
    url: "/account/get/curr",
    method: "post",
    data: null,
  });
}

export function updateUserApi(data) {
  return request({
    url: "/account/update/basic",
    method: "post",
    data,
  });
}

export function updatePwdApi(data) {
  return request({
    url: "/account/update/pwd",
    method: "post",
    data,
  });
}

export function getPasswordKey() {
  return request({
    url: "/account/getPasswordKey",
    method: "post",
  });
}

