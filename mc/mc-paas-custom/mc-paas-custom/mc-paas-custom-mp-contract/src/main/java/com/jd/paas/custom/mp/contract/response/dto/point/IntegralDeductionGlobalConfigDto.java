package com.jd.paas.custom.mp.contract.response.dto.point;

import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

public class IntegralDeductionGlobalConfigDto {

    // 会员年度抵扣次数限制配置
    private List<IntegralDeductionCardLimitDto> yearlyDeductionLimits;

    // 店铺月度抵扣金额限制配置
    private List<ShopMonthlyLimitDto> shopMonthlyLimits;

    /// <summary>
    /// 付费会员
    /// </summary>
    private boolean payingMember;
    /**
     * 付费会员 次数限制
     */
    private Integer vipLimit;

    public List<IntegralDeductionCardLimitDto> getYearlyDeductionLimits() {
        return yearlyDeductionLimits;
    }

    public void setYearlyDeductionLimits(List<IntegralDeductionCardLimitDto> yearlyDeductionLimits) {
        this.yearlyDeductionLimits = yearlyDeductionLimits;
    }

    public List<ShopMonthlyLimitDto> getShopMonthlyLimits() {
        return shopMonthlyLimits;
    }

    public void setShopMonthlyLimits(List<ShopMonthlyLimitDto> shopMonthlyLimits) {
        this.shopMonthlyLimits = shopMonthlyLimits;
    }

    public boolean isPayingMember() {
        return payingMember;
    }

    public void setPayingMember(boolean payingMember) {
        this.payingMember = payingMember;
    }

    public Integer getVipLimit() {
        return vipLimit;
    }

    public void setVipLimit(Integer vipLimit) {
        this.vipLimit = vipLimit;
    }

    public static class IntegralDeductionCardLimitDto {
        /// <summary>
        /// 卡等级
        /// </summary>
        private long cardID;
        /// <summary>
        /// 卡名称
        /// </summary>
        private String cardTitle;

        private Integer cardLevel;

        /**
         * 次数限制
         */
        private Integer limit;

        public long getCardID() {
            return cardID;
        }

        public void setCardID(long cardID) {
            this.cardID = cardID;
        }

        public String getCardTitle() {
            return cardTitle;
        }

        public void setCardTitle(String cardTitle) {
            this.cardTitle = cardTitle;
        }

        public Integer getCardLevel() {
            return cardLevel;
        }

        public void setCardLevel(Integer cardLevel) {
            this.cardLevel = cardLevel;
        }

        public Integer getLimit() {
            return limit;
        }

        public void setLimit(Integer limit) {
            this.limit = limit;
        }
    }

    // 店铺月度限额配置
    public static class ShopMonthlyLimitDto {
        private Long shopId;

        private String shopName;

        private BigDecimal maxMonthlyAmount;

        public Long getShopId() {
            return shopId;
        }

        public void setShopId(Long shopId) {
            this.shopId = shopId;
        }

        public String getShopName() {
            return shopName;
        }

        public void setShopName(String shopName) {
            this.shopName = shopName;
        }

        public BigDecimal getMaxMonthlyAmount() {
            return maxMonthlyAmount;
        }

        public void setMaxMonthlyAmount(BigDecimal maxMonthlyAmount) {
            this.maxMonthlyAmount = maxMonthlyAmount;
        }
    }
}
