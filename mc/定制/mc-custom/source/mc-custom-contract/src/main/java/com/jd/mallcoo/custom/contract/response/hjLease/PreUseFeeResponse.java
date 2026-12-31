package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class PreUseFeeResponse {

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    /**
     * 当前订单是否使用会员抵扣
     */
    @ApiModelProperty(value = "是否可使用会员抵扣")
    private boolean hasMemberDiscount;

    /**
     * 支付使用费金额
     */
    @ApiModelProperty(value = "支付使用费金额")
    private BigDecimal ufPayAmount;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public BigDecimal getUfPayAmount() {
        return ufPayAmount;
    }

    public void setUfPayAmount(BigDecimal ufPayAmount) {
        this.ufPayAmount = ufPayAmount;
    }


}
