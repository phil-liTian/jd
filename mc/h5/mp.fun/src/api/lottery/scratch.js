import { request } from '@/utils/request'

//大转盘活动
export function addScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/AddScratch',
    data,
  })
}
export function copyScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/CopyScratch',
    data,
  })
}
export function getScratchList(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetScratchList',
    data,
  })
}
export function modifyBaseScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/ModifyBaseScratch',
    data,
  })
}
export function modifyPrizeScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/ModifyPrizeScratch',
    data,
  })
}
export function deleteScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/DeleteScratch',
    data,
  })
}

export function getScratchByID(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetScratchByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Scratch/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Scratch/ShelfOff',
    data,
  })
}
export function closeScratch(data) {
  return request({
    url: '/Lottery/V1/Scratch/CloseScratch',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Scratch/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Scratch/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetPrizeMulti',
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
    url: '/Lottery/V1/Scratch/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Scratch/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Scratch/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Scratch/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Scratch/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Scratch/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Scratch/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Scratch/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Scratch/ExportWinRecordList',
    data,
  })
}

export function getPrizeList(data) {
  return request({
    url: '/Lottery/V1/Smash/GetPrizeMulti',
    data
  })
}







