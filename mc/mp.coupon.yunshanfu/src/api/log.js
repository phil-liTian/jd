import { request } from "@/utils/request";

//获取武商券接口调用日志分页
export function listYsfApiLogPage(data){
  return request({
    url: "Log/v1/ListYsfApiLogPage",
    data
  });
}

//获取武商券接口熔断日志分页
export function listBreakerLogPage(data){
  return request({
    url: "Log/v1/ListBreakerLogPage",
    data
  });
}

