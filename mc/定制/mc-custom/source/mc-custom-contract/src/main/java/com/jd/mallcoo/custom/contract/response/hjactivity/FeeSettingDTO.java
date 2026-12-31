package com.jd.mallcoo.custom.contract.response.hjactivity;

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
    @ApiModelProperty(value = "当日卡级配置")
    private List<CardDepositBonusConfigDTO> nowBonusConfig;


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

    public List<CardDepositBonusConfigDTO> getNowBonusConfig() {
        return nowBonusConfig;
    }

    public void setNowBonusConfig(List<CardDepositBonusConfigDTO> nowBonusConfig) {
        this.nowBonusConfig = nowBonusConfig;
    }

    public Boolean getEnableMonthlyJointDiscount() {
        return enableMonthlyJointDiscount;
    }

    public void setEnableMonthlyJointDiscount(Boolean enableMonthlyJointDiscount) {
        this.enableMonthlyJointDiscount = enableMonthlyJointDiscount;
    }
}
