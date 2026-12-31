import { request } from "@/utils/request";

export function getList(data) {
  return request({
    url: "/open/apiconfig/getList",
    method:"post",
    data
  });
}

export function getApiConfig(data) {
  return request({
    url: "/open/apiconfig/getApiConfig",
    method:"post",
    data
  });
}

export function updateApiConfig(data) {
  return request({
    url: "/open/apiconfig/updateApiConfig",
    method:"post",
    data
  });
}

export function updateSimApiConfig(data) {
  return request({
    url: "/open/apiconfig/updateSimApiConfig",
    method:"post",
    data
  });
}

export function updatePublishStatus(data) {
  return request({
    url: "/open/apiconfig/updatePublishStatus",
    method:"post",
    data
  });
}

export function addApiConfig(data) {
  return request({
    url: "/open/apiconfig/addApiConfig",
    method:"post",
    data
  });
}

export function deleteApiConfig(data) {
  return request({
    url: "/open/apiconfig/deleteApiConfig",
    method:"post",
    data
  });
}

export function importApiConfig(data) {
  return request({
    url: "/open/apiconfig/importApiConfig",
    method:"post",
    data
  });
}

export function generateMarkdownDoc(data) {
  return request({
    url: "/open/apiconfig/generateMarkdownDoc",
    method:"post",
    data
  });
}

export function debugApiConfig(data) {
  return request({
    url: "/open/apiconfig/debugApiConfig",
    method:"post",
    data
  });
}

export function getDiffVersionApiList(data) {
  return request({
    url: "/open/apiconfig/getDiffVersionApiList",
    method:"post",
    data
  });
}
