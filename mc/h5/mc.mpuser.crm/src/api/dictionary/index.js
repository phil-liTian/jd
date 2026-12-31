import { request } from "@/utils/request";

// 获取集团列表
export function getDictionaryCode(code) {
  const params = {"code": code}
  return request({
    url: "/dict/getCode",
    params,
    method: "get",
  });
}
