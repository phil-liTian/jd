import { request } from "@/utils/request";

export function getAppTypeList(data) {
  return request({
    url: "/appType/getPageList",
    method: "post",
    data
  });
}

export function getAppType(data) {
  return request({
    url: "/appType/getDetail",
    method: "post",
    data
  });
}

export function updateAppTypeState(data) {
  return request({
    url: "/appType/updateState",
    method: "post",
    data
  });
}

export function addAppType(data) {
  return request({
    url: "/appType/add",
    method: "post",
    data
  });
}

export function updateAppType(data) {
  return request({
    url: "/appType/update",
    method: "post",
    data
  });
}

export function getAppTypeListByDevId(data) {
  return request({
    url: "/appType/getAppTypeListByDevId",
    method: "post",
    data
  });
}

//批量新增
export function addCoupon(data) {
  return request({
    url: "/app/coupon/add",
    method: "post",
    data
  });
}

//单条删除
export function deleteCoupon(data) {
  return request({
    url: "/app/coupon/delete",
    method: "post",
    data
  });
}

//查询分页列表
export function getCouponPageList(data) {
  return request({
    url: "/app/coupon/getPageList",
    method: "post",
    data
  });
}

//单条编辑
export function updateCoupon(data) {
  return request({
    url: "/app/coupon/update",
    method: "post",
    data
  });
}