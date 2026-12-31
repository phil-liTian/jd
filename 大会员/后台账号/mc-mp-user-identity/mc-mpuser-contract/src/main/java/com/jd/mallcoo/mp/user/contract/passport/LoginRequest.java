package com.jd.mallcoo.mp.user.contract.passport;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/1 12:02
 */
@Data
public class LoginRequest {

    /**
     * userName
     */
    @JsonProperty("userName")
    @NotBlank
    private String userName;

    /**
     * userName
     */
    @JsonProperty("password")
    @NotBlank
    private String password;

    /**
     * userName
     */
    @JsonProperty("isPersistent")
    private Boolean persistent;

    /**
     * userName
     */
    @JsonProperty("persistentDays")
    private Integer persistentDays;

    /**
     * userName
     */
    @JsonProperty("isCrossDomain")
    private Boolean crossDomain;

    public LoginRequest() {
        crossDomain = false;
    }
}
