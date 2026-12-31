const axios = require('axios');
const config = require('../config');

/**
 * 微信小程序工具函数
 */

/**
 * 通过code获取session_key和openid
 * @param {string} code - 微信登录code
 * @returns {Promise<{openid: string, session_key: string, unionid?: string}>}
 */
async function getSessionByCode(code) {
  const { appId, appSecret, apiDomain } = config.wechat;
  
  if (!appId || !appSecret) {
    throw new Error('微信小程序配置缺失');
  }

  const url = `${apiDomain}/sns/jscode2session`;
  const params = {
    appid: appId,
    secret: appSecret,
    js_code: code,
    grant_type: 'authorization_code'
  };

  try {
    const response = await axios.get(url, { params });
    const { data } = response;

    if (data.errcode) {
      throw new Error(`微信登录失败: ${data.errmsg}`);
    }

    return {
      openid: data.openid,
      session_key: data.session_key,
      unionid: data.unionid
    };
  } catch (error) {
    console.error('微信code换session失败:', error.message);
    throw new Error('微信登录失败，请重试');
  }
}

/**
 * 获取用户手机号（需要 button 组件的 getphonenumber 事件）
 * @param {string} code - 手机号获取凭证
 * @returns {Promise<string>} 手机号
 */
async function getPhoneNumber(code) {
  const { appId, appSecret, apiDomain } = config.wechat;
  
  const url = `${apiDomain}/wxa/business/getuserphonenumber`;
  const params = {
    access_token: await getAccessToken()
  };

  try {
    const response = await axios.post(url, { code });
    const { data } = response;

    if (data.errcode !== 0) {
      throw new Error(`获取手机号失败: ${data.errmsg}`);
    }

    return data.phone_info.phoneNumber;
  } catch (error) {
    console.error('获取手机号失败:', error.message);
    throw new Error('获取手机号失败，请重试');
  }
}

// 缓存 access_token
let cachedAccessToken = null;
let tokenExpireTime = 0;

/**
 * 获取小程序 access_token
 * @returns {Promise<string>}
 */
async function getAccessToken() {
  const now = Date.now();
  
  // 检查缓存的token是否有效
  if (cachedAccessToken && now < tokenExpireTime) {
    return cachedAccessToken;
  }

  const { appId, appSecret, apiDomain } = config.wechat;
  const url = `${apiDomain}/cgi-bin/token`;
  const params = {
    grant_type: 'client_credential',
    appid: appId,
    secret: appSecret
  };

  try {
    const response = await axios.get(url, { params });
    const { data } = response;

    if (data.errcode) {
      throw new Error(`获取access_token失败: ${data.errmsg}`);
    }

    // 缓存token，提前5分钟过期
    cachedAccessToken = data.access_token;
    tokenExpireTime = now + (data.expires_in - 300) * 1000;

    return cachedAccessToken;
  } catch (error) {
    console.error('获取access_token失败:', error.message);
    throw new Error('获取授权失败，请重试');
  }
}

/**
 * 校验用户信息的签名
 * @param {string} sessionKey - 会话密钥
 * @param {string} rawData - 原始数据
 * @param {string} signature - 签名
 * @returns {boolean}
 */
function verifyUserInfo(sessionKey, rawData, signature) {
  const crypto = require('crypto');
  const sha256 = crypto.createHash('sha256');
  sha256.update(rawData + sessionKey);
  const calculatedSignature = sha256.digest('hex');
  return calculatedSignature === signature;
}

module.exports = {
  getSessionByCode,
  getPhoneNumber,
  getAccessToken,
  verifyUserInfo
};