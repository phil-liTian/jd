package com.jd.paas.custom.pojo.mongo.point;

import com.jd.paas.custom.pojo.mongo.base.BaseGroupIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

/**
 * 积分抵现 全局配置
 */
@Document(collection = "IntegralDeductionGlobalConfig")
public class IntegralDeductionGlobalConfig extends BaseGroupIDEntity {

    // 会员年度抵扣次数限制配置
    @Field("YearlyDeductionLimits")
    private List<IntegralDeductionCardLimit> yearlyDeductionLimits;

    // 店铺月度抵扣金额限制配置
    @Field("ShopMonthlyLimits")
    private List<ShopMonthlyLimit> shopMonthlyLimits;

    /// <summary>
    /// 付费会员
    /// </summary>
    @Field(value = "PayingMember")
    private boolean payingMember;

    /**
     * 付费会员 次数限制
     */
    @Field(value = "VipLimit")
    private Integer vipLimit;

    public List<IntegralDeductionCardLimit> getYearlyDeductionLimits() {
        return yearlyDeductionLimits;
    }

    public void setYearlyDeductionLimits(List<IntegralDeductionCardLimit> yearlyDeductionLimits) {
        this.yearlyDeductionLimits = yearlyDeductionLimits;
    }

    public List<ShopMonthlyLimit> getShopMonthlyLimits() {
        return shopMonthlyLimits;
    }

    public void setShopMonthlyLimits(List<ShopMonthlyLimit> shopMonthlyLimits) {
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

    public static class IntegralDeductionCardLimit {
        /// <summary>
        /// 卡等级
        /// </summary>
        @Field(value = "CardID")
        private long cardID;
        /// <summary>
        /// 卡名称
        /// </summary>
        @Field(value = "CardTitle")
        private String cardTitle;

        @Field(value = "CardLevel")
        private Integer cardLevel;

        /**
         * 次数限制
         */
        @Field(value = "Limit")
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
    public static class ShopMonthlyLimit {
        @Field("ShopId")
        private Long shopId;

        @Field("ShopName")
        private String shopName;

        @Field("MaxMonthlyAmount")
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
