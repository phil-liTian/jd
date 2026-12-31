package com.abin.mallchat.common.user.service.impl;

import cn.hutool.core.util.StrUtil;
import com.abin.mallchat.common.common.constant.RedisKey;
import com.abin.mallchat.common.common.utils.JwtUtils;
import com.abin.mallchat.common.common.utils.RedisUtils;
import com.abin.mallchat.common.user.dao.UserDao;
import com.abin.mallchat.common.user.domain.entity.User;
import com.abin.mallchat.common.user.domain.enums.RoleEnum;
import com.abin.mallchat.common.user.domain.vo.request.user.AccountLoginReq;
import com.abin.mallchat.common.user.domain.vo.response.user.AccountLoginResp;
import com.abin.mallchat.common.user.service.IRoleService;
import com.abin.mallchat.common.user.service.LoginService;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

import java.util.Objects;
import java.util.concurrent.TimeUnit;

/**
 * Description: 登录相关处理类
 * Author: <a href="https://github.com/zongzibinbin">abin</a>
 * Date: 2023-03-19
 */
@Service
@Slf4j
public class LoginServiceImpl implements LoginService {

    @Autowired
    private JwtUtils jwtUtils;
    @Autowired
    private UserDao userDao;
    @Autowired
    private IRoleService iRoleService;
    //token过期时间
    private static final Integer TOKEN_EXPIRE_DAYS = 5;
    //token续期时间
    private static final Integer TOKEN_RENEWAL_DAYS = 2;
    //账号密码登录密码在redis的key前缀（明文存储，仅本地调试用）
    private static final String ACCOUNT_PASSWORD_KEY = "accountPassword:account_%s";

    /**
     * 校验token是不是有效
     *
     * @param token
     * @return
     */
    @Override
    public boolean verify(String token) {
        Long uid = jwtUtils.getUidOrNull(token);
        if (Objects.isNull(uid)) {
            return false;
        }
        String key = RedisKey.getKey(RedisKey.USER_TOKEN_STRING, uid);
        String realToken = RedisUtils.getStr(key);
        return Objects.equals(token, realToken);//有可能token失效了，需要校验是不是和最新token一致
    }

    @Async
    @Override
    public void renewalTokenIfNecessary(String token) {
        Long uid = jwtUtils.getUidOrNull(token);
        if (Objects.isNull(uid)) {
            return;
        }
        String key = RedisKey.getKey(RedisKey.USER_TOKEN_STRING, uid);
        long expireDays = RedisUtils.getExpire(key, TimeUnit.DAYS);
        if (expireDays == -2) {//不存在的key
            return;
        }
        if (expireDays < TOKEN_RENEWAL_DAYS) {//小于一天的token帮忙续期
            RedisUtils.expire(key, TOKEN_EXPIRE_DAYS, TimeUnit.DAYS);
        }
    }

    @Override
    public String login(Long uid) {
        String key = RedisKey.getKey(RedisKey.USER_TOKEN_STRING, uid);
        String token = RedisUtils.getStr(key);
        if (StrUtil.isNotBlank(token)) {
            return token;
        }
        //获取用户token
        token = jwtUtils.createToken(uid);
        RedisUtils.set(key, token, TOKEN_EXPIRE_DAYS, TimeUnit.DAYS);//token过期用redis中心化控制，初期采用5天过期，剩1天自动续期的方案。后续可以用双token实现
        return token;
    }

    @Override
    public Long getValidUid(String token) {
        boolean verify = verify(token);
        return verify ? jwtUtils.getUidOrNull(token) : null;
    }

    @Override
    public AccountLoginResp accountLogin(AccountLoginReq req) {
        String account = req.getAccount();
        String password = req.getPassword();
        //先按用户名查
        User user = userDao.getByName(account);
        boolean registered = true;
        if (Objects.isNull(user)) {
            //用户不存在 → 注册新用户
            user = new User();
            user.setName(account);
            user.setAvatar("");
            user.setOpenId("local_" + account);
            userDao.save(user);
            //保存密码
            RedisUtils.set(String.format(ACCOUNT_PASSWORD_KEY, account), password);
            registered = false;
        } else {
            //校验密码
            String savedPassword = RedisUtils.getStr(String.format(ACCOUNT_PASSWORD_KEY, account));
            if (StrUtil.isBlank(savedPassword)) {
                //老用户没设过密码（历史微信用户），用当前输入的密码初始化
                RedisUtils.set(String.format(ACCOUNT_PASSWORD_KEY, account), password);
            } else if (!Objects.equals(savedPassword, password)) {
                throw new RuntimeException("账号或密码错误");
            }
        }
        //生成token
        String token = login(user.getId());
        AccountLoginResp resp = new AccountLoginResp();
        resp.setUid(user.getId());
        resp.setName(user.getName());
        resp.setAvatar(user.getAvatar());
        resp.setToken(token);
        resp.setRegistered(registered);
        resp.setPower(iRoleService.hasPower(user.getId(), RoleEnum.ADMIN) ? 1 : 0);
        return resp;
    }

    public static void main(String[] args) {
        System.out.println();
    }
}
