package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;


@Document(collection = "HJLeaseItem")
public class HJLeaseItem extends BaseMallIdEntity {

    /**
     * 配置类型 HJ - LeaseDeviceTypeEnum
     */
    @Field(value = "DeviceType")
    private Integer deviceType;

    /**
     * 封面图片
     */
    @Field(value = "Image")
    private String image;

    /**
     * 物品名称
     */
    @Field(value = "Title")
    private String title;

    /**
     * 物品介绍
     */
    @Field(value = "ItemDes")
    private String itemDes;

//    /**
//     * 导航地址列表
//     */
//    @Field(value = "AddressList")
//    private List<LeaseAddressModel> addressList;

    /**
     * 租借协议/ 租借服务须知
     */
    @Field(value = "RentalTerms")
    private String rentalTerms;

    /**
     * 使用说明
     */
    @Field(value = "UsageInstructions")
    private String usageInstructions;

    /**
     * 费用说明
     */
    @Field(value = "FeeDescription")
    private String feeDescription;

    /**
     * 租借结束说明
     */
    @Field(value = "RentalEndDescription")
    private String rentalEndDescription;

    /**
     * 租借方式
     * 0: 无需归还
     * 1: 需要归还
     */
    @Field(value = "ReturnType")
    private Integer returnType;

//    /**
//     * 计费方式
//     * 0: 免费租借
//     * 1: 收费租借
//     */
//    @Field(value = "BillingType")
//    private Integer billingType;

    //region 押金配置
    /**
     * 押金配置
     */
    @Field(value = "DepositAmountConfigs")
    private List<CardDepositAmountConfig> depositAmountConfigs;
    //endregion

    //region 租借费用
    /**
     * 服务费方式
     * 0: 按次收费
     * 1: 按时长收费
     * 2: 分柜按时计费
     */
    @Field(value = "ServiceType")
    private Integer serviceType;

    /**
     * 服务费配置
     */
    @Field(value = "ServiceChargeList")
    private List<ServiceChargeConfig> serviceChargeList;

    /**
     * 是否配置会员 抵扣次数
     */
    @Field(value = "AllowMemberLimit")
    private boolean allowMemberLimit;

    /**
     * 累积多少天
     */
    @Field(value = "CumulativeDays")
    private int cumulativeDays;

    /**
     * 最多抵扣次数
     */
    @Field(value = "MemberLimit")
    private int memberLimit;

    //endregion


    //region 优惠方式
    /**
     * 是否设置 积分抵扣
     */
    @Field(value = "AllowDeductionPoints")
    private boolean allowDeductionPoints;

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
     * 是否设置 最大 积分抵扣上限
     */
    @Field(value = "AllowMaxDeductionPoints")
    private boolean allowMaxDeductionPoints;

    /**
     * 抵扣 最大金额值
     */
    @Field(value = "DeductionMaxAmount")
    private BigDecimal deductionMaxAmount;
    //endregion


    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @Field(value = "Status")
    private Integer status;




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

    public String getRentalEndDescription() {
        return rentalEndDescription;
    }

    public void setRentalEndDescription(String rentalEndDescription) {
        this.rentalEndDescription = rentalEndDescription;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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

//    public Integer getBillingType() {
//        return billingType;
//    }
//
//    public void setBillingType(Integer billingType) {
//        this.billingType = billingType;
//    }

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
}
