import { request } from "@/utils/request";

//获取短信验证码列表
export function getSmsCodeList(data) {
  return request({
    url: "/smscode/list",
    data,
  });
}