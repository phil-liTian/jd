import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_CustomV3;

// ==================== Tab 配置 ====================

export function getTabConfig(data) {
  return request({
    url: baseUrl + "/SYTGLMp/GetTabConfig",
    method: "post",
    data,
  });
}

export function saveTabConfig(data) {
  return request({
    url: baseUrl + "/SYTGLMp/SaveTabConfig",
    method: "post",
    data
  });
}

// ==================== 车场聚合页配置 ====================

export function getParkingAggConfig(data) {
  return request({
    url: baseUrl + "/SYTGLMp/GetParkingAggConfig",
    method: "post",
    data
  });
}

export function saveParkingAggConfig(data) {
  return request({
    url: baseUrl + "/SYTGLMp/SaveParkingAggConfig",
    method: "post",
    data
  });
}
