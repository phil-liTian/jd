import {request} from '@/utils/request'
import {createThrottledApi} from '@/utils/apiThrottle'
const baseUrlv3=process.env.VUE_APP_CustomV3
/**
 * VIC预约相关API接口 
 * 包含预约管理、查询、配置等功能 分类7294
 */

/**
 * 调整预约信息
 * @param {Object} data - 调整预约信息的参数
 * @param {number} data.id - 预约记录ID
 * @param {string} data.reservationDate - 预约日期
 * @param {string} data.tableId - 桌台ID
 * @param {number} data.personCount - 预约人数
 * @param {string} data.remark - 备注信息
 * @returns {Promise} 返回调整结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 返回数据
 */
export function adjustReservation(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/AdjustReservation`,
    method: 'post',
    data
  })
}

/**
 * 取消预约
 * @param {Object} data - 取消预约参数
 * @param {number} data.id - 预约记录ID
 * @param {string} data.cancelReason - 取消原因
 * @returns {Promise} 返回取消结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 返回数据
 */
export function cancelReservation(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/CancelReservation`,
    method: 'post',
    data
  })
}

/**
 * 查询预约资格
 * @param {Object} data - 查询预约资格参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.userId - 用户ID（可选）
 * @param {string} data.searchKey - 搜索关键字（手机号或会员卡号）
 * @returns {Promise} 返回预约资格信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 预约资格数据
 * @returns {number} data.userId - 用户ID
 * @returns {string} data.mobile - 手机号
 * @returns {string} data.cardNo - 会员卡号
 * @returns {boolean} data.canReservation - 是否可预约
 * @returns {number} data.reservationDays - 预约时间（未来几天）
 * @returns {number} data.reservationDuration - 单次预约时长（小时）
 * @returns {number} data.reservationInterval - 预约场次间隔（分钟）
 * @returns {Object} data.dailyReservationStartTime - 每日可预约开始时段
 * @returns {number} data.dailyReservationStartTime.hour - 小时
 * @returns {number} data.dailyReservationStartTime.minute - 分钟
 * @returns {number} data.dailyReservationStartTime.second - 秒
 * @returns {number} data.dailyReservationStartTime.nano - 纳秒
 * @returns {Object} data.dailyReservationEndTime - 每日可预约结束时段
 * @returns {number} data.dailyReservationEndTime.hour - 小时
 * @returns {number} data.dailyReservationEndTime.minute - 分钟
 * @returns {number} data.dailyReservationEndTime.second - 秒
 * @returns {number} data.dailyReservationEndTime.nano - 纳秒
 * @returns {number} data.cardTypeID - 会员卡类型ID
 * @returns {string} data.cardTitle - 当前会员卡名称（等级）
 */
export function checkReservationQualification(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/CheckReservationQualification`,
    method: 'post',
    data
  })
}

/**
 * 客服台预约
 * @param {Object} data - 客服台预约参数
 * @param {string} data.mobile - 手机号
 * @param {string} data.reservationDate - 预约日期
 * @param {string} data.tableId - 桌台ID
 * @param {number} data.personCount - 预约人数
 * @param {number} data.reservationCategory - 预约类型（1:提前预约, 2:临时入场）
 * @param {string} data.afternoonTeaPackageId - 下午茶套餐ID（可选）
 * @param {string} data.remark - 备注信息
 * @param {number} data.operatorId - 操作人ID
 * @param {string} data.operatorName - 操作人姓名
 * @returns {Promise} 返回预约记录ID
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {number} data - 预约记录ID
 */
export function createCustomerServiceReservation(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/CreateCustomerServiceReservation`,
    method: 'post',
    data
  })
}

