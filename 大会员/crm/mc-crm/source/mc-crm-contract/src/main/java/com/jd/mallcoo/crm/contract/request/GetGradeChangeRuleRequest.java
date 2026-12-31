package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author zzc
 */
@ApiModel(value="获取会员升降级规则请求")
public class GetGradeChangeRuleRequest {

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
