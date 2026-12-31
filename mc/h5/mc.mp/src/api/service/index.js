import { request_pms as request } from "@/utils/request";

// 商场下拉列表
export function getMallBriList() {
  return request({
    url: "/service/getMallBriList",
    method: "post"
  });
}

// 商场列表查询
export function getMallSimList(data) {
  return request({
    url: "/service/getMallSimList",
    method: "post",
    data
  });
}


// 集团下拉列表
export function getGroupBriList() {
  return request({
    url: "/service/getGroupBriList",
    method: "post"
  });
}

// 项目下拉列表
export function getProjectBriList() {
  return request({
    url: "/service/getProjectBriList",
    method: "post"
  });
}


// 查询数据字典
export function getBasicData(data) {
  return request({
    url: "/service/getBasicData",
    method: "post",
    data
  });
}

// 查询数据字典
export function getMultipleBasicData(data) {
  return request({
    url: "/service/getMultipleBasicData",
    method: "post",
    data
  });
}

// 通过父节点id查询子节点行政区域
export function getRegionListByParent(data) {
  return request({
    url: "/service/getRegionListByParent",
    method: "post",
    data
  });
}

// 查询指定层级的行政区域
export function getRegionListByLevel(data) {
  return request({
    url: "/service/getRegionListByLevel",
    method: "post",
    data
  });
}

export function getCmsUserList(data) {
  return request({
    url: "/service/getCmsUserList",
    method: "post",
    data
  });
}

// 获取商场下拉列表
export function getMallList(data) {
  return request({
    url: '/api/pms/service/getMallBriList',
    data,
  })
}