/**
 * 查询可用预约桌台
 * @param {Object} data - 查询可用桌台参数
 * @param {string} data.reservationDate - 预约日期
 * @param {string} data.reservationTime - 预约时间
 * @param {number} data.mallId - 商场ID
 * @returns {Promise} 返回可用桌台列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Array} data - 桌台列表
 * @returns {string} data[].tableId - 桌台ID
 * @returns {string} data[].tableName - 桌台名称
 * @returns {number} data[].capacity - 可容纳人数
 * @returns {number} data[].reservationStatus - 桌台状态（0: 未预约, 1: 已预约）
 * @returns {string} data[].location - 桌台位置
 * @returns {string} data[].imaUrl - 桌台图片URL
 * @returns {string} data[].description - 桌台描述
 * @returns {boolean} data[].enabled - 是否可用
 * @returns {number} data[].sortOrder - 排序序号
 */
export function getAvailableTables(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetAvailableTables`,
    method: 'post',
    data
  })
}
/**
 * 查询可预约场次
 * @param {Object} data - 查询可预约场次参数
 * @param {Object} data.Header - 请求头信息
 * @param {string} data.Header.TraceID - 追踪ID
 * @param {string} data.Header.Version - 版本号
 * @param {string} data.Header.RpcID - RPC ID
 * @param {string} data.Header.Token - 令牌
 * @param {number} data.MallID - 商场ID
 * @param {number} data.personCount - 预约人数，必须大于等于1
 * @param {string} data.reservationDate - 预约日期，格式：yyyy-MM-dd
 * @returns {Promise} 返回可预约场次列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Array} data - 场次列表
 * @returns {string} data[].sessionTime - 场次时间，格式：HH:mm
 * @returns {boolean} data[].available - 是否可预约，true：可预约，false：不可预约
 */
export function getAvailableSessionsOrigin(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetAvailableSessions`,
    method: 'post',
    data
  })
}

/**
 * 查询客户消息通知
 * @param {Object} data - 查询通知参数
 * @param {number} data.userId - 用户ID（可选）
 * @param {string} data.mobile - 手机号（可选）
 * @param {number} data.notificationType - 通知类型（可选，1:预约成功 2:预约取消 3:预约提醒 4:系统通知）
 * @param {number} data.readStatus - 通知状态（可选，0:未读 1:已读）
 * @param {number} data.pageIndex - 页索引
 * @param {number} data.pageSize - 每页数量
 * @returns {Promise} 返回分页通知列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 分页数据
 * @returns {number} data.pageIndex - 页索引
 * @returns {number} data.pageSize - 页大小
 * @returns {number} data.totalCount - 数据总行数
 * @returns {Array} data.data - 通知列表
 * @returns {number} data.data[].id - 通知ID
 * @returns {number} data.data[].userId - 用户ID
 * @returns {string} data.data[].mobile - 手机号
 * @returns {number} data.data[].notificationType - 通知类型
 * @returns {string} data.data[].notificationTime - 通知时间
 * @returns {number} data.data[].readStatus - 通知状态
 */
