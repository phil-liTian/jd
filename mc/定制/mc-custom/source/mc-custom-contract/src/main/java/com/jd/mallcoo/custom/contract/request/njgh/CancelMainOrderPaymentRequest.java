package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 南京光环来宾楼 - 主单取消支付请求（C端）
 *
 * @author liuxiaoqing45
 */
public class CancelMainOrderPaymentRequest extends BaseUserIdRequest {

    @JsonProperty("OrderNo")
    @NotBlank(message = "订单号不能为空")
    @ApiModelProperty(value = "订单号", required = true)
    private String orderNo;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
}