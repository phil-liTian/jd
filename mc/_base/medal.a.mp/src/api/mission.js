import { request } from "@/utils/request";

export function getMissionList(data) {
  return request({
    url: "/mission/getMissionList",
    data
  });
}
export function getList(data) {
  return request({
    url: "/mission/getList",
    data
  });
}

export function getNoneGradeList(data) {
  return request({
    url: "/mission/getNoneGradeList",
    data
  });
}

export function getGradeMissionList(data) {
  return request({
    url: "/mission/getGradeMissionList",
    data
  });
}

export function getAllMissionList(data) {
  return request({
    url: "/mission/getAllMissionList",
    data
  });
}
export function getMissionByID(params) {
  return request({
    url: "/mission/getMissionByID",
    method: "get",
    params
  });
}
export function getMissionJoinList(data) {
  return request({
    url: "/mission/getMissionJoinList",
    data
  });
}
export function exportMissionJoinList(data) {
  return request({
    url: "/mission/exportMissionJoinList",
    data
  });
}
export function updateMissionStatus(data) {
  return request({
    url: "/mission/updateMissionStatus",
    data
  });
}
export function delMission(data) {
  return request({
    url: "/mission/delMission",
    data
  });
}
export function saveMission(data) {
  return request({
    url: "/mission/saveMission",
    data
  });
}
export function getImsRulesList(params) {
  return request({
    url: "/mission/getImsRulesList",
    method: "get",
    params
  });
}
export function getImsEvents() {
  return request({
    url: "/mission/getMarketingEventData",
    method: "get"
  });
}