export function getNotificationList(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetNotificationList`,
    method: 'post',
    data
  })
}

/**
 * 查询预约配置
 * @param {Object} data - 查询预约配置参数
 * @param {number} data.MallID - 商场ID
 * @returns {Promise} 返回预约配置信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 预约配置数据
 * @returns {number} data.id - 配置ID
 * @returns {number} data.mallid - 商场ID
 * @returns {number} data.advanceReservationFreeCount - 提前预约免费次数/月
 * @returns {number} data.exceedPointsPerTime - 超出后需支付积分/次
 * @returns {number} data.tempEntryFreeCount - 临时入场免费次数/月
 * @returns {string} data.exceedPromptText - 超出后提示文案
 * @returns {Array} data.supportCardLevels - 支持预约的卡级集合
 * @returns {number} data.supportCardLevels[].cardTypeID - 会员卡级别ID
 * @returns {string} data.supportCardLevels[].cardTypeName - 会员卡级别名称
 * @returns {number} data.reservationDays - 预约时间（未来几天）
 * @returns {number} data.reservationDuration - 单次预约时长（小时）
 * @returns {number} data.reservationInterval - 预约场次间隔（分钟）
 * @returns {number} data.comeInBefore - 预约开始前多久可以开始进入（分钟）
 * @returns {string} data.dailyReservationStartTime - 每日预约开始时间

 * @returns {Object} data.dailyReservationEndTime - 每日预约结束时间
 * @returns {number} data.dailyReservationEndTime.hour - 小时
 * @returns {number} data.dailyReservationEndTime.minute - 分钟
 * @returns {number} data.dailyReservationEndTime.second - 秒
 * @returns {number} data.dailyReservationEndTime.nano - 纳秒
 * @returns {string} data.teaCancellationDeadlineTime - 下午茶取消截止时间

 * @returns {string} data.tableImage - 桌台图片URL
 * @returns {string} data.reservationDesc - 预约说明
 * @returns {number} data.afternoonTeaFreeCount - 下午茶套餐免费次数/月
 * @returns {Array} data.afternoonTeaPackages - 下午茶套餐列表
 * @returns {string} data.afternoonTeaPackages[].packageId - 套餐ID
 * @returns {string} data.afternoonTeaPackages[].packageCode - 套餐编码
 * @returns {string} data.afternoonTeaPackages[].packageName - 套餐名称
 * @returns {string} data.afternoonTeaPackages[].packageDescription - 套餐描述
 * @returns {string} data.afternoonTeaPackages[].packageImage - 套餐图片
 * @returns {number} data.afternoonTeaPackages[].exceedDeductPoints - 下午茶套餐超出抵扣积分
 * @returns {number} data.afternoonTeaPackages[].status - 套餐状态 (0:禁用, 1:启用)
 * @returns {number} data.scanCodeDistance - 扫码入场距离（米）
 * @returns {Object} data.vicLocation - VIC场地坐标
 * @returns {number} data.vicLocation.longitude - 经度
 * @returns {number} data.vicLocation.latitude - 纬度
 * @returns {string} data.vicName - VIC场地名称
 * @returns {string} data.vicAddress - VIC场地地址
 * @returns {string} data.homePageImg - 首页图片
 * @returns {number} data.codeRefreshSecs - 会员码刷新时间（秒）
 */
export function getReservationConfigOrigin(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetReservationConfig`,
    method: 'post',
    data
  })
}

/**
 * 查询预约记录详细日志
 * @param {Object} data - 查询日志参数
 * @param {number} data.reservationRecordId - 预约记录ID
 * @returns {Promise} 返回操作日志列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Array} data - 日志列表
 * @returns {number} data[].id - 日志ID
 * @returns {number} data[].reservationRecordId - 关联的预约记录ID
 * @returns {number} data[].operatorId - 操作人ID
 * @returns {string} data[].operatorName - 操作人姓名
 * @returns {string} data[].operationInfo - 操作信息
 * @returns {string} data[].remark - 备注
 * @returns {string} data[].createTime - 操作时间
 */
export function getReservationOperationLogs(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetReservationOperationLogs`,
    method: 'post',
    data
  })
}

/**
 * 查询会员画像
 * @param {Object} data - 查询会员画像参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.cardNo - 会员卡号
 * @returns {Promise} 返回会员画像信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 会员画像数据
 */
export function getMemberProfile(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/MemberProfile`,
    method: 'post',
    data
  })
}

