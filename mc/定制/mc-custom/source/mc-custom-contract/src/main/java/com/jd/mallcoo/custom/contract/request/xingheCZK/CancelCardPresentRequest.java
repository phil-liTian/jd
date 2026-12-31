package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CancelCardPresentRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "赠送的虚拟卡卡号")
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
