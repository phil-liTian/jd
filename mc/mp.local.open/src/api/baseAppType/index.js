import { request } from "@/utils/request";

export function getBaseAppTypeList(data) {
  return request({
    url: "/open/baseAppType/getPageList",
    method: "post",
    data
  });
}

export function getBaseAppType(data) {
  return request({
    url: "/open/baseAppType/getDetail",
    method: "post",
    data
  });
}

export function updateBaseAppTypeState(data) {
  return request({
    url: "/open/baseAppType/updateState",
    method: "post",
    data
  });
}

export function addBaseAppType(data) {
  return request({
    url: "/open/baseAppType/add",
    method: "post",
    data
  });
}

export function updateBaseAppType(data) {
  return request({
    url: "/open/baseAppType/update",
    method: "post",
    data
  });
}

export function getEnableBaseAppTypeList(data) {
  return request({
    url: "/open/baseAppType/getEnableList",
    method: "post",
    data
  });
}
