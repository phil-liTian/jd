import { request } from "@/utils/request";

//post
export function saveBaseConfig(data) {
  return request({
    url: "/baseconfig/saveBaseConfig",
    data
  });
}

//get
export function getBaseConfig(params) {
  return request({
    url: "/baseconfig/getBaseConfig",
    method: "get",
    params
  });
}
