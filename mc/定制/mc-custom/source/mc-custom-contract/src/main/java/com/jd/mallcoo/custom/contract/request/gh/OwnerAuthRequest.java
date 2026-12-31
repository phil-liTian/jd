package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
public class OwnerAuthRequest extends BaseMallIDRequest {
    /**
     * 手机号
     * 手机号优先级
     * 先是Mobile参数的值（跟当前账号不一样）
     * 然后是EncryptMobile，
     * 都没有是用当前登录人手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号(手机号优先级:1.Mobile参数的值（跟当前账号手机号不一样），2.EncryptMobile，3.当前账号手机号)")
    private String mobile;
    /**
     * 验证码
     */
    @JsonProperty("Code")
    @ApiModelProperty(value = "验证码")
    private  String code;

    /**
     * 加密手机号
     */
    @JsonProperty("EncryptMobile")
    @ApiModelProperty(value = "加密手机号")
    private String encryptMobile;

    public String getEncryptMobile() {
        return encryptMobile;
    }

    public void setEncryptMobile(String encryptMobile) {
        this.encryptMobile = encryptMobile;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
