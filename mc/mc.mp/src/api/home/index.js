import { request_sam } from "@/utils/request";

//post
export function getCount(data) {
  return request_sam({
    url: "/api/MallIndex/GetCount",
    method: "post",
    data
  });
}

export function getCountGroup(data) {
  return request_sam({
    url: "/api/MallIndex/GetCountGroup",
    method: "post",
    data
  });
}
export function getCountGroupByDate(data) {
  return request_sam({
    url: "/api/MallIndex/GetCountGroupByDate",
    method: "post",
    data
  });
}
export function getTodoItemList(data) {
  return request_sam({
    url: "/api/MallIndex/GetTodoItemList",
    method: "post",
    data
  });
}
export function getNoticeList(data) {
  return request_sam({
    url: "/api/MallIndex/GetNoticeList",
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
    url: "/api/MallIndex/GetMallSurvey",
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
export function isHasPermission(data) {
  return request_sam({
    url: "/Mall/IsHasPermission",
    method: "post",
    data
  });
}
export function hasWeakAccount(data) {
  return request_sam({
    url: "/api/pmsn/account/hasWeak",
    method: "post",
    data
  });
}

export function postMallGetMallIsBuyBI(data) {
  return request_sam({
    url: "/api/home/mall/getMallIsBuyBI",
    method: "post",
    data
  });
}
