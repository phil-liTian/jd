import instance from '../../../extra/apis/instance'
import {customV3Options,customV3BaseUrl} from '../../../extra/apis/apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/54190
 * @user: holmes
 * @date: 2024/10/28
 * @params:
 * @return:
 */

export  const getProductList = data => instance(`${customV3BaseUrl}/GHTicket/GetProductList`, data, false,customV3Options)
export  const getProductDayPartStockList = data => instance(`${customV3BaseUrl}/GHTicket/GetProductDayPartStockList`, data, false,customV3Options)
export  const createOrder = data => instance(`${customV3BaseUrl}/GHTicket/CreateOrder`, data, true,customV3Options)
export  const getProductPriceList = data => instance(`${customV3BaseUrl}/GHTicket/GetProductPriceList`, data, false,customV3Options)
export  const getProductDetail = data => instance(`${customV3BaseUrl}/GHTicket/GetProductDetail`, data, false,customV3Options)
export  const getOrderList = data => instance(`${customV3BaseUrl}/GHTicket/GetOrderList`, data, false,customV3Options)
export  const getOrder = data => instance(`${customV3BaseUrl}/GHTicket/GetOrder`, data, false,customV3Options)
export  const refundOrder = data => instance(`${customV3BaseUrl}/GHTicket/RefundOrder`, data, false,customV3Options)

