import { request } from "@/utils/request";

export function getGroups() {
  return request({
    url: "organization/group/list",
    method: "get",
  });
}

export function getProjects(id) {
  return request({
    url: "organization/project/list/" + id,
    method: "get",
  });
}

export function getProjectsTreeByProjectId(id) {
  return request({
    url: "organization/project/listTree/" + id,
    method: "get",
  });
}

export function getByKeyword(data) {
  return request({
    url: "organization/project/search",
    method: "post",
    data,
  });
}

export function getAllProjectsByProjectId(id, data) {
  return request({
    url: "organization/project/listAll/" + id,
    method: "post",
    data,
  });
}

export function getAllByProjectId(id) {
  return request({
    url: "organization/project/childList/"+id,
    method: "get",
  });
}

export function getProjectByGroupIds(data) {
  return request({
    url: "organization/project/getProjectByGroupIds",
    method: "post",
    data,
  });
}

export function insertProject(data) {
  return request({
    url: "organization/project/insert",
    method: "post",
    data,
  });
}

export function updateProject(id, data) {
  return request({
    url: "organization/project/update/" + id,
    method: "post",
    data,
  });
}

export function deleteProject(id) {
  return request({
    url: "organization/project/delete/" + id,
    method: "post",
  });
}

export function getProjectByCity() {
  return request_pmsn({
    url: "organization/project/getByCity",
    method: "get",
  });
}

// 查询集团列表
export function getInnerGroupList(userId) {
  var url = "organization/group/innerList/";
  if (userId) {
    url = url + "?userId=" + userId;
  }
  return request({
    url: url,
    method: "get",
  });
}
// 根据集团ID查询集团下属项目
export function getInnerGroupProjectList(id, userId) {
  var url = "organization/project/innerList/" + id;
  if (userId) {
    url = url + "?userId=" + userId;
  }
  return request({
    url: url,
    method: "get",
  });
}
// 查询单项目
export function getSingleProjectList(userId) {
  var url = "organization/project/getByCity";
  if (userId) {
    url = url + "?userId=" + userId;
  }
  return request({
    url: url,
    method: "get",
  });
}

// id列表查询项目
export function getOrgListByIds(ids) {
  return request({
    url: "organization/getByIds",
    method: "post",
    data: { orgIds: ids }
  });
}

// 查询项目列表
export function getProjectByIds(ids) {
  return request({
    url: "platform/mall/getByIds",
    method: "post",
    data: { mallIds: ids }
  });
}
