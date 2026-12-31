package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:36
 */
@Data
public class ModifyCMSUserRequest {

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Min(1)
    private long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 真实姓名
     */
    @JsonProperty("RealName")
    private String realName;
}
