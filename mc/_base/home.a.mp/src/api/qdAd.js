import request from '@/utils/request_fnV2'
const baseUrlv3=process.env.VUE_APP_CustomV3
/**
 * 广告投放相关API接口 
 * 包含广告投放项目管理、数据看板等功能 分类14259
 */

/**
 * 新增/编辑广告投放项目管理
 * @param {Object} data - 广告投放项目参数
 
 * @param {string} data.mallName - 项目名称
 * @param {string} data.channel - 广告渠道
 * @param {string} data.cType - C端类型
 * @param {string} data.miniProgramAppId - 小程序APPID
 * @param {string} data.miniProgramAppName - 小程序名称
 * @param {number} data.enableStatus - 启用状态，0：禁用，1：启用
 * @param {number} data.projectSharingRatio - 项目分成比例
 * @param {string} data.openScreenAdvertiseCode - 开屏广告Code
 * @returns {Promise} 返回操作结果
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {number} d.data - 记录ID
 */
export function saveAdvertiseProject(data) {
  return request({
    url: `${baseUrlv3}/advertise/save`,
    method: 'post',
    data
  })
}

/**
 * 修改记录查询
 * @param {Object} params - 查询参数
 * @param {number} params.id - 记录ID
 * @returns {Promise} 返回修改记录列表
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Array} d.data - 修改记录列表
 * @returns {number} d.data[].advertiseProjectManagementId - 广告投放项目记录ID
 * @returns {Object} d.data[].before - 修改前内容
 * @returns {Object} d.data[].after - 修改后内容
 * @returns {number} d.data[].creatorId - 修改人ID
 * @returns {string} d.data[].creator - 修改人名称
 * @returns {string} d.data[].createTime - 修改时间
 */
export function getAdvertiseModifyLog(params) {
  return request({
    url: `${baseUrlv3}/advertise/getModifyLog`,
    method: 'get',
    params
  })
}

/**
 * 广告投放项目管理列表查询
 * @param {Object} data - 查询参数
 * @param {number} data.pageIndex - 页索引
 * @param {number} data.pageSize - 页大小
 * @returns {Promise} 返回项目管理列表
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Object} d.data - 分页数据
 * @returns {number} d.data.pageIndex - 页索引
 * @returns {number} d.data.pageSize - 页大小
 * @returns {number} d.data.totalCount - 数据总行数
 * @returns {Array} d.data.data - 项目列表
 * @returns {number} d.data.data[].id - ID
 
 * @returns {string} d.data.data[].mallName - 项目名称
 * @returns {string} d.data.data[].channel - 广告渠道
 * @returns {string} d.data.data[].cType - C端类型
 * @returns {string} d.data.data[].miniProgramAppId - 小程序APPID
 * @returns {string} d.data.data[].miniProgramName - 小程序名称
 * @returns {number} d.data.data[].enableStatus - 启用状态
 * @returns {number} d.data.data[].projectSharingRatio - 项目分成比例
 * @returns {string} d.data.data[].openScreenAdvertiseCode - 开屏广告Code
 * @returns {number} d.data.data[].creatorId - 创建人ID
 * @returns {string} d.data.data[].creator - 创建人名称
 * @returns {string} d.data.data[].createTime - 创建时间
 * @returns {number} d.data.data[].updatorId - 修改人ID
 * @returns {string} d.data.data[].updator - 修改人名称
 * @returns {string} d.data.data[].updateTime - 修改时间
 */
export function queryAdvertiseProjectList(data) {
  return request({
    url: `${baseUrlv3}/advertise/queryList`,
    method: 'post',
    data
  })
}

