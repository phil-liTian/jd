import request from "../utils/request_sys";
import qs from "qs";

const ori = location.origin
let baseURL = ori + '/api'

//可以走本地代理
if (process.env.NODE_ENV == "development") {
  baseURL = "/api";
}

const FormContent = { "Content-Type": "application/x-www-form-urlencoded" };
const JsonContent = { "Content-Type": "application/json" };

export function getSelect(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    baseURL,
    url: "/mp/Sysfunction/CommonSysfunction",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getCategory(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    baseURL,
    url: "/mp/Sysfunction/GetSysfuncCategoryList",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getDetail(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    baseURL,
    url: "/mp/Sysfunction/SysfunctionList",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getShops(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    baseURL,
    url: "/mp/Sysfunction/GetShopListByMallID",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getChannels(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    baseURL,
    url: "/mp/Sysfunction/GetChannelListByMallID",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getModuleList(data) {
  let headers = JsonContent;
  return request({
    baseURL,
    url: "/mp/enterprisewx/corpKf/moduleList",
    data,
    headers,
  });
}
