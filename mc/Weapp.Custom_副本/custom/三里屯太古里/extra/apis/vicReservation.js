import instance from './instance'
import {customV3BaseUrl,customV3Options as customV3Option2} from './apiConfig'
const customV3Options = {
  ...customV3Option2,
  noShowLoading: true,
}

/**
 * @describe: 查询预约配置
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @return {Promise} 返回预约配置信息
 * 返回数据包含：
 * - reservationDesc: 预约说明
 * - scanCodeDistance: 扫码入场距离（米）
 * - vicLocation: Vic场地坐标（经度和纬度）
 * - vicName: Vic场地名称
 * - vicAddress: Vic场地地址
 * - homePageImg: 首页图片
 * - tableImage: 桌台图片
 * - codeRefreshSecs: 会员码刷新时间（秒）
 * - personLimitCount: 人数限制
 * - comeInBefore: 开始前多久可以入场
 * - availableDates: 可预约日期
 */
export const getReservationConfig = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetReservationConfig`,data, false,{
  ...customV3Options,
  apiName: 'getReservationConfig',
  isSavePromise: true,
  noShowLoading: true,
})

/**
 * @describe: 查询预约信息
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} [data.reservationId] - 预约记录ID，可选参数，不传则查询用户最新预约记录
 * @return {Promise} 返回预约信息
 * 返回数据包含：
 * - reservationDatePre: 预约日期格式（今天）
 * - reservationDate: 预约日期（yyyy-MM-dd）
 * - reservationSession: 预约场次时间String
 * - personCount: 预约人数
 * - hasAfternoonTea: 是否预约下午茶（true：已预约下午茶，false：未预约下午茶）
 * - afternoonTeaPackage: 下午茶套餐信息，当hasAfternoonTea为true时返回套餐详情
 */
export const getReservationInfo = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetReservationInfo`, data, false, {
  ...customV3Options,
  noShowError: true,
  noShowLoading: true,
})

/**
 * @describe: 查询预约场次
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.reservationDate - 预约日期，格式：yyyy-MM-dd（必填）
 * @param {number} data.personCount - 预约人数，必须大于等于1（必填）
 * @return {Promise} 返回可预约场次列表
 * 返回数据包含：
 * - sessionTime: 场次时间（HH:mm格式）
 * - available: 是否可预约（true：可预约，false：不可预约）
 */
export const getAvailableSessions = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetAvailableSessions`, data, false, customV3Options)

/**
 * @describe: 查询下午茶套餐
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @return {Promise} 返回下午茶套餐列表
 * 返回数据包含：
 * - packageId: 套餐ID（字符串类型）
 * - packageName: 套餐名称
 * - packageDescription: 套餐描述
 * - packageImage: 套餐图片URL
 */
export const getAfternoonTea = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetAfternoonTea`, data, false, customV3Options)

/**
 * @describe: 查询用户的免费预约次数
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.reservationCategory - 预约类型（1:提前预约, 2:临时入场）
 * @param {string} data.packageId - 下午茶套餐ID
 * @return {Promise} 返回用户预约次数信息
 * 返回数据包含：
 * - freeReservationCount: 免费预约次数，用户剩余的免费VIC预约次数
 * - exceedReservationPoints: 超出扣积分数，当免费次数用完后每次预约需要扣除的积分数
 * - freeAfternoonTeaCount: 下午茶免费次数，用户剩余的免费下午茶次数
 * - currentAvailablePoints: 当前可用积分，用户当前账户的可用积分余额
 */
