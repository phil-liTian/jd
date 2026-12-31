import { request } from "@/utils/request";

export function getPage(data) {
  return request({
    url: "/checkConfig/getPage",
    data,
  });
}

export function save(data) {
  return request({
    url: "/checkConfig/save",
    data,
  });
}