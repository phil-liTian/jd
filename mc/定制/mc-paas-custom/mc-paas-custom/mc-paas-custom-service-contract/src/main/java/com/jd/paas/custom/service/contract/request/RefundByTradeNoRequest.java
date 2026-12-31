package com.jd.paas.custom.service.contract.request;

import io.swagger.annotations.ApiModel;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:13
 * @Desc 退单
 */
@ApiModel("退单")
@Data
public class RefundByTradeNoRequest extends RefundCheckByTradeNoRequest {
    /**
     * 退单号
     */
    private String refundOrderNo;
}
