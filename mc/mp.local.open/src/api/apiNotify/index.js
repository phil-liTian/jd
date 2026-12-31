import { request } from "@/utils/request";

export function getApiNotifyPageList(data) {
  return request({
    url: "/open/apiNotify/getPageList",
    method: "post",
    data
  });
}

export function getApiNotifyDetail(data) {
  return request({
    url: "/open/apiNotify/getDetail",
    method: "post",
    data
  });
}

export function addApiNotify(data) {
  return request({
    url: "/open/apiNotify/add",
    method: "post",
    data
  });
}

export function updateApiNotify(data) {
  return request({
    url: "/open/apiNotify/update",
    method: "post",
    data
  });
}

export function updateApiNotifyStatus(data) {
  return request({
    url: "/open/apiNotify/updateStatus",
    method: "post",
    data
  });
}

export function deleteApiNotify(data) {
  return request({
    url: "/open/apiNotify/delete",
    method: "post",
    data
  });
}

export function getApiNotifyDownList(params) {
  return request({
    url: "/open/apiNotify/getList",
    method: "get",
    params
  });
}

export function generateMarkdownDoc(data) {
  return request({
    url: "/open/apiNotify/generateMarkdownDoc",
    method:"post",
    data
  });
}

export function getHistoryList(data) {
  return request({
    url: "/open/apiNotify/getHistoryList",
    method:"post",
    data
  });
}
