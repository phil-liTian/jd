import { request_mp } from "@/utils/request";

export function getGroupBriList(data) {
  return request_mp({
    url: "/group/getBriList",
    method: "post",
    data,
  });
}