/**
 * 根据ID查询单条数据详情
 * @param {Object} params - 查询参数
 * @param {number} params.id - 记录ID
 * @returns {Promise} 返回单条详情
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Object} d.data - 详情数据
 * @returns {number} d.data.id - ID
 
 * @returns {string} d.data.mallName - 项目名称
 * @returns {string} d.data.channel - 广告渠道
 * @returns {string} d.data.cType - C端类型
 * @returns {string} d.data.miniProgramAppId - 小程序APPID
 * @returns {string} d.data.miniProgramName - 小程序名称
 * @returns {number} d.data.enableStatus - 启用状态
 * @returns {number} d.data.projectSharingRatio - 项目分成比例
 * @returns {string} d.data.openScreenAdvertiseCode - 开屏广告Code
 * @returns {number} d.data.creatorId - 创建人ID
 * @returns {string} d.data.creator - 创建人名称
 * @returns {string} d.data.createTime - 创建时间
 * @returns {number} d.data.updatorId - 修改人ID
 * @returns {string} d.data.updator - 修改人名称
 * @returns {string} d.data.updateTime - 修改时间
 */
export function getAdvertiseProjectById(params) {
  return request({
    url: `${baseUrlv3}/advertise/getById`,
    method: 'get',
    params
  })
}

/**
 * 启用广告投放项目
 * @param {Object} params - 启用参数
 * @param {number} params.id - 记录ID
 * @returns {Promise} 返回启用结果
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {boolean} d.data - 启用结果
 */
export function enableAdvertiseProject(params) {
  return request({
    url: `${baseUrlv3}/advertise/enable`,
    method: 'get',
    params
  })
}

/**
 * 禁用广告投放项目
 * @param {Object} params - 禁用参数
 * @param {number} params.id - 记录ID
 * @returns {Promise} 返回禁用结果
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {boolean} d.data - 禁用结果
 */
export function disableAdvertiseProject(params) {
  return request({
    url: `${baseUrlv3}/advertise/disable`,
    method: 'get',
    params
  })
}

/**
 * 运营层数据看板查询
 * @param {Object} data - 查询参数
 * @param {number} data.pageIndex - 页索引
 * @param {number} data.pageSize - 页大小
 * @param {string} data.sharingDate - 日期
 
 * @param {string} data.mallName - 项目名称
 * @returns {Promise} 返回运营层数据看板
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Object} d.data - 分页数据
 * @returns {number} d.data.pageIndex - 页索引
 * @returns {number} d.data.pageSize - 页大小
 * @returns {number} d.data.totalCount - 数据总行数
 * @returns {Array} d.data.data - 数据列表
 * @returns {string} d.data.data[].sharingDate - 日期
 
 * @returns {string} d.data.data[].mallName - 项目名称
 * @returns {string} d.data.data[].miniProgramAppId - 小程序APPID
 * @returns {string} d.data.data[].miniProgramName - 小程序名称
 * @returns {string} d.data.data[].exposurePv - 曝光PV
 * @returns {string} d.data.data[].exposureUv - 曝光UV
 * @returns {string} d.data.data[].clickPv - 点击PV
 * @returns {number} d.data.data[].projectSharingRatio - 项目分成比例
 * @returns {string} d.data.data[].projectIncome - 项目收益（元）
 * @returns {string} d.data.data[].mallcooIncome - 猫酷收益（元）
 * @returns {string} d.data.data[].clickRate - 点击率
 * @returns {string} d.data.data[].projectEcpm - 项目ecpm
 * @returns {string} d.data.data[].mallcooEcpm - 猫酷ecpm
 * @returns {string} d.data.data[].type - 广告类型
 * @returns {string} d.data.data[].advertiseCode - 广告位code
 * @returns {string} d.data.data[].mediumName - 媒体名称
 * @returns {string} d.data.data[].advertName - 广告名称
 */
export function dataBoardYyView(data) {
  return request({
    url: `${baseUrlv3}/advertise/dataBoardYyView`,
    method: 'post',
    data
  })
}

