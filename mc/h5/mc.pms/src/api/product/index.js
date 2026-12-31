import { request } from "@/utils/request";

// 产品下拉列表
export function getProductBriList(data) {
  return request({
    url: "/product/getBirList",
    method:"post",
    data
  });
}

export function getProductSimList(data) {
  return request({
    url: "/product/getSimList",
    method:"post",
    data
  });
}


export function getProductList(data) {
  return request({
    url: "/product/getList",
    data,
  });
}

export function getProduct(params) {
  return request({
    url: "/product/get",
    method: 'get',
    params,
  });
}

export function addProduct(data) {
  return request({
    url: "/product/add",
    data,
  });
}

export function updateProduct(data) {
  return request({
    url: "/product/update",
    data,
  });
}

export function updateEnable(data) {
  return request({
    url: "/product/updateEnable",
    data
  });
}

export function updateShelf(data) {
  return request({
    url: "/product/updateShelf",
    data
  });
}

export function deleteProduct(data) {
  return request({
    url: "/product/delete",
    data
  });
}

export function getProductItemLog(data) {
  return request({
    url: "/product/item/log",
    data
  });
}