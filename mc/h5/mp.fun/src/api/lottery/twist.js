import { request } from '@/utils/request'

export function addApi(data) {
  return request({
    url: '/Lottery/V1/twist/add',
    data,
  })
}
export function getPageListApi(data) {
  return request({
    url: '/Lottery/V1/twist/getPageList',
    data,
  })
}
export function publishApi(data) {
  return request({
    url: '/Lottery/V1/twist/publish',
    data,
  })
}
export function getByIDApi(data) {
  return request({
    url: '/Lottery/V1/twist/getByID',
    data,
  })
}
export function updateApi(data) {
  return request({
    url: '/Lottery/V1/twist/update',
    data,
  })
}
export function getFakeDatasApi(data) {
  return request({
    url: '/Lottery/V1/twist/getFakeDatas',
    data,
  })
}
//


export function checkWinRecordApi(data) {
  return request({
    url: '/Lottery/V1/twist/checkWinRecord',
    data,
  })
}
export function changeCountApi(data) {
  return request({
    url: '/Lottery/V1/twist/changeCount',
    data,
  })
}
export function addPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/twist/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/twist/GetPrizeMulti',
    data,
  })
}
export function getPrizeApi(data) {
  return request({
    url: '/Lottery/V1/MultiPrize/GetPrize',
    data,
  })
}

export function changeShelfStatusApi(data) {
  return request({
    url: '/Lottery/V1/twist/changeShelfStatus',
    data,
  })
}
//


export function getDrawRecordPageListApi(data) {
  return request({
    url: '/Lottery/V1/twist/GetDrawRecordPageList',
    data,
  })
}


export function getWinRecordPageListApi(data) {
  return request({
    url: '/Lottery/V1/twist/GetWinRecordPageList',
    data,
  })
}

export function exportDrawRecord(data) {
  return request({
    url: '/Lottery/V1/twist/ExportDrawRecordList',
    data,
  })
}

export function exportWinRecord(data) {
  return request({
    url: '/Lottery/V1/twist/ExportWinRecordList',
    data,
  })
}

export function prizeShelfOnApi(data) {
  return request({
    url: '/Lottery/V1/twist/prizeshelfOn',
    data,
  })
}

export function prizeShelfOffApi(data) {
  return request({
    url: '/Lottery/V1/twist/prizeshelfOff',
    data,
  })
}
//活动下架

export function shelfOffApi(data) {
  return request({
    url: '/Lottery/V1/twist/shelfOff',
    data,
  })
}

export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/twist/AdjustPrizeCount',
    data,
  })
}

export function delTwist(data) {
  return request({
    url: '/Lottery/V1/twist/DelTwist',
    data,
  })
}

export function closeTwist(data) {
  return request({
    url: '/Lottery/V1/twist/CloseTwist',
    data,
  })
}










