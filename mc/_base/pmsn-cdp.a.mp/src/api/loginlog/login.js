import { request } from "@/utils/request";

export function getPageListApi(data) {
  return request({
    url: "/loginLog/list",
    method: "post",
    data,
  });
}

export function getSelfPageListApi(data) {
  return request({
    url: "/loginLog/listCurrentUser",
    method: "post",
    data,
  });
}

