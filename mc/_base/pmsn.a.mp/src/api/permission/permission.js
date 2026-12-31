import { request } from "@/utils/request";

export function getSiteListApi() {
  return request({
    url: "/permission/sites",
    method: "get",
    data: null,
  });
}

export function getPermissionListApi(data) {
  return request({
    url: "/permission/permissions/structure",
    method: "post",
    data,
  });
}

export function addPermissionApi(data) {
  return request({
    url: "/permission/insert",
    method: "post",
    data,
  });
}

export function updatePermissionApi(id, data) {
  return request({
    url: "/permission/update/" + id,
    method: "post",
    data,
  });
}

export function deletePermissionApi(id) {
  return request({
    url: "/permission/delete/" + id,
    method: "post",
  });
}

export function getPermissions(data) {
  return request({
    url: "/permission/getPermissions",
    method: "post",
    data
  });
}

