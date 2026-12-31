import { defHttp } from '@/apis/index';

const api = '/api/userriskcontrol';

// #################### 拦截 #####################
// 获取发生来源枚举列表
export function sourceTypeList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/get/sourceTypeList`,
    data,
  });
}

// 获取拦截记录
export function getinterceptlist(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/get/record`,
    data,
  });
}

// 导出拦截记录
export function getrecordExport(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/get/recordExport`,
    data,
  });
}

// 获取拦截配置
export function getinterceptconfig(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/get/config`,
    data,
  });
}

// 保存拦截配置
export function saveinterceptconfig(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/save/config`,
    data,
  });
}

// 添加白名单(拦截记录)
export function interceptaddwhiteList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/add/whiteList`,
    data,
  });
}

// 添加手机号段
export function addmobileSegment(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/risk/intercept/add/mobileSegment`,
    data,
  });
}

// #################### 拦截 end #####################

// #################### 黑名单 #####################
// 添加黑名单
export function addblackList(data: any): Promise<unknown> {
  return defHttp.post(
    {
      url: `${api}/blackList/add`,
      data,
    },
    {
      isTransformResponse: false,
    }
  );
}

// 添加白名单(黑名单)
export function blackaddwhiteList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/add/whiteList`,
    data,
  });
}

// 获取商场标签配置
export function getbiTagConfig(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/get/biTagConfig?mallId=${data.mallId}`,
    data,
  });
}

// 获取黑名单列表
export function getblackList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/getList`,
    data,
  });
}

// 黑名单导入excel
export function blackimportexcel(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/import/excel`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
}

// 移除黑名单
export function blackremoverecord(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/remove/record`,
    data,
  });
}

// 保存商场标签配置
export function savebiTagConfig(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/save/biTagConfig`,
    data,
  });
}

// 黑名单导入excel检查
export function blackimportcheck(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/blackList/import/check`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
}

// #################### 黑名单 end #####################

// #################### 白名单 #####################
// 添加白名单
export function addwhiteList(data: any): Promise<unknown> {
  return defHttp.post(
    {
      url: `${api}/whiteList/add`,
      data,
    },
    {
      isTransformResponse: false,
    }
  );
}

// 获取白名单列表
export function getwhiteList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/whiteList/get/list`,
    data,
  });
}

// 白名单导入excel
export function getimportexcel(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/whiteList/import/excel`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
}

// 移除白名单
export function removewhiteList(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/whiteList/remove`,
    data,
  });
}

// 白名单导入excel检查
export function whiteListimportcheck(data: any): Promise<unknown> {
  return defHttp.post({
    url: `${api}/whiteList/import/check`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  });
}

// #################### 白名单 end #####################