export const getUserFreeReservationCount = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetUserFreeReservationCount`, data, false, {
  ...customV3Options,
  noShowError: true,
})

/**
 * @describe: VIC预约
 * @param {Object} data - 预约参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.reservationDate - 预约日期，格式：yyyy-MM-dd (如: 2024-01-15)
 * @param {Object} data.reservationSession - 预约场次时间对象
 * @param {number} data.reservationSession.hour - 小时 (0-23)
 * @param {number} data.reservationSession.minute - 分钟 (0-59)
 * @param {number} data.reservationSession.second - 秒 (固定为0)
 * @param {number} data.reservationSession.nano - 纳秒 (固定为0)
 * @param {number} data.personCount - 预约人数 (1-4人)
 * @param {number} data.userId - 用户ID (必填)
 * @param {string} data.mobile - 用户手机号 (11位数字)
 * @param {number} data.reservationCategory - 预约类型（1:提前预约, 2:临时入场）
 * @param {number} data.reservationType - 预约方式（1:线上预约, 2:客服台预约）
 * @param {string} [data.remark] - 备注信息，可选参数
 * @param {boolean} [data.hasAfternoonTea] - 是否预约下午茶，可选参数 (默认false)
 * @param {string} [data.packageId] - 下午茶套餐ID，可选参数 (当hasAfternoonTea为true时必填)
 * @param {number} [data.operatorId] - 操作员ID，可选参数
 * @param {string} [data.operatorName] - 操作员姓名，可选参数
 * @return {Promise} 返回预约结果
 * 返回数据包含：
 * - reservationId: 预约记录ID
 * - reservationNo: 预约单号
 * - status: 预约状态
 */
export const vicReservation = data => instance(`${customV3BaseUrl}/TaikooLi/VIC/Reservation`, data, false, customV3Options)

/**
 * @describe: VIC取消预约
 * @param {Object} data - 取消预约参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.reservationId - 预约记录ID
 * @return {Promise} 返回取消结果
 */
export const cancelVicReservation = data => instance(`${customV3BaseUrl}/TaikooLi/VIC/CancelReservation`, data, false, customV3Options)

/**
 * @describe: 预约详情
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.reservationId - 预约记录ID
 * @return {Promise} 返回预约详情
 * 返回数据包含：
 * - reservationNo: 预约单号
 * - status: 预约状态（1：待使用，2：已使用，3：已取消，4：已过期）
 * - statusDesc: 预约状态描述
 * - reservationDatePre: 预约日期格式（今天）
 * - reservationDate: 预约日期（yyyy-MM-dd）
 * - reservationSession: 预约场次时间（HH:mm）
 * - personCount: 预约人数
 * - hasAfternoonTea: 是否预约下午茶
 * - afternoonTeaPackage: 下午茶套餐信息
 * - reservationTime: 下单时间
 * - cancelReturnTime: 取消返还积分或免费次数的时间
 * - entryTime: 入场时间
 * - leaveTime: 出场时间
 * - consumedPoints: 消耗积分
 */
export const getReservationDetail = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetReservationDetail`, data, false, customV3Options)

/**
 * @describe: 预约列表
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} [data.userId] - 用户ID，可选参数
 * @param {number} [data.pageIndex] - 页码，可选参数，默认1
 * @param {number} [data.pageSize] - 每页数量，可选参数，默认10
 * @param {number} [data.status] - 预约状态筛选，可选参数
 * @param {string} [data.startDate] - 开始日期筛选，可选参数，格式：yyyy-MM-dd
 * @param {string} [data.endDate] - 结束日期筛选，可选参数，格式：yyyy-MM-dd
 * @return {Promise} 返回预约记录列表
 * 返回数据包含预约记录数组，每个记录包含：
 * - reservationNo: 预约单号
 * - status: 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）
 * - statusDesc: 预约状态描述
 * - reservationDatePre: 预约日期格式（今天）
 * - reservationDate: 预约日期（yyyy-MM-dd）
 * - reservationSession: 预约场次时间（HH:mm）
 * - personCount: 预约人数
 * - hasAfternoonTea: 是否预约下午茶
 * - afternoonTeaPackage: 下午茶套餐信息
 * - reservationTime: 下单时间
 * - cancelReturnTime: 取消返还积分或免费次数的时间
 * - entryTime: 入场时间
 * - leaveTime: 出场时间
 * - consumedPoints: 消耗积分
 */
export const getReservationRecord = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetReservationRecord`, data, false, customV3Options)

export const getMemberCode = data => instance(`${customV3BaseUrl}/TaikooLi/vic/GetMemberCode`, data, false, customV3Options)

