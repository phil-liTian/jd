import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'

/**
* @describe: https://yapi.mallcoo.cn/project/411/interface/api/53422
* @user: holmes
* @date: 2024/08/12 16:31:39
* @params:
* @return:
*/
export const certificationHandler = data => instance(`${customV3BaseUrl}/GH/OwnerAuth`, data, false, customV3Options)
export const sendSmSCode = data => instance(`${customV3BaseUrl}/GH/SendSmSCode`, data, false, customV3Options)
export const acceptInvite = data => instance(`${customV3BaseUrl}/GH/AcceptInvite`, data, false, customV3Options)
export const getInviteRecord = data => instance(`${customV3BaseUrl}/GH/GetInviteRecord`, data, false, customV3Options)
export const isCheckOwner = data => instance(`${customV3BaseUrl}/GH/IsCheckOwner`, data, false, customV3Options)
/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/54235
 * @user: holmes
 * @date: 2024/11/15
 * @params:
 * @return:
 */
export const getTotalPoint = data => instance(`${customV3BaseUrl}/GH/GetTotalPoint`, data, false, customV3Options)
export const stepSync = data => instance(`${customV3BaseUrl}/GH/StepSync`, data, true, customV3Options)

// 南京光环来宾楼 - 首页配置查询
export const getNJGHHomePageConfig = data => instance(`${customV3BaseUrl}/NJGH/GetHomePageConfig`, data, false, customV3Options)
// 南京光环来宾楼 - 壁画空间配置查询
export const getNJGHMuralSpaceConfig = data => instance(`${customV3BaseUrl}/NJGH/GetMuralSpaceConfig`, data, false, customV3Options)
// 南京光环来宾楼 - 参观预约配置查询（栏目/票种/时间段）
export const getNJGHReservationConfig = data => instance(`${customV3BaseUrl}/NJGH/GetReservationConfig`, data, false, customV3Options)
// 南京光环来宾楼 - 提交预约（统一下单：免费直提 / 收费创建订单返回 PayOrderId）
export const submitNJGHReservation = data => instance(`${customV3BaseUrl}/NJGH/SubmitReservation`, data, true, customV3Options)
// 南京光环来宾楼 - 查询时间段剩余量
export const getNJGHTimeSlotStock = data => instance(`${customV3BaseUrl}/NJGH/GetTimeSlotStock`, data, false, customV3Options)
// 南京光环来宾楼 - 查询我的预约订单列表
export const getNJGHMyReservationOrders = data => instance(`${customV3BaseUrl}/NJGH/GetMyReservationOrders`, data, false, customV3Options)
// 南京光环来宾楼 - 取消预约
export const cancelNJGHReservation = data => instance(`${customV3BaseUrl}/NJGH/CancelReservation`, data, true, customV3Options)
// 南京光环来宾楼 - 取消主订单支付（入参 OrderNo）
export const cancelNJGHMainOrderPayment = data => instance(`${customV3BaseUrl}/NJGH/CancelMainOrderPayment`, data, true, customV3Options)
// 南京光环来宾楼 - 语音讲解详情查询（入参 Id，返回 name 及 zh/en 双语富文本与视频号 feedId）
export const getNJGHAudioGuideDetail = data => instance(`${customV3BaseUrl}/NJGH/GetAudioGuideDetail`, data, false, customV3Options)
// 南京光环来宾楼 - 根据栏目ID查询票种列表（入参 ColumnId）
export const getNJGHColumnTickets = data => instance(`${customV3BaseUrl}/NJGH/GetColumnTickets`, data, false, customV3Options)
// 南京光环来宾楼 - 查询订单详情（入参 OrderNo）
export const getNJGHOrderDetail = data => instance(`${customV3BaseUrl}/NJGH/GetOrderDetail`, data, false, customV3Options)
// 南京光环来宾楼 - 查询子订单核销码列表（入参 SubOrderId，待核销/部分核销订单使用）
export const getNJGHSubOrderCodes = data => instance(`${customV3BaseUrl}/NJGH/GetSubOrderCodes`, data, false, customV3Options)
// 南京光环来宾楼 - 查询子订单详情（入参 SubOrderId）
export const getNJGHSubOrderDetail = data => instance(`${customV3BaseUrl}/NJGH/GetSubOrderDetail`, data, false, customV3Options)
