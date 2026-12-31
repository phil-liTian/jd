import {statusList} from '../detail/config'

import {getLeaseOrderDetail} from '../apis/index'
export async function getOrderDetail (orderNo) {
  const res  = await getLeaseOrderDetail({
    orderNo,
  })
  if(res.bizCode !== 1) {
    return
  }
  const { orderStatus, useMinutes, ...detail} = res.data
  const { ufOrderAmount, ufPayAmount, bonusDeductionAmount } = detail
  detail.discountAmount = parseFloat((ufOrderAmount - ufPayAmount - (bonusDeductionAmount || 0)).toFixed(2))
  return {
    statusName: statusList[orderStatus],
    orderStatus,
    useMinutes,
    useMinutesStr: !useMinutes ? '' : useMinutes > 60 ? `${Math.floor(useMinutes / 60)}小时${useMinutes%60}分钟`: `${useMinutes}分钟`,
    ...detail,
  }
}
