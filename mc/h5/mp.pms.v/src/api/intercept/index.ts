import request from '@/utils/request'
import requestAndUpload from '@/utils/request_upload'



// 查询业务配置列表分页
export function getListPage(data: any): Promise<unknown> {
    return request({
      url: '/api/liteappintercept/businessconfig/getListPage',
      data,
    })
  }

  // 查询指定业务配置
export function getDetailById(data: any): Promise<unknown> {
    return request({
      url: '/api/liteappintercept/businessconfig/getDetailById',
      data,
    })
  }
  
  // 新增/编辑业务配置接口
  export function addOrUpdate(data: any): Promise<unknown> {
    return request({
      url: '/api/liteappintercept/businessconfig/addOrUpdate',
      data,
    })
  }
  
  // 发布配置
  export function publish(data: any): Promise<unknown> {
    return request({
      url: '/api/liteappintercept/businessconfig/publish',
      data,
    })
  }