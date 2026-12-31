package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
@ApiModel
public class ProjectSimpleDTO {
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long id;
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
