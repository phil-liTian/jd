/**
 * 统一响应工具函数
 */

/**
 * 成功响应
 * @param {Object} res - Express响应对象
 * @param {any} data - 响应数据
 * @param {string} message - 成功消息
 * @param {number} code - 状态码（默认200）
 */
const success = (res, data = null, message = 'success', code = 200) => {
  res.json({
    code,
    data,
    message
  });
};

/**
 * 错误响应
 * @param {Object} res - Express响应对象
 * @param {string} message - 错误消息
 * @param {number} code - 状态码（默认400）
 * @param {any} data - 错误数据（可选）
 */
const error = (res, message = '操作失败', code = 400, data = null) => {
  res.status(code).json({
    code,
    data,
    message
  });
};

/**
 * 分页响应
 * @param {Object} res - Express响应对象
 * @param {Array} list - 数据列表
 * @param {number} total - 总记录数
 * @param {number} page - 当前页码
 * @param {number} pageSize - 每页条数
 * @param {string} message - 成功消息
 */
const paginate = (res, list, total, page = 1, pageSize = 10, message = 'success') => {
  res.json({
    code: 200,
    data: {
      list,
      total,
      page: Number(page),
      pageSize: Number(pageSize),
      totalPages: Math.ceil(total / pageSize)
    },
    message
  });
};

/**
 * 创建错误对象
 * @param {string} message - 错误消息
 * @param {number} status - HTTP状态码
 * @param {string} name - 错误名称
 */
const createError = (message, status = 500, name = 'Error') => {
  const error = new Error(message);
  error.status = status;
  error.name = name;
  return error;
};

module.exports = {
  success,
  error,
  paginate,
  createError
};