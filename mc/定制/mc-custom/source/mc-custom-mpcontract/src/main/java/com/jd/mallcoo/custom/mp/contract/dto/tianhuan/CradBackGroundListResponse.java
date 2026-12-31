package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class CradBackGroundListResponse extends BaseDto {

    private Long cardTypeID;
    private String cradBackGround;
    private String cardTitle;

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCradBackGround() {
        return cradBackGround;
    }

    public void setCradBackGround(String cradBackGround) {
        this.cradBackGround = cradBackGround;
    }
}
