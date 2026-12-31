package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿能账户
 */
@Document(value = "HJUserEnergy")
public class HJUserEnergy extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    @Field(value = "NickName")
    private String nickName;

    @Field(value = "UserName")
    private String userName;

    /**
     * 累积能量值
     */
    @Field(value = "TotalEnergyValue")
    private long totalEnergyValue;

    /**
     * 剩余能量值
     */
    @Field(value = "RemainingEnergyValue")
    private long remainingEnergyValue;

    /**
     * 碳总值
     * 单位 kg
     */
    @Field(value = "TotalCarbonValue")
    private double totalCarbonValue;

    /**
     * 步行碳值
     * 单位 kg
     */
    @Field(value = "WalkingCarbonValue")
    private double walkingCarbonValue;

    /**
     * 步行次数
     */
    @Field(value = "WalkingCount")
    private int walkingCount;

    /**
     * 自带杯碳值
     * 单位 kg
     */
    @Field(value = "CupCarbonValue")
    private double cupCarbonValue;

    /**
     * 自带杯次数
     */
    @Field(value = "CupCount")
    private int cupCount;

    /**
     * 兑换碳值
     * 单位 kg
     */
    @Field(value = "ExchangeCarbonValue")
    private double exchangeCarbonValue;

    /**
     * 兑换碳次数
     */
    @Field(value = "ExchangeCount")
    private int exchangeCount;

    /**
     * 兑换树苗
     */
    @Field(value = "ExchangeSapling")
    private int exchangeSapling;

    /**
     * 兑换积分
     */
    @Field(value = "ExchangePoints")
    private int exchangePoints;

    /**
     * 兑换公益金
     */
    @Field(value = "ExchangeFund")
    private int exchangeFund;

    /**
     * 激活时间
     * 绿能账户激活时间
     */
    @Field(value = "ActivationTime")
    private LocalDateTime activationTime;

    /**
     * 激活来源
     * EnergyActivationSourceEnum
     */
    @Field(value = "ActivationSource")
    private Integer activationSource;

    /**
     * 数据来源
     * EnergyDataSourceEnum
     */
    @Field(value = "DataSource")
    private Integer dataSource;


    /**
     * 是否 办公楼会员
     */
    @Field(value = "OfficeMember")
    private Boolean officeMember;

    public Boolean getOfficeMember() {
        return officeMember;
    }

    public void setOfficeMember(Boolean officeMember) {
        this.officeMember = officeMember;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public int getExchangeFund() {
        return exchangeFund;
    }

    public void setExchangeFund(int exchangeFund) {
        this.exchangeFund = exchangeFund;
    }

    public Integer getActivationSource() {
        return activationSource;
    }

    public void setActivationSource(Integer activationSource) {
        this.activationSource = activationSource;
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

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public long getRemainingEnergyValue() {
        return remainingEnergyValue;
    }

    public void setRemainingEnergyValue(long remainingEnergyValue) {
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
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }
}
