import { request_sys } from "../utils/request";

const ori = location.origin
let sysBaseURL = ori + "/api"

//可以走本地代理
if (process.env.NODE_ENV == "development") {
  sysBaseURL = "/api";
}

if(process.env.VUE_APP_MP_api){
  sysBaseURL = process.env.VUE_APP_MP_api +  "/api"
}
//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getRes(data) {
  return request_sys({
    baseURL: sysBaseURL,
    url: "/sysfunction/GetSysfunctionResList",
    data
  });
}

//获取系统跳转功能组件得sysfuntionid
export function updateRes(data) {
  return request_sys({
    baseURL: sysBaseURL,
    url: "/sysfunction/UpdateSysfunctionRes",
    data
  });
}
