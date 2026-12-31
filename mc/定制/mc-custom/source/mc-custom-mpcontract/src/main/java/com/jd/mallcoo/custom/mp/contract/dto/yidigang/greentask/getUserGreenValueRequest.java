package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class getUserGreenValueRequest extends BasePageRequestV2 {
    private String mobile;
    private String cardNo;
    private Long userId;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
