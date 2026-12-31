package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class GetLeaseItemResponse {
    @ApiModelProperty(value = "ID", required = true)
    private Long id;

    @ApiModelProperty(value = "物品名称")
    private String title;

    @ApiModelProperty(value = "封面图片")
    private String image;

    @ApiModelProperty(value = "设备类型")
    private Integer deviceType;

    //region 设备状态
    @ApiModelProperty(value = "使用状态 0:未使用 1：使用中")
    private String useStatus;
     @ApiModelProperty(value = "打开状态 0：关闭中 1：打开中(当设备故障中)")
    private String openStatus;
    //endregion

    @ApiModelProperty(value = "物品介绍")
    private String itemDes;

    @ApiModelProperty(value = "租借协议/ 租借服务须知")
    private String rentalTerms;

    @ApiModelProperty(value = "使用说明")
    private String usageInstructions;

    @ApiModelProperty(value = "费用说明")
    private String feeDescription;

    @ApiModelProperty(value = "租借结束说明")
    private String rentalEndDescription;

    @ApiModelProperty(value = "租借方式")
    private Integer returnType;

    //region 押金配置
    @ApiModelProperty(value = "押金配置")
    private List<CardDepositAmountConfigModel> depositAmountConfigs;
    //endregion

    //region 租借费用
    @ApiModelProperty(value = "服务费方式 * 0: 按次收费   * 1: 按时长收费")
    private Integer serviceType;

    @ApiModelProperty(value = "服务费配置")
    private List<ServiceChargeConfigModel> serviceChargeList;

    @ApiModelProperty(value = "是否配置会员抵扣次数")
    private boolean allowMemberLimit;

    @ApiModelProperty(value = "累积多少天")
    private int cumulativeDays;

    @ApiModelProperty(value = "最多抵扣次数")
    private int memberLimit;
    //endregion

    //region 优惠方式
    @ApiModelProperty(value = "是否设置 积分抵扣")
    private boolean allowDeductionPoints;

    @ApiModelProperty(value = "抵扣积分值")
    private Integer deductionBonus;

    @ApiModelProperty(value = "抵扣金额值")
    private BigDecimal deductionAmount;
    //endregion

    //region 当前 设备信息
    @ApiModelProperty(value = "当前最小使用单位的可用数量,例如：储物柜 ，单个柜门就是一个最小使用单位")
    private Integer deviceCanUseNumber;
    @ApiModelProperty(value = "当前最小使用单位的总数量")
    private Integer deviceTotalNumber;
    @ApiModelProperty(value = "设备投放区域")
    private String areaNo;
    @ApiModelProperty(value = "设备投放区域")
    private String areaName;
    //endregion


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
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

    public String getRentalEndDescription() {
        return rentalEndDescription;
    }

    public void setRentalEndDescription(String rentalEndDescription) {
        this.rentalEndDescription = rentalEndDescription;
    }

    public Integer getReturnType() {
        return returnType;
    }

    public void setReturnType(Integer returnType) {
        this.returnType = returnType;
    }

    public List<CardDepositAmountConfigModel> getDepositAmountConfigs() {
        return depositAmountConfigs;
    }

    public void setDepositAmountConfigs(List<CardDepositAmountConfigModel> depositAmountConfigs) {
        this.depositAmountConfigs = depositAmountConfigs;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
    }

    public List<ServiceChargeConfigModel> getServiceChargeList() {
        return serviceChargeList;
    }

    public void setServiceChargeList(List<ServiceChargeConfigModel> serviceChargeList) {
        this.serviceChargeList = serviceChargeList;
    }

    public boolean isAllowMemberLimit() {
        return allowMemberLimit;
    }

    public void setAllowMemberLimit(boolean allowMemberLimit) {
        this.allowMemberLimit = allowMemberLimit;
    }

    public int getCumulativeDays() {
        return cumulativeDays;
    }

    public void setCumulativeDays(int cumulativeDays) {
        this.cumulativeDays = cumulativeDays;
    }

    public int getMemberLimit() {
        return memberLimit;
    }

    public void setMemberLimit(int memberLimit) {
        this.memberLimit = memberLimit;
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

    public String getUseStatus() {
        return useStatus;
    }

    public void setUseStatus(String useStatus) {
        this.useStatus = useStatus;
    }

    public String getOpenStatus() {
        return openStatus;
    }

    public void setOpenStatus(String openStatus) {
        this.openStatus = openStatus;
    }

    public Integer getDeviceCanUseNumber() {
        return deviceCanUseNumber;
    }

    public void setDeviceCanUseNumber(Integer deviceCanUseNumber) {
        this.deviceCanUseNumber = deviceCanUseNumber;
    }

    public String getAreaNo() {
        return areaNo;
    }

    public void setAreaNo(String areaNo) {
        this.areaNo = areaNo;
    }

    public String getAreaName() {
        return areaName;
    }

    public void setAreaName(String areaName) {
        this.areaName = areaName;
    }

    public Integer getDeviceTotalNumber() {
        return deviceTotalNumber;
    }

    public void setDeviceTotalNumber(Integer deviceTotalNumber) {
        this.deviceTotalNumber = deviceTotalNumber;
    }
}
