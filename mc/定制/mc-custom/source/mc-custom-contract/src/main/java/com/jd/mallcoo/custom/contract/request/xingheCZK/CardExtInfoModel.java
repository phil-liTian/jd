package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.contract.base.ShopInfoV2Dto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class CardExtInfoModel {

    @ApiModelProperty(value = "卡账目", name = "CardBalance")
    @JsonProperty("CardBalance")
    private String cardBalance;

    @ApiModelProperty(value = "级别", name = "CardLever")
    @JsonProperty("CardLever")
    private String cardLever;

    @ApiModelProperty(value = "卡名称", name = "CardName")
    @JsonProperty("CardName")
    private String cardName;

    @ApiModelProperty(value = "卡号", name = "CardNo")
    @JsonProperty("CardNo")
    private String cardNo;

    @ApiModelProperty(value = "卡BIN", name = "CardBin")
    @JsonProperty("CardBin")
    private String cardBin;

    /**
     * 储值卡类型
     * 0：主卡
     * 1：COCO提货卡 / 通用提货卡
     * 2：品类提货卡
     */
    @ApiModelProperty(value = "卡类型", name = "CardType")
    @JsonProperty("CardType")
    private Integer cardType;

    public String getCardBalance() {
        return cardBalance;
    }

    public void setCardBalance(String cardBalance) {
        this.cardBalance = cardBalance;
    }

    public String getCardLever() {
        return cardLever;
    }

    public void setCardLever(String cardLever) {
        this.cardLever = cardLever;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardBin() {
        return cardBin;
    }

    public void setCardBin(String cardBin) {
        this.cardBin = cardBin;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }
}