/**
 * 查询预约记录列表
 * @param {Object} data - 查询预约记录参数
 * @param {string} data.mobile - 手机号（可选）
 * @param {number} data.userId - 用户ID（可选）
 * @param {number} data.status - 预约状态（可选，1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）
 * @param {number} data.reservationType - 预约方式（可选，1:线上预约, 2:客服台预约）
 * @param {number} data.reservationCategory - 预约类型（可选，1:提前预约, 2:临时入场）
 * @param {string} data.reservationDateStart - 预约日期开始（可选）
 * @param {string} data.reservationDateEnd - 预约日期结束（可选）
 * @param {string} data.tableId - 桌台ID（可选）
 * @param {number} data.pageIndex - 页索引
 * @param {number} data.pageSize - 每页数量
 * @returns {Promise} 返回分页预约记录列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 分页数据
 * @returns {number} data.pageIndex - 页索引
 * @returns {number} data.pageSize - 页大小
 * @returns {number} data.totalCount - 数据总行数
 * @returns {Array} data.data - 预约记录列表
 * @returns {number} data.data[].id - 预约记录ID
 * @returns {number} data.data[].userId - 用户ID
 * @returns {string} data.data[].mobile - 手机号
 * @returns {Object} data.data[].memberCardLevel - 会员卡级信息
 * @returns {number} data.data[].memberCardLevel.cardTypeID - 会员卡级别ID
 * @returns {string} data.data[].memberCardLevel.cardTypeName - 会员卡级别名称
 * @returns {number} data.data[].reservationType - 预约方式
 * @returns {number} data.data[].reservationCategory - 预约类型
 * @returns {number} data.data[].deductPoints - 预约抵扣积分
 * @returns {number} data.data[].personCount - 预约人数
 * @returns {string} data.data[].reservationDate - 预约日期
 * @returns {string} data.data[].reservationSession - 预约场次
 * @returns {string} data.data[].tableId - 桌台ID
 * @returns {string} data.data[].tableName - 桌台名称
 * @returns {Object} data.data[].afternoonTeaPackage - 下午茶套餐信息
 * @returns {string} data.data[].afternoonTeaPackage.packageId - 套餐ID
 * @returns {string} data.data[].afternoonTeaPackage.packageCode - 套餐编码
 * @returns {string} data.data[].afternoonTeaPackage.packageName - 套餐名称
 * @returns {string} data.data[].afternoonTeaPackage.packageDescription - 套餐描述
 * @returns {string} data.data[].afternoonTeaPackage.packageImage - 套餐图片
 * @returns {number} data.data[].afternoonTeaPackage.exceedDeductPoints - 下午茶套餐超出抵扣积分
 * @returns {number} data.data[].afternoonTeaPackage.status - 套餐状态 (0:禁用, 1:启用)
 * @returns {number} data.data[].teaDeductPoints - 下午茶抵扣积分
 * @returns {string} data.data[].remark - 备注
 * @returns {string} data.data[].reservationTime - 预约时间
 * @returns {string} data.data[].entryTime - 入场时间
 * @returns {string} data.data[].leaveTime - 离场时间
 * @returns {string} data.data[].updater - 更新人
 * @returns {number} data.data[].updaterId - 更新人ID
 * @returns {number} data.data[].isServed - 是否出餐（0:否, 1:是）
 * @returns {number} data.data[].status - 预约状态
 */
