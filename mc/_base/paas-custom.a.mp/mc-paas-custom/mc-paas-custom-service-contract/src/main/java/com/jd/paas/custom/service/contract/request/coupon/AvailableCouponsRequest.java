package com.jd.paas.custom.service.contract.request.coupon;

import com.jd.paas.custom.service.contract.request.point.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 查询会员可用券请求
 */
@Data
@ApiModel(description = "查询会员可用券请求")
public class AvailableCouponsRequest extends BaseMallIDRequest implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 交易订单号
     * 用于标识唯一的交易订单，关联查询可用券的订单信息
     */
    @ApiModelProperty(value = "交易订单号", required = true)
    private String orderNo;

    /**
     * 订单金额
     * 订单的实际消费金额，用于计算可用券的适用范围
     */
    @ApiModelProperty(value = "订单金额", required = true)
    private double amount;

    /**
     * 商户编码
     * 标识商户的唯一编码，用于查询该商户下可用的优惠券
     */
    @ApiModelProperty(value = "商户编码", required = true)
    private String shopCode;

    /**
     * 会员动态码
     * 会员的唯一标识码，用于查询该会员可用的优惠券
     */
    @ApiModelProperty(value = "动态码会员", required = true)
    private String memberCode;
}
