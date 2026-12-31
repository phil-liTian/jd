package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * 编辑退货退积分规则接口入参
 *
 * @author gelian
 * @date 2020/9/8 10:52
 */
@ApiModel(value = "编辑退货退积分规则接口入参")
public class UpdateReturnBonusRuleRequest {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键", required = false)
    private Long id;

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 可退积分时间（天）
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "可退积分时间（天）")
    private Integer dayLimit;

    /**
     * 积分下限
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "积分下限")
    private BigDecimal minBonus;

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

    public Integer getDayLimit() {
        return dayLimit;
    }

    public void setDayLimit(Integer dayLimit) {
        this.dayLimit = dayLimit;
    }

    public BigDecimal getMinBonus() {
        return minBonus;
    }

    public void setMinBonus(BigDecimal minBonus) {
        this.minBonus = minBonus;
    }
}
