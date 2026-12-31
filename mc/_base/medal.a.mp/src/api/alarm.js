import { request } from "@/utils/request";
export function saveConfig(data) {
  return request({
    url: "/alarm/saveConfig",
    data
  });
}
export function getConfig(params) {
  return request({
    url: "/alarm/getConfig",
    method: "get",
    params
  });
}
