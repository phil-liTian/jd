import { request } from "@/utils/request";

export function getMedalList(data) {
  return request({
    url: "/medal/getMedalList",
    data
  });
}

export function addMedal(data) {
  return request({
    url: "/medal/addMedal",
    data
  });
}

export function getMedalByID(data) {
  return request({
    url: "/medal/getMedalByID",
    data
  });
}

export function delMedal(data) {
  return request({
    url: "/medal/delMedal",
    data
  });
}

export function updateStatus(data) {
  return request({
    url: "/medal/updateStatus",
    data
  });
}

export function getMedalDownListByType(data) {
  return request({
    url: "/medal/getMedalDownListByType",
    data
  });
}
export function getMedalAwardList(data) {
  return request({
    url: "/medal/getMedalAwardList",
    data
  });
}
export function exportMedalAwardList(data) {
  return request({
    url: "/medal/exportMedalAwardList",
    data
  });
}
