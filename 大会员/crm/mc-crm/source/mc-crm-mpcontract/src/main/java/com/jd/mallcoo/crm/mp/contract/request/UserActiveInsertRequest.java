package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 新增用户激活项目
 *
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
@ApiModel("新增用户激活项目")
public class UserActiveInsertRequest {
    /**
     * 用户ID from user id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户ID", required = true)
    private Long userId;

    /**
     * 集团ID from group id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 激活项目ID from project id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "激活项目ID", required = true)
    private Long projectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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
}
