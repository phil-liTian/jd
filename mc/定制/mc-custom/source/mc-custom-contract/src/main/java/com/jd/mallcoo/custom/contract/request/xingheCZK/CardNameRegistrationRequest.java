package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CardNameRegistrationRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "登记姓名")
    private String registeredName;

    @ApiModelProperty(value = "登记手机号")
    private String registeredMobile;

    @ApiModelProperty(value = "充值卡号")
    private String cardNo;

    @ApiModelProperty(value = "购买储值卡ID")
    private long cardActivityID;

    @ApiModelProperty(value = "购卡数量")
    private Integer num;

    public String getRegisteredName() {
        return registeredName;
    }

    public void setRegisteredName(String registeredName) {
        this.registeredName = registeredName;
    }

    public String getRegisteredMobile() {
        return registeredMobile;
    }

    public void setRegisteredMobile(String registeredMobile) {
        this.registeredMobile = registeredMobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }
}
