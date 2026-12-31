package com.jd.mallcoo.custom.contract.request.ghTicket;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class RefundOrderRequest extends BaseUserIdRequest {

    /**
     * 系统订单号
     *  票务系统单号
     */
    @ApiModelProperty(value = "系统订单号")
    private String orderNo;

    /**
     * 退单数量
     */
    @ApiModelProperty(value = "退单数量")
    private int quantity;

    /**
     * 退单电子票号集合，多个用逗号分隔
     */
    @ApiModelProperty(value = "退单电子票号集合，多个用逗号分隔")
    private String eticketNo;

    /**
     * 退单原因
     */
    @ApiModelProperty(value = "退单原因")
    private String reason;


    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public String getEticketNo() {
        return eticketNo;
    }

    public void setEticketNo(String eticketNo) {
        this.eticketNo = eticketNo;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }
}
