import { request } from "@/utils/request";

export function getDeveloperList(data) {
  return request({
    url: "/developer/getPageList",
    method: "post",
    data
  });
}

export function getDeveloper(data) {
  return request({
    url: "/developer/getDetail",
    method: "post",
    data
  });
}

export function updateDeveloperState(data) {
  return request({
    url: "/developer/updateState",
    method: "post",
    data
  });
}

export function addDeveloper(data) {
  return request({
    url: "/developer/add",
    method: "post",
    data
  });
}

export function updateDeveloper(data) {
  return request({
    url: "/developer/update",
    method: "post",
    data
  });
}

export function getDeveloperDownList(data) {
  return request({
    url: "/developer/getEnableList",
    method: "post",
    data
  });
}
