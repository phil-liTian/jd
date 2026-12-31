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
 * @Desc 券组合核销检查响应
 */
@Data
@ApiModel(description = "券组合核销检查响应")
public class CouponVerifyCombinationDto implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 累计订单金额门槛
     * 本次检查中所有券的门槛金额总和
     */
    @ApiModelProperty(value = "累计订单金额门槛")
    private double totalThresholdAmount;

    /**
     * 累计可抵扣金额
     * 本次检查中所有券实际可抵扣的金额总和
     */
    @ApiModelProperty(value = "累计可抵扣金额")
    private double totalDiscountAmount;

    /**
     * 累计券张数
     * 本次检查涉及的优惠券总数量
     */
    @ApiModelProperty(value = "累计券张数")
    private int totalCouponCount;

    /**
     * 核销券所属用户id
     */
    @ApiModelProperty(value = "核销券所属用户id")
    private long userId;


    //
    // 摘要:
    //     商户ID
    private long ShopID ;
    //
    // 摘要:
    //     商户名称
    private String ShopName ;

    //
    // 摘要:
    //     项目ID
    private long MallID ;
    //
    // 摘要:
    //     项目名称
    private String MallName ;

    /**
     * 校验券
     */
    private List<CheckUseCoupon> checkUseCoupons;

    @Data
    public static class CheckUseCoupon {
        /**
         * 用户ID
         */
        private Long userId;

        /**
         * 优惠券名称
         */
        private String couponName;

        /**
         * 优惠券类型
         */
        private Integer couponType;

        /**
         * 优惠券ID
         */
        private Long couponId;

        /**
         * 验证码
         */
        private String vCode;

        /**
         * CVR ID
         */
        private long cvrId;

        /**
         * CVR 编号
         */
        private String cvrNo;

        /**
         * 优惠金额（单位：元）
         */
        private double reduceMoney;

        /**
         * 抵扣门槛
         */
        private Double deductible;

        /**
         * 生效时间
         */
        private LocalDateTime enableTime;

        /**
         * 过期时间
         */
        private LocalDateTime overdueTime;

        /**
         * 券核销规则ID
         */
        private Long couponVerifyRuleId;
    }
}
