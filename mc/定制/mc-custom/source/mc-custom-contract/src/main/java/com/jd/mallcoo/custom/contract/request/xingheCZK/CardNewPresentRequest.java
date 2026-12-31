package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CardNewPresentRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "受赠人手机号")
    private String receiveMobile;

    @ApiModelProperty(value = "支付密码")
    private String cardPwd;

    @ApiModelProperty(value = "赠送的虚拟卡卡号")
    private String cardNo;

    @ApiModelProperty(value = "赠言")
    private String message;

    public String getReceiveMobile() {
        return receiveMobile;
    }

    public void setReceiveMobile(String receiveMobile) {
        this.receiveMobile = receiveMobile;
    }

    public String getCardPwd() {
        return cardPwd;
    }

    public void setCardPwd(String cardPwd) {
        this.cardPwd = cardPwd;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
