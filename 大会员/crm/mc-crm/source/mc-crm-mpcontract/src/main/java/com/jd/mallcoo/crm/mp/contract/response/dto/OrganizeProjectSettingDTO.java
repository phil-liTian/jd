package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 集团项目基础配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@ApiModel("集团项目基础配置")
public class OrganizeProjectSettingDTO {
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
     * 集团类型
     */
    @ApiModelProperty(value = "集团类型，取值：1-会员积分池统一,2-会员积分池分开,3-每个项目独享会员积分体系")
    private Integer businessPoolType;
    /**
     * 是否为空集团
     */
    @ApiModelProperty(value = "是否为空集团")
    private Integer isEmpty;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;
    /**
     * 是否为测试项目
     */
    @ApiModelProperty(value = "是否为测试项目")
    private Integer isTest;
    /**
     * 项目类型
     */
    @ApiModelProperty(value = "项目类型，取值：1-购物中心,2-写字楼,3-住宅,4-酒店,5-其他")
    private Integer projectType;
    /**
     * 会员池id
     */
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;
    /**
     * 积分池id
     */
    @ApiModelProperty(value = "积分池id")
    private Long bonusPoolId;
    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称")
    private String bonusPoolName;

    /**
     * 是否是多项目集团 0:否|1:是
     */
    @ApiModelProperty(value = "是否是多项目集团 0:否|1:是")
    private Integer isMultiProject;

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

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public Integer getIsEmpty() {
        return isEmpty;
    }

    public void setIsEmpty(Integer isEmpty) {
        this.isEmpty = isEmpty;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public Integer getIsMultiProject() {
        return isMultiProject;
    }

    public void setIsMultiProject(Integer isMultiProject) {
        this.isMultiProject = isMultiProject;
    }
}
