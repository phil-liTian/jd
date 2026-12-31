import request from "@/utils/request_shopping";

//获取秒杀商品列表
export function getSeckillProductListApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/GetSeckillSelectProduct',
    data,
  })
}
//获取秒杀活动列表
export function getSeckillActiveListApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/GetList',
    data,
  })
}

//获取秒杀活动详情
export function getSeckillActiveDetailApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/GetDetail',
    data,
  })
}
//保存秒杀活动详情
export function saveSeckillActiveApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/Save',
    data,
  })
}
//上线秒杀活动
export function onlineSeckillActiveApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/Online',
    data,
  })
}
//保存秒杀活动
export function offlineSeckillActiveApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/Offline',
    data,
  })
}
//删除秒杀活动
export function deleteSeckillActiveApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/Delete',
    data,
  })
}


