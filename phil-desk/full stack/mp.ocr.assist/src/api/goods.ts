import request2 from '@/utils/request2'

// 商品数据集上传接口
export function uploadDataset(data: { file: File; name: string; description: string }) {
  const formData = new FormData()

  // 构造请求对象
  const requestData = {
    name: data.name,
    description: data.description,
  }

  const requestBlob = new Blob([JSON.stringify(requestData)], {
    type: 'application/json'
  })

  formData.append('request', requestBlob)
  formData.append('file', data.file)

  return request2({
    url: '/mc/goods/dataset/upload',
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 获取商品数据集列表
export function getDatasetList(data: { lastId?: number; prePageIndex: number; pageIndex: number; pageSize: number; datasetName?: string }) {
  return request2({
    url: '/mc/goods/dataset/getList',
    method: 'post',
    data,
  })
}

// 根据ID获取商品数据集
export function getDatasetById(datasetId: number) {
  return request2({
    url: '/mc/goods/dataset/getById',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 获取待标注/待复核的商品数据
export function getOne(datasetId: number, type: number) {
  return request2({
    url: '/mc/goods/datasetDetail/getOne',
    method: 'post',
    params: {
      datasetId,
      type,
    },
  })
}

// 商品标注 - 提交标签
export function labelAnnotate(data: any) {
  return request2({
    url: '/mc/goods/datasetDetail/annotate/label',
    method: 'post',
    data,
  })
}

// 商品标注 - 获取数据集详情列表
export function getDatasetDetailList(data: { datasetId: number; lastId?: number; prePageIndex: number; pageIndex: number; pageSize: number }) {
  return request2({
    url: '/mc/goods/datasetDetail/getList',
    method: 'post',
    data,
  })
}

// 商品复核 - 提交标签
export function labelReview(data: any) {
  return request2({
    url: '/mc/goods/datasetDetail/review/label',
    method: 'post',
    data,
  })
}

// 根据详情ID获取单条商品数据
export function getDatasetDetailById(detailId: number) {
  return request2({
    url: '/mc/goods/datasetDetail/getById',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 商品数据集详情导出
export function exportDatasetDetail(data: any) {
  return request2({
    url: '/mc/goods/datasetDetail/export',
    method: 'post',
    data,
  })
}

// 商品识别 - 标注
export function recognizeAnnotate(data: any) {
  return request2({
    url: '/mc/goods/datasetDetail/annotate/recognize',
    method: 'post',
    data,
  })
}

// 商品识别 - 复核
export function recognizeReview(data: any) {
  return request2({
    url: '/mc/goods/datasetDetail/review/recognize',
    method: 'post',
    data,
  })
}

// 返回上一步
export function goBack(detailId: number) {
  return request2({
    url: '/mc/goods/datasetDetail/back',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 获取下一条商品数据
export function getNext(request: any) {
  return request2({
    url: '/mc/goods/datasetDetail/getNext',
    method: 'post',
    data: request,
  })
}

// 获取上一条商品数据
export function getPre(request: any) {
  return request2({
    url: '/mc/goods/datasetDetail/getPre',
    method: 'post',
    data: request,
  })
}

// 重置商品数据
export function reset(detailId: number) {
  return request2({
    url: '/mc/goods/datasetDetail/reset',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 商品数据集全量分析
export function analysisDataset(datasetId: number) {
  return request2({
    url: '/mc/goods/datasetDetail/analysis',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 获取商品分析数据
export function getAnalysis(datasetId: number) {
  return request2({
    url: '/mc/goods/datasetDetail/getAnalysis',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

export default {
  getDatasetList,
  uploadDataset,
  getDatasetById,
  getOne,
  recognizeAnnotate,
  recognizeReview,
  labelAnnotate,
  labelReview,
  getDatasetDetailById,
  getDatasetDetailList,
  exportDatasetDetail,
  getNext,
  getPre,
  reset,
  goBack,
  analysisDataset,
  getAnalysis,
}