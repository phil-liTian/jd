import instance from './instance';
import { ApiRootUrl_Hui_Promotion as ApiRootUrlHuiPromotion, ApiRootUrl_Hui_Activity as ApiRootUrlHuiActivity } from '../../utils/config/api';
const apiHui = ApiRootUrlHuiPromotion.replace('Promotion/', '');
export const getActiveList = function getActiveList(data) {
    return instance(`${ApiRootUrlHuiPromotion}GetList`, data);
};
/**
 * @describe: 根据券ID获取订单列表
 * @user: holmes
 * @date: 2022/3/28
 * @params:
 * @return:
 */
export const getDZSignOrderListByCouponIds = function getDZSignOrderListByCouponIds(data) {
    return instance(`${ApiRootUrlHuiActivity}GetDZSignOrderListByCouponIds`, data);
};
export const getActivityCalendarSignList = function getActivityCalendarSignList(data) {
    return instance(`${ApiRootUrlHuiActivity}GetActivityCalendarSignList`, data);
};
export const getActivityInfo = function getActivityInfo(data) {
    return instance(`${ApiRootUrlHuiActivity}GetActivityInfo`, data);
};
export const getChoiseSessionList = function getChoiseSessionList(data) {
    return instance(`${ApiRootUrlHuiActivity}GetChoiseSessionList`, data);
};
export const getActivitySignDetail = function getActivitySignDetail(data) {
    return instance(`${ApiRootUrlHuiActivity}GetActivitySignDetail`, data);
};
/**
 * @describe: 修改场次获取场次列表
 * @user: holmes
 * @date: 2022/8/9
 * @return:
 * @param { object } data 字符串
 */
export const getSessionList = function getSessionList(data) {
    return instance(`${apiHui}Customized/getSessionList`, data);
};
/**
 * @describe: 修改报名信息
 * @user: holmes
 * @date: 2022/8/10
 * @return:
 */
export const changeSignInformation = function changeSignInformation(data) {
    return instance(`${apiHui}Customized/ChangeSignInformation`, data);
};
/**
 * @describe: 获取实名认证信息
 * @user: holmes
 * @date: 2022/8/11
 * @return:
 */
export const getOrderRealName = function getOrderRealName(data) {
    return instance(`${apiHui}Customized/GetOrderRealName`, data);
};
