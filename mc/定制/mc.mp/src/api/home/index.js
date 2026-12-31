
import { request_sam } from "@/utils/request";

//post
export function getCount(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getCount",
    method: "post",
    data
  });
}

export function getCountGroup(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getCountGroup",
    method: "post",
    data
  });
}
export function getCountGroupByDate(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getCountGroupByDate",
    method: "post",
    data
  });
}
export function getTodoItemList(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getTodoItemList",
    method: "post",
    data
  });
}
export function getNoticeList(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getNoticeList",
    method: "post",
    data
  });
}
export function getDocsNoticeList(data) {
  return request_sam({
    url: "/api/docs/docinfos/notice/list",
    method: "post",
    data
  });
}
export function getMallSurvey(data) {
  return request_sam({
    url: "/api/mp/mallIndex/getMallSurvey",
    method: "post",
    data
  });
}
export function getMallMaintInfo(data) {
  return request_sam({
    url: "/api/pms/maint/getMallMaintInfo",
    method: "post",
    data
  });
}
export function getMallAccountsBalance(params) {
  return request_sam({
    url: "/api/sms/account/getMallAccountsBalance",
    method: "get",
    params
  });
}
export function isHasPermission(params) {
  return request_sam({
    url: "/api/mp/Mall/IsHasPermission",
    method: "post",
    params
  });
}
export function hasWeakAccount(data) {
  return request_sam({
    url: "/api/pmsn/account/hasWeak",
    method: "post",
    data
  });
}

