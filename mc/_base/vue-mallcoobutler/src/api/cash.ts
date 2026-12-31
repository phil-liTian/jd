// import request from "@/utils/request"
import request from '@/utils/request_shopping'
import qs from 'qs'
import config from '../utils/config'

export function getShopInfo(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: '/API/UserManager/GetShopInfo',
    data,
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function getUserInfo(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: `/API/UserManager/GetUserInfo`,
    data,
  })
}

export function fundBalanceQuery(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: '/API/fund/FundBalanceQuery',
    data,
  })
}

export function fundWithDrawRecord(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: '/API/fund/FundWithDrawRecord',
    data,
  })
}

export function fundWithDrawRecordDetail(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: '/API/fund/FundWithDrawRecordDetail',
    data,
  })
}

export function fundWithdraw(data = {}) {
  return request({
    baseURL: config.m2Domain,
    withCredentials: true,
    url: '/API/fund/FundWithdraw',
    data,
  })
}

export function channelAccountInfoQuery(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/ChannelAccountInfoQuery`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function getBillAcquireRecord(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/GetBillAcquireRecord`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function createBillExportTask(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/CreateBillExportTask`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function getShopFundReceiptExpense(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/GetShopFundReceiptExpense`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function queryShopApplyAccounts(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/QueryShopApplyAccounts`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function getMallShopSignInfo(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/MallShopApplyApi/QueryMallShopSignInfo`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}

export function getBalanceAccountDetail(data = {}) {
  return request({
    baseURL: config.pay,
    withCredentials: true,
    url: `/api/FundApi/QueryShopPaymentDetail`,
    data: qs.stringify(data),
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
    },
  })
}
