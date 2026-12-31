package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class GetPurchaseCardDeductionResponse {

    //region 抵扣配置
    @ApiModelProperty(value = "支持积分抵扣")
    private boolean hasPointDeduction;

    @ApiModelProperty(value = "抵扣积分值")
    private Integer deductionBonus;

    @ApiModelProperty(value = "抵扣金额值")
    private BigDecimal deductionAmount;

    @ApiModelProperty(value = "抵扣 最大金额值")
    private BigDecimal deductionMaxAmount;

    @ApiModelProperty(value = "积分兑换比例配置")
    private List<PointDeductionModelDto> pointDeductionModelList;

    @ApiModelProperty(value = "支持券抵扣")
    private boolean hasCouponDeduction;

    @ApiModelProperty(value = "券配置")
    private List<UserCouponInformationModel> deductionCouponInfoList;
    //endregion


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
