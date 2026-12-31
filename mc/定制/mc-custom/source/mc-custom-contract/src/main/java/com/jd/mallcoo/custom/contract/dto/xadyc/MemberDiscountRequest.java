package com.jd.mallcoo.custom.contract.dto.xadyc;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class MemberDiscountRequest extends BaseMallIDRequest {
    private String floor;
    private String cardName;
    private Boolean isPointPay;
    private String searchKey;

    public String getSearchKey() {
        return searchKey;
    }

    public void setSearchKey(String searchKey) {
        this.searchKey = searchKey;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public Boolean getPointPay() {
        return isPointPay;
    }

    public void setPointPay(Boolean pointPay) {
        isPointPay = pointPay;
    }
}
