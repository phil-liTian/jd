package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.jd.mallcoo.custom.contract.base.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class GetCardRechargeConfigResponse {
    @ApiModelProperty(value = "卡余额")
    private String totalAmount;

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 充值类型
     * 1：优惠价充值
     * 2：充值送赠金
     */
    @ApiModelProperty(value = "充值类型")
    private Integer rechargeType;

    /**
     * 充值金额配置
     */
    @ApiModelProperty(value = "充值金额配置")
    private List<RechargeAmountModelDto> rechargeAmountConfig;


    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getRechargeType() {
        return rechargeType;
    }

    public void setRechargeType(Integer rechargeType) {
        this.rechargeType = rechargeType;
    }

    public List<RechargeAmountModelDto> getRechargeAmountConfig() {
        return rechargeAmountConfig;
    }

    public void setRechargeAmountConfig(List<RechargeAmountModelDto> rechargeAmountConfig) {
        this.rechargeAmountConfig = rechargeAmountConfig;
    }


    public static class RechargeAmountModelDto {
        /**
         * 提货卡面额(元）=  赠金 + 售价【实际到账金额】
         */
        @ApiModelProperty(value = "提货卡面额(元）")
        private BigDecimal displayAmount;

        /**
         * 膨胀金
         */
        @ApiModelProperty(value = "赠金")
        private BigDecimal expansionAmount;

        /**
         * 提货卡售价(元）
         */
        @ApiModelProperty(value = "提货卡售价(元）")
        private BigDecimal salesAmount;

        //region 抵扣配置
        /**
         * 支持积分抵扣
         */
        @ApiModelProperty(value = "HasPointDeduction")
        private boolean hasPointDeduction;

        /**
         * 抵扣积分值
         */
        @ApiModelProperty(value = "DeductionBonus")
        private Integer deductionBonus;

        /**
         * 抵扣金额值
         */
        @ApiModelProperty(value = "DeductionAmount")
        private BigDecimal deductionAmount;

        /**
         * 抵扣 最大金额值
         */
        @ApiModelProperty(value = "DeductionMaxAmount")
        private BigDecimal deductionMaxAmount;

        /**
         * 积分兑换比例配置
         */
        @ApiModelProperty(value = "PointDeductionModelList")
        private List<PointDeductionModelDto> pointDeductionModelList;

        /**
         * 支持券抵扣
         */
        @ApiModelProperty(value = "HasCouponDeduction")
        private boolean hasCouponDeduction;

        /**
         * 券配置 - 不投放
         */
        @ApiModelProperty(value = "DeductionCouponInfoList")
        private List<UserCouponInformationModel> deductionCouponInfoList;
        //endregion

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

        public BigDecimal getExpansionAmount() {
            return expansionAmount;
        }

        public void setExpansionAmount(BigDecimal expansionAmount) {
            this.expansionAmount = expansionAmount;
        }

        public boolean isHasPointDeduction() {
            return hasPointDeduction;
        }

        public void setHasPointDeduction(boolean hasPointDeduction) {
            this.hasPointDeduction = hasPointDeduction;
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

        public List<PointDeductionModelDto> getPointDeductionModelList() {
            return pointDeductionModelList;
        }

        public void setPointDeductionModelList(List<PointDeductionModelDto> pointDeductionModelList) {
            this.pointDeductionModelList = pointDeductionModelList;
        }

        public boolean isHasCouponDeduction() {
            return hasCouponDeduction;
        }

        public void setHasCouponDeduction(boolean hasCouponDeduction) {
            this.hasCouponDeduction = hasCouponDeduction;
        }

        public List<UserCouponInformationModel> getDeductionCouponInfoList() {
            return deductionCouponInfoList;
        }

        public void setDeductionCouponInfoList(List<UserCouponInformationModel> deductionCouponInfoList) {
            this.deductionCouponInfoList = deductionCouponInfoList;
        }
    }

    
}
