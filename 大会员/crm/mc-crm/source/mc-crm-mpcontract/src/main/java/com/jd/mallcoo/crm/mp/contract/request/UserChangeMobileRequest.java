package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;

/**
 * 修改用户手机号
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@ApiModel("修改用户手机号")
public class UserChangeMobileRequest {
    /**
     * 用户id
     */
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 手机号
     */
    @NotEmpty
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;
    /**
     * 短信验证码
     */
    @NotEmpty
    @ApiModelProperty(value = "短信验证码", required = true)
    private String smsCode;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getSmsCode() {
        return smsCode;
    }

    public void setSmsCode(String smsCode) {
        this.smsCode = smsCode;
    }
}
