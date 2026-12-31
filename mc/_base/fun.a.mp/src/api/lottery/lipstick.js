import { request } from '@/utils/request'

export function editLSConfig(data) {
  return request({
    url: '/Lottery/V1/Lipstick/EditLSConfig',
    data,
  })
}
export function getLSConfig(data) {
  return request({
    url: '/Lottery/V1/Lipstick/GetLSConfig',
    data,
  })
}
export function addApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/add',
    data,
  })
}
export function getPageListApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/getPageList',
    data,
  })
}
export function publishApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/publish',
    data,
  })
}
export function shelfOffApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/ShelfOff',
    data,
  })
}
export function getByIDApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/getByID',
    data,
  })
}
export function updateApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/update',
    data,
  })
}
export function getFakeDatasApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/getFakeDatas',
    data,
  })
}
//


export function checkWinRecordApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/checkWinRecord',
    data,
  })
}
export function changeCountApi(data) {
  return request({
    url: '/Lottery/V1/Lipstick/changeCount',
    data,
  })
}

export function getDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Lipstick/GetDrawRecordList',
    data,
  })
}

export function exportDrawRecord(data) {
  return request({
    url: '/Lottery/V1/Lipstick/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Lipstick/GetWinRecordList',
    data,
  })
}

export function exportWinRecord(data) {
  return request({
    url: '/Lottery/V1/Lipstick/ExportWinRecordList',
    data,
  })
}

export function GetPassRecordList(data) {
  return request({
    url: '/Lottery/V1/Lipstick/GetPassRecordList',
    data,
  })
}

export function delLipstic(data) {
  return request({
    url: '/Lottery/V1/Lipstick/DelLipstic',
    data,
  })
}

export function closeLipstic(data) {
  return request({
    url: '/Lottery/V1/Lipstick/CloseLipstic',
    data,
  })
}




