import { request } from '@/utils/request'

//大转盘活动
export function addXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/AddXBox',
    data,
  })
}
export function copyXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/CopyXBox',
    data,
  })
}
export function getXBoxList(data) {
  return request({
    url: '/Lottery/V1/XBox/GetXBoxList',
    data,
  })
}
export function modifyBaseXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/ModifyBaseXBox',
    data,
  })
}
export function modifyPrizeXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/ModifyPrizeXBox',
    data,
  })
}
export function deleteXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/DeleteXBox',
    data,
  })
}

export function getXBoxByID(data) {
  return request({
    url: '/Lottery/V1/XBox/GetXBoxByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/XBox/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/XBox/ShelfOff',
    data,
  })
}
export function closeXBox(data) {
  return request({
    url: '/Lottery/V1/XBox/CloseXBox',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/XBox/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/XBox/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/XBox/AddPrizeMulti',
    data,
  })
}
//奖品
export function delDraftPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/XBox/DelDraftPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/XBox/GetPrizeMulti',
    data,
  })
}
export function addPrizeMultiDraft(data) {
  return request({
    url: '/Lottery/V1/XBox/AddDraftPrizeMulti',
    data,
  })
}
export function prizeShelfOff(data) {
  return request({
    url: '/Lottery/V1/XBox/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/XBox/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/XBox/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/XBox/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/XBox/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/XBox/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/XBox/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/XBox/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/XBox/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/XBox/ExportWinRecordList',
    data,
  })
}


export function getGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/XBox/GetGlobalConfig',
    data,
  })
}

export function editGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/XBox/EditGlobalConfig',
    data,
  })
}






