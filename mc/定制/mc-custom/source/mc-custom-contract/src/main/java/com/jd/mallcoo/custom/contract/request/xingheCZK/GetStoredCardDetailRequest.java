package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoredCardDetailRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    @ApiModelProperty(value = "储值卡卡号")
    private String cardNo;

    @ApiModelProperty(value = "卡级别：P：父卡；S：子卡")
    private String cardLever;

    @ApiModelProperty(value = "卡余额")
    private String cardBalance;

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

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

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
