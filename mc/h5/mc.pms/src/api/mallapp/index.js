import { request } from "@/utils/request";

export function getMallAppList(data) {
  return request({
    url: "/maint/mallApp/getPageList",
    data
  });
}