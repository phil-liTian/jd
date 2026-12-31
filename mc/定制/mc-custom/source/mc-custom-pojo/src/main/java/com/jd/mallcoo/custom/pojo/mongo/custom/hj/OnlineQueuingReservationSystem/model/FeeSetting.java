package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 费用设置
 */
public class FeeSetting {

    /**
     * 是否开启排号支付积分
     */
    @Field(value = "EnablePayBonus")
    private boolean enablePayBonus;

    /**
     * 排号所需积分
     */
    @Field(value = "Bonus")
    private int bonus;

    /**
     * 是否开启联名会员首次优惠
     */
    @Field(value = "EnableMonthlyJointDiscount")
    private Boolean enableMonthlyJointDiscount;


    /**
     * 是否开启按会员卡级设置
     */
    @Field(value = "EnableMemberCard")
    private boolean enableMemberCard;


    /**
     * 工作日 卡级配置
     */
    @Field(value = "WorkdayBonusConfig")
    private List<CardDepositBonusConfig> workdayBonusConfig;

    /**
     * 假期 卡级配置
     */
    @Field(value = "HolidayBonusConfig")
    private List<CardDepositBonusConfig> holidayBonusConfig;


    /**
     * 自定义时段 卡级配置
     */
    @Field(value = "CustomTimeBonusConfig")
    private List<CardDepositBonusConfig> customTimeBonusConfig;


    public boolean isEnablePayBonus() {
        return enablePayBonus;
    }

    public void setEnablePayBonus(boolean enablePayBonus) {
        this.enablePayBonus = enablePayBonus;
    }

    public int getBonus() {
        return bonus;
    }

    public void setBonus(int bonus) {
        this.bonus = bonus;
    }

    public boolean isEnableMemberCard() {
        return enableMemberCard;
    }

    public void setEnableMemberCard(boolean enableMemberCard) {
        this.enableMemberCard = enableMemberCard;
    }

    public List<CardDepositBonusConfig> getWorkdayBonusConfig() {
        return workdayBonusConfig;
    }

    public void setWorkdayBonusConfig(List<CardDepositBonusConfig> workdayBonusConfig) {
        this.workdayBonusConfig = workdayBonusConfig;
    }

    public List<CardDepositBonusConfig> getHolidayBonusConfig() {
        return holidayBonusConfig;
    }

    public void setHolidayBonusConfig(List<CardDepositBonusConfig> holidayBonusConfig) {
        this.holidayBonusConfig = holidayBonusConfig;
    }

    public List<CardDepositBonusConfig> getCustomTimeBonusConfig() {
        return customTimeBonusConfig;
    }

    public void setCustomTimeBonusConfig(List<CardDepositBonusConfig> customTimeBonusConfig) {
        this.customTimeBonusConfig = customTimeBonusConfig;
    }

    public Boolean getEnableMonthlyJointDiscount() {
        return enableMonthlyJointDiscount;
    }

    public void setEnableMonthlyJointDiscount(Boolean enableMonthlyJointDiscount) {
        this.enableMonthlyJointDiscount = enableMonthlyJointDiscount;
    }
}