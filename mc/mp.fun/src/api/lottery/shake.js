import { request } from '@/utils/request'

//摇一摇活动
export function addShake(data) {
  return request({
    url: '/Lottery/V1/Shake/AddShake',
    data,
  })
}
export function copyShake(data) {
  return request({
    url: '/Lottery/V1/Shake/CopyShake',
    data,
  })
}
export function getShakeList(data) {
  return request({
    url: '/Lottery/V1/Shake/GetShakeList',
    data,
  })
}
export function modifyBaseShake(data) {
  return request({
    url: '/Lottery/V1/Shake/ModifyBaseShake',
    data,
  })
}
export function modifyPrizeShake(data) {
  return request({
    url: '/Lottery/V1/Shake/ModifyPrizeShake',
    data,
  })
}
export function deleteShake(data) {
  return request({
    url: '/Lottery/V1/Shake/DeleteShake',
    data,
  })
}

export function getShakeByID(data) {
  return request({
    url: '/Lottery/V1/Shake/GetShakeByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Shake/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Shake/ShelfOff',
    data,
  })
}
export function closeShake(data) {
  return request({
    url: '/Lottery/V1/Shake/CloseShake',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Shake/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Shake/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Shake/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Shake/GetPrizeMulti',
    data,
  })
}
export function getPrizeApi(data) {
  return request({
    url: '/Lottery/V1/MultiPrize/GetPrize',
    data,
  })
}
export function prizeShelfOff(data) {
  return request({
    url: '/Lottery/V1/Shake/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Shake/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Shake/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Shake/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Shake/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Shake/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Shake/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Shake/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Shake/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Shake/ExportWinRecordList',
    data,
  })
}

export function getPrizeList(data) {
  return request({
    url: '/Lottery/V1/Smash/GetPrizeMulti',
    data
  })
}







