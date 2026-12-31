
import request from '@/utils/request'
const api = '/api/enterprisewx'

// =========欢迎语==========
// 新增欢迎语
export function addWelcomeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/add',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}
// 删除欢迎语
export function deleteWelcomeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/delete',
    data,
  })
}
// 查询欢迎语
export function getWelcomeConfigListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/list',
    data,
  })
}

// 编辑欢迎语
export function updateWelcomeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/update',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 获取欢迎语下拉列表
export function getDownLoadWelcomeListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/getDownLoadWelcomeList',
    data,
  })
}

// 获取欢迎语分类下拉列表
export function getDownLoadWelcomeClassifyListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/getDownLoadWelcomeClassifyList',
    data,
  })
}

// 获取欢迎语分类列表
export function getWelcomeClassifyListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/getWelcomeClassifyList',
    data,
  })
}

// 获取欢迎语分类列表
export function saveWelcomeClassifyApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/saveWelcomeClassify',
    data,
  })
}

// 保存，新增欢迎语配置 
export function saveWelcomeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/save',
    data,
  })
}

// 获取新客欢迎语配置 
export function getWelcomeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/welcomeConfig/getWelcomeConfig',
    params: data,
    method: 'get',
  })
}