export function getReservationRecordList(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetReservationRecordList`,
    method: 'post',
    data
  })
}
/**
 * 查询预约记录详情
 * @param {Object} data - 查询预约记录详情参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.id - 预约记录ID
 * @param {boolean} data.validategt0 - 是否验证大于0（可选，默认false）
 * @returns {Promise} 返回预约记录详情
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 预约记录详情数据
 * @returns {number} data.id - 预约记录ID
 * @returns {number} data.userId - 用户ID
 * @returns {string} data.mobile - 手机号
 * @returns {Object} data.memberCardLevel - 会员卡级信息
 * @returns {number} data.memberCardLevel.cardTypeID - 会员卡级别ID
 * @returns {string} data.memberCardLevel.cardTypeName - 会员卡级别名称
 * @returns {string} data.cardTypeName - 会员卡类型名称
 * @returns {number} data.reservationType - 预约方式
 * @returns {string} data.reservationTypeDesc - 预约方式描述
 * @returns {number} data.reservationCategory - 预约类型
 * @returns {string} data.reservationCategoryDesc - 预约类型描述
 * @returns {number} data.deductPoints - 预约抵扣积分
 * @returns {number} data.personCount - 预约人数
 * @returns {string} data.reservationDate - 预约日期
 * @returns {Object} data.reservationSession - 预约场次时间
 * @returns {number} data.reservationSession.hour - 小时
 * @returns {number} data.reservationSession.minute - 分钟
 * @returns {number} data.reservationSession.second - 秒
 * @returns {number} data.reservationSession.nano - 纳秒
 * @returns {string} data.tableId - 桌台ID
 * @returns {string} data.tableName - 桌台名称
 * @returns {Object} data.afternoonTeaPackage - 下午茶套餐信息
 * @returns {string} data.afternoonTeaPackage.packageId - 套餐ID
 * @returns {string} data.afternoonTeaPackage.packageCode - 套餐编码
 * @returns {string} data.afternoonTeaPackage.packageName - 套餐名称
 * @returns {string} data.afternoonTeaPackage.packageDescription - 套餐描述
 * @returns {string} data.afternoonTeaPackage.packageImage - 套餐图片
 * @returns {number} data.afternoonTeaPackage.exceedDeductPoints - 下午茶套餐超出抵扣积分
 * @returns {number} data.afternoonTeaPackage.status - 套餐状态 (0:禁用, 1:启用)
 * @returns {string} data.teaPackageName - 下午茶套餐名称
 * @returns {number} data.teaDeductPoints - 下午茶抵扣积分
 * @returns {string} data.remark - 备注信息
 * @returns {string} data.reservationTime - 预约时间
 * @returns {string} data.entryTime - 入场时间
 * @returns {string} data.leaveTime - 离场时间
 * @returns {string} data.updater - 更新人姓名
 * @returns {number} data.updaterId - 更新人ID
 * @returns {string} data.updateTime - 更新时间
 * @returns {number} data.isServed - 是否出餐（0:否, 1:是）
 * @returns {string} data.servedDesc - 出餐状态描述
 * @returns {number} data.status - 预约状态
 * @returns {string} data.statusDesc - 预约状态描述
 */
export function getReservationRecord(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetReservationRecord`,
    method: 'post',
    data
  })
}

/**
 * 标记离场
 * @param {Object} data - 标记离场参数
 * @param {number} data.id - 预约记录ID
 * @param {string} data.leaveTime - 离场时间
 * @param {number} data.operatorId - 操作人ID
 * @param {string} data.operatorName - 操作人姓名
 * @param {string} data.remark - 备注信息（可选）
 * @returns {Promise} 返回标记结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {boolean} data - 标记结果
 */
export function markLeave(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/MarkLeave`,
    method: 'post',
    data
  })
}

/**
 * 标记出餐
 * @param {Object} data - 标记出餐参数
 * @param {number} data.id - 预约记录ID
 * @param {number} data.operatorId - 操作人ID
 * @param {string} data.operatorName - 操作人姓名
 * @param {string} data.remark - 备注信息（可选）
 * @returns {Promise} 返回标记结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {boolean} data - 标记结果
 */
export function markServed(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/MarkServed`,
    method: 'post',
    data
  })
}

