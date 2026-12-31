package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

@Data
public class AuthUpdatePasswordRequest {

    /**
     * 是否首次登录
     */
    @JsonProperty("IsFirstLogin")
    private boolean firstLogin;

    /**
     * 旧密码
     */
    @JsonProperty("OldPassword")
    @NotBlank
    private String oldPassword;

    /**
     * 新密码
     */
    @JsonProperty("NewPassword")
    @NotBlank
    private String newPassword;

    /**
     * 新密码确认
     */
    @JsonProperty("ConfirmNewPassword")
    private Integer confirmNewPassword;
}
