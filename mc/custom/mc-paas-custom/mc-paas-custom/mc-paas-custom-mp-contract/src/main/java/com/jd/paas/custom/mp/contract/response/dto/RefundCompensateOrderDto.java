package com.jd.paas.custom.mp.contract.response.dto;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 10:35
 * @Desc 退货补偿单dto
 */
@Data
public class RefundCompensateOrderDto extends BaseDTO {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 订单编号(自动生成)
     */
    private String orderNo;

    /**
     * 交易单ID
     */
    private String tradeId;

    /**
     * 订单流水号
     */
    private String tradeSerialNo;

    /**
     * 消费商户
     */
    private Long shopId;

    /**
     * 消费商户名称
     */
    private String shopName;

    /**
     * 消费金额
     */
    private double amount;

    /**
     * 消费时间
     */
    private LocalDateTime consumeTime;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 满赠补偿信息
     */
    private List<ImsRightsEntityDto> imsRightsList;

    /**
     * 补偿积分详情
     */
    private CompensateBonusDto compensateBonus;

    /**
     * 订单状态
     */
    private Integer compensateStatus;

    /**
     * 参考金额
     */
    private double estimateAmount;

    /**
     * 实付金额
     */
    private double realAmount;

    /**
     * 补偿备注
     */
    private String compensateRemark;

    @Data
    public static class ImsRightsEntityDto {
        /**
         * 满赠活动ID
         */
        private Long planId;

        /**
         * 满赠活动名称
         */
        private String planName;

        /**
         * 权益类型 0：积分 其余各种券类型ID
         */
        private int rightsType;

        /**
         * 权益类型名称
         */
        private String rightsTypeName;

        /**
         * 权益名称
         */
        private String rightsName;

        /**
         * 权益积分
         */
        private double rightsBonus;

        /**
         * 权益状态 3：未使用 1：已使用 2：已过期 5:已作废 0:未知
         */
        private int rightsStatus = 0;

        /**
         * 权益ID
         */
        private Long rightsId;

        /**
         * 权益编号
         */
        private String rightsNo;

        /**
         * 是否需要补偿
         */
        private boolean needCompensate;
        /**
         * 预估补偿金额
         */
        private double compensateAmount;
        /**
         * 实际补偿金额
         */
        private double realCompensateAmount;
    }

    @Data
    public static class CompensateBonusDto {
        /**
         * 账户积分
         */
        private double accountBonus;

        /**
         * 抵现积分
         */
        private double cashBonus;

        /**
         * 待偿还积分
         */
        private double waitRepayBonus;

        /**
         * 满赠积分
         */
        private double imsBonus;

        /**
         * 消费积分
         */
        private double consumeBonus;

        /**
         * 正账积分 = 账户积分 + 抵现积分
         */
        private double totalBonus;

        /**
         * 待减积分 = 待偿还积分 + 满赠积分 + 消费积分
         */
        private double decBonus;

        /**
         * 积分预估补偿金额
         */
        private double estimateBonusAmount;

        /**
         * 积分实际补偿金额
         */
        private double realBonusAmount;

        /**
         * 剩余积分 = 正账积分 - 待减积分
         */
        private double surplusBonus;
    }
}
