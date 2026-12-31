package com.jd.mallcoo.crm.domain;

import com.baomidou.mybatisplus.annotation.TableField;

import java.math.BigDecimal;

public class BonusRuleSelectedEntity {
    public BonusRuleSelectedEntity(){
        bonus=BigDecimal.ZERO;
        multiple=BigDecimal.ZERO;
        unit=BigDecimal.ZERO;
        unitBouns=BigDecimal.ZERO;
        computingMode=0;
    }

    /**
     * 规则ID
     */
    private Long mBonusRuleID;
    /**
     * 规则名称
     */
    private String ruleName;

    /**
     * 积分计算方式 0:未配置
     */
    private Integer computingMode;

    public Integer getComputingMode() {
        return computingMode;
    }

    public void setComputingMode(Integer computingMode) {
        this.computingMode = computingMode;
    }

    public Long getmBonusRuleID() {
        return mBonusRuleID;
    }

    public void setmBonusRuleID(long mBonusRuleID) {
        this.mBonusRuleID = mBonusRuleID;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public BigDecimal getUnit() {
        return unit;
    }

    public void setUnit(BigDecimal unit) {
        this.unit = unit;
    }

    public BigDecimal getUnitBouns() {
        return unitBouns;
    }

    public void setUnitBouns(BigDecimal unitBouns) {
        this.unitBouns = unitBouns;
    }

    /**
     * 获取积分
     */
    private BigDecimal bonus;
    /**
     * 倍数
     */
    private BigDecimal multiple;
    /**
     * 单位
     */
    private BigDecimal unit;
    /**
     * 单位积分
     */
    private BigDecimal unitBouns;
}
