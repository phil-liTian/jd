import request from '@/utils/request'

// 获取答题详情
export function GetAward(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/GetAward',
    data,
  })
}

// 获取问卷网地址
export function GoToSurvey(data: any): Promise<unknown> {
  return request({
    url: '/api/wenjuan/Survey/GoToSurvey',
    data,
  })
}

//获取当前mall的appid跟username
export function GetBasicAppMessageRequest(data: any): Promise<unknown> {
  return request({
    url: '/a/liteapp/api/WxMiniAppCode/GetBasicAppMessageRequest',
    data,
  })
}

// 获取WxConfig配置
export function GetWxConfig(data: any): Promise<unknown> {
  return request({
    url: '/api/home/MP/GetWxConfig',
    data,
  })
}
