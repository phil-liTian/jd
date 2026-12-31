import request from '../utils/request_sys'
import qs from "qs";

const api = '/api/mp'
const api2 = '/api'

const FormContent = { "Content-Type": "application/x-www-form-urlencoded" };
const JsonContent = { "Content-Type": "application/json" };

export function getSelect(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    url: api + "/Sysfunction/CommonSysfunction",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getCategory(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    url: api + "/Sysfunction/GetSysfuncCategoryList",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getDetail(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    url: api + "/Sysfunction/SysfunctionList",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getShops(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    url: api + "/Sysfunction/GetShopListByMallID",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getChannels(data) {
  let { iscross, ...d } = data;
  let headers = iscross ? FormContent : JsonContent;
  return request({
    url: api + "/Sysfunction/GetChannelListByMallID",
    data: iscross ? qs.stringify(d) : d,
    headers,
  });
}

export function getModuleList(data) {
  return request({
    url: api2 + "/enterprisewx/corpKf/moduleList",
    data,
    headers: JsonContent,
  });
}
