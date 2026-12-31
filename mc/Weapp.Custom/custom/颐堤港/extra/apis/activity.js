import instance from './instance'
import api from '../../utils/config/api'

const customV3Options = {
  mallIdKey: 'MallID',
}
const baseUrl = 'api/customv3/'
/**
 * @describe: 绑定购买和预约活动
 * @user: holmes
 * @date: 2024/1/30
 * @params:
 * @return:
 */

export const bindActivityTicketIDList = (data) => instance(`${baseUrl}YiDiGang/BindActivityTicketIDList`, data, true, customV3Options)
/**
 * @describe: 查询报名活动订单ID
 * @user: holmes
 * @date: 2024/1/30
 * @params:
 * @return:
 */
export const getActivityOrderByID = (data) => instance(`${baseUrl}YiDiGang/GetActivityOrderByID`, data, true, customV3Options)

export const getActivityOrderInfo = (data) => instance(`${baseUrl}YiDiGang/GetActivityOrderInfo`, data, true, customV3Options)
export const getAllActivityTicket = (data) => instance(`${baseUrl}YiDiGang/GetAllActivityTicket`, data, true, customV3Options)
export const cancelBindActivityTicketID = (data) => instance(`${baseUrl}YiDiGang/cancelBindActivityTicketID`, data, true, customV3Options)
export const getActivitySignDetail = (data) => instance(`${api.ApiRootUrl_Hui_Activity}GetActivitySignDetail`, data, true, customV3Options)

