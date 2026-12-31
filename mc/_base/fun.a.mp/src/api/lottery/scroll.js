import { request } from '@/utils/request'

//大转盘活动
export function addScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/AddScroll',
    data,
  })
}
export function copyScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/CopyScroll',
    data,
  })
}
export function getScrollList(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetScrollList',
    data,
  })
}
export function modifyBaseScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/ModifyBaseScroll',
    data,
  })
}
export function modifyPrizeScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/ModifyPrizeScroll',
    data,
  })
}
export function deleteScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/DeleteScroll',
    data,
  })
}

export function getScrollByID(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetScrollByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Scroll/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Scroll/ShelfOff',
    data,
  })
}
export function closeScroll(data) {
  return request({
    url: '/Lottery/V1/Scroll/CloseScroll',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Scroll/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Scroll/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetPrizeMulti',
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
    url: '/Lottery/V1/Scroll/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Scroll/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Scroll/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Scroll/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Scroll/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Scroll/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Scroll/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Scroll/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Scroll/ExportWinRecordList',
    data,
  })
}

export function getPrizeList(data) {
  return request({
    url: '/Lottery/V1/Smash/GetPrizeMulti',
    data
  })
}







