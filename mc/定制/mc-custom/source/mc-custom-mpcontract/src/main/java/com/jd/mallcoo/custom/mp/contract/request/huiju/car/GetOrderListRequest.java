package com.jd.mallcoo.custom.mp.contract.request.huiju.car;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderListRequest extends BasePageRequest {

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "手机号")
    private String mobile;
    @ApiModelProperty(value = "卡号")
    private String cardNo;
    @ApiModelProperty(value = "车牌号")
    private String plateNo;

    @ApiModelProperty(value = "订单状态")
    private Integer orderStatus;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
