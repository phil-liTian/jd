import { request } from '@/utils/request'

//大转盘活动
export function addRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/AddRotary',
    data,
  })
}
export function copyRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/CopyRotary',
    data,
  })
}
export function getRotaryList(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetRotaryList',
    data,
  })
}
export function modifyBaseRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/ModifyBaseRotary',
    data,
  })
}
export function modifyPrizeRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/ModifyPrizeRotary',
    data,
  })
}
export function deleteRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/DeleteRotary',
    data,
  })
}

export function getRotaryByID(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetRotaryByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Rotary/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Rotary/ShelfOff',
    data,
  })
}
export function closeRotary(data) {
  return request({
    url: '/Lottery/V1/Rotary/CloseRotary',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Rotary/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Rotary/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetPrizeMulti',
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
    url: '/Lottery/V1/Rotary/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Rotary/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Rotary/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Rotary/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Rotary/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Rotary/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Rotary/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Rotary/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Rotary/ExportWinRecordList',
    data,
  })
}

export function getPrizeList(data) {
  return request({
    url: '/Lottery/V1/Smash/GetPrizeMulti',
    data
  })
}







