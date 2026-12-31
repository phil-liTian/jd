/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 * @Description: 会员卡相关接口
 */
import instance from './instance'

const uris = {
  getMallCard: 'api/user/MallCard/Get',
  getCardBackground: 'api/customv3/TH/cardBackGround',
}

/**
 * @describe: 获取会员卡信息
 * @params: data - 请求参数，MallID 会自动添加
 * @return: Promise
 */
export const getMallCard = function (data) {
  return instance(uris.getMallCard, data, false, {
    mallIdKey: 'MallId',
  })
}

/**
 * @describe: 获取会员卡背景
 * @params: data - 请求参数，MallID 会自动添加
 * @return: Promise
 */
export const getCardBackground = function (data) {
  return instance(uris.getCardBackground, data)
}