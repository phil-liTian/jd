import { request } from '@/utils/request'

export function addApi(data) {
  return request({
    url: '/Lottery/V1/smash/add',
    data,
  })
}
export function getPageListApi(data) {
  return request({
    url: '/Lottery/V1/smash/getPageList',
    data,
  })
}
export function publishApi(data) {
  return request({
    url: '/Lottery/V1/smash/publish',
    data,
  })
}
export function getByIDApi(data) {
  return request({
    url: '/Lottery/V1/smash/getByID',
    data,
  })
}
export function updateApi(data) {
  return request({
    url: '/Lottery/V1/smash/update',
    data,
  })
}
export function getFakeDatasApi(data) {
  return request({
    url: '/Lottery/V1/smash/getFakeDatas',
    data,
  })
}
//


export function checkWinRecordApi(data) {
  return request({
    url: '/Lottery/V1/smash/checkWinRecord',
    data,
  })
}
export function changeCountApi(data) {
  return request({
    url: '/Lottery/V1/smash/changeCount',
    data,
  })
}
export function addPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/smash/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/smash/GetPrizeMulti',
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
    url: '/Lottery/V1/smash/changeShelfStatus',
    data,
  })
}
//


export function getDrawRecordPageListApi(data) {
  return request({
    url: '/Lottery/V1/smash/GetDrawRecordPageList',
    data,
  })
}


export function getWinRecordPageListApi(data) {
  return request({
    url: '/Lottery/V1/smash/GetWinRecordPageList',
    data,
  })
}

export function exportDrawRecord(data) {
  return request({
    url: '/Lottery/V1/smash/ExportDrawRecordList',
    data,
  })
}

export function exportWinRecord(data) {
  return request({
    url: '/Lottery/V1/smash/ExportWinRecordList',
    data,
  })
}

export function prizeShelfOnApi(data) {
  return request({
    url: '/Lottery/V1/smash/prizeshelfOn',
    data,
  })
}

export function prizeShelfOffApi(data) {
  return request({
    url: '/Lottery/V1/smash/prizeshelfOff',
    data,
  })
}
//活动下架

export function shelfOffApi(data) {
  return request({
    url: '/Lottery/V1/smash/shelfOff',
    data,
  })
}

export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/smash/AdjustPrizeCount',
    data,
  })
}

export function delSmash(data) {
  return request({
    url: '/Lottery/V1/smash/DelSmash',
    data,
  })
}

export function closeSmash(data) {
  return request({
    url: '/Lottery/V1/smash/CloseSmash',
    data,
  })
}










