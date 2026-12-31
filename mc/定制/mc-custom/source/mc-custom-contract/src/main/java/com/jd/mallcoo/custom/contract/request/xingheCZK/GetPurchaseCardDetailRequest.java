package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetPurchaseCardDetailRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

}
