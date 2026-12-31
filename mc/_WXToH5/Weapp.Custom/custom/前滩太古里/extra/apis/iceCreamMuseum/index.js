import instance from '../instance';
const uri = {
    getIceCreamMuseumConfig: 'api/custom/TGL/GetIceCreamMuseumConfig',
    getMyCouponForIceCreamMuseum: 'api/custom/TGL/GetMyCouponForIceCreamMuseum',
    salesCountByDayRange: 'api/taikooli/TicketSales/SalesCountByDayRange',
    salesCountByDay: 'api/taikooli/TicketSales/SalesCountByDay',
    buySession: 'api/taikooli/TicketSales/BuySession',
    salesSessionByDayRange: 'api/taikooli/TicketSales/SalesSessionByDayRange',
    lockSession: 'api/taikooli/TicketSales/LockSession',
    notifySession: 'api/taikooli/TicketSales/NotifySession',
};
export const getIceCreamMuseumConfig = data => {
    return instance(uri.getIceCreamMuseumConfig, data);
};
/**
 * @describe: 获取券码
 * @user: holmes
 * @date: 2022/3/25
 * @params: http://yapi.mallcoo.cn/project/27/interface/api/16028
 * @return:
 */
export const getMyCouponForIceCreamMuseum = data => {
    return instance(uri.getMyCouponForIceCreamMuseum, data);
};
/**
 * @describe: 日历场次数量
 * @user: holmes
 * @date: 2022/6/29
 * @params:
 * @return:
 */
export const salesCountByDayRange = data => {
    return instance(uri.salesCountByDayRange, data);
};
export const salesCountByDay = data => {
    return instance(uri.salesCountByDay, data);
};
export const buySession = data => {
    return instance(uri.buySession, data);
};
/**
 * @describe: 按时间段查询某个活动的场次
 * @user: holmes
 * @date: 2022/8/15
 * @return:
 */
export const salesSessionByDayRange = data => {
    return instance(uri.salesSessionByDayRange, data);
};
/* 修改场次锁场次 */
export const lockSession = data => {
    return instance(uri.lockSession, data);
};
/* 通知扣库存 */
export const notifySession = data => {
    return instance(uri.notifySession, data);
};
