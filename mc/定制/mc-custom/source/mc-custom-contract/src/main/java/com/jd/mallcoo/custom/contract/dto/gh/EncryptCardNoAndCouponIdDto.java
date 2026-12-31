package com.jd.mallcoo.custom.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-08-25
 */
public class EncryptCardNoAndCouponIdDto {

    /**
     * 券code
     */
    @JsonProperty("CouponCode")
    private String couponCode;
    /**
     * token
     */
    @JsonProperty("Token")
    private String token;

    /**
     * token
     */
    @JsonProperty("TokenV2")
    private String tokenV2;

    public String getTokenV2() {
        return tokenV2;
    }

    public void setTokenV2(String tokenV2) {
        this.tokenV2 = tokenV2;
    }

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }
}
