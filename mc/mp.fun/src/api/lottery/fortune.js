import { request } from '@/utils/request'

export function addFortune(data) {
  return request({
    url: '/Lottery/V1/Fortune/AddFortune',
    data,
  })
}

export function editFortune(data) {
  return request({
    url: '/Lottery/V1/Fortune/EditFortune',
    data,
  })
}

export function delFortune(data) {
  return request({
    url: '/Lottery/V1/Fortune/DelFortune',
    data,
  })
}

export function updateShelfStatus(data) {
  return request({
    url: '/Lottery/V1/Fortune/UpdateShelfStatus',
    data,
  })
}

export function getPageList(data) {
  return request({
    url: '/Lottery/V1/Fortune/GetPageList',
    data,
  })
}
  export function adjustLimitCount(data) {
    return request({
      url: '/Lottery/V1/Fortune/AdjustLimitCount',
      data,
    })
  }

  export function adjustPrizeCount(data) {
    return request({
      url: '/Lottery/V1/Fortune/AdjustPrizeCount',
      data,
    })
  }


export function getFortuneByID(data) {
  return request({
    url: '/Lottery/V1/Fortune/GetFortuneByID',
    data,
  })
}

export function getDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Fortune/GetDrawRecordList',
    data,
  })
}
export function exportDrawRecord(data) {
  return request({
    url: '/Lottery/V1/Fortune/ExportDrawRecordList',
    data,
  })
}
export function getWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Fortune/GetWinRecordList',
    data,
  })
}

export function exportWinRecord(data) {
  return request({
    url: '/Lottery/V1/Fortune/ExportWinRecordList',
    data,
  })
}

export function closeFortune(data) {
  return request({
    url: '/Lottery/V1/Fortune/CloseFortune',
    data,
  })
}
