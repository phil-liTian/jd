package com.jd.paas.custom.service.contract.response.dto.coupon;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 券核销单查询响应
 */
@Data
@ApiModel(description = "券核销单查询响应")
public class CouponVerifyOrderDto extends CouponCancelVerifyDto {

    /**
     * 核销单号
     * 核销单的唯一标识，用于后续查询或操作该核销单
     */
    @ApiModelProperty(value = "核销单号")
    private String verifyNo;

    /**
     * 订单状态
     */
    @ApiModelProperty(value = "订单状态")
    private int orderStatus;
    /**
     * 订单状态描述
     */
    @ApiModelProperty(value = "订单状态描述")
    private String orderStatusDesc;

    /**
     * 券明细
     * 该核销单中使用的所有优惠券的详细信息列表
     */
    @ApiModelProperty(value = "券明细")
    private List<CouponDetailDto> couponDetails;

    /**
     * 订单信息
     * 
     * 包含交易订单的基本信息，如订单号、店铺信息、消费金额、用户信息和消费时间等
     * 用于展示核销单关联的订单详情
     */
    @Data
    public static class OrderInfoDto  {

        /**
         * 交易单号
         * 订单的唯一标识，用于关联订单系统中的订单信息
         */
        @ApiModelProperty(value = "交易单号")
        private String orderNo;

        /**
         * 消费店铺编码
         * 消费发生的店铺的唯一编码
         */
        @ApiModelProperty(value = "消费店铺编码")
        private String shopCode;

        /**
         * 消费店铺名称
         * 消费发生的店铺名称，用于展示
         */
        @ApiModelProperty(value = "消费店铺名称")
        private String shopName;

        /**
         * 消费金额
         * 订单的实际消费金额
         */
        @ApiModelProperty(value = "消费金额")
        private double amount;

        /**
         * 用户手机号
         * 消费用户的手机号码，用于用户身份识别
         */
        @ApiModelProperty(value = "用户手机号")
        private String mobile;

        /**
         * 消费时间
         * 订单创建或消费发生的时间，格式为字符串
         */
        @ApiModelProperty(value = "消费时间")
        private LocalDateTime orderTime;
    }

    /**
     * 券详情
     * 
     * 包含已核销券的详细信息，如券名称、类型、ID、规则编号、抵扣条件、券码、抵用金额和有效期等
     * 用于展示核销单中每张券的具体信息
     */
    @Data
    public static class CouponDetailDto implements Serializable {
        private static final long serialVersionUID = 1L;

        /**
         * 券名称
         * 优惠券的名称，用于展示
         */
        @ApiModelProperty(value = "券名称")
        private String couponName;

        /**
         * 券ID
         * 优惠券的唯一标识
         */
        @ApiModelProperty(value = "券ID")
        private Long couponId;

        /**
         * 券规则编号
         * 优惠券关联的规则编号，用于查询券的使用规则
         */
        @ApiModelProperty(value = "券规则编号")
        private String couponRuleNo;

        /**
         * 抵扣条件
         * 使用该券的门槛条件，如满多少元可用
         */
        @ApiModelProperty(value = "抵扣条件")
        private Double thresholdAmount;

        /**
         * 券码
         * 优惠券的唯一券码，用于核销标识
         */
        @ApiModelProperty(value = "券码")
        private String vCode;

        /**
         * 抵用金额
         * 该券实际抵扣的金额
         */
        @ApiModelProperty(value = "抵用金额")
        private double discountAmount;

        /**
         * 券有效期-开始
         */
        private LocalDateTime effectiveTimeStart;

        /**
         * 券有效期-结束
         */
        private LocalDateTime effectiveTimeEnd;
    }
}
