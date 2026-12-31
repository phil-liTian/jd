package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

public class GetCardTypeByBinNoResponse {

    @ApiModelProperty(value = "卡Bin")
    private String cardBin;

    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 提货卡类型
     * 0：主卡
     * 1：COCO提货卡
     * 2：品类提货卡
     */
    @ApiModelProperty(value = "提货卡类型")
    private Integer cardType;

    public String getCardBin() {
        return cardBin;
    }

    public void setCardBin(String cardBin) {
        this.cardBin = cardBin;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }
}
