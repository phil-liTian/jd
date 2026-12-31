package com.jd.mallcoo.mp.user.contract.passport;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import lombok.Data;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.NotNull;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/4 13:34
 */
@Data
public class CheckSmsCodeRequest {

    /**
     * 手机号
     */
    @IsMobile
    @JsonProperty("mobile")
    private String mobile;

    /**
     * 验证码
     */
    @JsonProperty("code")
    private String code;
}
