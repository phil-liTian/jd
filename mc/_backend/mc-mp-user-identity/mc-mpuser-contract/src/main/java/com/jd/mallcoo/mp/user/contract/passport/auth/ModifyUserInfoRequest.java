package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class ModifyUserInfoRequest {


    /**
     * 用户头像
     */
    @JsonProperty("Avatar")
    private String avatar;

    /**
     * 用户头像
     */
    @JsonProperty("RealName")
    private String realName;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
}
