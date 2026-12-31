import { request } from '@/utils/request'

//大转盘活动
export function addGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/AddGuess',
    data,
  })
}
export function copyGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/CopyGuess',
    data,
  })
}
export function getGuessList(data) {
  return request({
    url: '/Lottery/V1/Guess/GetGuessList',
    data,
  })
}
export function modifyBaseGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/ModifyBaseGuess',
    data,
  })
}
export function modifyPrizeGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/ModifyPrizeGuess',
    data,
  })
}
export function deleteGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/DeleteGuess',
    data,
  })
}

export function getGuessByID(data) {
  return request({
    url: '/Lottery/V1/Guess/GetGuessByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Guess/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Guess/ShelfOff',
    data,
  })
}
export function closeGuess(data) {
  return request({
    url: '/Lottery/V1/Guess/CloseGuess',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Guess/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Guess/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Guess/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Guess/GetPrizeMulti',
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
    url: '/Lottery/V1/Guess/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Guess/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Guess/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Guess/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Guess/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Guess/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Guess/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Guess/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Guess/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Guess/ExportWinRecordList',
    data,
  })
}


export function getGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/Guess/GetGlobalConfig',
    data,
  })
}

export function editGlobalConfig(data) {
  return request({
    url: '/Lottery/V1/Guess/EditGlobalConfig',
    data,
  })
}

export function getAllLotteryGuess(data) {
  return request({
    url: "/Lottery/V1/Guess/GetAllLotteryGuess",
    data
  });
}






