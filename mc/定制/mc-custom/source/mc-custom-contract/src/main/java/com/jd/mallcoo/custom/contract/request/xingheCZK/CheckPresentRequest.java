package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CheckPresentRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "受赠人手机号")
    private String receiveMobile;

    @ApiModelProperty(value = "赠送的虚拟卡卡号")
    private String cardNo;

    public String getReceiveMobile() {
        return receiveMobile;
    }

    public void setReceiveMobile(String receiveMobile) {
        this.receiveMobile = receiveMobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
