import { request } from "@/utils/request";

export function getOpenRolePageList(data) {
  return request({
    url: "/open/openRole/getPageList",
    method: "post",
    data
  });
}

export function getOpenRoleEnableList(data) {
  return request({
    url: "/open/openRole/getEnableList",
    method: "post",
    data
  });
}

export function getDeveloperRoleList(data) {
  return request({
    url: "/open/openRole/getDeveloperRoleList",
    method: "post",
    data
  });
}

export function addOpenRole(data) {
  return request({
    url: "/open/openRole/add",
    method: "post",
    data
  });
}

export function updateOpenRole(data) {
  return request({
    url: "/open/openRole/update",
    method: "post",
    data
  });
}

export function getOpenRoleDetail(data) {
  return request({
    url: "/open/openRole/getDetail",
    method: "post",
    data
  });
}

export function updateOpenRoleRank(data) {
  return request({
    url: "/open/openRole/updateRank",
    method: "post",
    data
  });
}

export function updateOpenRoleState(data) {
  return request({
    url: "/open/openRole/updateState",
    method: "post",
    data
  });
}