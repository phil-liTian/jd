import request from "@/components/System/utils/request_sys";

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getRes(data) {
  return request({
    url: "/sysfunction/GetSysfunctionResList",
    data
  });
}

//获取系统跳转功能组件得sysfuntionid
export function updateRes(data) {
  return request({
    url: "/sysfunction/UpdateSysfunctionRes",
    data
  });
}
