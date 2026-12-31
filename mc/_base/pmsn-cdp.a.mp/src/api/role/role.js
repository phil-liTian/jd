import { request } from "@/utils/request";

export function getSiteListApi() {
  return request({
    url: "/permission/sites",
    method: "get",
    data: null,
  });
}

export function getRoleListApi(data) {
  return request({
    url: "/role/list",
    method: "post",
    data,
  });
}

export function getRoleApi(id) {
  return request({
    url: "/role/" + id,
    method: "get",
  });
}

export function deleteRoleApi(id) {
  return request({
    url: "/role/delete/" + id,
    method: "post",
  });
}

export function insertRoleApi(data) {
  return request({
    url: "/role/insert",
    method: "post",
    data
  });
}

export function updateRoleApi(id, data) {
  return request({
    url: "/role/update/" + id,
    method: "post",
    data
  });
}
