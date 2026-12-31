import { request } from "@/utils/request";

//查询指定层级的行政区域
export function getListByLevel(data) {
  return request({
    url: "/region/getList/byLevel",
    method: "post",
    data
  });
}

//获取省市区
export function getAll() {
  return request({
    url: "/region/getList",
    method: "post",
  });
}

