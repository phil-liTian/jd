import { request } from "@/utils/request";

export function getMallBriList(data) {
  return request({
    url: "/open/mallService/getMallBriList",
    method: "post",
    data
  });
}

export function getMallBriListByGroupId(data) {
  return request({
    url: "/open/mallService/getMallBriListByGroupId",
    method: "post",
    data
  });
}

export function getGroupBriList(data) {
  return request({
    url: "/open/mallService/getGroupBriList",
    method: "post",
    data
  });
}
