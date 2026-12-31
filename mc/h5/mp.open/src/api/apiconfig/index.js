import { request } from "@/utils/request";

export function getList(data) {
  return request({
    url: "/apiconfig/getList",
    method:"post",
    data
  });
}

export function getApiConfig(data) {
  return request({
    url: "/apiconfig/getApiConfig",
    method:"post",
    data
  });
}

export function updateApiConfig(data) {
  return request({
    url: "/apiconfig/updateApiConfig",
    method:"post",
    data
  });
}

export function updateSimApiConfig(data) {
  return request({
    url: "/apiconfig/updateSimApiConfig",
    method:"post",
    data
  });
}

export function updatePublishStatus(data) {
  return request({
    url: "/apiconfig/updatePublishStatus",
    method:"post",
    data
  });
}

export function addApiConfig(data) {
  return request({
    url: "/apiconfig/addApiConfig",
    method:"post",
    data
  });
}

export function deleteApiConfig(data) {
  return request({
    url: "/apiconfig/deleteApiConfig",
    method:"post",
    data
  });
}

export function importApiConfig(data) {
  return request({
    url: "/apiconfig/importApiConfig",
    method:"post",
    data
  });
}

export function generateMarkdownDoc(data) {
  return request({
    url: "/apiconfig/generateMarkdownDoc",
    method:"post",
    data
  });
}

export function debugApiConfig(data) {
  return request({
    url: "/apiconfig/debugApiConfig",
    method:"post",
    data
  });
}

export function getDiffVersionApiList(data) {
  return request({
    url: "/apiconfig/getDiffVersionApiList",
    method:"post",
    data
  });
}
