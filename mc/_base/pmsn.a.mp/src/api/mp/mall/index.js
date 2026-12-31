import { request_mp } from "@/utils/request";

export function getMallBriList(data) {
  return request_mp({
    url: "/mall/getBriList",
    method: "post",
    data,
  });
}