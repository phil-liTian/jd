import request2 from '@/utils/request2'

// 模型上传接口
export function uploadModel(data: {
  modelName: string
  transition: Record<number, string>
}) {
  return request2({
    url: '/mc/detectModel/upload',
    method: 'post',
    data,
  })
}

// 获取模型列表
export function getModelList(data: {
  lastId?: number
  prePageIndex: number
  pageIndex: number
  pageSize: number
  modelName?: string
}) {
  return request2({
    url: '/mc/detectModel/getList',
    method: 'post',
    data,
  })
}

// 删除模型
export function deleteModel(modelId: number) {
  return request2({
    url: '/mc/detectModel/delete',
    method: 'post',
    params: {
      id: modelId
    },
  })
}

// 获取模型详情
export function getModelById(modelId: number) {
  return request2({
    url: '/mc/detectModel/getById',
    method: 'post',
    params: {
      modelId
    },
  })
}

// 更新模型
export function updateModel(data: {
  id: number
  modelName: string
  transition: Record<number, string>
}) {
  return request2({
    url: '/mc/detectModel/update',
    method: 'post',
    data,
  })
}