/**
 * 修改预约配置
 * @param {Object} data - 修改预约配置参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.advanceReservationFreeCount - 提前预约免费次数/月
 * @param {number} data.exceedPointsPerTime - 超出后需支付积分/次
 * @param {number} data.tempEntryFreeCount - 临时入场免费次数/月
 * @param {string} data.exceedPromptText - 超出后提示文案
 * @param {Array} data.supportCardLevels - 支持预约的卡级集合
 * @param {number} data.supportCardLevels[].cardTypeID - 会员卡级别ID
 * @param {string} data.supportCardLevels[].cardTypeName - 会员卡级别名称
 * @param {number} data.reservationDays - 预约时间（未来几天）
 * @param {number} data.reservationDuration - 单次预约时长（小时）
 * @param {number} data.reservationInterval - 预约场次间隔（分钟）
 * @param {number} data.comeInBefore - 预约开始前多久可以开始进入（分钟）
 * @param {string} data.dailyReservationStartTime - 每日预约开始时间
 * @param {Object} data.dailyReservationEndTime - 每日预约结束时间
 * @param {number} data.dailyReservationEndTime.hour - 小时
 * @param {number} data.dailyReservationEndTime.minute - 分钟
 * @param {number} data.dailyReservationEndTime.second - 秒
 * @param {number} data.dailyReservationEndTime.nano - 纳秒
 * @param {string} data.teaCancellationDeadlineTime - 下午茶预约取消截止时间点（前一天几点前取消）

 * @param {string} data.tableImage - 桌台图片URL
 * @param {number} data.afternoonTeaFreeCount - 下午茶套餐免费次数/月
 * @param {Array} data.afternoonTeaPackages - 下午茶套餐列表
 * @param {string} data.afternoonTeaPackages[].packageId - 套餐ID
 * @param {string} data.afternoonTeaPackages[].packageCode - 套餐编码
 * @param {string} data.afternoonTeaPackages[].packageName - 套餐名称
 * @param {string} data.afternoonTeaPackages[].packageDescription - 套餐描述
 * @param {string} data.afternoonTeaPackages[].packageImage - 套餐图片
 * @param {number} data.afternoonTeaPackages[].exceedDeductPoints - 下午茶套餐超出抵扣积分
 * @param {number} data.afternoonTeaPackages[].status - 套餐状态 (0:禁用, 1:启用)
 * @param {string} data.reservationDesc - 预约说明
 * @param {number} data.scanCodeDistance - 扫码入场距离（米）
 * @param {Object} data.vicLocation - VIC场地坐标
 * @param {number} data.vicLocation.longitude - 经度
 * @param {number} data.vicLocation.latitude - 纬度
 * @param {string} data.vicName - VIC场地名称
 * @param {string} data.vicAddress - VIC场地地址
 * @param {string} data.homePageImg - 首页图片
 * @param {number} data.codeRefreshSecs - 会员码刷新时间（秒）
 * @returns {Promise} 返回修改结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {boolean} data - 修改结果
 */
export function updateReservationConfig(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/UpdateReservationConfig`,
    method: 'post',
    data
  })
}

/**
 * 查询预约记录日历
 * @param {Object} data - 查询预约记录日历参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.calendarDay - 预约日期 (格式: YYYY-MM-DD)
 * @param {string} data.mobile - 预约手机号（可选）
 * @param {number} data.reservationType - 预约方式（可选，1:线上预约, 2:客服台预约）
 * @returns {Promise} 返回预约记录日历数据
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Array} data - 预约记录列表
 * @returns {string} data[].tableId - 桌台ID
 * @returns {string} data[].tableName - 桌台名称
 * @returns {number} data[].capacity - 可容纳人数
 * @returns {Array} data[].recordList - 预约记录列表
 * @returns {String} data[].recordList[].sessionStart - 预约场次开始时间
 * @returns {String} data[].recordList[].sessionEnd - 预约场次结束时间
 * @returns {boolean} data[].recordList[].hasAfternoonTea - 是否预约下午茶
 * @returns {number} data[].recordList[].status - 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败）
 * @returns {number} data[].recordList[].id - 预约id
 */
export function getReservationRecordListByCalendarDay(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/getReservationRecordListByCalendarDay`,
    method: 'post',
    data
  })
}
/**
 * 导出预约记录列表
 * @param {Object} data - 导出预约记录参数
 * @param {string} data.mobile - 手机号（可选）
 * @param {number} data.reservationType - 预约方式（可选，1:线上预约, 2:客服台预约）
 * @param {number} data.reservationCategory - 预约类型（可选，1:提前预约, 2:临时入场）
 * @param {number} data.status - 预约状态（可选）
 * @param {number} data.isServed - 是否出餐（可选，0:否, 1:是）
 * @param {string} data.reservationDateStart - 预约开始日期（可选）
 * @param {string} data.reservationDateEnd - 预约结束日期（可选）
 * @returns {Promise} 返回导出结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 返回数据
 */
