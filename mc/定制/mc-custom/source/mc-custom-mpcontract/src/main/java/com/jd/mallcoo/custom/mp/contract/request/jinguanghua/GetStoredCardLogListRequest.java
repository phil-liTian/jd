package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoredCardLogListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "储值卡ID")
    private Long cardActivityID;

    public Long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(Long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }
}
