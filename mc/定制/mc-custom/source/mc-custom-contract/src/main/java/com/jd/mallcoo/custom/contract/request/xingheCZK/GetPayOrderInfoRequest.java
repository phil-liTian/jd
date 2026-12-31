package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetPayOrderInfoRequest extends BaseMallIDRequest {

    @JsonProperty("UserID")
    private long userID ;

    @ApiModelProperty(value = "支付单号")
    @JsonProperty("OrderNo")
    private String orderNo;

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

}
