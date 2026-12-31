import { request, request_mp } from "@/utils/request";
import axios from "axios";

// 获取平台层级列表（系统第一层级，code=25）
export function getPlatformLevelListApi() {
  return request_mp({
    url: "/basicData/getList/byCode",
    method: "post",
    data: { code: "25" },
  });
}

// 获取App层级列表（系统第二层级）
export function getAppLevelListApi() {
  return request({
    url: "/menu2/app/getList",
    method: "post",
    data: {},
  });
}


export function getMenuPermissionTreeApi(data) {
  return request({
    url: "/functionPermission/getMenuPermissionTree",
    method: "get",
    data,
  });
}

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

// 查询角色已关联的权限点（编辑回显）
export function getPermissionsByRoleIdApi(roleId) {
  return request({
    url: "/functionPermission/getPermissionsByRoleId?roleId=" + roleId,
    method: "get",
    // data: { roleId },
  });
}

// 保存角色的 App/菜单/权限点关联关系
export function savePermissionApi(data) {
  return request({
    url: "/functionPermission/savePermission",
    method: "post",
    data,
  });
}
