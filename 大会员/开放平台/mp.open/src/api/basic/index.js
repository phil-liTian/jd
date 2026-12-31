import { request } from "@/utils/request";

// 查询基础数据字典
export function getBasicList(data) {
  return request({
    url: "/basicData/getBasicDataList",
    method:"post",
    data
  });
}

// 更新
export function updateBasicData(data) {
  return request({
    url: "/basicData/updateBasicData",
    method:"post",
    data
  });
}

// 启用/禁用
export function updateBasicDataStatus(data) {
  return request({
    url: "/basicData/updateBasicDataStatus",
    method:"post",
    data
  });
}

// 新增
export function addBasicData(data) {
  return request({
    url: "/basicData/addBasicData",
    method:"post",
    data
  });
}

// 删除
export function deleteBasicData(data) {
  return request({
    url: "/basicData/deleteBasicData",
    method:"post",
    data
  });
}

// 查询业务类别下拉列表
export function getBizList(data) {
  return request({
    url: "/basicData/getBizList",
    method:"post",
    data
  });
}

// 查询多个基础数据字典下拉列表
export function getMutilBasicDataList(data) {
  return request({
    url: "/basicData/getMutilBasicDataList",
    method:"post",
    data
  });
}