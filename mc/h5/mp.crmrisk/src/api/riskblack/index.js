import { request_risk } from "@/utils/request";

//删除指定黑名单子规则
export function deleteriskblack(data) {
  return request_risk({
    url: "/riskblacklistrule/delete",
    method: "post",
    data
  });
}

//禁用 指定黑名单子规则
export function disableriskblack(data) {
  return request_risk({
    url: "/riskblacklistrule/disable",
    method: "post",
    data
  });
}

//启用 指定黑名单子规则
export function enableriskblack(data) {
  return request_risk({
    url: "/riskblacklistrule/enable",
    method: "post",
    data
  });
}

//查询黑名单子规则
export function getriskblack(data) {
  return request_risk({
    url: "/riskblacklistrule/get",
    method: "post",
    data
  });
}

//查询黑名单子规则List
export function getriskblacklist(data) {
  return request_risk({
    url: "/riskblacklistrule/list",
    method: "post",
    data
  });
}

//分页查询黑名单子规则
export function getriskblackpage(data) {
  return request_risk({
    url: "/riskblacklistrule/page",
    method: "post",
    data
  });
}

//保存黑名单子规则
export function saveriskblacklist(data) {
  return request_risk({
    url: "/riskblacklistrule/save",
    method: "post",
    data
  });
}