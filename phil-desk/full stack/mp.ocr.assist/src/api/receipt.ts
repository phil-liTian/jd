import request2 from '@/utils/request2'

// 数据集上传接口
export function uploadDataset(data: { file: File; datasetName: string; description: string; attributes: string[] }) {
  const formData = new FormData()

  // 构造请求对象
  const requestData = {
    datasetName: data.datasetName,
    description: data.description,
    attributes: data.attributes,
  }

  const requestBlob = new Blob([JSON.stringify(requestData)], {
    type: 'application/json'
  })

  formData.append('request', requestBlob)
  formData.append('file', data.file)

  return request2({
    url: '/mc/recognize/dataset/upload',
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 获取数据集列表
export function getDatasetList(data: { lastId?: number; prePageIndex: number; pageIndex: number; pageSize: number; datasetName?: string }) {
  return request2({
    url: '/mc/recognize/dataset/getList',
    method: 'post',
    data,
  })
}

export function getDatasetById(datasetId: number) {
  return request2({
    url: '/mc/recognize/dataset/getById',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 获取待标注 / 待复核数据
export function getOne(datasetId: number, type: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/getOne',
    method: 'post',
    params: {
      datasetId,
      type,
    },
  })
}

// 提交标签接口（标注）
export function labelAnnotate(data: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/annotate/label',
    method: 'post',
    data,
  })
}

// 获取数据集详情列表
export function getDatasetDetailList(data: { datasetId: number; lastId?: number; prePageIndex: number; pageIndex: number; pageSize: number }) {
  return request2({
    url: '/mc/recognize/datasetDetail/getList',
    method: 'post',
    data,
  })
}

// 提交标签接口（二次标注）
export function labelReview(data: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/review/label',
    method: 'post',
    data,
  })
}

// 获取单条数据集详情
export function getDatasetDetailById(detailId: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/getById',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 数据集详情导出接口
export function exportDatasetDetail(data: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/export',
    method: 'post',
    data,
  })
}

// 标注
export function recognizeAnnotate(data: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/annotate/recognize',
    method: 'post',
    data,
  })
}

//复核
export function recognizeReview(data: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/review/recognize',
    method: 'post',
    data,
  })
}

// 返回接口
export function goBack(detailId: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/back',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 获取下一条数据
export function getNext(request: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/getNext',
    method: 'post',
    data: request,
  })
}

// 获取上一条数据
export function getPre(request: any) {
  return request2({
    url: '/mc/recognize/datasetDetail/getPre',
    method: 'post',
    data: request,
  })
}

// 重置
export function reset(detailId: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/reset',
    method: 'post',
    params: {
      detailId,
    },
  })
}

// 全量分析数据
export function analysisDataset(datasetId: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/analysis',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 获取分析数据
export function getAnalysis(datasetId: number) {
  return request2({
    url: '/mc/recognize/datasetDetail/getAnalysis',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 获取在线数据集数量
export function getOnlineDatasetCount(data: {
  datasetName: string
  description: string
  attributes: string[]
  createTimeStart: string
  createTimeEnd: string
  batchStatus?: number
  manualIdentifyOwner?: number
  manualIdentify?: boolean
  aiIdentifyStatus?: number
  consumeStatus?: number
  mallIdList?: number[]
}) {
  return request2({
    url: '/mc/recognize/dataset/getOnlineDatasetCount',
    method: 'post',
    data,
  })
}

// 上传在线数据集
export function uploadOnlineDataset(data: {
  datasetName: string
  description: string
  attributes: string[]
  createTimeStart: string
  createTimeEnd: string
  batchStatus?: number
  manualIdentifyOwner?: number
  manualIdentify?: boolean
  aiIdentifyStatus?: number
  consumeStatus?: number
  mallIdList?: number[]
}) {
  return request2({
    url: '/mc/recognize/dataset/uploadOnline',
    method: 'post',
    data,
  })
}

// 获取商场简单列表
export function getMallSimpleList() {
  return request2({
    url: 'public/getMallSimpleList',
    method: 'post',
    data: {
      searchKey: '',
      groupId: ''
    }
  })
}

// 锁定数据集
export function lockDataset(datasetId: number) {
  return request2({
    url: '/mc/recognize/dataset/lock',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

// 解锁数据集
export function unlockDataset(datasetId: number) {
  return request2({
    url: '/mc/recognize/dataset/unlock',
    method: 'post',
    params: {
      datasetId,
    },
  })
}
