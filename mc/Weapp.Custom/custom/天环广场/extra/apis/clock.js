import instance from './instance'

const uris = {
  getPunchInActivityList: 'api/customv3/YuBei/GetPunchInActivityList',
  getPunchInActivity: 'api/customv3/YuBei/GetPunchInActivity',
  getPunchInRecordList: 'api/customv3/YuBei/GetPunchInRecordList',
  punchIn: 'api/customv3/YuBei/PunchIn',
}
/**
 * @describe: 获取打卡活动列表
 * @user: holmes
 * @date: 2022/6/23
 * @params:
 * @return:
 */
export const getPunchInActivityList = data =>
  instance(uris.getPunchInActivityList, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 获取打卡详情
 * @user: holmes
 * @date: 2022/6/23
 * @params:
 * @return:
 */
export const getPunchInActivity = data =>
  instance(uris.getPunchInActivity, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 打卡记录
 * @user: holmes
 * @date: 2022/6/23
 * @params:
 * @return:
 */
export const getPunchInRecordList = data =>
  instance(uris.getPunchInRecordList, data, false, {
    mallIdKey: 'MallID',
  })
/**
 * @describe: 打卡
 * @user: holmes
 * @date: 2022/6/28
 * @params:
 * @return:
 */
export const punchIn = data =>
  instance(uris.punchIn, data, false, {
    mallIdKey: 'MallID',
  })
