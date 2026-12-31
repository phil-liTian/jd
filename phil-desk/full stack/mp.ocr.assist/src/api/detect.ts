import request2 from '@/utils/request2'
import type { Ref, UnwrapRef } from 'vue'

/** 获取所有模型列表（用于下拉选择） */
export function getAllModels() {
  return request2({
    url: '/mc/detectModel/getAllList',
    method: 'post',
  })
}

/** 获取检测数据集列表 */
export function getDatasetList(data: any) {
  return request2({
    url: '/mc/detect/dataset/getList',
    method: 'post',
    data,
  })
}

/** 上传数据集 */
export function uploadDataset(data: any) {
  return request2({
    url: '/mc/detect/dataset/upload',
    method: 'post',
    fulldata: true,
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

/** 获取识别数据 */
export function getDetectDatasetDetail(params: { datasetId: string | number; type: number }) {
  return request2({
    url: 'mc/detect/datasetDetail/getOne',
    method: 'post',
    params,
  })
}

/** 标注接口 */
export function annotateDataset(data: any) {
  return request2({
    url: '/mc/detect/datasetDetail/annotate',
    method: 'post',
    data,
  })
}

/** 复核接口 */
export function reviewDataset(data: any) {
  return request2({
    url: '/mc/detect/datasetDetail/review',
    method: 'post',
    data,
  })
}

/** 重标接口 */
export function checkDataset(data: any) {
  return request2({
    url: '/mc/detect/datasetDetail/check',
    method: 'post',
    data,
  })
}

/** 返回接口 */
export function goBack(detailId: number) {
  return request2({
    url: '/mc/detect/datasetDetail/back',
    method: 'post',
    params: { detailId },
  })
}

/** 获取检测数据集详情列表 */
export function getDetectDetailList(data: any) {
  return request2({
    url: '/mc/detect/datasetDetail/getList',
    method: 'post',
    data,
  })
}

/** 导出数据 */
export function exportData(data: any) {
  return request2({
    url: '/mc/detect/datasetDetail/export',
    method: 'post',
    data,
  })
}

/** 根据ID获取数据集信息 */
export function getDatasetById(datasetId: number) {
  return request2({
    url: '/mc/detect/dataset/getById',
    method: 'post',
    params: {
      datasetId,
    },
  })
}

/** 获取下一条数据 */
export function getNext(request: any) {
  return request2({
    url: '/mc/detect/datasetDetail/getNext',
    method: 'post',
    data: request,
  })
}

/** 获取上一条数据 */
export function getPre(request: any) {
  return request2({
    url: '/mc/detect/datasetDetail/getPre',
    method: 'post',
    data: request,
  })
}

/** 重置 */
export function reset(detailId: number) {
  return request2({
    url: '/mc/detect/datasetDetail/reset',
    method: 'post',
    params: {
      detailId,
    },
  })
}

/** 根据detailId获取单条数据详情 */
export function getDetailById(detailId: number) {
  return request2({
    url: '/mc/detect/datasetDetail/getById',
    method: 'post',
    params: {
      detailId,
    },
  })
}
