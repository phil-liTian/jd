import { request } from "@/utils/request";
//获取勋章用户列表
export function getMedalUserList(data) {
  return request({
    url: "/medaluser/getMedalUserList",
    data
  });
}
//获取用户的任务列表
export function getUserMissionList(data) {
  return request({
    url: "/medaluser/getUserMissionList",
    data
  });
}
//移除用户勋章
export function deleteUserMedal(data) {
  return request({
    url: "/medaluser/deleteUserMedal",
    data
  });
}
//获取用户的勋章列表
export function getUserMedalList(data) {
  return request({
    url: "/medaluser/getUserMedalList",
    data
  });
}
export function getMedalList(params) {
  return request({
    url: "/medaluser/getMedalList",
    method: "get",
    params
  });
}
export function reissueMedal(data) {
  return request({
    url: "/medaluser/reissueMedal",
    data
  });
}
export function changProgressCount(data) {
  return request({
    url: "/medaluser/changProgressCount",
    data
  });
}
export function updateUserBlackStatus(data) {
  return request({
    url: "/medaluser/updateUserBlackStatus",
    data
  });
}
