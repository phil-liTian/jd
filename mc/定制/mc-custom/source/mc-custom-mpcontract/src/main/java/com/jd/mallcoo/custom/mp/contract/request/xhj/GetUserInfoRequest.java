package com.jd.mallcoo.custom.mp.contract.request.xhj;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetUserInfoRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "用户会员卡号")
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    @ApiModelProperty(value = "商场ID")
    private Long shopID;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}
