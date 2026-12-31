package com.jd.mallcoo.custom.contract.dto.henglong;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class QueryMallCardRequest extends BaseMallIDRequest {
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
