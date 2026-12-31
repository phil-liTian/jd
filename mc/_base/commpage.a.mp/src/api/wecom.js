import { request } from "@/utils/request";
const api = "/api/enterprisewx";

// ===============selectcode==============
// 获取企微入口配置
export function getBizEnterConfigApi(data) {
  return request({
    url: api + "/authorize/getBizEnterConfig",
    data
  });
}

// 更新企微入口配置
export function updateEnterConfigApi(data) {
  return request({
    url: api + "/authorize/updateEnterConfig",
    data
  });
}

// 客户群二维码列表
export function getCorpGroupQrcodeListApi(data) {
  return request({
    url: api + "/corpGroup/qrcode/list",
    data
  });
}

// 客户联系人二维码列表
export function getContactQrcodeListApi(data) {
  return request({
    url: api + "/contact/qrcode/list",
    data
  });
}

// ===============selectcustomer==============
// 获取组件客户分页列表
export function getCorpCustomerModuleListApi(data) {
  return request({
    url: api + "/corpCustomer/module/list",
    data
  });
}

// 客户联系人下拉列表
export function getCorpUserContactDownListApi(data) {
  return request({
    url: api + "/corpUser/contact/downList",
    data
  });
}

// 标签列表, 客户：1, 客户群：3
export function getCorpTagListApi(data) {
  return request({
    url: api + "/corpTag/list",
    data
  });
}

// ===============selectcorp==============
// 获取组件客户群分页列表
export function getCorpGroupModuleListApi(data) {
  return request({
    url: api + "/corpGroup/module/list",
    data
  });
}

// 保存配置
export function saveCustomerFilterConfigApi(data) {
  return request({
    url: api + "/customerFilterConfig/save",
    data
  });
}

// ===============selectconcat==============
// 获取组件客户联系人分页列表
export function getCorpUserModuleListApi(data) {
  return request({
    url: api + "/corpUser/getByUserIds",
    data
  });
}

// 修改配置
export function updateCustomerFilterConfigApi(data) {
  return request({
    url: api + "/customerFilterConfig/update",
    data
  });
}

// 查询配置
export function getCustomerFilterConfigApi(data) {
  return request({
    url: api + "/customerFilterConfig/get",
    params: data,
    method: "get"
  });
}

// 接待员列表
export function getShopDownListApi(data) {
  return request({
    url: api + "/corpKf/getShopDownList",
    params: data,
    method: "get"
  });
}

// 组件项目客服列表
export function getKfModuleListApi(data) {
  return request({
    url: "/api/mp/enterprisewx/corpKf/moduleList",
    data
  });
}
