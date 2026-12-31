const express = require('express');
const router = express.Router();
const { success, error } = require('../utils/response.util');
const { getSessionByCode } = require('../utils/wechat.util');
const { generateTokenPair, verifyRefreshToken } = require('../utils/jwt.util');
const User = require('../models/user.model');

// 微信小程序登录
router.post('/login', async (req, res) => {
  try {
    const { code, userInfo } = req.body;

    // 参数校验
    if (!code) {
      return error(res, '请提供微信登录code', 400);
    }

    // 1. 使用code换取session_key和openid
    const { openid, session_key } = await getSessionByCode(code);

    // 2. 查询或创建用户
    let user = await User.findOne({ where: { openid } });
    let isNewUser = false;

    if (!user) {
      // 新用户，创建用户记录
      isNewUser = true;
      user = await User.create({
        openid,
        session_key,
        name: userInfo?.nickname || '小星星',
        avatar: userInfo?.avatarUrl || '',
        total_stars: 0,
        today_stars: 0,
        week_stars: 0,
        streak: 0
      });
    } else {
      // 老用户，更新session_key和用户信息
      const updateData = { session_key };
      if (userInfo?.nickname) {
        updateData.name = userInfo.nickname;
      }
      if (userInfo?.avatarUrl) {
        updateData.avatar = userInfo.avatarUrl;
      }
      await user.update(updateData);
      // 重新获取更新后的用户数据
      await user.reload();
    }

    // 3. 检查并重置每日星星（跨天逻辑）
    await User.checkAndResetDailyStars(user);

    // 4. 生成JWT token
    const tokenPair = generateTokenPair(user);

    // 5. 返回登录结果
    success(res, {
      token: tokenPair.accessToken,
      userId: user.id,
      isNewUser,
      name: user.name
    }, '登录成功');

  } catch (err) {
    console.error('登录失败:', err.message);
    error(res, err.message || '登录失败', 500);
  }
});

// 刷新token
router.post('/refresh-token', async (req, res) => {
  try {
    const { refreshToken } = req.body;

    if (!refreshToken) {
      return error(res, '请提供刷新令牌', 400);
    }

    // 验证刷新令牌
    const decoded = verifyRefreshToken(refreshToken);
    if (!decoded) {
      return error(res, '刷新令牌无效或已过期', 401);
    }

    // 从数据库获取用户信息
    const user = await User.findByPk(decoded.userId);

    if (!user) {
      return error(res, '用户不存在', 401);
    }

    // 检查并重置每日星星
    await User.checkAndResetDailyStars(user);

    // 生成新的token对
    const tokenPair = generateTokenPair(user);

    success(res, {
      token: tokenPair.accessToken,
      refreshToken: tokenPair.refreshToken
    }, 'token刷新成功');
  } catch (err) {
    console.error('刷新token失败:', err.message);
    error(res, 'token刷新失败', 401);
  }
});

// 退出登录
router.post('/logout', async (req, res) => {
  try {
    // 从请求头获取token
    const authHeader = req.headers.authorization;
    if (authHeader && authHeader.startsWith('Bearer ')) {
      const token = authHeader.substring(7);
      const { verifyToken } = require('../utils/jwt.util');
      const decoded = verifyToken(token);
      
      if (decoded && decoded.userId) {
        // 清除session_key（可选，取决于业务需求）
        await User.update(
          { session_key: null },
          { where: { id: decoded.userId } }
        );
      }
    }

    success(res, null, '退出登录成功');
  } catch (err) {
    console.error('退出登录失败:', err.message);
    error(res, '退出登录失败', 500);
  }
});

module.exports = router;