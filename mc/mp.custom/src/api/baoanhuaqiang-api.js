import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_CustomV3

/**
 * 全量覆盖性初始化小区楼栋信息配置
 * 删除商场相关的所有小区楼栋信息配置，重新导入
 * @param {Object} data - 请求参数
 * @param {string} data.MallID - 商场ID
 * @param {File} data.file - 数据文件json格式
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {string} returns.data - 返回数据
 */
export function fullInitCommunityBuilding(data) {
    return request({
        url: baseUrl + "/BAHQOwner/fullInitCommunityBuilding",
        method: "POST",
        data,
    });
}

/**
 * 增量覆盖小区楼栋信息配置
 * 以商场+小区+楼栋编码为唯一标识，如果存在则覆盖，不存在则新增
 * @param {Object} data - 请求参数
 * @param {string} data.MallID - 商场ID
 * @param {File} data.file - 数据文件json格式
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {string} returns.data - 返回数据
 */
export function appendCommunityBuilding(data) {
    return request({
        url: baseUrl + "/BAHQOwner/appendCommunityBuilding",
        method: "POST",
        data,
    });
}

/**
 * 修改单条小区楼栋信息配置
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {boolean} returns.data - 操作结果
 */
export function updateOneCommunityBuilding(data) {
    return request({
        url: baseUrl + "/BAHQOwner/updateOneCommunityBuilding",
        method: "POST",
        data,
    });
}

/**
 * 删除单条小区楼栋信息配置
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {boolean} returns.data - 操作结果
 */
export function delOneCommunityBuilding(data) {
    return request({
        url: baseUrl + "/BAHQOwner/delOneCommunityBuilding",
        method: "POST",
        data,
    });
}

/**
 * 分页查询认证提交记录列表
 * @param {Object} data - 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} data.lastId - 上一次所在页的最后一条数据id
 * @param {number} data.prePageIndex - 上一次的页索引，可以与当前页索引相同
 * @param {number} data.pageIndex - 页索引，从1开始
 * @param {number} data.pageSize - 每页数量，最小为1
 * @param {boolean} data.needPage - 需要分页的请求，需要设置为true
 * @param {string} [data.ownerName] - 业主姓名
 * @param {string} [data.communityName] - 小区名称
 * @param {string} [data.buildingName] - 楼栋名称
 * @param {string} [data.floor] - 楼层
 * @param {string} [data.roomNo] - 室号
 * @param {number} [data.reviewStatus] - 审核状态:0-审核中,1-审核不通过,2-审核通过
 * @param {string} [data.createTimeStart] - 记录创建时间-开始
 * @param {string} [data.createTimeEnd] - 记录创建时间-结束
 * @param {string} [data.approveTimeStart] - 审核通过时间-开始
 * @param {string} [data.approveTimeEnd] - 审核通过时间-结束
 * @param {number} [data.queryType] - 查询类型: 0 or null-全部记录, 1-有效认证的业主
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {Object} returns.data - 分页数据
 * @returns {number} returns.data.pageIndex - 页索引
 * @returns {number} returns.data.pageSize - 页大小
 * @returns {number} returns.data.totalCount - 数据总行数
 * @returns {Array} returns.data.data - 认证记录列表
 * @returns {number} returns.data.data[].id - 认证记录ID
 * @returns {number} returns.data.data[].mallID - 商场ID
 * @returns {string} returns.data.data[].ownerName - 业主姓名
 * @returns {string} returns.data.data[].ownerIDNumber - 身份证号
 * @returns {string} returns.data.data[].communityName - 小区名称
 * @returns {string} returns.data.data[].communityCode - 小区编码
 * @returns {string} returns.data.data[].buildingName - 楼栋名称
 * @returns {string} returns.data.data[].buildingCode - 楼栋编码
 * @returns {string} returns.data.data[].floor - 楼层
 * @returns {string} returns.data.data[].roomNo - 室号
 * @returns {Array<string>} returns.data.data[].affixes - 附件地址
 * @returns {number} returns.data.data[].reviewStatus - 认证审核状态
 * @returns {string} returns.data.data[].reviewStatusStr - 认证审核状态
 * @returns {number} returns.data.data[].reviewerId - 认证审核人ID
 * @returns {string} returns.data.data[].reviewerName - 认证审核人姓名
 * @returns {string} returns.data.data[].reviewTime - 认证审核时间
 * @returns {string} returns.data.data[].reviewDesc - 认证审核备注
 * @returns {string} returns.data.data[].ownerUid - 业主 系统用户ID
 * @returns {string} returns.data.data[].ownerUsername - 业主 系统用户名
 * @returns {string} returns.data.data[].createTime - 创建时间
 * @returns {string} returns.data.data[].updateTime - 更新时间
 */
