package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoreCardDetailRequest extends BaseUserIdRequest {

    /**
     * 储值卡活动编码
     */
    @ApiModelProperty(value = "储值卡活动编码")
    private String cardActivityNo;

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }


    @ApiModelProperty(value = "猫酷方唯一订单编号(订单号_张数)")
    private String cardOrderNo;

    public String getCardOrderNo() {
        return cardOrderNo;
    }

    public void setCardOrderNo(String cardOrderNo) {
        this.cardOrderNo = cardOrderNo;
    }
}
