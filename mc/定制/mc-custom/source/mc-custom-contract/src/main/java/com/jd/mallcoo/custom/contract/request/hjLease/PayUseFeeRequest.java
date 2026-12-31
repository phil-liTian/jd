package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

public class PayUseFeeRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "订单编号")
    @NotNull(message = "订单编号不能为空")
    private String orderNo;

    @ApiModelProperty(value = "抵扣使用积分")
    private Integer useBonus;

    @ApiModelProperty(value = "使用会员抵扣")
    private boolean hasMemberDiscount;

    @ApiModelProperty(value = "支付回调地址")
    private String callbackUrl;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(Integer useBonus) {
        this.useBonus = useBonus;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }
}
