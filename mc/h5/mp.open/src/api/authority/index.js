import { request } from "@/utils/request";

export function getAuthorityList(data) {
  return request({
    url: "/authority/getList",
    method: "post",
    data
  });
}

export function addAuthority(data) {
  return request({
    url: "/authority/add",
    method: "post",
    data
  });
}

export function updateAuthority(data) {
  return request({
    url: "/authority/update",
    method: "post",
    data
  });
}

export function deleteAuthority(data) {
  return request({
    url: "/authority/delete",
    method: "post",
    data
  });
}

export function getAuthorityClassifyList(data) {
  return request({
    url: "/authorityClassify/getDownList",
    method: "post",
    data
  });
}

export function addAuthorityClassify(data) {
  return request({
    url: "/authorityClassify/add",
    method: "post",
    data
  });
}

export function updateAuthorityClassify(data) {
  return request({
    url: "/authorityClassify/update",
    method: "post",
    data
  });
}

export function deleteAuthorityClassify(data) {
  return request({
    url: "/authorityClassify/delete",
    method: "post",
    data
  });
}
