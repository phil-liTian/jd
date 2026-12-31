const jwt = require('jsonwebtoken');
const config = require('../config');

/**
 * JWT 工具函数
 */

/**
 * 生成JWT token
 * @param {Object} payload - 要编码的数据
 * @param {string} expiresIn - 过期时间，默认配置中的值
 * @returns {string} JWT token
 */
function generateToken(payload, expiresIn = config.server.jwtExpiresIn) {
  return jwt.sign(payload, config.server.jwtSecret, {
    expiresIn
  });
}

/**
 * 验证JWT token
 * @param {string} token - JWT token
 * @returns {Object|null} 解码后的数据，如果验证失败返回null
 */
function verifyToken(token) {
  try {
    return jwt.verify(token, config.server.jwtSecret);
  } catch (error) {
    console.error('JWT验证失败:', error.message);
    return null;
  }
}

/**
 * 解析JWT token（不验证签名）
 * @param {string} token - JWT token
 * @returns {Object|null} 解码后的数据
 */
function decodeToken(token) {
  try {
    return jwt.decode(token);
  } catch (error) {
    return null;
  }
}

/**
 * 生成访问令牌和刷新令牌
 * @param {Object} user - 用户信息
 * @returns {Object} { accessToken, refreshToken, expiresIn }
 */
function generateTokenPair(user) {
  const accessToken = generateToken(
    {
      userId: user.id,
      openid: user.openid,
      type: 'access'
    },
    config.server.jwtExpiresIn
  );

  const refreshToken = generateToken(
    {
      userId: user.id,
      openid: user.openid,
      type: 'refresh'
    },
    '30d' // 刷新令牌30天有效
  );

  return {
    accessToken,
    refreshToken,
    expiresIn: config.server.jwtExpiresIn
  };
}

/**
 * 验证刷新令牌
 * @param {string} token - 刷新令牌
 * @returns {Object|null}
 */
function verifyRefreshToken(token) {
  const decoded = verifyToken(token);
  if (!decoded || decoded.type !== 'refresh') {
    return null;
  }
  return decoded;
}

module.exports = {
  generateToken,
  verifyToken,
  decodeToken,
  generateTokenPair,
  verifyRefreshToken
};