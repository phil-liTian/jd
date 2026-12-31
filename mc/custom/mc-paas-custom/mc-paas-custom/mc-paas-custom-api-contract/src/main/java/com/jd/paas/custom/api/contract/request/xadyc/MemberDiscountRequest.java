package com.jd.paas.custom.api.contract.request.xadyc;

import com.jd.paas.custom.api.contract.base.BaseMallIDV1Request;

public class MemberDiscountRequest extends BaseMallIDV1Request {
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
