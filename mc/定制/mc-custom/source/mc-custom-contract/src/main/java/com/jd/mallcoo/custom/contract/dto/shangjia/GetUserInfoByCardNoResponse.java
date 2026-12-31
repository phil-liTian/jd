package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetUserInfoByCardNoResponse {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 卡标题
     */
    @JsonProperty("CardTitle")
    private String cardTitle;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 卡等级
     */
    @JsonProperty("CardLevel")
    private Long cardLevel;

    /*
     * 卡样ID
     */
    @JsonProperty("CardTypeID")
    private Integer cardTypeID;

    /**
     * 普通车牌
     */
    @JsonProperty("OrdinaryPlate")
    private String ordinaryPlate;

    /**
     * 至尊车牌
     */
    @JsonProperty("SupremePlate")
    private String supremePlate;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Long cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getOrdinaryPlate() {
        return ordinaryPlate;
    }

    public void setOrdinaryPlate(String ordinaryPlate) {
        this.ordinaryPlate = ordinaryPlate;
    }

    public String getSupremePlate() {
        return supremePlate;
    }

    public void setSupremePlate(String supremePlate) {
        this.supremePlate = supremePlate;
    }
}
