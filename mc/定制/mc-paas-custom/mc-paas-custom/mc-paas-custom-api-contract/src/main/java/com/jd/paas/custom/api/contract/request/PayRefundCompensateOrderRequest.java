package com.jd.paas.custom.api.contract.request;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 14:09
 * @Desc 退货补偿单支付
 */
@Data
public class PayRefundCompensateOrderRequest extends RefundCompensateOrderRequest{
    /**
     * 支付回调地址
     */
    @ApiModelProperty(value = "支付回跳地址")
    private String callbackUrl;
}
