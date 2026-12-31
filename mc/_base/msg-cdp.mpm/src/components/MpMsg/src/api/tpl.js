import { request } from "../utils/request";
let api = "/api/email";

const ori = location.origin

let baseURL = ori

//可以走本地代理
if (process.env.NODE_ENV == "development") {
  baseURL = "/baseapi";
}

if(process.env.VUE_APP_MP_api){
  baseURL = process.env.VUE_APP_MP_api +  "/baseapi"
  api = process.env.VUE_APP_MP_api +  "/api/email"
}

export function getPublicTemplateList(data) {
  return request({
    baseURL,
    url: api + "/template/getPublicTemplateList",
    data
  });
}

export function getPublicTemplate(data) {
  return request({
    baseURL,
    url: api + "/template/getPublicTemplate",
    data
  });
}

export function getMailboxListByMallId(data) {
  return request({
    baseURL,
    url: api + "/mailMailbox/getMailboxListByMallId",
    data
  });
}
