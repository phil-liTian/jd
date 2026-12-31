import { request } from "@/utils/request";
import { uploadFile } from "@/utils/index";

// 更新项目基础信息
export function updateProjectBase(data) {
  return request({
    url: "/project/baseupdate",
    method: "post",
    data
  });
}

// 查询项目（包含集团名称、会员池名称、积分池名称）
export function getProjectBase(data) {
  return request({
    url: "/project/wrap",
    method: "get",
    params: data
  });
}

// 查询项目下的业态（层级结构）
export function getProjectFormat(data) {
  return request({
    url: "/category/levellist",
    method: "get",
    params: data
  });
}

// 分页查询业态
export function getFormatList(data) {
  return request({
    url: "/category/page",
    method: "post",
    data
  });
}

// 更新状态
export function updateFormatState(data) {
  return request({
    url: "/category/updatebizstatus",
    method: "post",
    data
  });
}
// 更新状态
export function updateMerchantState(data) {
  return request({
    url: "/shop/updatebizstatus",
    method: "post",
    data
  });
}

// 新增业态
export function addFormat(data) {
  return request({
    url: "/category/insert",
    method: "post",
    data
  });
}

// 更新业态
export function updateFormat(data) {
  return request({
    url: "/category/update",
    method: "post",
    data
  });
}

// 查询单个业态
export function getFormatDetail(data) {
  return request({
    url: "/category/getwrapper",
    method: "get",
    params: data
  });
}

// 分页查询商户列表
export function getShopList(data) {
  return request({
    url: "/shop/page",
    method: "post",
    data
  });
}

// 获取汉字全拼
export function getFullPY(data) {
  return request({
    url: "/pinyin/getcomplex",
    method: "get",
    params: data
  });
}

// 新增或更新商户
export function updateMerchant(data) {
  return request({
    url: "/shop/insertorupdate",
    method: "post",
    data
  });
}

// 查询商户
export function getMerchantDetail(data) {
  return request({
    url: "/shop/getbyid",
    method: "get",
    params: data
  });
}

// 批量导入业态
export function uploadFormat(data) {
  return uploadFile("/category/upload", data);
}

// 批量导入商户
export function uploadShop(data) {
  return uploadFile("/shop/upload", data);
}

// 下载导入模板
export function downTemplate({ type }) {
  location.href = `${process.env.VUE_APP_BASE_API_FN}/download/template?type=${type}`;
}
// 导出业态列表
export function exportCategoryList(data) {
  return request({
    url: "/category/export",
    data
  });
}
// 导出商户列表
export function exportShopList(data) {
  return request({
    url: "/shop/export",
    data
  });
}

// 同步业态
export function syncCategory(data) {
  return request({
    url: "/category/sync",
    data
  });
}

// 同步商户
export function syncShop(data) {
  return request({
    url: "/shop/sync",
    data
  });
}

// 查询会员池下的商户列表
export function getShopsByMemberPoolId(data) {
  return request({
    url: "/shop/memberpool/list",
    method: "get",
    params: data
  });
}
