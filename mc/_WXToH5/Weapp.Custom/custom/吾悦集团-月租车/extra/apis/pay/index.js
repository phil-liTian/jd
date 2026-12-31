import instance from '../instance';
const uris = {
    payOfApply: 'api/customv3/WuYue/payOfApply',
    payOrderDetail: 'api/customv3/WuYue/payOrderDetail',
    payOrderbyApplyId: 'api/customv3/WuYue/payOrderbyApplyId',
    payOrderList: 'api/customv3/WuYue/payOrderList',
    cancelPay: 'api/customv3/WuYue/cancelPay',
};
export const payOfApply = function (data) {
    return instance(uris.payOfApply, data, false);
};
export const payOrderDetail = function (data) {
    return instance(uris.payOrderDetail, data, false);
};
export const payOrderbyApplyId = function (data) {
    return instance(uris.payOrderbyApplyId, data, true);
};
export const payOrderList = function (data) {
    return instance(uris.payOrderList, data, true);
};
export const cancelPay = function (data) {
    return instance(uris.cancelPay, data, false);
};
