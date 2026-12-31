package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author yuanchengman
 * @date 2023-03-22
 */
@ApiModel
public class MaintCheckRequest {
    /**
     * 集团Id
     */
    @ApiModelProperty(value = "集团Id")
    private Long groupId;
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目Id")
    private Long projectId;
    /**
     * 前端vue页面访问路由
     */
    @NotBlank
    @ApiModelProperty(value = "前端vue页面访问路由", required = true)
    private String pageRoute;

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

    public String getPageRoute() {
        return pageRoute;
    }

    public void setPageRoute(String pageRoute) {
        this.pageRoute = pageRoute;
    }
}
