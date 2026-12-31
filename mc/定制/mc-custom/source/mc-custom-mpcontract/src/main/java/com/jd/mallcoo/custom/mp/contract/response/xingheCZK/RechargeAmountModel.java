package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class RechargeAmountModel {
    /**
     * 提货卡面额(元）/ 赠金 + 售价
     */
    @ApiModelProperty(value = "提货卡面额")
    private BigDecimal displayAmount;

    /**
     * 膨胀金
     */
    @ApiModelProperty(value = "赠金")
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @ApiModelProperty(value = "提货卡售价")
    private BigDecimal salesAmount;


    //region 抵扣配置
    /**
     * 支持积分抵扣
     */
    @ApiModelProperty(value = "HasPointDeduction")
    private boolean hasPointDeduction;

    @ApiModelProperty(value = "抵扣积分值")
    private Integer deductionBonus;

    @ApiModelProperty(value = "抵扣金额值")
    private BigDecimal deductionAmount;

    @ApiModelProperty(value = "抵扣最大金额值")
    private BigDecimal deductionMaxAmount;

    /**
     * 积分兑换比例配置
     */
    @ApiModelProperty(value = "PointDeductionModelList")
    private List<PointDeductionModel> pointDeductionModelList;

    /**
     * 支持券抵扣
     */
    @ApiModelProperty(value = "HasCouponDeduction")
    private boolean hasCouponDeduction;

    /**
     * 券配置 - 不投放
     */
    @ApiModelProperty(value = "DeductionCouponInfoList")
    private List<CouponInformationModel> deductionCouponInfoList;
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

    public List<CouponInformationModel> getDeductionCouponInfoList() {
        return deductionCouponInfoList;
    }

    public void setDeductionCouponInfoList(List<CouponInformationModel> deductionCouponInfoList) {
        this.deductionCouponInfoList = deductionCouponInfoList;
    }
}
