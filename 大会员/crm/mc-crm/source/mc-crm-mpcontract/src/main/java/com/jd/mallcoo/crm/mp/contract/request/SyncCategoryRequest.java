package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-11-30
 */
@ApiModel
public class SyncCategoryRequest {
    /**
     * 项目Id
     */
    @NotNull
    @ApiModelProperty(value = "项目Id", required = true)
    private Long projectId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
