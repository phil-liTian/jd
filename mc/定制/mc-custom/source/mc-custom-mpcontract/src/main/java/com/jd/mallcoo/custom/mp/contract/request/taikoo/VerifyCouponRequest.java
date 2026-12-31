package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/5/7 13:59
 * @Desc poc券核销
 */
public class VerifyCouponRequest extends BaseMallIDRequest {
    /**
     * 券码
     */
    private String vCode;

    /**
     * 商户ID
     */
    private Long shopId;

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
