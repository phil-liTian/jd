package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

public class GroupProjectDTO extends ResProjectDTO {
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private Long groupName;

    public Long getGroupName() {
        return groupName;
    }

    public void setGroupName(Long groupName) {
        this.groupName = groupName;
    }
}
