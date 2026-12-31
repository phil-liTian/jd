import { request_mp } from "@/utils/request";

export function getGroupBriList(data) {
  return request_mp({
    url: "/api/home/group/getBriList",
    method: "post",
    data,
  });
}