import common from '../../../utils/common'
import { getLeaseItemDetail } from '../apis/index'
import getDoubleMemberUrl from '../../../extra/extraUtils/getDoubleMemberUrl'

export const doubleMemberUrl = function (params = {}) {
  return getDoubleMemberUrl({
    ...params,
    appName: '第三方租赁',
  })
}

export const levelList = [
  {
    name: '荟聚x宜家联名会员',
    level: 2,
    rule: '',
  },
  {
    name: '荟聚会员',
    level: 1,
    rule: '',
  },
  // {
  //   name: '非会员',
  //   level: 0,
  //   rule: '',
  // },
]
export function upLevel ({ currentTarget: { dataset: { level } } }) {
  if (level === 1) {
    common.goAuthPage(this.pageUrl)
  }
  if (level === 2) {
    common.goRoutePage(this.data.doubleMemberUrl)
  }
}

export function setLevelList (level, isCurrent) {
  const { levelList } = this.data
  this.setData({
    currentLevel: level,
    levelList: levelList.filter(n => (isCurrent ? n.level > level : n.level >= level) && !(level !== 1 && n.level === 1)),
  })
}

export function getItemDetail (id, lockerType, isSetServiceAmountConfigs = true) {
  return getLeaseItemDetail({
    deviceNo: id || this.options.id,
  }).then(res => {
    if (res.bizCode !== 1) {
      return
    }

    const { serviceChargeList, depositAmountConfigs } = res.data
    const { currentLevel: cardLevel } = this.data

    const selectedType = serviceChargeList.findIndex(n => n.lockerCount> 0) || ''
    this.setData({
      detail: res.data,
      selectedType: serviceChargeList.length > 1 ? selectedType : 0,
      currentDepositAmountConfigs: depositAmountConfigs.find(n => n.cardLevel === cardLevel) || {},
    })
    if (isSetServiceAmountConfigs) {
      setServiceAmountConfigs.call(this, serviceChargeList, lockerType || serviceChargeList[selectedType]?.lockerType, res.data)
    }
  })
}

function getPointsStr (detail = {}) {
  const { allowDeductionPoints, deductionBonus, deductionAmount } = detail
  return allowDeductionPoints ? `${deductionBonus}积分抵扣${deductionAmount}元` : ''
}

export function setServiceAmountConfigs (serviceChargeList, lockerType, detail) {
  if (!serviceChargeList) {
    return
  }
  const { cardLevel } = this.data
  let index = lockerType ? serviceChargeList.findIndex(n => n.lockerType === lockerType) : 0
  const { serviceAmountConfigs, ...amountConfig } = serviceChargeList[index] || {}
  const list = levelList.map(n => {
    const item = serviceAmountConfigs.find(m => n.level === m.cardLevel) || {}
    return {
      ...n,
      rule: item.amount || item.timeMinute ? `享${item.amount ? `${item.amount}元优惠` : `${parseFloat((item.timeMinute / 60).toFixed(1))}小时免费`}` : getPointsStr(detail),
    }
  })
  const currentLevelAmountConfig = serviceAmountConfigs.find(n => n.cardLevel === cardLevel) || {}
  if (!currentLevelAmountConfig.amount) {
    currentLevelAmountConfig.amount = parseFloat((currentLevelAmountConfig.timeMinute / amountConfig.timeMinute * amountConfig.amount).toFixed(2)) || 0
  } 
  this.setData({
    serviceChargeList,
    amountConfig,
    currentLevelAmountConfig: serviceAmountConfigs.find(n => n.cardLevel === cardLevel) || {},
    levelList: list,
    currentRule: list?.find(n => n.level === cardLevel),
  })
  if (cardLevel) {
    this.setLevelList(cardLevel)
  }
}


export const statusList = ['', '已完成', '已取消', '待支付押金', '待支付', '租借中', '租借中', '待支付', '待支付', '押金退款中', '押金退款失败', '遗失', '押金退款失败', '待支付']
