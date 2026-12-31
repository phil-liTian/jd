package com.jd.paas.custom.pojo.mongo.pos;

import com.jd.paas.custom.pojo.mongo.base.BaseIdEntity;
import com.jd.paas.custom.pojo.mongo.base.BaseMallIdEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 16:45
 * @Desc TODO
 */
@Document(collection = "CouponVerificationOrder")
@Data
public class CouponVerificationOrder extends BaseIdEntity {
    /**
     * 核销单号
     */
    private String verificationNo;

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 用户ID
     */
    private Long uid;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 商户ID
     */
    private Long shopId;

    /**
     * 商户编码
     */
    private String shopCode;

    /**
     * 订单金额
     */
    private double orderAmount;

    /**
     * 抵扣金额
     */
    private double deductionAmount;

    /**
     * 累计抵扣门槛
     * 该核销单中所有券的门槛金额总和
     */
    private double totalThresholdAmount;

    /**
     * 抵扣张数
     */
    private int deductionCount;

    /**
     * 订单状态
     */
    private int orderStatus;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 撤销时间
     */
    private LocalDateTime cancelTime;

    /**
     * 最后修改时间
     */
    private LocalDateTime updateTime;

    /**
     * 核销券信息
     */
    private List<VerifyCoupon> coupons;

    @Data
    public static class VerifyCoupon {
        /**
         * 券核销规则ID
         */
        private Long couponVerifyRuleId;

        /**
         * 券模板ID
         */
        private Long couponTemplateId;

        /**
         * 券模板编号
         */
        private String couponTemplateCode;

        /**
         * 券标题
         */
        private String couponTitle;

        /**
         * 券码
         */
        private String vCode;

        /**
         * 抵扣条件
         * 例如：满多少元可用
         */
        private Double deductible;

        /**
         * 抵扣金额
         */
        private double deductionAmount;

        /**
         * 券有效期-开始
         */
        private LocalDateTime effectiveTimeStart;

        /**
         * 券有效期-结束
         */
        private LocalDateTime effectiveTimeEnd;

        /**
         * 规则说明
         */
        private String ruleDesc;
    }
}
