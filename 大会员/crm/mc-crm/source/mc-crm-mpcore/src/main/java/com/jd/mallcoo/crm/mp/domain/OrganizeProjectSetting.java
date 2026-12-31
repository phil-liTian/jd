package com.jd.mallcoo.crm.mp.domain;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
public class OrganizeProjectSetting {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 集团名称
     */
    private String groupName;
    /**
     * 集团类型
     */
    private Integer businessPoolType;
    /**
     * 是否为空集团
     */
    private Integer isEmpty;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 项目名称
     */
    private String projectName;
    /**
     * 是否为测试项目
     */
    private Integer isTest;
    /**
     * 项目类型
     */
    private Integer projectType;
    /**
     * 会员池id
     */
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    private String memberPoolName;
    /**
     * 积分池id
     */
    private Long bonusPoolId;
    /**
     * 积分池名称
     */
    private String bonusPoolName;

    /**
     * 是否是多项目集团 0:否|1:是
     */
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
