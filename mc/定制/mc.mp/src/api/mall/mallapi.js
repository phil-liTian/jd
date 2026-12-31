import { request } from "@/utils/request";

export function getMallSimInfo(data) {
  return request({
    url: "/mall/getMallSimInfo",
    data,
  });
}

//包含用户类型判断
export function getMallList(data) {
  return request({
    url: "/mall/getList",
    data,
  });
}

export function getMallPageList(data) {
  return request({
    url: "/mall/getFlxList",
    data,
  });
}

export function getMallBriList(data) {
  return request({
    url: "/mall/getBriList",
    data,
  });
}

export function getMallBriListByGroupId(data) {
  return request({
    url: "/mall/getBriList/byGroupId",
    data,
  });
}

export function updateGroupId(data) {
  return request({
    url: "/mall/addMallToGroup",
    data,
  });
}

export function deleteGroupId(data) {
  return request({
    url: "/mall/deleteGroupId",
    data,
  });
}

export function getSingleMallList(data) {
  return request({
    url: "/mall/getSingleMallList",
    data,
  });
}

export function getBriListByPoolUnSigned(data) {
  return request({
    url: "/mall/getBriList/byPoolUnSigned",
    data,
  });
}

export function getCityList(data) {
  return request({
    url: "/mall/getCityList",
    data,
  });
}

// 冻结项目
export function freezeMall(data) {
  return request({
    url: "/mall/freeze",
    data,
  });
}

// 解冻项目
export function unfreezeMall(data) {
  return request({
    url: "/mall/unfreeze",
    data,
  });
}

// 新增/编辑商场
export function addMall(data) {
  return request({
    url: "/mall/addMall",
    data,
  });
}

// 通过父节点ID查询行政区域
export function getRegionList(data) {
  return request({
    url: "/region/getList/byParentId",
    data,
  });
}

// 集团下拉列表
export function getGroupBriList(data = {}) {
  return request({
    url: "/group/getBriList",
    data,
  });
}
