import { request, request_risk } from '@/utils/request';

//查询集团项目基础信息
export function getDict(params) {
  return request_risk({
    url: "/dict/getCode?code="+params,
    method: "get"
  });
}
