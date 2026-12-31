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
 * @Desc 券组合核销检查请求
 */
@Data
@ApiModel(description = "券组合核销检查请求")
public class CouponVerifyCombinationRequest extends BaseMallIDRequest implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商户编码
     * 标识商户的唯一编码，用于验证券在该商户下的可用性
     */
    @ApiModelProperty(value = "商户编码", required = true)
    private String shopCode;

    /**
     * 交易订单号
     * 用于标识唯一的交易订单，关联核销券的订单信息
     */
    @ApiModelProperty(value = "交易订单号", required = true)
    private String orderNo;

    /**
     * 订单金额
     * 订单的实际消费金额，用于验证券的适用条件和计算抵扣金额
     */
    @ApiModelProperty(value = "订单金额", required = true)
    private double amount;

    /**
     * 券码组合
     * 需要进行组合核销检查的券码列表，用于验证多张券一起使用的可行性
     */
    @ApiModelProperty(value = "券码组合", required = true)
    private List<String> vCodes;
}
