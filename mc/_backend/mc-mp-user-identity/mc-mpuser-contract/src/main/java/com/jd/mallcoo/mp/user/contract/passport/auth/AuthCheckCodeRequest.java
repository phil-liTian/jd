package com.jd.mallcoo.mp.user.contract.passport.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import com.jd.mallcoo.mp.user.contract.passport.CheckRequest;
import lombok.Data;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

@Data
public class AuthCheckCodeRequest {

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    @NotNull(message = "请传入商场ID")
    @Min(value = 10000L, message = "请传入标准版商场ID")
    private Long mallId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @NotBlank(message = "请传入手机号")
    private String mobile;

    /**
     * 手机号
     */
    @JsonProperty("VCode")
    @NotBlank(message = "请传入验证码")
    private String vcode;

    /**
     * 是否首次登录
     */
    @JsonProperty("IsFirstLogin")
    private Boolean isFirstLogin;
}
