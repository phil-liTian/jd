import { request } from "@/utils/request";



export function getPage(data) {
  return request({
    url: "/activityUploadManage/getPage",
    data
  });
}

export function getInfo(data) {
  return request({
    url: "/activityUploadManage/getInfo",
    data
  });
}

export function audit(data) {
  return request({
    url: "/activityUploadManage/audit",
    data
  });
}

export function getExemptShopList(data) {
  return request({
    url: "/activityUploadManage/getExemptShopList",
    data
  });
}

export function getExemptShopCandidateList(data) {
  return request({
    url: "/activityUploadManage/getExemptShopCandidateList",
    data
  });
}

export function addExemptShop(data) {
  return request({
    url: "/activityUploadManage/addExemptShop",
    data
  });
}

export function deleteExemptShop(data) {
  return request({
    url: "/activityUploadManage/deleteExemptShop",
    data
  });
}
