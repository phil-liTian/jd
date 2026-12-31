
package com.jd.mallcoo.crm.mp.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Range;

import java.math.BigDecimal;
import java.util.List;

/**
 * 升降级条件
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("升降级条件")
public class GradeConditionRequest {

    /**
     * 会员升降级条件id
     */
    @ApiModelProperty(value = "会员升降级条件id")
    private Long id;

    /**
     * 升降级时间条件
     */
    @ApiModelProperty(value = "升降级时间条件")
    private Integer timeCondition;

    /**
     * 升降级条件
     */
    @ApiModelProperty(value = "升降级条件")
    private Integer gradeCondition;

    /**
     * 升降级数值
     */
    @ApiModelProperty(value = "升降级数值")
    @Range(max = 999999999L)
    private BigDecimal conditionValue;

    /**
     * 升降级时间年度条件
     */
    @ApiModelProperty(value = "升降级时间年度条件")
    private Integer gradetimeYearCondition;

    /**
     * 商户Id集合
     */
    @ApiModelProperty(value = "商户Id集合")
    private List<Long> shopIds;

    /**
     * 反选商户Id集合
     */
    @ApiModelProperty(value = "反选商户Id集合")
    private List<Long> notShopIds;

    /**
     * 项目Id集合
     */
    @ApiModelProperty(value = "项目Id集合")
    private List<Long> projectIds;

    /**
     * 反选项目Id集合
     */
    @ApiModelProperty(value = "反选项目Id集合")
    private List<Long> notProjectIds;

    /**
     * 自定义-年月日，数值
     */
    @ApiModelProperty(value = "自定义-年月日，数值")
    private Integer customNumber;

    public List<Long> getNotShopIds() {
        return notShopIds;
    }

    public void setNotShopIds(List<Long> notShopIds) {
        this.notShopIds = notShopIds;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public List<Long> getNotProjectIds() {
        return notProjectIds;
    }

    public void setNotProjectIds(List<Long> notProjectIds) {
        this.notProjectIds = notProjectIds;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Integer getCustomNumber() {
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}

