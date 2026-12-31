package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-03-08
 */
@ApiModel
public class BonusClearPlanDetail {
    /**
     * 清零时间
     */
    @ApiModelProperty("清零时间")
    private LocalDateTime clearTime;
    /**
     * 积分来源项目Id
     */
    @ApiModelProperty("积分来源项目Id")
    private Long projectId;
    /**
     * 积分来源项目名称
     */
    @ApiModelProperty("积分来源项目名称")
    private String projectName;
    /**
     * 清零积分值
     */
    @ApiModelProperty("清零积分值")
    private BigDecimal bonus;

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
}
