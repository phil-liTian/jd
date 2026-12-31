import { request } from "@/utils/request";

export function getMallSimInfo(data) {
  return request({
    url: "/mall/getMallSimInfo",
    data,
  });
}

//包含用户类型判断
export function getMallList(data) {
  return request({
    url: "/mall/getList",
    data,
  });
}

export function getMallPageList(data) {
  return request({
    url: "/mall/getFlxList",
    data,
  });
}

export function getMallBriList(data) {
  return request({
    url: "/mall/getBriList",
    data,
  });
}

export function updateGroupId(data) {
  return request({
    url: "/mall/addMallToGroup",
    data,
  });
}

export function deleteGroupId(data) {
  return request({
    url: "/mall/deleteGroupId",
    data,
  });
}

export function getSingleMallList(data) {
  return request({
    url: "/mall/getSingleMallList",
    data,
  });
}

export function getBriListByPoolUnSigned(data) {
  return request({
    url: "/mall/getBriList/byPoolUnSigned",
    data,
  });
}

export function getCityList(data) {
  return request({
    url: "/mall/getCityList",
    data,
  });
}
