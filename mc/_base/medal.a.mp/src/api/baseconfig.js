import { request } from "@/utils/request";
export function saveBaseConfig(data) {
  return request({
    url: "/baseconfig/saveBaseConfig",
    data
  });
}
export function getBaseConfig(params) {
  return request({
    url: "/baseconfig/getBaseConfig",
    method: "get",
    params
  });
}
