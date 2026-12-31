package com.jd.mallcoo.crm.mp.contract.response.dto;

import java.math.BigDecimal;

/**
 * @author zzc
 * 升降级规则条件
 */
public class GradeConditionDTO {
    /**
     * 降级时间条件
     */
    private Integer deGradeTimeCondition;
    /**
     * 升级时间条件
     */
    private Integer upGradeTimeCondition;
    /**
     * 降级条件
     */
    private Integer deGradeCondition;
    /**
     * 升级条件
     */
    private Integer upGradeCondition;
    /**
     * 升降级数值
     */
    private BigDecimal conditionValue;
    /**
     * 升降级时间年条件（变为当前等级之日起n年内）
     */
    private Integer gradeTimeYearCondition;

    public Integer getDeGradeTimeCondition() {
        return deGradeTimeCondition;
    }

    public void setDeGradeTimeCondition(Integer deGradeTimeCondition) {
        this.deGradeTimeCondition = deGradeTimeCondition;
    }

    public Integer getUpGradeTimeCondition() {
        return upGradeTimeCondition;
    }

    public void setUpGradeTimeCondition(Integer upGradeTimeCondition) {
        this.upGradeTimeCondition = upGradeTimeCondition;
    }

    public Integer getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(Integer deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }

    public Integer getUpGradeCondition() {
        return upGradeCondition;
    }

    public void setUpGradeCondition(Integer upGradeCondition) {
        this.upGradeCondition = upGradeCondition;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public Integer getGradeTimeYearCondition() {
        return gradeTimeYearCondition;
    }

    public void setGradeTimeYearCondition(Integer gradeTimeYearCondition) {
        this.gradeTimeYearCondition = gradeTimeYearCondition;
    }
}
