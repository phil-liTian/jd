import request from '@/utils/request'

//文档列表
export function Getdoclist(id: number) {
  return request({
    url: '/docs/docinfos/list/' + id,
  })
}
//文档详情
export function Getdocdetail(id: number) {
  return request({
    url: '/docs/docinfos/docdetail/' + id,
  })
}

//新增文档
export function Postdoclist(data: object) {
  return request({
    url: '/docs/docinfos/article',
    data,
    method: 'post',
  })
}

//更新文档
export function Putdoclist(id: number, data: object) {
  return request({
    url: '/docs/docinfos/article/' + id,
    data,
    method: 'put',
  })
}

//删除文档
export function Deletedoclist(id: number) {
  return request({
    url: '/docs/docinfos/article/' + id,
    method: 'delete',
  })
}

//菜单
export function GetOperMenu(id: number) {
  return request({
    url: '/docs/docinfos/opermenu/' + id,
  })
}
//菜单
export function GetAllmenu() {
  return request({
    url: '/docs/docinfos/opermenu',
  })
}

// 菜单位置
export function PostRectifyOrder(data: Array<{}>) {
  return request({
    url: '/docs/docinfos/RectifyOrder',
    data,
    method: 'post',
  })
}

//获取业务字典
export function GetServiceGroup(id: number) {
  return request({
    url: '/docs/docinfos/servicegroup/' + id,
  })
}
//获取业务字典列表
export function GetServiceList(id: number) {
  return request({
    url: '/docs/docinfos/servicelist/' + id,
  })
}

//新增业务字典
export function PostService(data: object) {
  return request({
    url: '/docs/docinfos/service',
    data,
    method: 'post',
  })
}

//更新业务字典
export function PutService(id: number, data: object) {
  return request({
    url: '/docs/docinfos/service/' + id,
    data,
    method: 'put',
  })
}

//删除业务字典
export function DeleteService(id: number) {
  return request({
    url: '/docs/docinfos/service/' + id,
    method: 'delete',
  })
}

//获取业务相关文档列表
export function GetRelatedList(data: object) {
  return request({
    url: '/docs/docinfos/related/list',
    method: 'post',
    data,
  })
}

// 搜索关键字文档
export function PostOpersearch(data: object) {
  return request({
    url: '/docs/docinfos/opersearch',
    method: 'post',
    data,
  })
}

//公告
export function GetNoticeList(data: object) {
  return request({
    url: '/docs/docinfos/notice/list',
    method: 'post',
    data,
  })
}
