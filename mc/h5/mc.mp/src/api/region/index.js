import { request } from "@/utils/request";

//查询指定层级的行政区域
export function getRegionListByLevel(data) {
  return request({
    url: "/region/getList/byLevel",
    method: "post",
    data
  });
}

//查询指定父级id的行政区域
export function getRegionListByParentId(data) {
  return request({
    url: "/region/getList/byParentId",
    method: "post",
    data
  });
}

//获取省市区
export function getAllRegion(data) {
  return request({
    url: "/region/getRegionList",
    method: "post",
    data
  });
}

//获取区域详细信息
export function getRegionById(params) {
  return request({
    url: "/region/getRegionById",
    method: "get",
    params
  });
}

//更新区域状态
export function updateRegionStatus(data) {
  return request({
    url: "/region/updateRegionStatus",
    method: "post",
    data
  });
}

//更新城市等级
export function updateCityLevel(data) {
  return request({
    url: "/region/updateCityLevel",
    method: "post",
    data
  });
}

//更新是否是已开发城市标识
export function updateHasDevelopFlag(data) {
  return request({
    url: "/region/updateHasDevelopFlag",
    method: "post",
    data
  });
}

//更新区域信息
export function updateRegionInfo(data) {
  return request({
    url: "/region/updateRegionInfo",
    method: "post",
    data
  });
}

//新增区域信息
export function addRegionInfo(data) {
  return request({
    url: "/region/addRegionInfo",
    method: "post",
    data
  });
}
