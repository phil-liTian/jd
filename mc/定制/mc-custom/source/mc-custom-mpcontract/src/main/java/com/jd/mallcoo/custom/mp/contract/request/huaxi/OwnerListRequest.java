package com.jd.mallcoo.custom.mp.contract.request.huaxi;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-05-29
 */
public class OwnerListRequest extends BasePageRequest {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员手机号
     */
    @JsonProperty("CardMobile")
    private  String CardMobile;

    public String getCardMobile() {
        return CardMobile;
    }

    public void setCardMobile(String cardMobile) {
        CardMobile = cardMobile;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
