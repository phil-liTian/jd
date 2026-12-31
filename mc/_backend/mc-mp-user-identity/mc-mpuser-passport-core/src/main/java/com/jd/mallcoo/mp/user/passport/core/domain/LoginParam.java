package com.jd.mallcoo.mp.user.passport.core.domain;

import lombok.Data;
import org.apache.commons.lang3.StringUtils;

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

    public LoginParam() {
        this.userName = StringUtils.EMPTY;
        this.password = StringUtils.EMPTY;
        this.persistent = false;
        this.persistentDays = 30;
        this.googleAuthSecretKey = StringUtils.EMPTY;
        this.mallId = 0;
        this.mobile = StringUtils.EMPTY;
        this.checkPhoneForLogin = false;
        this.checkAuthCode = false;
        this.firstLogin = false;
    }
}
