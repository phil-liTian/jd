package com.jd.paas.custom.api.contract.response;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 14:11
 * @Desc TODO
 */
@Data
public class PayRefundCompensateOrderDTO {

    public PayRefundCompensateOrderDTO(){}

    public PayRefundCompensateOrderDTO(String orderNo,String payOrderID){
        this.orderNo = orderNo;
        this.payOrderID = payOrderID;
    }

    /**
     * 订单号
     */
    @ApiModelProperty("订单号")
    private String orderNo;

    /**
     * 支付单ID
     */
    @ApiModelProperty("支付单ID")
    private String payOrderID;
}
