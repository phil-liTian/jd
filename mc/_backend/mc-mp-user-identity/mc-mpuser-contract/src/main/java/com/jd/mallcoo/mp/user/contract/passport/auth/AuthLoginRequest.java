package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

@Data
public class AuthLoginRequest {

    /**
     * userName
     */
    @JsonProperty("UserName")
    @NotBlank(message = "请输入用户名")
    private String userName;

    /**
     * userName
     */
    @JsonProperty("Password")
    @NotBlank(message = "请输入密码")
    private String password;

    /**
     * userName
     */
    @JsonProperty("IsPersistent")
    private Boolean persistent;

    /**
     * userName
     */
    @JsonProperty("PersistentDays")
    private Integer persistentDays;

    /**
     * userName
     */
    @JsonProperty("IsCrossDomain")
    private Boolean crossDomain;

    public AuthLoginRequest() {
        crossDomain = false;
    }
}
