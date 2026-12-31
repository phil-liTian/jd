import instance from '../../../../extra/apis/instance'

import {customV3BaseUrl, customV3Options} from '../../../../extra/apis/apiConfig'
export const getMall = data => instance('api/home/Mall/Get', data, false ,{ mallIdKey: 'ID'})

export const verifyOwner = (data,showError) => instance(`${customV3BaseUrl}/ZHZX/VerifyOwner`, data, !showError,customV3Options)
export const sendSmSOwnerCode = data => instance(`${customV3BaseUrl}/ZHZX/SendSmSOwnerCode`, data, false,customV3Options)
export const receiveOwnerReward = data => instance(`${customV3BaseUrl}/ZHZX/ReceiveOwnerReward`, data, true,customV3Options)
