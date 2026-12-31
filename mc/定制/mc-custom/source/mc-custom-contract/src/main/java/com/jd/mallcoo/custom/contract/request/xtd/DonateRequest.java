package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public class DonateRequest extends BaseMallIDRequest {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID",name = "ProjectId")
    @JsonProperty("ProjectId")
    private long projectId;

    /**
     * 捐赠值
     */
    @ApiModelProperty(value = "捐赠值",name = "Integral")
    @JsonProperty("Integral")
    private long integral;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }
}
