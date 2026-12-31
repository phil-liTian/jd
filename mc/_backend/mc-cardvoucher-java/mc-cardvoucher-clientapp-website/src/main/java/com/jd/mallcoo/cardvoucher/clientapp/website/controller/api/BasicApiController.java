package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;


import com.jd.mallcoo.user.login.LoginUtil;

/**
 * 基础API控制器
 * 为API Controller提供基础功能
 * @author mallcoo
 */
public class BasicApiController {

    /**
     * 获取当前登录用户ID
     * @return 用户ID
     */
    protected Long getUID() {
        return LoginUtil.getUserId();
    }

}
