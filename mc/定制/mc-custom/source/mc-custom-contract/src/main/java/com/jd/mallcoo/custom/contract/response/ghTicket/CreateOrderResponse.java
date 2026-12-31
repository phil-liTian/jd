package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class CreateOrderResponse {
    /**
     * 系统订单号
     */
    @ApiModelProperty(value = "系统订单号")
    private String orderNo;

    /**
     * 调用方订单号
     */
    @ApiModelProperty(value = "调用方订单号")
    private String distributorOrderNo;

    /**
     * 是否需支付 0需支付  1不需支付
     */
    @ApiModelProperty(value = "是否需支付 0需支付  1不需支付")
    private int payStatus;

    /**
     * 消费凭证列表
     */
    @ApiModelProperty(value = "消费凭证列表")
    private List<ConsumeVoucherModel> consumeVoucherList;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDistributorOrderNo() {
        return distributorOrderNo;
    }

    public void setDistributorOrderNo(String distributorOrderNo) {
        this.distributorOrderNo = distributorOrderNo;
    }

    public int getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(int payStatus) {
        this.payStatus = payStatus;
    }

    public List<ConsumeVoucherModel> getConsumeVoucherList() {
        return consumeVoucherList;
    }

    public void setConsumeVoucherList(List<ConsumeVoucherModel> consumeVoucherList) {
        this.consumeVoucherList = consumeVoucherList;
    }
}
