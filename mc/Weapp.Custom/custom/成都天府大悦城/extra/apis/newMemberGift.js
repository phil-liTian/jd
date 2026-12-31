import instance from './instance';
/**
 * @describe: 获取新人礼包配置
 * @user: holmes
 * @date: 2023/4/11
 * @params:
 * @return:
 */
export const getGiftPackageConfig = () => instance('api/customv3/CDDYC/GetGiftPackageConfig', {}, false, {
    mallIdKey: 'MallID',
});
/**
 * @describe: 领取礼包
 * @user: holmes
 * @date: 2023/4/11
 * @params:
 * @return:
 */
export const receiveGiftCoupon = (data) => instance('api/customv3/CDDYC/ReceiveGiftCoupon', data, false, {
    mallIdKey: 'MallID',
});
