package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV3;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.TopImageModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

/**
 * 星河集团 - 提货卡 - 全局/主卡 配置
 */
@Document(collection = "XHStoredConfig")
public class XHStoredConfig extends BaseMallIdEntity {

    /**
     * 活动名称
     */
    @Field(value = "ActivityTitle")
    private String activityTitle;

    /**
     * 开卡广告图
     */
    @Field(value = "OpenCardImageList")
    private List<TopImageModel> openCardImageList;

    /**
     * 充值广告图
     */
    @Field(value = "RechargeAdImageList")
    private List<TopImageModel> rechargeAdImageList;

    /**
     * 顶部轮播文案配置
     */
    @Field(value = "TopCarouselConfig")
    private List<String> topCarouselConfig;


    /**
     * 转增时效全局配置
     */
    @Field(value = "TransferValidity")
    private Integer transferValidity;

    /**
     * 客服电话
     */
    @Field(value = "ServiceTel")
    private String serviceTel;

    /**
     * 适用商户
     */
    @Field(value = "ShopInfoList")
    private List<ShopInfoV3> shopInfoList;

    /**
     * 提货卡使用规则
     */
    @Field(value = "UsageRules")
    private String usageRules;

    /**
     * 卡详情 底部文案
     */
    @Field(value = "BottomTip")
    private String bottomTip;

    /**
     * 电子卡包协议说明
     */
    @Field(value = "AgreementDescription")
    private String agreementDescription;

    /**
     * 充值类型
     * 1：优惠价充值
     * 2：充值送赠金
     */
    @Field(value = "RechargeType")
    private Integer rechargeType;

    /**
     * 充值金额配置
     */
    @Field(value = "RechargeAmountConfig")
    private List<RechargeAmountModel> rechargeAmountConfig;

    /**
     * 成功页广告图
     */
    @Field(value = "SuccessAdImageList")
    private List<TopImageModel> successAdImageList;


    /**
     * 支付顺序说明配置
     */
    @Field(value = "PaymentOrderDescription ")
    private String paymentOrderDescription;

    /**
     * 卡包支付说明
     */
    @Field(value = "PaymentDescription")
    private String paymentDescription;

    /**
     * 绑卡指引
     */
    @Field(value = "CardBindingGuide")
    private String cardBindingGuide;

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public List<TopImageModel> getOpenCardImageList() {
        return openCardImageList;
    }

    public void setOpenCardImageList(List<TopImageModel> openCardImageList) {
        this.openCardImageList = openCardImageList;
    }

    public List<TopImageModel> getRechargeAdImageList() {
        return rechargeAdImageList;
    }

    public void setRechargeAdImageList(List<TopImageModel> rechargeAdImageList) {
        this.rechargeAdImageList = rechargeAdImageList;
    }

    public List<String> getTopCarouselConfig() {
        return topCarouselConfig;
    }

    public void setTopCarouselConfig(List<String> topCarouselConfig) {
        this.topCarouselConfig = topCarouselConfig;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
    }

    public String getServiceTel() {
        return serviceTel;
    }

    public void setServiceTel(String serviceTel) {
        this.serviceTel = serviceTel;
    }

    public List<ShopInfoV3> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public String getUsageRules() {
        return usageRules;
    }

    public void setUsageRules(String usageRules) {
        this.usageRules = usageRules;
    }

    public String getBottomTip() {
        return bottomTip;
    }

    public void setBottomTip(String bottomTip) {
        this.bottomTip = bottomTip;
    }

    public String getAgreementDescription() {
        return agreementDescription;
    }

    public void setAgreementDescription(String agreementDescription) {
        this.agreementDescription = agreementDescription;
    }

    public Integer getRechargeType() {
        return rechargeType;
    }

    public void setRechargeType(Integer rechargeType) {
        this.rechargeType = rechargeType;
    }

    public List<RechargeAmountModel> getRechargeAmountConfig() {
        return rechargeAmountConfig;
    }

    public void setRechargeAmountConfig(List<RechargeAmountModel> rechargeAmountConfig) {
        this.rechargeAmountConfig = rechargeAmountConfig;
    }

    public List<TopImageModel> getSuccessAdImageList() {
        return successAdImageList;
    }

    public void setSuccessAdImageList(List<TopImageModel> successAdImageList) {
        this.successAdImageList = successAdImageList;
    }

