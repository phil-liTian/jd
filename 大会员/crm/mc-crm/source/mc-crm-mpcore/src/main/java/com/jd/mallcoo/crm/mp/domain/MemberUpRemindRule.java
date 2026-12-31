package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;

/**
 * 升级预提醒规则
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
public class MemberUpRemindRule {

    /**
     * 升级规则ID
     */
    private long ruleId;

    /**
     * 升级时间条件
     */
    private int upGradeTimeCondition;

    /**
     * 升级条件
     */
    private int upGradeCondition;

    /**
     * 升降级数值
     */
    private BigDecimal conditionValue;

    /**
     * 升降级时间年条件（变为当前等级之日起n年内）
     */
    private int gradeTimeYearCondition;
    /**
     * 预提醒数值
     */
    private BigDecimal preRemindValue;

    public long getRuleId() {
        return ruleId;
    }

    public void setRuleId(long ruleId) {
        this.ruleId = ruleId;
    }

    public int getUpGradeTimeCondition() {
        return upGradeTimeCondition;
    }

    public void setUpGradeTimeCondition(int upGradeTimeCondition) {
        this.upGradeTimeCondition = upGradeTimeCondition;
    }

    public int getUpGradeCondition() {
        return upGradeCondition;
    }

    public void setUpGradeCondition(int upGradeCondition) {
        this.upGradeCondition = upGradeCondition;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public int getGradeTimeYearCondition() {
        return gradeTimeYearCondition;
    }

    public void setGradeTimeYearCondition(int gradeTimeYearCondition) {
        this.gradeTimeYearCondition = gradeTimeYearCondition;
    }

    public BigDecimal getPreRemindValue() {
        return preRemindValue;
    }

    public void setPreRemindValue(BigDecimal preRemindValue) {
        this.preRemindValue = preRemindValue;
    }
}
