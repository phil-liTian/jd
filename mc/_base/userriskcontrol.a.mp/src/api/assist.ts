import request from '@/utils/request'

const api = '/api/userriskcontrol'

// #################### 拦截 #####################
// 获取发生来源枚举列表
export function sourceTypeList(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/get/sourceTypeList`,
    data,
  })
}

// 获取拦截记录
export function getinterceptlist(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/get/record`,
    data,
  })
}

// 导出拦截记录
export function getrecordExport(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/get/recordExport`,
    data,
  })
}

// 获取拦截配置
export function getinterceptconfig(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/get/config`,
    data,
  })
}

// 保存拦截配置
export function saveinterceptconfig(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/save/config`,
    data,
  })
}

// 添加白名单(拦截记录)
export function interceptaddwhiteList(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/add/whiteList`,
    data,
  })
}

// 添加手机号段
export function addmobileSegment(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/add/mobileSegment`,
    data,
  })
}

// 获取国际手机号代码
export function getinternationalmobilecode(data: any): Promise<unknown> {
  return request({
    url: `${api}/risk/intercept/get/getinternationalmobilecode`,
    params: { mallId: data?.mallId },
    data,
  })
}

// #################### 拦截 end #####################


// #################### 黑名单 #####################
// 添加黑名单
export function addblackList(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/add`,
    data,
  })
}

// 添加白名单(黑名单)
export function blackaddwhiteList(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/add/whiteList`,
    data,
  })
}

// 获取项目标签配置
export function getbiTagConfig(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/get/biTagConfig?mallId=10008`,
    data,
  })
}

// 获取黑名单列表
export function getblackList(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/getList`,
    data,
  })
}

// 黑名单导入excel
export function blackimportexcel(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/import/excel`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 移除黑名单
export function blackremoverecord(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/remove/record`,
    data,
  })
}

// 保存项目标签配置
export function savebiTagConfig(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/save/biTagConfig`,
    data,
  })
}

// 黑名单导入excel检查
export function blackimportcheck(data: any): Promise<unknown> {
  return request({
    url: `${api}/blackList/import/check`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// #################### 黑名单 end #####################

// #################### 白名单 #####################
// 添加白名单
export function addwhiteList(data: any): Promise<unknown> {
  return request({
    url: `${api}/whiteList/add`,
    data,
  })
}

// 获取白名单列表
export function getwhiteList(data: any): Promise<unknown> {
  return request({
    url: `${api}/whiteList/get/list`,
    data,
  })
}

// 白名单导入excel
export function getimportexcel(data: any): Promise<unknown> {
  return request({
    url: `${api}/whiteList/import/excel`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 移除白名单
export function removewhiteList(data: any): Promise<unknown> {
  return request({
    url: `${api}/whiteList/remove`,
    data,
  })
}

// 白名单导入excel检查
export function whiteListimportcheck(data: any): Promise<unknown> {
  return request({
    url: `${api}/whiteList/import/check`,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// #################### 白名单 end #####################
