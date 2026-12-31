import instance from './instance'

const uris = {
  getBestTradingList: 'api/customv3/YuBei/GetBestTradingList',
  getBestTradingDetail: 'api/customv3/YuBei/GetBestTradingDetail',
}
/**
 * @describe: 获取潮物列表
 * @user: holmes
 * @date: 2022/6/15
 * @params:
 * @return:
 */

export const getBestTradingList = data =>
  instance(uris.getBestTradingList, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 获取潮物详情
 * @user: holmes
 * @date: 2022/6/15
 * @params:
 * @return:
 */
export const getBestTradingDetail = data =>
  instance(uris.getBestTradingDetail, data, false, {
    mallIdKey: 'MallID',
  })
