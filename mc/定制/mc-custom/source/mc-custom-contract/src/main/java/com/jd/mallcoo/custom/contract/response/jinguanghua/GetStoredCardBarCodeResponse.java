package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

public class GetStoredCardBarCodeResponse extends GetMyStoredCardResponse {

    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    @ApiModelProperty(value = "储值卡活动编码")
    private String cardActivityNo;

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "支付二维码")
    private String payBarCode;

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getPayBarCode() {
        return payBarCode;
    }

    public void setPayBarCode(String payBarCode) {
        this.payBarCode = payBarCode;
    }
}
