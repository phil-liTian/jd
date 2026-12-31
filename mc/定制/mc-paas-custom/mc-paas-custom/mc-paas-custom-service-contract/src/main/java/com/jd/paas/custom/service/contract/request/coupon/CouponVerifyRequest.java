package com.jd.paas.custom.service.contract.request.coupon;

import com.jd.paas.custom.service.contract.request.point.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 券组合核销请求
 */
@Data
@ApiModel(description = "券组合核销请求")
public class CouponVerifyRequest extends BaseMallIDRequest implements Serializable {
    private static final long serialVersionUID = 1L;

    @ApiModelProperty(value = "交易订单号", required = true)
    private String orderNo;

    @ApiModelProperty(value = "商户编码", required = true)
    private String shopCode;

    @ApiModelProperty(value = "订单金额", required = true)
    private double amount;

    @ApiModelProperty(value = "券码组合", required = true)
    private List<String> vCodes;
}
