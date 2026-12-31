package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class PayOrderCardConsumeRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "支付版本号", name = "Version")
    @JsonProperty("Version")
    public int version;

    @JsonProperty("UserID")
    private long userID;

    @ApiModelProperty(value = "支付单号", name = "OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    @ApiModelProperty(value = "付款卡号", name = "CardNoList")
    @JsonProperty("CardNoList")
    private List<String> cardNoList;

    @ApiModelProperty(value = "订单时间", name = "OrderTime")
    @JsonProperty("OrderTime")
    private String orderTime;

    @ApiModelProperty(value = "支付密码", name = "OrderPwd")
    @JsonProperty("OrderPwd")
    private String orderPwd;

    public String getOrderPwd() {
        return orderPwd;
    }

    public void setOrderPwd(String orderPwd) {
        this.orderPwd = orderPwd;
    }

    public String getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(String orderTime) {
        this.orderTime = orderTime;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }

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

    public List<String> getCardNoList() {
        return cardNoList;
    }

    public void setCardNoList(List<String> cardNoList) {
        this.cardNoList = cardNoList;
    }
}
