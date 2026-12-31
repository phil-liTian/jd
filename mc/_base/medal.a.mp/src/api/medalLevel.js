import { request } from "@/utils/request";

// 查询升降级列表
export function getMedalLevelList(data) {
  return request({
    url: "/medalLevel/getMedalLevelList",
    data
  });
}

// 查询升降级下拉列表
export function getMedalLevelDownList(data) {
  return request({
    url: "/medalLevel/getMedalLevelDownList",
    data
  });
}

// 查询勋章升降级详情
export function getMedalLevelByID(data) {
  return request({
    url: "/medalLevel/getMedalLevelByID",
    data
  });
}

// 更新升降级状态
export function updateMedalLevelStatus(data) {
  return request({
    url: "/medalLevel/updateMedalLevelStatus",
    data
  });
}

// 更新升降级数据
export function saveMedalLevel(data) {
  return request({
    url: "/medalLevel/saveMedalLevel",
    data
  });
}

// 新增升降级数据
export function addMedalLevel(data) {
  return request({
    url: "/medalLevel/addMedalLevel",
    data
  });
}

// 删除勋章升降级关系
export function deleteMedalLevel(params) {
  return request({
    url: "/medalLevel/deleteMedalLevel",
    method: "get",
    params
  });
}
