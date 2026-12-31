package com.jd.mallcoo.custom.mp.contract.request.metazx;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
public class OldMemberPageListRequest extends BasePageRequest {

    /**
     *    小程序openid
     */
    @JsonProperty("MiniOpenId")
    private String miniOpenId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private  String mobile;
    /**
     * 是否绑定
     */
    @JsonProperty("IsBind")
    private Boolean hasBind;

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(Boolean hasBind) {
        this.hasBind = hasBind;
    }
}
