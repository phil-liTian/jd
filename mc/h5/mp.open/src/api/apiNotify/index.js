import { request } from "@/utils/request";

export function getApiNotifyPageList(data) {
  return request({
    url: "/apiNotify/getPageList",
    method: "post",
    data
  });
}

export function getApiNotifyDetail(data) {
  return request({
    url: "/apiNotify/getDetail",
    method: "post",
    data
  });
}

export function addApiNotify(data) {
  return request({
    url: "/apiNotify/add",
    method: "post",
    data
  });
}

export function updateApiNotify(data) {
  return request({
    url: "/apiNotify/update",
    method: "post",
    data
  });
}

export function updateApiNotifyStatus(data) {
  return request({
    url: "/apiNotify/updateStatus",
    method: "post",
    data
  });
}

export function deleteApiNotify(data) {
  return request({
    url: "/apiNotify/delete",
    method: "post",
    data
  });
}

export function getApiNotifyDownList(params) {
  return request({
    url: "/apiNotify/getList",
    method: "get",
    params
  });
}

export function generateMarkdownDoc(data) {
  return request({
    url: "/apiNotify/generateMarkdownDoc",
    method:"post",
    data
  });
}

export function getHistoryList(data) {
  return request({
    url: "/apiNotify/getHistoryList",
    method:"post",
    data
  });
}
