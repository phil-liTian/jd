import { request } from "@/utils/request";

// 根据code查询基础数据字典
export function getBasicListByCode(data) {
  return request({
    url: "/basicData/getList/byCode",
    method: "post",
    data
  });
}

// 查询基础数据字典
export function getBasicList() {
  return request({
    url: "/basicData/getBasicDataList",
    method: "get"
  });
}

// 更新
export function updateBasicData(data) {
  return request({
    url: "/basicData/updateBasicData",
    method: "post",
    data
  });
}

// 新增
export function addBasicData(data) {
  return request({
    url: "/basicData/addBasicData",
    method: "post",
    data
  });
}

// 删除
export function deleteBasicData(data) {
  return request({
    url: "/basicData/deleteBasicData",
    method: "post",
    data
  });
}

// 查询code最大值
export function getMaxCode(params) {
  return request({
    url: "/basicData/getMaxCode",
    method: "get",
    params
  });
}

// 保存排序
export function updateSort(data) {
  return request({
    url: "/basicData/updateSort",
    method: "post",
    data
  });
}
