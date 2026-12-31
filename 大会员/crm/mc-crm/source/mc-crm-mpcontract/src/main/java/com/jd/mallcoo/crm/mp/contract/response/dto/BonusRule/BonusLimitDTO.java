package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 积分上限管理规则标准DTO
 *
 * @author gelian
 * @date 2020/9/7 11:00
 */
@ApiModel(value = "积分上限管理规则标准DTO")
public class BonusLimitDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID from group id")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @ApiModelProperty(value = "积分池ID from businesspool id")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty(value = "项目ID from project id")
    private Long projectId;

    /**
     * 每天积分总上限
     */
    @ApiModelProperty(value = "每天积分总上限")
    private BigDecimal totalBonusDay;

    /**
     * 每天积分个人总上限
     */
    @ApiModelProperty(value = "每天积分个人总上限")
    private BigDecimal totalBonusPerDay;

    /**
     * 积分类型 from data_dic
     */
    @ApiModelProperty(value = "积分类型 from data_dic")
    private Integer bonusAction;

    /**
     * 每天次数总上限
     */
    @ApiModelProperty(value = "每天次数总上限")
    private Integer totalTimesDay;

    /**
     * 每天个人次总上限
     */
    @ApiModelProperty(value = "每天个人次总上限")
    private Integer totalTimesPerDay;

    /**
     * 每月个人次数总上限
     */
    @ApiModelProperty(value = "每月个人次数总上限")
    private BigDecimal totalBonusPerMonth;

    /**
     * 每月个人积分总上限
     */
    @ApiModelProperty(value = "每月个人积分总上限")
    private Integer totalTimesPerMonth;

    /**
     * 排序顺序
     */
    @ApiModelProperty(value = "排序顺序")
    private Integer weight;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public BigDecimal getTotalBonusDay() {
        return totalBonusDay;
    }

    public void setTotalBonusDay(BigDecimal totalBonusDay) {
        this.totalBonusDay = totalBonusDay;
    }

    public BigDecimal getTotalBonusPerDay() {
        return totalBonusPerDay;
    }

    public void setTotalBonusPerDay(BigDecimal totalBonusPerDay) {
        this.totalBonusPerDay = totalBonusPerDay;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public Integer getTotalTimesDay() {
        return totalTimesDay;
    }

    public void setTotalTimesDay(Integer totalTimesDay) {
        this.totalTimesDay = totalTimesDay;
    }

    public Integer getTotalTimesPerDay() {
        return totalTimesPerDay;
    }

    public void setTotalTimesPerDay(Integer totalTimesPerDay) {
        this.totalTimesPerDay = totalTimesPerDay;
    }

    public BigDecimal getTotalBonusPerMonth() {
        return totalBonusPerMonth;
    }

    public void setTotalBonusPerMonth(BigDecimal totalBonusPerMonth) {
        this.totalBonusPerMonth = totalBonusPerMonth;
    }

    public Integer getTotalTimesPerMonth() {
        return totalTimesPerMonth;
    }

    public void setTotalTimesPerMonth(Integer totalTimesPerMonth) {
        this.totalTimesPerMonth = totalTimesPerMonth;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getWeight() {
        return this.weight;
    }

    public void setWeight(Integer weight) {
        this.weight = weight;
    }
}
