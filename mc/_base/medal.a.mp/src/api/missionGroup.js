import { request } from "@/utils/request";

export function getMissionGroupList(data) {
  return request({
    url: "/missionGroup/getMissionGroupList",
    data
  });
}

export function getMissionGroupDownList(data) {
  return request({
    url: "/missionGroup/getMissionGroupDownList",
    data
  });
}

export function getMissionGroupByID(data) {
  return request({
    url: "/missionGroup/getMissionGroupByID",    
    data
  });
}

export function updateMissionGroupStatus(data) {
  return request({
    url: "/missionGroup/updateMissionGroupStatus",
    data
  });
}

export function saveMissionGroup(data) {
  return request({
    url: "/missionGroup/saveMissionGroup",
    data
  });
}

export function addMissionGroup(data) {
  return request({
    url: "/missionGroup/addMissionGroup",
    data
  });
}
