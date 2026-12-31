import { request } from "@/utils/request";

export function getDeveloperList(data) {
  return request({
    url: "/open/developer/getPageList",
    method: "post",
    data
  });
}

export function getDeveloper(data) {
  return request({
    url: "/open/developer/getDetail",
    method: "post",
    data
  });
}

export function updateDeveloperState(data) {
  return request({
    url: "/open/developer/updateState",
    method: "post",
    data
  });
}

export function addDeveloper(data) {
  return request({
    url: "/open/developer/add",
    method: "post",
    data
  });
}

export function updateDeveloper(data) {
  return request({
    url: "/open/developer/update",
    method: "post",
    data
  });
}

export function getDeveloperDownList(data) {
  return request({
    url: "/open/developer/getEnableList",
    method: "post",
    data
  });
}
