package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author zzc
 * 升降级规则条件
 */
@ApiModel(value = "升降级规则条件")
public class GradeConditionDTO {

    @ApiModelProperty(value = "降级时间条件")
    private Integer deGradeTimeCondition;

    @ApiModelProperty(value = "升级时间条件")
    private Integer upGradeTimeCondition;

    @ApiModelProperty(value = "降级条件")
    private Integer deGradeCondition;

    @ApiModelProperty(value = "升级条件")
    private Integer upGradeCondition;

    @ApiModelProperty(value = "升降级数值")
    private BigDecimal conditionValue;

    @ApiModelProperty(value = "升降级时间年条件（变为当前等级之日起n年内）")
    private Integer gradeTimeYearCondition;

    @ApiModelProperty(value = "当前已获得值")
    private BigDecimal currentConditionValue;

    @ApiModelProperty(value = "升级条件总值")
    private BigDecimal conditionSumValue;

    @ApiModelProperty(value = "进度值（360）")
    private Double progressRate;

    @ApiModelProperty(value = "自定义-年月日，数值")
    private  Integer customNumber;

    /**
     * 商户IDs
     */
    @ApiModelProperty(value = "商户IDs")
    private List<Long> shopIds;

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public Integer getCustomNumber() {
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }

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

    public BigDecimal getCurrentConditionValue() {
        return currentConditionValue;
    }

    public void setCurrentConditionValue(BigDecimal currentConditionValue) {
        this.currentConditionValue = currentConditionValue;
    }

    public BigDecimal getConditionSumValue() {
        return conditionSumValue;
    }

    public void setConditionSumValue(BigDecimal conditionSumValue) {
        this.conditionSumValue = conditionSumValue;
    }

    public Double getProgressRate() {
        return progressRate;
    }

    public void setProgressRate(Double progressRate) {
        this.progressRate = progressRate;
    }
}
