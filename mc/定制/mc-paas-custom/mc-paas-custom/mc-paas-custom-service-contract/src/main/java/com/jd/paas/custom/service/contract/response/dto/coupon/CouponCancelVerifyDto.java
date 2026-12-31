package com.jd.paas.custom.service.contract.response.dto.coupon;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 券撤销核销响应
 */
@Data
@ApiModel(description = "券撤销核销响应")
public class CouponCancelVerifyDto implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 消费单数据
     * 包含订单的基本信息，如订单号、店铺信息、消费金额等
     */
    @ApiModelProperty(value = "消费单数据")
    private CouponVerifyOrderDto.OrderInfoDto orderInfo;


    /**
     * 累计核销券张数
     * 该核销单中使用的优惠券总数量
     */
    @ApiModelProperty(value = "累计核销券张数")
    private int totalCouponCount;

    /**
     * 累计抵扣门槛
     * 该核销单中所有券的门槛金额总和
     */
    @ApiModelProperty(value = "累计抵扣门槛")
    private double totalThresholdAmount;

    /**
     * 累计抵扣金额
     * 该核销单中所有券实际抵扣的金额总和
     */
    @ApiModelProperty(value = "累计抵扣金额")
    private double totalDiscountAmount;
}
