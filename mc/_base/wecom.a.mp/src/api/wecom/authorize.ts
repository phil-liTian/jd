import request from '@/utils/request'
const api = '/api/enterprisewx'

// 项目企微账号授权配置管理

// 通讯录授权
// export function AuthorizeBindApp(data: any): Promise<unknown> {
//   return request({
//     url: api + '/authorize/bindApp',
//     data,
//   })
// }

// 通解绑讯录授权
export function AuthorizeCancelAppAuth(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/cancelAppAuth',
    data,
  })
}

// 通解微企管家授权
export function AuthorizeCancelAuth(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/cancelAuth',
    data,
  })
}

// 获取项目层授权信息
export function AuthorizeGetAuthInfo(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/getAuthInfo',
    data,
  })
}

// 获取集团层授权信息
export function AuthorizeGroupGetAuthInfo(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/group/getAuthInfo',
    data,
  })
}

// 获取企微入口配置
export function AuthorizeGetEnterConfig(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/getEnterConfig',
    data,
  })
}

// 更新企微入口配置
export function AuthorizeUpdateEnterConfig(data: any): Promise<unknown> {
  return request({
    url: api + '/authorize/updateEnterConfig',
    data,
  })
}
