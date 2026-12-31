package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-29
 */
@ApiModel
public class OpenConfigWrapperDTO extends OpenConfigDTO {
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String groupName;
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