export function queryOwnerVerifyRecord(data) {
    return request({
        url: baseUrl + "/BAHQOwner/queryOwnerVerifyRecord",
        method: "POST",
        data,
    });
}

/**
 * 单条认证记录详情
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {Object} returns.data - 认证记录详情
 * @returns {number} returns.data.id - 认证记录ID
 * @returns {number} returns.data.mallID - 商场ID
 * @returns {string} returns.data.ownerName - 业主姓名
 * @returns {string} returns.data.ownerIDNumber - 身份证号
 * @returns {string} returns.data.communityName - 小区名称
 * @returns {string} returns.data.communityCode - 小区编码
 * @returns {string} returns.data.buildingName - 楼栋名称
 * @returns {string} returns.data.buildingCode - 楼栋编码
 * @returns {string} returns.data.floor - 楼层
 * @returns {string} returns.data.roomNo - 室号
 * @returns {Array<string>} returns.data.affixes - 附件地址
 * @returns {number} returns.data.reviewStatus - 认证审核状态
 * @returns {string} returns.data.reviewStatusStr - 认证审核状态
 * @returns {number} returns.data.reviewerId - 认证审核人ID
 * @returns {string} returns.data.reviewerName - 认证审核人姓名
 * @returns {string} returns.data.reviewTime - 认证审核时间
 * @returns {string} returns.data.reviewDesc - 认证审核备注
 * @returns {string} returns.data.ownerUid - 业主 系统用户ID
 * @returns {string} returns.data.ownerUsername - 业主 系统用户名
 * @returns {string} returns.data.createTime - 创建时间
 * @returns {string} returns.data.updateTime - 更新时间
 */
export function getOwnerVerifyRecordDetail(data) {
    return request({
        url: baseUrl + "/BAHQOwner/getOwnerVerifyRecordDetail",
        method: "POST",
        data,
    });
}

/**
 * 单条认证记录审核通过
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {boolean} returns.data - 操作结果
 */
export function approvalOwnerVerifyRecord(data) {
    return request({
        url: baseUrl + "/BAHQOwner/approvalOwnerVerifyRecord",
        method: "POST",
        data,
    });
}

/**
 * 单条认证记录审核驳回
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {boolean} returns.data - 操作结果
 */
export function rejectOwnerVerifyRecord(data) {
    return request({
        url: baseUrl + "/BAHQOwner/rejectOwnerVerifyRecord",
        method: "POST",
        data,
    });
}

/**
 * 单条认证记录删除
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {boolean} returns.data - 操作结果
 */
export function delOwnerVerifyRecord(data) {
    return request({
        url: baseUrl + "/BAHQOwner/delOwnerVerifyRecord",
        method: "POST",
        data,
    });
}

/**
 * 认证记录导出
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回结果
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {string} returns.msg - 消息
 * @returns {null} returns.data - 返回数据
 */
export function exportOwnerVerifyRecord(data) {
    return request({
        url: baseUrl + "/BAHQOwner/exportOwnerVerifyRecord",
        method: "POST",
        data,
    });
}