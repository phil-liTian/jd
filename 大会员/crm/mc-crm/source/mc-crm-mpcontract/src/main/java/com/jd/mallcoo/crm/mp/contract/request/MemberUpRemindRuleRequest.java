package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
public class MemberUpRemindRuleRequest {
    /**
     * 会员升降级规则id
     */
    @Min(0)
    @ApiModelProperty(value = "会员升降级条件id")
    private Long ruleId;

    /**
     * 升降级时间条件
     */
    @ApiModelProperty(value = "升降级时间条件")
    private Integer upGradeTimeCondition;

    /**
     * 升降级条件
     */
    @ApiModelProperty(value = "升降级条件")
    private Integer upGradeCondition;

    /**
     * 升降级数值
     */
    @ApiModelProperty(value = "升降级数值")
    private BigDecimal conditionValue;

    /**
     * 升降级时间年度条件
     */
    @ApiModelProperty(value = "升降级时间年度条件")
    private Integer gradeTimeYearCondition;
    /**
     * 预提醒数值
     */
    @ApiModelProperty(value = "预提醒数值")
    private BigDecimal preRemindValue;

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public Integer getUpGradeTimeCondition() {
        return upGradeTimeCondition;
    }

    public void setUpGradeTimeCondition(Integer upGradeTimeCondition) {
        this.upGradeTimeCondition = upGradeTimeCondition;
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

    public BigDecimal getPreRemindValue() {
        return preRemindValue;
    }

    public void setPreRemindValue(BigDecimal preRemindValue) {
        this.preRemindValue = preRemindValue;
    }
}
