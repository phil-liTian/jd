package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 业务池简单类（用于列表）
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
@ApiModel(value = "业务池简单类（用于列表）")
public class BusinessPoolSimpleDTO {
    /**
     * 业务池id
     */
    @ApiModelProperty(value = "业务池id")
    private Long id;
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 业务池类型，对应 BusinessPoolTypeEnum
     */
    @ApiModelProperty(value = "业务池类型，对应 BusinessPoolTypeEnum")
    private Integer businessType;
    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @ApiModelProperty(value = "逻辑状态 0:未设置|1:正常|2:冻结|3:删除")
    private Integer bizStatus;
    /**
     * 业务池名称
     */
    @ApiModelProperty(value = "业务池名称")
    private String name;
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String groupName;
    /**
     * 包含项目
     */
    @ApiModelProperty(value = "包含项目")
    private List<ProjectBaseDTO> projects;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }
}
