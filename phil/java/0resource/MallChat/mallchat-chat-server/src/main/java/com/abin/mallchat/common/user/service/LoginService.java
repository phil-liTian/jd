package com.abin.mallchat.common.user.service;

import com.abin.mallchat.common.user.domain.vo.request.user.AccountLoginReq;
import com.abin.mallchat.common.user.domain.vo.response.user.AccountLoginResp;

/**
 * Description: 登录相关处理类
 * Author: <a href="https://github.com/zongzibinbin">abin</a>
 * Date: 2023-03-19
 */
public interface LoginService {


    /**
     * 校验token是不是有效
     *
     * @param token
     * @return
     */
    boolean verify(String token);

    /**
     * 刷新token有效期
     *
     * @param token
     */
    void renewalTokenIfNecessary(String token);

    /**
     * 登录成功，获取token
     *
     * @param uid
     * @return 返回token
     */
    String login(Long uid);

    /**
     * 如果token有效，返回uid
     *
     * @param token
     * @return
     */
    Long getValidUid(String token);

    /**
     * 账号密码登录：用户名存在则校验密码，不存在则按账号+密码注册新用户
     *
     * @param req 账号密码
     * @return 登录响应（含 token）
     */
    AccountLoginResp accountLogin(AccountLoginReq req);

}
