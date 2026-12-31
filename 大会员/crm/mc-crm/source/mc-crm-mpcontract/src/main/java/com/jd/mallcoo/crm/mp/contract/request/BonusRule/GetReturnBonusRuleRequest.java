package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 获取项目对应的退货退积分规则接口入参DTO
 *
 * @author gelian
 * @date 2020/9/8 10:35
 */
@ApiModel(value = "获取项目对应的退货退积分规则接口入参DTO")
public class GetReturnBonusRuleRequest {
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
}
