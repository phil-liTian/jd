import { request } from "@/utils/request";

export function getMedalClassifyList(data) {
  return request({
    url: "/medalClassify/getMedalClassifyList",
    data
  });
}

export function getMedalClassifyDownList(data) {
  return request({
    url: "/medalClassify/getMedalClassifyDownList",
    data
  });
}

// 获取已启用的勋章分类下拉列表
export function getMedalClassifyEnabledList(data) {
  return request({
    url: "/medalClassify/getMedalClassifyEnabledList",
    data
  });
}

export function getMedalClassifyByID(data) {
  return request({
    url: "/medalClassify/getMedalClassifyByID",    
    data
  });
}

export function updateMedalClassifyStatus(data) {
  return request({
    url: "/medalClassify/updateMedalClassifyStatus",
    data
  });
}

export function saveMedalClassify(data) {
  return request({
    url: "/medalClassify/saveMedalClassify",
    data
  });
}

export function addMedalClassify(data) {
  return request({
    url: "/medalClassify/addMedalClassify",
    data
  });
}
