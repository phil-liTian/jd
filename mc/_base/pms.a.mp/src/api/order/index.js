import { request } from "@/utils/request";

// 获取订单列表
export function getOrderPageList(data) {
  return request({
    url: "/product/order/getOrderPageList",
    method:"post",
    data
  });
}


// 获取订单详情
export function getOrderInfo(data) {
    return request({
      url: "/product/order/getOrderInfo",
      method:"post",
      data
    });
}

// 获取子订单列表
export function getOrderItemPageList(data) {
    return request({
      url: "/product/order/getOrderItemPageList",
      method:"post",
      data
    });
}

// 获取子订单列表(所有)
export function getOrderItemList(data) {
  return request({
    url: "/product/order/getOrderItemList",
    method:"post",
    data
  });
}

// 获取子订单详情
export function getOrderItemInfo(data) {
    return request({
      url: "/product/order/getOrderItemInfo",
      method:"post",
      data
    });
}

// 新增试用订单
export function addFreeOrder(data) {
  return request({
    url: "/product/order/addFreeOrder",
    method:"post",
    data
  });
}

// 新增付费订单
export function addFeeOrder(data) {
  return request({
    url: "/product/order/addFeeOrder",
    method:"post",
    data
  });
}

// 更新试用订单
export function updateFreeOrder(data) {
  return request({
    url: "/product/order/updateFreeOrder",
    method:"post",
    data
  });
}

// 更新付费订单
export function updateFeeOrder(data) {
  return request({
    url: "/product/order/updateFeeOrder",
    method:"post",
    data
  });
}

// 更新订单审核状态
export function updateApproveStatus(data) {
  return request({
    url: "/product/order/updateApproveStatus",
    method:"post",
    data
  });
}

// 更新子订单上线状态
export function updateOnLineStatus(data) {
  return request({
    url: "/product/order/updateOnLineStatus",
    method:"post",
    data
  });
}

// 查询导出数据量
export function getProdOrderItemListCount(data) {
  return request({
    url: "/product/order/getProdOrderItemListCount",
    method:"post",
    data
  });
}

// 上线确认
export function confirmOnLine(data) {
  return request({
    url: "/product/order/confirmOnLine",
    method:"post",
    data
  });
}

// 终验确认
export function confirmCheck(data) {
  return request({
    url: "/product/order/confirmCheck",
    method:"post",
    data
  });
}

// 获取子订单文件
export function getOrderItemFileList(data) {
  return request({
    url: "/product/order/getOrderItemFileList",
    method:"post",
    data
  });
}