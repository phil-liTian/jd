package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import io.swagger.annotations.ApiOperation;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 13:46
 * @Desc pos补偿单
 */
@Data
public class RefundCompensateOrderRequest extends BaseMallIdRequest {
    /**
     * 订单号
     */
    @ApiModelProperty(value = "订单号")
    private String orderNo;
}
