import instance from './instance'

const uris = {
  getDrawLotsList: 'api/customv3/YuBei/GetDrawLotsList',
  getDrawLotsDetail: 'api/customv3/YuBei/GetDrawLotsDetail',
  confirmTheDraw: 'api/customv3/YuBei/ConfirmTheDraw',
  getDrawLotsTopImage: 'api/customv3/YuBei/GetDrawLotsTopImage',
  getDrawLotsRecord: 'api/customv3/YuBei/GetDrawLotsRecord',
  getDrawLotsRecordInfo: 'api/customv3/YuBei/GetDrawLotsRecordInfo',
}
/**
 * @describe: 获取列表
 * @user: holmes
 * @date: 2022/6/15
 * @params:
 * @return:
 */

export const getDrawLotsList = data =>
  instance(uris.getDrawLotsList, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 获取详情
 * @user: holmes
 * @date: 2022/6/15
 * @params:
 * @return:
 */
export const getDrawLotsDetail = data =>
  instance(uris.getDrawLotsDetail, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 列表头图
 * @user: holmes
 * @date: 2022/6/17
 * @params:
 * @return:
 */
export const getDrawLotsTopImage = data =>
  instance(uris.getDrawLotsTopImage, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 提交抽签
 * @user: holmes
 * @date: 2022/6/17
 * @params:
 * @return:
 */
export const confirmTheDraw = data =>
  instance(uris.confirmTheDraw, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 当前用户的抽签记录
 * @user: holmes
 * @date: 2022/6/20
 * @params:
 * @return:
 */
export const getDrawLotsRecord = data =>
  instance(uris.getDrawLotsRecord, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 抽签记录详情
 * @user: holmes
 * @date: 2022/6/20
 * @params:
 * @return:
 */
export const getDrawLotsRecordInfo = data =>
  instance(uris.getDrawLotsRecordInfo, data, false, {
    mallIdKey: 'MallID',
  })
