package com.jd.paas.custom.mp.contract.request.point;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetUserInfoRequest extends BaseMallIdRequest {
    @ApiModelProperty(value = "用户会员卡号")
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    @ApiModelProperty(value = "项目ID")
    private Long shopID;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}
