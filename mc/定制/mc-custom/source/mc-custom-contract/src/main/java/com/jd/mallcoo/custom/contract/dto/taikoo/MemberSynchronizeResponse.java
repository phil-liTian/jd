package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;

public class MemberSynchronizeResponse {

    @JsonProperty("Status")
    private String status;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 卡样ID
     */
    @JsonProperty("CardTypeID")
    private Integer cardTypeID;

    /**
     * 原始卡类型ID
     */
    @JsonProperty("OriginalTypeID")
    private Integer originalTypeID;

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getOriginalTypeID() {
        return originalTypeID;
    }

    public void setOriginalTypeID(Integer originalTypeID) {
        this.originalTypeID = originalTypeID;
    }
}
