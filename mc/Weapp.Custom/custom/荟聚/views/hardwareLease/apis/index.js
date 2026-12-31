import instance from '../../../extra/apis/instance'
import { customV3BaseUrl, customV3Options } from '../../../extra/apis/apiConfig'
import common from '../../../utils/common'

const getBaseParams = function () {
  return {
    uuid: common.getLigthUID(),
  }
}

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/52291
 * @user: holmes
 * @date: 2024/5/28
 * @params:
 * @return:
 */
export const getLeaseItemDetail = data => instance(`${customV3BaseUrl}/HJLease/GetLeaseItemDetail`, Object.assign({}, data, getBaseParams()), false, customV3Options)



export const leaseItem = data => instance(`${customV3BaseUrl}/HJLease/LeaseItem`, Object.assign({}, data, getBaseParams()), true, customV3Options)




export const getLeaseOrder = data => instance(`${customV3BaseUrl}/HJLease/GetLeaseOrder`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const getLeaseOrderDetail = data => instance(`${customV3BaseUrl}/HJLease/GetLeaseOrderDetail`, Object.assign({}, data, getBaseParams()), false, {
  ...customV3Options,
  noShowLoading: true,
})

export const payAmountByOrderNo = data => instance(`${customV3BaseUrl}/HJLease/PayAmountByOrderNo`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const preUsageFee = data => instance(`${customV3BaseUrl}/HJLease/PreUsageFee`, Object.assign({}, data, getBaseParams()), false, {
  ...customV3Options,
  noShowLoading: true,
})

export const openCabinet = data => instance(`${customV3BaseUrl}/HJLease/OpenCabinet`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const returnUmbrella = data => instance(`${customV3BaseUrl}/HJLease/ReturnUmbrella`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const canUseNumber = data => instance(`${customV3BaseUrl}/HJLease/CanUseNumber`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const cancelLeaseOrder = data => instance(`${customV3BaseUrl}/HJLease/CancelLeaseOrder`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const getAreaDevices = data => instance(`${customV3BaseUrl}/HJLease/GetAreaDevices`, Object.assign({}, data, getBaseParams()), false, customV3Options)


