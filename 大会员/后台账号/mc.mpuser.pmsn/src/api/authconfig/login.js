import { request } from "@/utils/request";

export function getPageListApi(data) {
  return request({
    url: "/authConfig/authconfigs",
    method: "post",
    data,
  });
}

export function getMallListApi() {
  return request({
    url: "/platform/mall/current",
    method: "post",
  });
}

export function getGroupListApi() {
  return request({
    url: "/platform/group/current",
    method: "post",
  });
}

export function insertAuthConfigApi(data) {
  return request({
    url: "/authConfig/insertAuthConfig",
    method: "post",
    data,
  });
}

export function updateAuthConfigApi(data, id) {
  return request({
    url: "/authConfig/updateAuthConfig/" + id,
    method: "post",
    data,
  });
}

export function getAuthConfigApi(id) {
  return request({
    url: "/authConfig/authConfig/" + id,
    method: "get",
    data: null,
  });
}

