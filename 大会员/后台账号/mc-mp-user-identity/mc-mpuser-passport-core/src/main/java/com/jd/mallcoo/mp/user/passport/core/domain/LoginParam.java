package com.jd.mallcoo.mp.user.passport.core.domain;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/11 9:49
 */
@Data
public class LoginParam {

    private String userName;

    private String password;

    private Boolean persistent;

    private Integer persistentDays;

    private String googleAuthSecretKey;

    private long mallId;

    private String mobile;

    private Boolean checkPhoneForLogin;

    private Boolean checkAuthCode;

    private Boolean firstLogin;
}
