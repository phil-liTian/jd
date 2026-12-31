package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2022-10-27
 */
@ApiModel
public class UpgradeBonusRuleSettingRequest {
    /**
     * 项目Id
     */
    @NotNull
    @ApiModelProperty(value = "项目Id")
    private Long projectId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
