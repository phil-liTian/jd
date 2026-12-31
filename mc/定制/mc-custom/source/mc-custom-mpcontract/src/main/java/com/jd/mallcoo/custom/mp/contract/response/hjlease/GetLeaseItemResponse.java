package com.jd.mallcoo.custom.mp.contract.response.hjlease;

import com.jd.mallcoo.custom.common.enums.hj.LeaseDeviceTypeEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class GetLeaseItemResponse extends BaseDto {
    private Integer deviceType;
    private String deviceTypeStr;

    @ApiModelProperty(value = "活动标题")
    private String title;

    private String image;

    /**
     * 物品介绍
     */
    private String itemDes;

    /**
     * 租借协议/ 租借服务须知
     */
    private String rentalTerms;

    /**
     * 使用说明
     */
    private String usageInstructions;

    /**
     * 费用说明
     */
    private String feeDescription;

    /**
     * 租借结束说明
     */
    private String rentalEndDescription;

    /**
     * 租借方式
     * 0: 无需归还
     * 1: 需要归还
     */
    private Integer returnType;

    /**
     * 计费方式
     * 0: 免费租借
     * 1: 收费租借
     */
    private Integer billingType;

    //region 押金配置
    /**
     * 押金配置
     */
    private List<CardDepositAmountConfig> depositAmountConfigs;
    //endregion

    //region 租借费用
    /**
     * 服务费方式
     * 0: 按次收费
     * 1: 按时长收费
     * 2: 分柜按时计费
     */
    private Integer serviceType;

    /**
     * 服务费配置
     */
    private List<ServiceChargeConfig> serviceChargeList;

    /**
     * 是否配置会员 抵扣次数
     */
    private boolean allowMemberLimit;

    /**
     * 累积多少天
     */
    private Integer cumulativeDays;

    /**
     * 最多抵扣次数
     */
    private Integer memberLimit;

    //endregion



    //region 优惠方式
    /**
     * 是否设置 积分抵扣
     */
    private boolean allowDeductionPoints;

    /**
     * 抵扣积分值
     */
    private Integer deductionBonus;

    /**
     * 抵扣金额值
     */
    private BigDecimal deductionAmount;

    /**
     * 是否设置 最大 积分抵扣上限
     */
    private boolean allowMaxDeductionPoints;

    /**
     * 抵扣 最大金额值
     */
    private BigDecimal deductionMaxAmount;
    //endregion

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    private Integer status;


    public String getRentalEndDescription() {
        return rentalEndDescription;
    }

    public void setRentalEndDescription(String rentalEndDescription) {
        this.rentalEndDescription = rentalEndDescription;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        if(deviceType != null){
            this.deviceTypeStr = LeaseDeviceTypeEnum.getDesc(deviceType);
        }
        this.deviceType = deviceType;
    }

    public String getDeviceTypeStr() {
        return deviceTypeStr;
    }

    public void setDeviceTypeStr(String deviceTypeStr) {
        this.deviceTypeStr = deviceTypeStr;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getItemDes() {
        return itemDes;
    }

    public void setItemDes(String itemDes) {
        this.itemDes = itemDes;
    }

    public String getRentalTerms() {
        return rentalTerms;
    }

    public void setRentalTerms(String rentalTerms) {
        this.rentalTerms = rentalTerms;
    }

    public String getUsageInstructions() {
        return usageInstructions;
    }

    public void setUsageInstructions(String usageInstructions) {
        this.usageInstructions = usageInstructions;
    }

    public String getFeeDescription() {
        return feeDescription;
    }

    public void setFeeDescription(String feeDescription) {
        this.feeDescription = feeDescription;
    }

    public Integer getReturnType() {
        return returnType;
    }

    public void setReturnType(Integer returnType) {
        this.returnType = returnType;
    }

    public Integer getBillingType() {
        return billingType;
    }

    public void setBillingType(Integer billingType) {
        this.billingType = billingType;
    }

    public List<CardDepositAmountConfig> getDepositAmountConfigs() {
        return depositAmountConfigs;
    }

    public void setDepositAmountConfigs(List<CardDepositAmountConfig> depositAmountConfigs) {
        this.depositAmountConfigs = depositAmountConfigs;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
    }

    public List<ServiceChargeConfig> getServiceChargeList() {
        return serviceChargeList;
    }

    public void setServiceChargeList(List<ServiceChargeConfig> serviceChargeList) {
        this.serviceChargeList = serviceChargeList;
    }

    public boolean isAllowDeductionPoints() {
        return allowDeductionPoints;
    }

    public void setAllowDeductionPoints(boolean allowDeductionPoints) {
        this.allowDeductionPoints = allowDeductionPoints;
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

    public boolean isAllowMaxDeductionPoints() {
        return allowMaxDeductionPoints;
    }

    public void setAllowMaxDeductionPoints(boolean allowMaxDeductionPoints) {
        this.allowMaxDeductionPoints = allowMaxDeductionPoints;
    }

    public BigDecimal getDeductionMaxAmount() {
        return deductionMaxAmount;
    }

    public void setDeductionMaxAmount(BigDecimal deductionMaxAmount) {
        this.deductionMaxAmount = deductionMaxAmount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public boolean isAllowMemberLimit() {
        return allowMemberLimit;
    }

    public void setAllowMemberLimit(boolean allowMemberLimit) {
        this.allowMemberLimit = allowMemberLimit;
    }

    public Integer getCumulativeDays() {
        return cumulativeDays;
    }

    public void setCumulativeDays(Integer cumulativeDays) {
        this.cumulativeDays = cumulativeDays;
    }

    public Integer getMemberLimit() {
        return memberLimit;
    }

    public void setMemberLimit(Integer memberLimit) {
        this.memberLimit = memberLimit;
    }
}
