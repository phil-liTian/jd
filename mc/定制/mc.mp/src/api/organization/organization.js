import {request} from "@/utils/request";

// ==================== 新版组织架构树接口（懒加载） ====================

// 组织架构树根节点（集团列表）
export function getOrgTreeRoot(groupId) {
  return request({
    url: "/organization/tree/root",
    method: "get",
    params: groupId ? { groupId } : undefined,
  });
}

// 组织架构树子节点（懒加载展开）：集团→分组+项目；分组→项目；项目→商户
export function getOrgTreeChildren(nodeId) {
  return request({
    url: "/organization/tree/children/" + nodeId,
    method: "get",
  });
}

// 移动组织节点：{ id: 源节点ID, targetId: 目标节点ID }
export function moveOrgNode(data) {
  return request({
    url: "/organization/move",
    method: "post",
    data,
  });
}

// ==================== 旧版接口（兼容保留） ====================

export function getGroups() {
  return request({
    url: "/organization/group/list",
    method: "get",
  });
}

export function getProjects(id) {
  return request({
    url: "/organization/project/list/" + id,
    method: "get",
  });
}

export function getProjectsTreeByProjectId(id) {
  return request({
    url: "/organization/project/listTree/" + id,
    method: "get",
  });
}

export function getByKeyword(data) {
  return request({
    url: "/organization/project/search",
    method: "post",
    data,
  });
}

export function getAllProjectsByProjectId(id, data) {
  return request({
    url: "/organization/project/listAll/" + id,
    method: "post",
    data,
  });
}

export function getAllByProjectId(id) {
  return request({
    url: "/organization/project/list/" + id,
    method: "get",
  });
}

export function getProjectByGroupIds(data) {
  return request({
    url: "/organization/project/getProjectByGroupIds",
    method: "post",
    data,
  });
}

export function insertProject(data) {
  return request({
    url: "/organization/project/insert",
    method: "post",
    data,
  });
}

export function updateProject(id, data) {
  return request({
    url: "/organization/project/update/" + id,
    method: "post",
    data,
  });
}

export function deleteProject(id) {
  return request({
    url: "/organization/project/delete/" + id,
    method: "post",
  });
}

export function getProjectByCity() {
  return request({
    url: "/organization/project/getByCity",
    method: "get",
  });
}
