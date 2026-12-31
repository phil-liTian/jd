package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 业务池包装类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@ApiModel(value = "业务池包装类")
public class BusinessPoolWrapperDTO extends DTOBase {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String groupName;
    /**
     * 业务池类型，对应 BusinessPoolTypeEnum
     */
    @ApiModelProperty(value = "业务池类型，对应 BusinessPoolTypeEnum")
    private Integer businessType;
    /**
     * 业务池名称
     */
    @ApiModelProperty(value = "业务池名称")
    private String name;
    /**
     * 备注说明
     */
    @ApiModelProperty(value = "备注说明")
    private String remark;
    /**
     * 业务池包含的项目信息
     */
    @ApiModelProperty(value = "业务池包含的项目信息")
    private List<ProjectBaseDTO> projects;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }
}
