import { request } from "@/utils/request";

export function getAppTypeList(data) {
  return request({
    url: "/open/appType/getPageList",
    method: "post",
    data
  });
}

export function getAppType(data) {
  return request({
    url: "/open/appType/getDetail",
    method: "post",
    data
  });
}

export function updateAppTypeState(data) {
  return request({
    url: "/open/appType/updateState",
    method: "post",
    data
  });
}

export function addAppType(data) {
  return request({
    url: "/open/appType/add",
    method: "post",
    data
  });
}

export function updateAppType(data) {
  return request({
    url: "/open/appType/update",
    method: "post",
    data
  });
}

export function getAppTypeListByDevId(data) {
  return request({
    url: "/open/appType/getAppTypeListByDevId",
    method: "post",
    data
  });
}