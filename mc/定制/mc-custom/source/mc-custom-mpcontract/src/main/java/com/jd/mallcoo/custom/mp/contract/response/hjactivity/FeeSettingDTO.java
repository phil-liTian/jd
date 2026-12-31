package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class FeeSettingDTO {

    /**
     *
     */
    @ApiModelProperty(value = "是否开启排号支付积分")
    private boolean enablePayBonus;

    /**
     *
     */
    @ApiModelProperty(value = "排号所需积分")
    private int bonus;

    /**
     * 是否开启联名会员首次优惠
     */
    @ApiModelProperty(value = "是否开启联名会员首次优惠")
    private Boolean enableMonthlyJointDiscount;

    /**
     *
     */
    @ApiModelProperty(value = "是否开启按会员卡级设置")
    private boolean enableMemberCard;


    /**
     *
     */
    @ApiModelProperty(value = "工作日 卡级配置")
    private List<CardDepositBonusConfigDTO> workdayBonusConfig;

    /**
     *
     */
    @ApiModelProperty(value = "假期 卡级配置")
    private List<CardDepositBonusConfigDTO> holidayBonusConfig;


    /**
     *
     */
    @ApiModelProperty(value = "自定义时段 卡级配置")
    private List<CardDepositBonusConfigDTO> customTimeBonusConfig;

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

    public List<CardDepositBonusConfigDTO> getWorkdayBonusConfig() {
        return workdayBonusConfig;
    }

    public void setWorkdayBonusConfig(List<CardDepositBonusConfigDTO> workdayBonusConfig) {
        this.workdayBonusConfig = workdayBonusConfig;
    }

    public List<CardDepositBonusConfigDTO> getHolidayBonusConfig() {
        return holidayBonusConfig;
    }

    public void setHolidayBonusConfig(List<CardDepositBonusConfigDTO> holidayBonusConfig) {
        this.holidayBonusConfig = holidayBonusConfig;
    }

    public List<CardDepositBonusConfigDTO> getCustomTimeBonusConfig() {
        return customTimeBonusConfig;
    }

    public void setCustomTimeBonusConfig(List<CardDepositBonusConfigDTO> customTimeBonusConfig) {
        this.customTimeBonusConfig = customTimeBonusConfig;
    }

    public Boolean getEnableMonthlyJointDiscount() {
        return enableMonthlyJointDiscount;
    }

    public void setEnableMonthlyJointDiscount(Boolean enableMonthlyJointDiscount) {
        this.enableMonthlyJointDiscount = enableMonthlyJointDiscount;
    }
}
