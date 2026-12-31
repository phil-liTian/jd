package com.jd.paas.custom.service.contract.response.dto.coupon;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 券组合核销响应
 */
@Data
@ApiModel(description = "券组合核销响应")
public class CouponVerifyDto implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 累计券张数
     * 本次核销使用的优惠券总数量
     */
    @ApiModelProperty(value = "累计券张数")
    private Integer totalCouponCount;

    /**
     * 核销单号
     * 核销单的唯一标识，用于后续查询或操作该核销单
     */
    @ApiModelProperty(value = "核销单号")
    private String verifyNo;

    /**
     * 累计订单金额门槛
     * 本次核销中所有券的门槛金额总和
     */
    @ApiModelProperty(value = "累计订单金额门槛")
    private double totalThresholdAmount;

    /**
     * 累计可抵扣金额
     * 本次核销中所有券实际可抵扣的金额总和
     */
    @ApiModelProperty(value = "累计可抵扣金额")
    private double totalDiscountAmount;
}
