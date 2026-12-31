import { request } from "@/utils/request";

export function getCategoryList(data) {
  return request({
    url: "/product/category/getList",
    data,
  });
}

export function addCategory(data) {
  return request({
    url: "/product/category/add",
    data,
  });
}

export function updateCategory(data) {
  return request({
    url: "/product/category/update",
    data,
  });
}

export function deleteCategory(params) {
  return request({
    url: "/product/category/delete",
    method: 'get',
    params,
  });
}

export function addSubCategory(data) {
  return request({
    url: "/product/category/add",
    data,
  });
}




