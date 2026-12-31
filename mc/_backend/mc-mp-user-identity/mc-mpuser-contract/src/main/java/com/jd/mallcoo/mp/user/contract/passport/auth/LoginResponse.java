package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 小程序登录返回
 */
@Data
public class LoginResponse {

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    private String userName;
    /**
     *密码（密文）
     */
    @JsonProperty("PassWord")
    private String password;

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户所属商场
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 是否首次登录
     */
    @JsonProperty("IsFirstLogin")
    private boolean firstLogin;

    /**
     * 是否强制修改密码
     */
    @JsonProperty("ForceModifyPw")
    private int forceModifyPwd;

    /**
     * 是否需要验证手机号（二次认证）
     */
    @JsonProperty("IsCheckPhoneForLogin")
    private boolean checkPhoneForLogin;

    /**
     * 是否需要验证令牌（二次认证）
     */
    @JsonProperty("IsCheckAuthCode")
    private boolean checkAuthCode;

    /**
     * 是否保持登录
     */
    @JsonProperty("IsPersistent")
    private boolean persistent;

    /**
     * 保持登录时间
     */
    @JsonProperty("PersistentDays")
    private int persistentDays;

    /**
     * Ticket（跨域专用）
     */
    @JsonProperty("Ticket")
    private String ticket;
}
