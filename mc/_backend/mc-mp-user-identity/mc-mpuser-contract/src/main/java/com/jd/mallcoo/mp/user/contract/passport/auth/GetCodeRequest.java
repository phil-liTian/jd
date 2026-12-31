package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

@Data
public class GetCodeRequest {

    /**
     * 所属商场
     */
    @JsonProperty("MallID")
    @NotNull(message = "请传入商场ID")
    @Min(value = 10000L,message = "请传入标准版商场ID")
    private Long mallId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @NotBlank(message = "请传入手机号")
    private String mobile;

    /**
     * 短信验证码类型
     */
    @JsonProperty("SMSType")
    private int smsType;

    /**
     * 手机号验证类别
     */
    @JsonProperty("Scene")
    private int scene;
}