/**
 * 项目层数据看板查询
 * @param {Object} data - 查询参数
 * @param {number} data.pageIndex - 页索引
 * @param {number} data.pageSize - 页大小
 * @param {string} data.sharingDate - 日期
 
 * @param {string} data.mallName - 项目名称
 * @returns {Promise} 返回项目层数据看板
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Object} d.data - 分页数据
 * @returns {number} d.data.pageIndex - 页索引
 * @returns {number} d.data.pageSize - 页大小
 * @returns {number} d.data.totalCount - 数据总行数
 * @returns {Array} d.data.data - 数据列表
 * @returns {string} d.data.data[].sharingDate - 日期
 
 * @returns {string} d.data.data[].mallName - 项目名称
 * @returns {string} d.data.data[].miniProgramAppId - 小程序APPID
 * @returns {string} d.data.data[].miniProgramName - 小程序名称
 * @returns {string} d.data.data[].exposurePv - 曝光PV
 * @returns {string} d.data.data[].exposureUv - 曝光UV
 * @returns {string} d.data.data[].clickPv - 点击PV
 * @returns {number} d.data.data[].projectSharingRatio - 项目分成比例
 * @returns {string} d.data.data[].projectIncome - 项目收益（元）
 * @returns {string} d.data.data[].mallcooIncome - 猫酷收益（元）
 * @returns {string} d.data.data[].clickRate - 点击率
 * @returns {string} d.data.data[].projectEcpm - 项目ecpm
 * @returns {string} d.data.data[].mallcooEcpm - 猫酷ecpm
 * @returns {string} d.data.data[].type - 广告类型
 * @returns {string} d.data.data[].advertiseCode - 广告位code
 * @returns {string} d.data.data[].mediumName - 媒体名称
 * @returns {string} d.data.data[].advertName - 广告名称
 */
export function dataBoardProjectView(data) {
  return request({
    url: `${baseUrlv3}/advertise/dataBoardProjectView`,
    method: 'post',
    data
  })
}

/**
 * 运营层数据看板导出
 * @param {Object} data - 导出参数
 * @param {string} data.sharingDate - 日期
 
 * @param {string} data.mallName - 项目名称
 * @returns {Promise} 返回导出结果
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {Array} d.data - 导出文件ID列表
 */
export function dataBoardYyExport(data) {
  return request({
    url: `${baseUrlv3}/advertise/dataBoardYyExport`,
    method: 'post',
    data,
    responseType: 'blob'
  })
}

/**
 * 项目层数据看板导出
 * @param {Object} data - 导出参数
 * @param {string} data.sharingDate - 日期
 
 * @param {string} data.mallName - 项目名称
 * @returns {Promise} 返回导出结果
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {Array} d.data - 导出文件ID列表
 */
export function dataBoardProjectExport(data) {
  return request({
    url: `${baseUrlv3}/advertise/dataBoardProjectExport`,
    method: 'post',
    data,
    responseType: 'blob'
  })
}

/**
 * 查询基础数据字典
 * @param {Object} params - 查询参数
 * @param {string} params.code - 数据字典code
 * 
 * 广告渠道入参code：50
C端类型入参code：51
 * @returns {Promise} 返回基础数据字典
 * @returns {string} m - 状态码
 * @returns {string} e - 错误信息
 * @returns {Object} d - 数据对象
 * @returns {number} d.bizCode - 业务状态码
 * @returns {string} d.msg - 返回消息
 * @returns {Array} d.data - 数据字典列表
 * @returns {string} d.data[].code - 数据字典code
 * @returns {string} d.data[].name - 数据字典名称
 */
export function getBasicDataByCode(params) {
  return request({
    url: `${baseUrlv3}/Common/getBasicDataByCode`,
    method: 'get',
    params
  })
}

/**
 * 获取商场的小程序列表
 * @param {Object} data - 查询参数
 * @param {number} data.MallID - 商场ID
 * @param {boolean} data.IsPublish - 是否发布
 * @returns {Promise} 返回小程序列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 返回消息
 * @returns {Array} data - 小程序列表
 * @returns {string} data[].name - 商场名称
 * @returns {string} data[].appId - appId
 * @returns {string} data[].Version - 当前线上版本号
 * @returns {boolean} data[].IsCanJump - 是否开启模板消息跳转小程序
 * @returns {number} data[].miniId - 小程序发布相关中小程序管理中ID
 * @returns {number} data[].liteAppType - 小程序类型
 */
export function getWxMiniAppList(data) {
  return request({
    url: `${baseUrlv3}/Common/getWxMiniAppList`,
    method: 'post',
    data
  })
}