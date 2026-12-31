import { request } from "@/utils/request";

export function getAuthorityList(data) {
  return request({
    url: "/open/authority/getList",
    method: "post",
    data
  });
}

export function addAuthority(data) {
  return request({
    url: "/open/authority/add",
    method: "post",
    data
  });
}

export function updateAuthority(data) {
  return request({
    url: "/open/authority/update",
    method: "post",
    data
  });
}

export function deleteAuthority(data) {
  return request({
    url: "/open/authority/delete",
    method: "post",
    data
  });
}

export function getAuthorityClassifyList(data) {
  return request({
    url: "/open/authorityClassify/getDownList",
    method: "post",
    data
  });
}

export function addAuthorityClassify(data) {
  return request({
    url: "/open/authorityClassify/add",
    method: "post",
    data
  });
}

export function updateAuthorityClassify(data) {
  return request({
    url: "/open/authorityClassify/update",
    method: "post",
    data
  });
}

export function deleteAuthorityClassify(data) {
  return request({
    url: "/open/authorityClassify/delete",
    method: "post",
    data
  });
}
