package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 购卡页面 - 获取储值卡列表
 */
public class GetStoredCardListRequest  extends BaseUserIdRequest {

    /**
     * 储值卡活动编号
     */
    @ApiModelProperty(value = "储值卡活动编号",name = "cardActivityNo")
    private String cardActivityNo;

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    @ApiModelProperty(value = "购买张数")
    private int num;

    public int getNum() {
        return num;
    }

    public void setNum(int num) {
        this.num = num;
    }

    @ApiModelProperty(value = "支付回调地址")
    private String callbackUrl;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }
}
