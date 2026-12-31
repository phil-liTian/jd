package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class VipBuffetBonus_MKRequest extends BaseUserIdRequest {
    private String salesImg;
    private String payImg;

    public String getPayImg() {
        return payImg;
    }

    public void setPayImg(String payImg) {
        this.payImg = payImg;
    }

    public String getSalesImg() {
        return salesImg;
    }

    public void setSalesImg(String salesImg) {
        this.salesImg = salesImg;
    }
}
