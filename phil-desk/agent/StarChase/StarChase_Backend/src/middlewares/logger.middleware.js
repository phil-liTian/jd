const logger = require('../utils/logger.util');

const loggerMiddleware = (req, res, next) => {
  const start = Date.now();
  
  // 记录请求信息
  const logData = {
    method: req.method,
    url: req.url,
    ip: req.ip,
    userAgent: req.get('User-Agent'),
    timestamp: new Date().toISOString()
  };

  // 记录请求体（POST/PUT请求）
  if (req.method === 'POST' || req.method === 'PUT') {
    logData.body = req.body;
  }

  // 响应完成后记录响应信息
  res.on('finish', () => {
    const duration = Date.now() - start;
    logData.statusCode = res.statusCode;
    logData.duration = `${duration}ms`;

    // 根据状态码选择日志级别
    if (res.statusCode >= 500) {
      logger.error('Server Error:', logData);
    } else if (res.statusCode >= 400) {
      logger.warn('Client Error:', logData);
    } else {
      logger.info('Request Completed:', logData);
    }
  });

  // 响应错误时记录错误信息
  res.on('error', (error) => {
    logData.error = error.message;
    logger.error('Response Error:', logData);
  });

  next();
};

module.exports = loggerMiddleware;