import instance from './instance';
const uris = {
    getOrderStatistics: 'api/shopping/CustomOrder/GetOrderStatistics',
};
/**
 * @describe: 订单状态
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */
export const getOrderStatistics = data => instance(`${uris.getOrderStatistics}?mallID=${data.mallId}`, data);
