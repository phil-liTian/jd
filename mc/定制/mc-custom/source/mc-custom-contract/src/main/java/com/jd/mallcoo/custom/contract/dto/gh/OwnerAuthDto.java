package com.jd.mallcoo.custom.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-12
 */
public class OwnerAuthDto {

    /**
     * 是否业主
     */
    @JsonProperty("IsOwner")
    @ApiModelProperty(value = "手机号")
    private boolean hasOwner;
    /**
     * 验证的手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号（如果入参使用EncryptMobile，则是解密的手机号;如果入参使用Mobile，则直接返回Mobile，如果使用当前登录人手机号，则返回当前登录人的手机号）")
    private String mobile;

    public boolean getHasOwner() {
        return hasOwner;
    }

    public void setHasOwner(boolean hasOwner) {
        this.hasOwner = hasOwner;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
