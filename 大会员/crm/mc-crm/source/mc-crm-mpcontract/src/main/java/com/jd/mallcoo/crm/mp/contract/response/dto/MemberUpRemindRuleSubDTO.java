package com.jd.mallcoo.crm.mp.contract.response.dto;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-12
 */
public class MemberUpRemindRuleSubDTO {
    /**
     * 升降级时间条件
     */
    private Integer timeCondition;

    /**
     * 升降级条件
     */
    private Integer gradeCondition;

    /**
     * 升降级数值
     */
    private BigDecimal conditionValue;

    /**
     * 升降级时间年度条件
     */
    private Integer gradetimeYearCondition;
    /**
     * 预提醒数值
     */
    private BigDecimal preRemindValue;

    public Integer getTimeCondition() {
        return timeCondition;
    }

    public void setTimeCondition(Integer timeCondition) {
        this.timeCondition = timeCondition;
    }

    public Integer getGradeCondition() {
        return gradeCondition;
    }

    public void setGradeCondition(Integer gradeCondition) {
        this.gradeCondition = gradeCondition;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public Integer getGradetimeYearCondition() {
        return gradetimeYearCondition;
    }

    public void setGradetimeYearCondition(Integer gradetimeYearCondition) {
        this.gradetimeYearCondition = gradetimeYearCondition;
    }

    public BigDecimal getPreRemindValue() {
        return preRemindValue;
    }

    public void setPreRemindValue(BigDecimal preRemindValue) {
        this.preRemindValue = preRemindValue;
    }
}
