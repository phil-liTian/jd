package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

@ApiModel("消费积分上限会员卡级限制规则")
public class ConsBonusLimitRuleSaveDetailRequest {
    /**
     * 会员卡ID
     */
    @ApiModelProperty(value = "会员卡ID", required = true)
    private Long memberCardConfigId;

    /**
     * 每自然日金额（元）上限
     */
    @ApiModelProperty(value = "每自然日金额（元）上限")
    private BigDecimal amountDayMax;

    /**
     * 每自然日积分上限
     */
    @ApiModelProperty(value = "每自然日积分上限")
    private BigDecimal bonusDayMax;

    /**
     * 每自然日次数上限
     */
    @ApiModelProperty(value = "每自然日次数上限")
    private BigDecimal frequencyDayMax;

    /**
     * 每自然月金额（元）上限
     */
    @ApiModelProperty(value = "每自然月金额（元）上限")
    private BigDecimal amountMonthMax;

    /**
     * 每自然月积分上限
     */
    @ApiModelProperty(value = "每自然月积分上限")
    private BigDecimal bonusMonthMax;

    /**
     * 每自然月次数上限
     */
    @ApiModelProperty(value = "每自然月次数上限")
    private BigDecimal frequencyMonthMax;

    /**
     * 每自然年金额（元）上限
     */
    @ApiModelProperty(value = "每自然年金额（元）上限")
    private BigDecimal amountYearMax;

    /**
     * 每自然年积分上限
     */
    @ApiModelProperty(value = "每自然年积分上限")
    private BigDecimal bonusYearMax;

    /**
     * 每自然年次数上限
     */
    @ApiModelProperty(value = "每自然年次数上限")
    private BigDecimal frequencyYearMax;

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public BigDecimal getAmountDayMax() {
        return amountDayMax;
    }

    public void setAmountDayMax(BigDecimal amountDayMax) {
        this.amountDayMax = amountDayMax;
    }

    public BigDecimal getBonusDayMax() {
        return bonusDayMax;
    }

    public void setBonusDayMax(BigDecimal bonusDayMax) {
        this.bonusDayMax = bonusDayMax;
    }

    public BigDecimal getFrequencyDayMax() {
        return frequencyDayMax;
    }

    public void setFrequencyDayMax(BigDecimal frequencyDayMax) {
        this.frequencyDayMax = frequencyDayMax;
    }

    public BigDecimal getAmountMonthMax() {
        return amountMonthMax;
    }

    public void setAmountMonthMax(BigDecimal amountMonthMax) {
        this.amountMonthMax = amountMonthMax;
    }

    public BigDecimal getBonusMonthMax() {
        return bonusMonthMax;
    }

    public void setBonusMonthMax(BigDecimal bonusMonthMax) {
        this.bonusMonthMax = bonusMonthMax;
    }

    public BigDecimal getFrequencyMonthMax() {
        return frequencyMonthMax;
    }

    public void setFrequencyMonthMax(BigDecimal frequencyMonthMax) {
        this.frequencyMonthMax = frequencyMonthMax;
    }

    public BigDecimal getAmountYearMax() {
        return amountYearMax;
    }

    public void setAmountYearMax(BigDecimal amountYearMax) {
        this.amountYearMax = amountYearMax;
    }

    public BigDecimal getBonusYearMax() {
        return bonusYearMax;
    }

    public void setBonusYearMax(BigDecimal bonusYearMax) {
        this.bonusYearMax = bonusYearMax;
    }

    public BigDecimal getFrequencyYearMax() {
        return frequencyYearMax;
    }

    public void setFrequencyYearMax(BigDecimal frequencyYearMax) {
        this.frequencyYearMax = frequencyYearMax;
    }
}
