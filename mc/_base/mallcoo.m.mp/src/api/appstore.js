import { request } from '@/utils/request'

//获取轮播图列表
export function GetScrollPictureList() {
  return request({
    url: '/appstore/m/Plugin/GetScrollPictureList'
  })
}
//获取一级、二级分类列表
export function GetPluginTypeList() {
  return request({
      url: '/appstore/m/Plugin/GetPluginTypeList'
  })
}
//获取插件列表
export function GetPluginList(data) {
  return request({
      url: '/appstore/m/Plugin/GetPluginList',
      data
  })
}
//获取插件详情
export function GetPluginDetial(data) {
  return request({
      url: '/appstore/m/Plugin/GetPluginDetial',
      data
  })
}

