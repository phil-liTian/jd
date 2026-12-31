import { request } from "@/utils/request";

//组织架构管理
export function getGroupManage(data) {
  return request({
    url: "/projects/getMallListByQuery",
    method: "post",
    data
  });
}


//获取项目列表
export function getProjects(data) {
  return request({
    url: "/projects/page",
    data,
  });
}

//创建项目
export function addProject(data) {
  return request({
    url: "/project/insert",
    data,
  });
}

//获取项目详情信息
export function getProjectDetail(params) {
  return request({
    url: "/project/wrap",
    params,
    method: "get",
  });
}

//获取集团下拉数据
export function getGroupList(params) {
  return request({
    url: "/organize/all",
    params,
    method: "get",
  });
}

//获取省市区
export function getCity(params) {
  return request({
    url: "/regions/byparentid",
    params,
    method: "get",
  });
}

//查询指定层级的行政区域
export function getDepCity(params) {
  return request({
    url: "/regions/bydepth",
    params,
    method: "get",
  });
}

//编辑更新项目
export function updateProject(data) {
  return request({
    url: "/project/baseupdate",
    data,
  });
}

//获取集团下的业务池
export function getGroupPool(params) {
  return request({
    url: "/businesspools/base/group",
    params,
    method: "get",
  });
}

//获取集团下的项目列表（注册来源项目）
export function getGroupProjects(params) {
  return request({
    url: "/project/baselist/bygroup",
    params,
    method: "get",
  });
}

// 获取所有的国际手机号code
export function getAllInterMobileCodeList(params) {
  return request({
    url: "/interMobileCode/getAll",
    params,
    method: "get",
  });
}