export function exportReservationRecordList(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/ExportReservationRecordList`,
    method: 'post',
    data
  })
}

/**
 * 获取未读通知数量
 * @param {Object} data - 查询未读通知数量参数
 * @param {number} data.notificationType - 通知类型
 * @returns {Promise} 返回未读通知数量
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 未读数量数据
 */
export function getUnReadNotificationCountOrigin(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetUnReadNotificationCount`,
    method: 'post',
    data
  })
}

/**
 * 缓存版本的获取未读通知数量接口
 * 缓存时间：30秒，适用于通知数量这种不需要实时性的数据
 * @param {Object} data - 查询未读通知数量参数
 * @param {number} data.notificationType - 通知类型
 * @returns {Promise} 返回未读通知数量
 */
export const getUnReadNotificationCount = createThrottledApi(
  getUnReadNotificationCountOrigin,
  {
    enableCache: true,
    debug: true
  }
)

/**
 * 缓存版本的查询可预约场次接口
 * 缓存时间：10秒，适用于场次查询这种相对稳定的数据
 * @param {Object} data - 查询可预约场次参数
 * @param {Object} data.Header - 请求头信息
 * @param {number} data.MallID - 商场ID
 * @param {number} data.personCount - 预约人数
 * @param {string} data.reservationDate - 预约日期
 * @returns {Promise} 返回可预约场次列表
 */
export const getAvailableSessions = createThrottledApi(
  getAvailableSessionsOrigin,
  {
    enableCache: true,
    debug: false
  }
)
export const getReservationConfig = createThrottledApi(
  getReservationConfigOrigin,
  {
    enableCache: true,
    debug: false
  }
)

/**
 * 查询用户的剩余免费预约次数
 * @param {Object} data - 查询参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.mobile - 手机号
 * @returns {Promise} 返回用户免费预约次数信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 返回数据
 * @returns {number} data.userId - 用户ID
 * @returns {string} data.mobile - 手机号
 * @returns {number} data.temporaryReservationFreeCount - 临时预约免费次数，默认0
 * @returns {number} data.advanceReservationFreeCount - 提前预约免费次数，默认0
 * @returns {number} data.freeAfternoonTeaCount - 免费下午茶次数，默认0
 */
export function getUserFreeReservationCount(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetUserFreeReservationCount`,
    method: 'post',
    data
  })
}

/**
 * 增加用户的免费次数
 * @param {Object} data - 增加免费次数参数
 * @param {number} data.MallID - 商场ID
 * @param {string} data.mobile - 手机号
 * @param {number} data.temporaryReservationFreeCount - 临时预约免费次数，默认0
 * @param {number} data.advanceReservationFreeCount - 提前预约免费次数，默认0
 * @param {number} data.freeAfternoonTeaCount - 免费下午茶次数，默认0
 * @returns {Promise} 返回操作结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {boolean} data - 操作是否成功
 */
export function addUserFreeReservationCount(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/AddUserFreeReservationCount`,
    method: 'post',
    data
  })
}

/**
 * 查询指定月份的预约日期集合
 * @param {Object} data - 查询参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.yearMonth - 年月（格式：YYYYMM，如202601）
 * @returns {Promise} 返回预约日期列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Object} data - 返回数据
 * @returns {number} data.yearMonth - 年月
 * @returns {Array} data.blockDates - 预约日期数组，格式：["2026-01-15", "2026-01-20"]
 */
export function queryBlockDates(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/QueryBlockDates`,
    method: 'post',
    data
  })
}

/**
 * 保存预约日期
 * @param {Object} data - 保存参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.yearMonth - 年月（格式：YYYYMM，如202601）
 * @param {Array} data.blockDates - 预约日期数组，格式：["2026-01-15", "2026-01-20"]
 * @returns {Promise} 返回保存结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {boolean} data - 保存是否成功
 */
export function saveBlockDates(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/SaveBlockDates`,
    method: 'post',
    data
  })
}

/**
 * 查询可用套餐
 * @param {*} data 
 * @returns 
 */
export function getAvailablePackages(data) {
  return request({
    url: `${baseUrlv3}/Taikoo/VIC/GetAvailablePackages`,
    method: 'post',
    data
  })
}