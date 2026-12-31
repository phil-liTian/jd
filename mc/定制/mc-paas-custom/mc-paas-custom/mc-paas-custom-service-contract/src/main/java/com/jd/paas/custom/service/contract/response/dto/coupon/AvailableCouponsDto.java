package com.jd.paas.custom.service.contract.response.dto.coupon;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.paas.custom.service.contract.request.point.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4
 * @Desc 可用券列表响应
 */
@Data
@ApiModel(description = "可用券列表响应")
public class AvailableCouponsDto extends BaseMallIDRequest implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 可叠加券列表
     * 可以与其他券一起使用的优惠券组列表
     */
    @ApiModelProperty(value = "可叠加券列表")
    private List<CouponGroupDto> stackableCouponList;

    /**
     * 不可叠加券列表
     * 不能与其他券一起使用的优惠券组列表
     */
    @ApiModelProperty(value = "不可叠加券列表")
    private List<CouponGroupDto> nonStackableCouponList;

    /**
     * 不可用券列标签
     * 未达到门槛不能使用的券
     */
    @ApiModelProperty(value = "不可用券列标签")
    private List<CouponGroupDto> nonAvailableCouponList;

    /**
     * 券组信息
     * 
     * 包含同一规则下的券组信息，如券规则编号、抵扣门槛、券名称、抵扣金额、可用张数和券列表等
     * 用于对同类型的优惠券进行分组展示
     */
    @Data
    public static class CouponGroupDto implements Serializable {
        private static final long serialVersionUID = 1L;

        /**
         * 券规则编号
         * 优惠券关联的规则编号，用于查询券的使用规则
         */
        @ApiModelProperty(value = "券规则编号")
        private String couponRuleNo;

        /**
         * 单张抵扣门槛
         * 使用该券的门槛条件，如满多少元可用
         */
        @ApiModelProperty(value = "单张抵扣门槛")
        private Double thresholdAmount;

        /**
         * 券名称
         * 优惠券的名称，用于展示
         */
        @ApiModelProperty(value = "券名称")
        private String couponName;

        /**
         * 单张抵扣金额
         * 单张券可抵扣的金额
         */
        @ApiModelProperty(value = "单张抵扣金额")
        private double discountAmount;

        /**
         * 累计最大抵扣金额
         */
        @JsonIgnore
        private double totalDiscountAmount;

        /**
         * 单张券的折扣率（*100取整数）
         */
        private int ratio;

        /**
         * 最早过期时间
         */
        @JsonIgnore
        private LocalDateTime minExpireTime;

        /**
         * 可用张数
         * 该类型券的可用数量
         */
        @ApiModelProperty(value = "可用张数")
        private int availableCount;

        /**
         * 券列表
         * 该类型下的具体券码列表
         */
        @ApiModelProperty(value = "券列表")
        private List<AvailableCouponDetailDto> coupons;
    }

    /**
     * 券详情
     * 
     * 包含单张优惠券的详细信息，如是否推荐组合、券码和过期时间等
     * 用于展示可用券的具体信息，并标识是否为系统推荐的最优组合
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class AvailableCouponDetailDto implements Serializable {
        private static final long serialVersionUID = 1L;

        /**
         * 是否推荐组合
         * 标识该券是否为系统推荐的最优组合的一部分
         */
        @ApiModelProperty(value = "是否推荐组合")
        @JsonProperty("isRecommended")
        private boolean isRecommended;

        /**
         * 券码
         * 优惠券的唯一券码，用于核销标识
         */
        @ApiModelProperty(value = "券码")
        @JsonProperty("vCode")
        private String vCode;

        /**
         * 券过期时间
         * 优惠券的有效期截止时间
         */
        @ApiModelProperty(value = "券过期时间")
        private LocalDateTime expireTime;
    }
}