    public String getPaymentOrderDescription() {
        return paymentOrderDescription;
    }

    public void setPaymentOrderDescription(String paymentOrderDescription) {
        this.paymentOrderDescription = paymentOrderDescription;
    }

    public String getPaymentDescription() {
        return paymentDescription;
    }

    public void setPaymentDescription(String paymentDescription) {
        this.paymentDescription = paymentDescription;
    }

    public String getCardBindingGuide() {
        return cardBindingGuide;
    }

    public void setCardBindingGuide(String cardBindingGuide) {
        this.cardBindingGuide = cardBindingGuide;
    }


    public static class RechargeAmountModel {
        /**
         * 提货卡面额(元）/ 赠金 + 售价
         */
        @Field(value = "DisplayAmount")
        private BigDecimal displayAmount;

        /**
         * 膨胀金
         */
        @Field(value = "ExpansionAmount")
        private BigDecimal expansionAmount;

        /**
         * 提货卡售价(元）
         */
        @Field(value = "SalesAmount")
        private BigDecimal salesAmount;


        //region 抵扣配置
        /**
         * 支持积分抵扣
         */
        @Field(value = "HasPointDeduction")
        private boolean hasPointDeduction;

        /**
         * 抵扣积分值
         */
        @Field(value = "DeductionBonus")
        private Integer deductionBonus;

        /**
         * 抵扣金额值
         */
        @Field(value = "DeductionAmount")
        private BigDecimal deductionAmount;

        /**
         * 抵扣 最大金额值
         */
        @Field(value = "DeductionMaxAmount")
        private BigDecimal deductionMaxAmount;

        /**
         * 积分兑换比例配置
         */
        @Field(value = "PointDeductionModelList")
        private List<PointDeductionModel> pointDeductionModelList;

        /**
         * 支持券抵扣
         */
        @Field(value = "HasCouponDeduction")
        private boolean hasCouponDeduction;

        /**
         * 券配置 - 不投放
         */
        @Field(value = "DeductionCouponInfoList")
        private List<CouponInfoModel> deductionCouponInfoList;
        //endregion

        public BigDecimal getExpansionAmount() {
            return expansionAmount;
        }

        public void setExpansionAmount(BigDecimal expansionAmount) {
            this.expansionAmount = expansionAmount;
        }

        public BigDecimal getDisplayAmount() {
            return displayAmount;
        }

        public void setDisplayAmount(BigDecimal displayAmount) {
            this.displayAmount = displayAmount;
        }

        public BigDecimal getSalesAmount() {
            return salesAmount;
        }

        public void setSalesAmount(BigDecimal salesAmount) {
            this.salesAmount = salesAmount;
        }


        public boolean isHasPointDeduction() {
            return hasPointDeduction;
        }

        public void setHasPointDeduction(boolean hasPointDeduction) {
            this.hasPointDeduction = hasPointDeduction;
        }

        public List<PointDeductionModel> getPointDeductionModelList() {
            return pointDeductionModelList;
        }

        public void setPointDeductionModelList(List<PointDeductionModel> pointDeductionModelList) {
            this.pointDeductionModelList = pointDeductionModelList;
        }

        public boolean isHasCouponDeduction() {
            return hasCouponDeduction;
        }

        public void setHasCouponDeduction(boolean hasCouponDeduction) {
            this.hasCouponDeduction = hasCouponDeduction;
        }

        public List<CouponInfoModel> getDeductionCouponInfoList() {
            return deductionCouponInfoList;
        }

        public void setDeductionCouponInfoList(List<CouponInfoModel> deductionCouponInfoList) {
            this.deductionCouponInfoList = deductionCouponInfoList;
        }

        public Integer getDeductionBonus() {
            return deductionBonus;
        }

        public void setDeductionBonus(Integer deductionBonus) {
            this.deductionBonus = deductionBonus;
        }

        public BigDecimal getDeductionAmount() {
            return deductionAmount;
        }

        public void setDeductionAmount(BigDecimal deductionAmount) {
            this.deductionAmount = deductionAmount;
        }

        public BigDecimal getDeductionMaxAmount() {
            return deductionMaxAmount;
        }

        public void setDeductionMaxAmount(BigDecimal deductionMaxAmount) {
            this.deductionMaxAmount = deductionMaxAmount;
        }
    }

}
