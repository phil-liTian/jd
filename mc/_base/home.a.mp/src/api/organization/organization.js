import {request_pmsn} from "@/utils/request";

export function getGroups() {
  return request_pmsn({
    url: "/organization/group/list",
    method: "get",
  });
}

export function getProjects(id) {
  return request_pmsn({
    url: "/organization/project/list/" + id,
    method: "get",
  });
}

export function getProjectsTreeByProjectId(id) {
  return request_pmsn({
    url: "/organization/project/listTree/" + id,
    method: "get",
  });
}

export function getByKeyword(data) {
  return request_pmsn({
    url: "/organization/project/search",
    method: "post",
    data,
  });
}

export function getAllProjectsByProjectId(id, data) {
  return request_pmsn({
    url: "/organization/project/listAll/" + id,
    method: "post",
    data,
  });
}

export function getAllByProjectId(id) {
  return request_pmsn({
    url: "/organization/project/childList/"+id,
    method: "get",
  });
}

export function getProjectByGroupIds(data) {
  return request_pmsn({
    url: "/organization/project/getProjectByGroupIds",
    method: "post",
    data,
  });
}

export function insertProject(data) {
  return request_pmsn({
    url: "/organization/project/insert",
    method: "post",
    data,
  });
}

export function updateProject(id, data) {
  return request_pmsn({
    url: "/organization/project/update/" + id,
    method: "post",
    data,
  });
}

export function deleteProject(id) {
  return request_pmsn({
    url: "/organization/project/delete/" + id,
    method: "post",
  });
}

export function getProjectByCity() {
  return request_pmsn({
    url: "/organization/project/getByCity",
    method: "get",
  });
}