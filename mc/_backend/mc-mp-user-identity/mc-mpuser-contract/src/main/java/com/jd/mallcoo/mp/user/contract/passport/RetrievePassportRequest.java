package com.jd.mallcoo.mp.user.contract.passport;

import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import lombok.Data;

import javax.validation.constraints.NotNull;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 13:57
 */
@Data
public class RetrievePassportRequest {

    /**
     * 手机号
     */
    @NotNull
    @IsMobile
    private String mobile;

    /**
     * 验证码
     */
    private String verifyCode;

    /**
     * 用户名
     */
    private String userName;

    /**
     * 用户密码
     */
    private String userPassport;

    /**
     * 第二次用户密码
     */
    private String userPassportTwo;
}
