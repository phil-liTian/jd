import {ApiFunction, ApiRes} from '../../../../../@types/api'

import instance from '../instance'
const urls = {
  getForOpenCard: 'api/user/MallCardSetting/GetForOpenCard',
  isDoubleMember : 'api/custom/yjhj/IsDoubleMember',
}
/**
 * @describe: 获取开卡信息
 * @user: holmes
 * @date: 2022/7/28
 * @return:
 * @param { Object } data requestBody
 */

export const getForOpenCard = function (data?): Promise<ApiRes<{ IsRegisterOpenCard: boolean }>> {
  return instance(urls.getForOpenCard, data, false, { mallIdKey: 'MallID' })
}

export const getBaseUserInfo:ApiFunction<{ openID: string }, {Subscribe: number}> = (data) => instance('api/customv3/Common/GetBaseUserInfo', data, false, {
  'mallIdKey': 'mallID',
})

export const isDoubleMember:ApiFunction<unknown,number> = data => instance(urls.isDoubleMember, data)
