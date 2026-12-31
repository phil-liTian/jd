package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class UserEnergyResponse extends BaseDto {

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "累积能量值")
    @ExcelProperty("累积能量值")
    private int totalEnergyValue;

    @ApiModelProperty(value = "剩余能量值")
    @ExcelProperty("剩余能量值")
    private int remainingEnergyValue;

    @ApiModelProperty(value = "碳总值：单位 kg")
    @ExcelProperty("碳总值")
    private double totalCarbonValue;

    @ApiModelProperty(value = "步行碳值：单位kg")
    @ExcelProperty("步行碳值")
    private double walkingCarbonValue;

    @ApiModelProperty(value = "步行次数")
    @ExcelProperty("步行次数")
    private int walkingCount;

    @ApiModelProperty(value = "自带杯碳值：单位kg")
    @ExcelProperty("自带杯碳值")
    private double cupCarbonValue;

    @ApiModelProperty(value = "自带杯次数")
    @ExcelProperty("自带杯次数")
    private int cupCount;

    @ApiModelProperty(value = "兑换碳值：单位kg")
    @ExcelProperty("兑换碳值")
    private double exchangeCarbonValue;

    @ApiModelProperty(value = "兑换次数")
    @ExcelProperty("兑换次数")
    private int exchangeCount;

    @ApiModelProperty(value = "兑换树苗")
    @ExcelProperty("兑换树苗")
    private int exchangeSapling;

    @ApiModelProperty(value = "兑换积分")
    @ExcelProperty("兑换积分")
    private int exchangePoints;

    @ApiModelProperty(value = "兑换公益金")
//    @ExcelProperty("兑换公益金")
    @ExcelIgnore
    private int exchangeFund;

    @ApiModelProperty(value = "激活时间，绿能账户激活时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime activationTime;

    @ExcelProperty("激活时间")
    private String activationTimeStr;


    @ExcelProperty(value = "创建时间")
    private String createTimeStr;

    @ExcelProperty(value = "更新时间")
    private String updateTimeStr;

    @Override
    public void setCreateTime(LocalDateTime createTime) {
        super.setCreateTime(createTime);
        if(createTime != null){
            this.createTimeStr = createTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    @Override
    public void setUpdateTime(LocalDateTime updateTime) {
        super.setUpdateTime(updateTime);
        if(updateTime != null){
            this.updateTimeStr = updateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(int totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public int getRemainingEnergyValue() {
        return remainingEnergyValue;
    }

    public void setRemainingEnergyValue(int remainingEnergyValue) {
        this.remainingEnergyValue = remainingEnergyValue;
    }

    public double getTotalCarbonValue() {
        return totalCarbonValue;
    }

    public void setTotalCarbonValue(double totalCarbonValue) {
        this.totalCarbonValue = totalCarbonValue;
    }

    public double getWalkingCarbonValue() {
        return walkingCarbonValue;
    }

    public void setWalkingCarbonValue(double walkingCarbonValue) {
        this.walkingCarbonValue = walkingCarbonValue;
    }

    public int getWalkingCount() {
        return walkingCount;
    }

    public void setWalkingCount(int walkingCount) {
        this.walkingCount = walkingCount;
    }

    public double getCupCarbonValue() {
        return cupCarbonValue;
    }

    public void setCupCarbonValue(double cupCarbonValue) {
        this.cupCarbonValue = cupCarbonValue;
    }

    public int getCupCount() {
        return cupCount;
    }

    public void setCupCount(int cupCount) {
        this.cupCount = cupCount;
    }

    public double getExchangeCarbonValue() {
        return exchangeCarbonValue;
    }

    public void setExchangeCarbonValue(double exchangeCarbonValue) {
        this.exchangeCarbonValue = exchangeCarbonValue;
    }

    public int getExchangeCount() {
        return exchangeCount;
    }

    public void setExchangeCount(int exchangeCount) {
        this.exchangeCount = exchangeCount;
    }

    public int getExchangeSapling() {
        return exchangeSapling;
    }

    public void setExchangeSapling(int exchangeSapling) {
        this.exchangeSapling = exchangeSapling;
    }

    public int getExchangePoints() {
        return exchangePoints;
    }

    public void setExchangePoints(int exchangePoints) {
        this.exchangePoints = exchangePoints;
    }

    public LocalDateTime getActivationTime() {
        return activationTime;
    }

    public void setActivationTime(LocalDateTime activationTime) {
        this.activationTime = activationTime;
        if(activationTime!=null){
            this.activationTimeStr = DateTimeUtil.getLocalDateTimeToStr(activationTime,null);
        }
    }

    public String getActivationTimeStr() {
        return activationTimeStr;
    }

    public void setActivationTimeStr(String activationTimeStr) {
        this.activationTimeStr = activationTimeStr;
    }

    public int getExchangeFund() {
        return exchangeFund;
    }

    public void setExchangeFund(int exchangeFund) {
        this.exchangeFund = exchangeFund;
    }
}
