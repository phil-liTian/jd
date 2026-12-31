const logger = require('../utils/logger.util');

const errorMiddleware = (err, req, res, next) => {
  // 记录错误日志
  logger.error('Error occurred:', {
    error: err.message,
    stack: err.stack,
    url: req.url,
    method: req.method,
    ip: req.ip,
    userAgent: req.get('User-Agent'),
    timestamp: new Date().toISOString()
  });

  // 默认错误状态码和消息
  let status = err.status || 500;
  let message = err.message || '服务器内部错误';

  // 特殊错误处理
  if (err.name === 'ValidationError') {
    status = 400;
    message = '参数验证失败';
  } else if (err.name === 'UnauthorizedError') {
    status = 401;
    message = '未授权访问';
  } else if (err.name === 'ForbiddenError') {
    status = 403;
    message = '权限不足';
  } else if (err.name === 'NotFoundError') {
    status = 404;
    message = '资源不存在';
  } else if (err.name === 'ConflictError') {
    status = 409;
    message = '资源冲突';
  } else if (err.name === 'SequelizeUniqueConstraintError') {
    status = 409;
    message = '数据已存在';
  } else if (err.name === 'SequelizeValidationError') {
    status = 400;
    message = '数据验证失败';
  }

  // AI服务错误特殊处理
  if (err.message && err.message.includes('AI服务')) {
    status = 502;
    message = 'AI服务异常，请稍后再试';
  }

  // 开发环境显示详细错误信息
  if (process.env.NODE_ENV === 'development') {
    console.error('详细错误信息:', err);
  }

  // 返回错误响应
  res.status(status).json({
    code: status,
    data: null,
    message: message
  });
};

module.exports = errorMiddleware;