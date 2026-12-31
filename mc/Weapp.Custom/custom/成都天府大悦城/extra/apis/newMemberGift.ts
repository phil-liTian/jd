import instance from './instance'
import {ApiFunction} from '../../../../@types/api'

type couponItem = {
  couponName: string,
  hasGift: boolean,
  hasOpenPackage: boolean,
  info: string
}
/**
 * @describe: 获取新人礼包配置
 * @user: holmes
 * @date: 2023/4/11
 * @params:
 * @return:
 */
export const getGiftPackageConfig:ApiFunction<never, {
  couponInfoList: couponItem[]
}> = () => instance('api/customv3/CDDYC/GetGiftPackageConfig', {},false, {
  mallIdKey: 'MallID',
})

/**
 * @describe: 领取礼包
 * @user: holmes
 * @date: 2023/4/11
 * @params:
 * @return:
 */
export const receiveGiftCoupon:ApiFunction<{
  RuleNo: string
}, {
  couponInfoList: couponItem[]
}> = (data) => instance('api/customv3/CDDYC/ReceiveGiftCoupon', data,false, {
  mallIdKey: 'MallID',
})
