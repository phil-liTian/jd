import { request_pms as request } from "@/utils/request";

/**
 * 获取项目申请列表
 * @param {Object} data - 请求参数
 * @returns {Promise} - 请求结果
 */
export function getMallList(data) {
  return request({
    url: "/simple/mall/getList",
    data
  });
}
/**
 * 更新项目状态
 * @param {Object} data - 需要更新的状态数据
 * @returns {Promise} 请求的Promise对象
 */
export function updateMallStatus(data) {
  return request({
    url: "/simple/updateMallStatus",
    data
  });
}
/**
 * 新增项目申请
 * @param {Object} data - 提交的数据
 * @returns {Promise} 请求的Promise对象
 */
export function mallCommit(data) {
  return request({
    url: "/simple/mall/commit",
    data
  });
}

/**
 * 获取项目详情
 * @param {Object} data - 请求参数
 * @returns {Promise} - 请求结果
 */
export function getMallDetail(data) {
  return request({
    url: "/simple/mall/getDetail",
    data
  });
}

/**
 * 获取BI项目列表
 * @param {Object} data - 请求参数
 * @returns {Promise} - 请求结果
 */
export function getProjectList(data) {
  return request({
    url: "/simple/project/getList",
    data
  });
}

/**
 * 提交BI项目申请
 * @param {Object} data - 要提交的数据
 * @returns {Promise} 请求的Promise对象
 */
export function projectCommit(data) {
  return request({
    url: "/simple/project/commit",
    data
  });
}

/**
 * 获取BI项目详情
 * @param {Object} data - 请求参数
 * @returns {Promise} - 请求结果
 */
export function getProjectDetail(data) {
  return request({
    url: "/simple/project/getDetail",
    data
  });
}

/**
 * 绑定项目
 * @param {Object} data - 要绑定的数据
 * @returns {Promise} 请求的Promise对象
 */
export function bindMall(data) {
  return request({
    url: "/simple/project/bindMall",
    data
  });
}

/**
 * 重新开通
 * @param {Object} data - 请求数据
 * @returns {Promise} - 请求结果
 */
export function reTry(data) {
  return request({
    url: "/simple/project/reTry",
    data
  });
}

// 查询工单详情V2
export function queryProjectDetailV2(data) {
  return request({
    url: "/simple/apply/projectDetailQueryV2",
    method: "post",
    data
  });
}
