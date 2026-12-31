import { request } from "@/utils/request";
export function getLotteryTypeList(data) {
  return request({
    url: "/prize/getLotteryTypeList",
    data
  });
}
export function getLotteryInfoList(data) {
  return request({
    url: "/prize/getLotteryInfoList",
    data
  });
}
export function getGiftRuleInfoList(data) {
  return request({
    url: "/prize/getGiftRuleInfoList",
    data
  });
}
export function getTuanRuleInfoList(data) {
  return request({
    url: "/prize/getTuanRuleInfoList",
    data
  });
}
export function adjustPrizeCount(data) {
  return request({
    url: "/prize/adjustPrizeCount",
    data
  });
}
export function getPrize(params) {
  return request({
    url: "/prize/getPrize",
    method: "get",
    params
  });
}
export function getPrizes(params) {
  return request({
    url: "/prize/getPrizes",
    method: "get",
    params
  });
}
