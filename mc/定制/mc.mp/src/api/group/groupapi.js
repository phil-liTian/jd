import { request } from "@/utils/request";

export function getGroupInfo(data) {
  return request({
    url: "/group/getGroupInfo",
    data,
  });
}

export function getGroupPageList(data) {
  return request({
    url: "/group/getPageList",
    data,
  });
}

export function getGroupBriList(data) {
  return request({
    url: "/group/getBriList",
    data,
  });
}


export function updateGroup(data) {
  return request({
    url: "/group/updateGroup",
    data,
  });
}

export function addGroup(data) {
  return request({
    url: "/group/addGroup",
    data,
  });
}