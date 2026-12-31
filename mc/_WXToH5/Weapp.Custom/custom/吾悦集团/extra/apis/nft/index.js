import instance from '../instance'

const uris = {
  exchangeCollection: 'api/customv2/WuyueNFT/ExchangeCollection',
  getDigitalBannerList: 'api/customv2/WuyueNFT/GetDigitalBannerList',
  getDigitalCollectionList: 'api/customv2/WuyueNFT/GetDigitalCollectionList',
  getDigitalCollectionDetail: 'api/customv2/WuyueNFT/GetDigitalCollectionDetail',
  userIdentity: 'api/customv2/WuyueNFT/UserIdentity',
  buyCollection: 'api/customv2/WuyueNFT/BuyCollection',
  payOrderNotify: 'api/customv2/WuyueNFT/PayOrderNotify',
  getMyCollectionList: 'api/customv2/WuyueNFT/MyCollectionList',
  getMyOrderList: 'api/customv2/WuyueNFT/MyOrderList',
  getMyCollectionDetail: 'api/customv2/WuyueNFT/MyCollectionDetail',
  getOrderDetail: 'api/customv2/WuyueNFT/OrderDetail',
  getDigitalConfig: 'api/customv2/WuyueNFT/GetDigitalConfig',
}

/**
 * @describe: nft 兑换
 * @user: holmes
 * @date: 2021/12/10
 * @params:
 * @return:
 */

export const exchangeCollection = function(data) {
  return instance(uris.exchangeCollection, data)
}
/**
 * @describe: 获取首页banner
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const getDigitalBannerList = function(data) {
  return instance(uris.getDigitalBannerList, data)
}
/**
 * @describe: 获取藏品列表
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const getDigitalCollectionList = function(data) {
  return instance(uris.getDigitalCollectionList, data)
}
/**
 * @describe: 获取藏品详情
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const getDigitalCollectionDetail = function(data) {
  return instance(uris.getDigitalCollectionDetail, data)
}
/**
 * @describe: 身份认证
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const userIdentity = function(data) {
  return instance(uris.userIdentity, data)
}
/**
 * @describe: 购买 生成订单
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const buyCollection = function(data) {
  return instance(uris.buyCollection, data)
}
/**
 * @describe: 支付回调
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const payOrderNotify = function(data) {
  return instance(uris.payOrderNotify, data)
}
/**
 * @describe: 藏品记录列表
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const getMyCollectionList = function(data) {
  return instance(uris.getMyCollectionList, data)
}
/**
 * @describe: 订单列表
 * @user: holmes
 * @date: 2021/12/13
 * @params:
 * @return:
 */

export const getMyOrderList = function(data) {
  return instance(uris.getMyOrderList, data)
}
/**
 * @describe: 藏品记录跳转藏品详情
 * @user: holmes
 * @date: 2021/12/14
 * @params:
 * @return:
 */

export const getMyCollectionDetail = function(data) {
  return instance(uris.getMyCollectionDetail, data)
}

/**
 * @describe: 获取订单详情
 * @user: holmes
 * @date: 2021/12/14
 * @params:
 * @return:
 */

export const getOrderDetail = function(data) {
  return instance(uris.getOrderDetail, data)
}
/**
 * @describe: 获取配置
 * @user: holmes
 * @date: 2021/12/14
 * @params:
 * @return:
 */

export const getDigitalConfig = function(data) {
  return instance(uris.getDigitalConfig, data, false, {
    apiName: 'getDigitalConfig',
  })
}
