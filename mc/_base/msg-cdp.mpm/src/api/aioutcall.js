import { request } from "@/utils/request";
const appsrc = "/api/msg2/voiceCall";

export function getChargeList(data) {
  return request({
    url: appsrc + "/charge/getList",
    data
  });
}

export function getRecordList(data) {
  return request({
    url: appsrc + "/charge/getRecordList",
    data
  });
}

export function recordListExport(data) {
  return request({
    url: appsrc + "/charge/recordListExport",
    data
  });
}

export function orderRecharge(data) {
  return request({
    url: appsrc + "/charge/orderRecharge",
    data
  });
}

export function getAccountList(data) {
  return request({
    url: appsrc + "/account/getList",
    data
  });
}

export function getAccount(data) {
  return request({
    url: appsrc + "/account/getAccount",
    data
  });
}

export function accountEdit(data) {
  return request({
    url: appsrc + "/account/accountEdit",
    data
  });
}

export function accountStatusUpdate(data) {
  return request({
    url: appsrc + "/account/accountStatusUpdate",
    data
  });
}

export function getMallList() {
  return request({
    url: "/api/home/mall/getBriList"
  });
}

export function getGroupList() {
  return request({
    url: appsrc + "/config/getGroupList"
  });
}
