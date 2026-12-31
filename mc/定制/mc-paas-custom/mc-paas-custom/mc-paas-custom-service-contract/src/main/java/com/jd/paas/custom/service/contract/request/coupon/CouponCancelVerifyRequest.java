package com.jd.paas.custom.service.contract.request.coupon;

import com.jd.paas.custom.service.contract.request.point.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 券撤销核销请求
 */
@Data
@ApiModel(description = "券撤销核销请求")
public class CouponCancelVerifyRequest extends BaseMallIDRequest implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 交易订单号
     * 用于标识唯一的交易订单，关联撤销核销的订单信息
     */
    @ApiModelProperty(value = "交易订单号", required = true)
    private String orderNo;

    /**
     * 核销单号
     * 需要撤销的核销单的唯一标识，用于定位要撤销的核销记录
     */
    @ApiModelProperty(value = "核销单号", required = true)
    private String verifyNo;
}
