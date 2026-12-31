import request from '@/utils/request'
import request2 from '@/utils/request2'
import { uploadFile } from '@/utils/img'
import { UpLoad, UpFile } from '@/api/upload'
import config from '@/utils/config'
import axios from 'axios'

export function getReceiptRecognitionList(data: any) {
  return request2({
    url: '/mc/offlineIdentify/onlineIdentify',
    data,
  })
}

export function intoDataset(data: any) {
  return request2({
    url: 'mc/offlineIdentify/intoDataset',
    data,
  })
}

// 离线票据识别相关API
export function getOfflineIdentifyList(data: any) {
  return request2({
    url: '/mc/offlineIdentify/getList',
    data,
  })
}

export function getOfflineIdentifyTask(data: any) {
  return request2({
    url: '/mc/offlineIdentify/getTask',
    data,
  })
}

// 导出离线识别任务
export function exportOfflineIdentifyTask(data: any) {
  return request2({
    url: '/mc/offlineIdentify/export',
    method: 'post',
    data,
  })
}

export function uploadOfflineIdentify(data: any) {
  const formData = new FormData()

  // 构造请求对象
  const requestData = data.request

  const requestBlob = new Blob([JSON.stringify(requestData)], {
    type: 'application/json'
  })

  formData.append('request', requestBlob)
  formData.append('file', data.file)

  return request2({
    url: '/mc/offlineIdentify/upload',
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}
