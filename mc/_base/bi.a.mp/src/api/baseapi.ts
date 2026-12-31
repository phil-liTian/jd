import request from '@/utils/request'

// 用户信息
export function getUserInfo() {
  return request({
    url: '/user/info',
    method: 'get',
  })
}

// 菜单
export function getMenuLoad() {
  return request({
    url: '/menu',
    method: 'get',
  })
}
// 菜单V3
export function getMenuV3Load() {
  return request({
    url: '/menu/v3',
    method: 'get',
  })
}
// 调整菜单顺序
export function rectifyOrder(param: any, data: any) {
  return request({
    url: '/menu/RectifyOrder',
    method: 'post',
    params: param,
    data: data,
  })
}

// 用户信息
export function getHomeInfo() {
  return request({
    url: '/home/info',
    method: 'get',
  })
}

export function getNews(data: any) {
  return request({
    url: '/home/news',
    method: 'get',
    params: data,
  })
}

export function closingNews(newsID: any) {
  return request({
    url: '/home/news?newsID=' + newsID,
    method: 'post',
  })
}

//获取项目绑定的项目
export function getProjectMalls() {
  return request({
    url: '/project/malls',
    method: 'get',
  })
}

//数据面板维保信息
export function getdashboardmaintInfo() {
  return request({
    url: '/project/maintInfo/dashboard',
    method: 'get',
  })
}

//用户快速检索
export function getUserRetrieval(params: any) {
  return request({
    url: '/user/retrieval',
    method: 'get',
    params,
  })
}

// 修改高亮颜色
export function putTheme(data: any) {
  return request({
    url: '/project/theme',
    method: 'put',
    data,
  })
}

// 修改单位
export function putAxisunit(data: any) {
  return request({
    url: '/project/axisunit',
    method: 'put',
    data,
  })
}
//页面水印配置
export function putWatermark(data: any) {
  return request({
    url: '/project/watermark',
    method: 'put',
    data: data,
  })
}
