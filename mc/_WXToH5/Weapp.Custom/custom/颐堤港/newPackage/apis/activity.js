import instance from '../../extra/apis/instance'
const customV3Options = {
  mallIdKey: 'MallID',
}
/**
 * @describe: 获取活动对应的活动
 * @user: holmes
 * @date: 2024/1/30
 * @params:
 * @return:
 */

export const getActivityTicketConfig = (data) => instance('api/customv3/YiDiGang/GetActivityTicketConfig', data, true, customV3Options)

