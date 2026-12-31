import instance from '../instance'

const uris = {
  getBlockAndFloor: 'api/home/shop/GetBlockAndFloor',
  getListMallCategory: 'api/home/shop/GetListMallCategory',
  getMallConfigGetByMallID: 'api/home/MallConfig/GetByMallID',
  getShopList: 'api/home/shop/GetList',
  getShopDetail: 'api/home/shop/get',
  getRecommendList: 'api/content/Recommend/GetRecommend',
  getShopActive: 'api/home/Shop/GetPG_ByShop',
  getCommentList: 'api/home/Comment/GetList',
  getIsLaud: 'api/home/shop/IsLaud',
  laudInsertAsy: 'api/home/shop/LaudInsertAsy',
  favourite: 'api/home/shop/Favourite',
  getIsCollection: 'api/home/shop/IsCollection',
  getLineStatusBatch: 'api/catering/Restaurant/GetLineStatusBatch',
}
/**
 * @describe: 商户总览首页筛选区选项
 * @user: holmes
 * @date: 2021/11/23
 * @params:
 * @return:
 */

export const getBlockAndFloor = function(data) {
  return instance(uris.getBlockAndFloor, data, false)
}
/**
 * @describe: 商户分类
 * @user: holmes
 * @date: 2021/11/24
 * @params:
 * @return:
 */

export const getListMallCategory = function(data) {
  return instance(uris.getListMallCategory, data, false)
}
/**
 * @describe: 商户排序
 * @user: holmes
 * @date: 2021/11/24
 * @params:
 * @return:
 */

export const getMallConfigGetByMallID = function(data) {
  return instance(uris.getMallConfigGetByMallID, data, false)
}

/**
 * @describe: 获取商户列表
 * @user: holmes
 * @date: 2021/11/24
 * @params:
 * @return:
 */

export const getShopList = function(data) {
  return instance(uris.getShopList, data, false)
}

/**
 * @describe: 推荐位
 * @user: holmes
 * @date: 2021/11/25
 * @params:
 * @return:
 */
export const getRecommendList = function(data) {
  return instance(uris.getRecommendList, data, false)
}
/**
 * @describe: 商户详情
 * @user: holmes
 * @date: 2021/11/25
 * @params:
 * @return:
 */

export const getShopDetail = function(data) {
  return instance(uris.getShopDetail, data, false)
}
/**
 * @describe: 获取商户详情下的优惠、活动等数据
 * @user: holmes
 * @date: 2021/11/26
 * @params:
 * @return:
 */

export const getShopActive = function(data) {
  return instance(uris.getShopActive, data, false)
}

/**
 * @describe: 获取评论列表
 * @user: holmes
 * @date: 2021/11/26
 * @params:
 * @return:
 */

export const getCommentList = function(data) {
  return instance(uris.getCommentList, data, false)
}
/**
 * @describe: 点赞
 * @user: holmes
 * @date: 2021/11/26
 * @params:
 * @return:
 */

export const getIsLaud = function(data) {
  return instance(uris.getIsLaud, data, false)
}
export const laudInsertAsy = function(data) {
  return instance(uris.laudInsertAsy, data, false)
}
/**
 * @describe: 收藏
 * @user: holmes
 * @date: 2021/11/26
 * @params:
 * @return:
 */

export const favourite = function(data) {
  return instance(uris.favourite, data, false)
}
export const getIsCollection = function(data) {
  return instance(uris.getIsCollection, data, false)
}

export const getLineStatusBatch = function getLineStatusBatch(data) {
  return instance(uris.getLineStatusBatch, data, false)
}
