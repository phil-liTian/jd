import { request } from "@/utils/request";

export function getAppPageList(data) {
  return request({
    url: "/open/app/getPageList",
    method: "post",
    data
  });
}

export function getApp(data) {
  return request({
    url: "/open/app/getDetail",
    method: "post",
    data
  });
}

export function resetAppKeys(data) {
  return request({
    url: "/open/app/updateAppKeys",
    method: "post",
    data
  });
}

export function updateAppState(data) {
  return request({
    url: "/open/app/updateState",
    method: "post",
    data
  });
}

export function addApp(data) {
  return request({
    url: "/open/app/add",
    method: "post",
    data
  });
}

export function updateApp(data) {
  return request({
    url: "/open/app/update",
    method: "post",
    data
  });
}

export function addAppNotify(data) {
  return request({
    url: "/open/app/notify/add",
    method: "post",
    data
  });
}

export function updateAppNotify(data) {
  return request({
    url: "/open/app/notify/update",
    method: "post",
    data
  });
}

export function updateAppNotifyStatus(data) {
  return request({
    url: "/open/app/notify/updateState",
    method: "post",
    data
  });
}

export function deleteAppNotify(data) {
  return request({
    url: "/open/app/notify/delete",
    method: "post",
    data
  });
}

export function checkUrl(data) {
  return request({
    url: "/open/app/notify/checkUrl",
    method: "post",
    data
  });
}

export function getNotifyList(params) {
  return request({
    url: "/open/app/notify/getNotifyList",
    method: "get",
    params
  });
}
