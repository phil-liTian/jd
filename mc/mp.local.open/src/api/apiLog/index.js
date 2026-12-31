import { request } from "@/utils/request";

export function getApiLogList(data) {
  return request({
    url: "/open/apiLog/getPageList",
    method: "post",
    data
  });
}

export function getReactionLogList(data) {
  return request({
    url: "/open/apiLog/getReactionPageList",
    method: "post",
    data
  });
}
