package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
public class BusinessPoolDataSimple {
    /**
     * 业务池id
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 业务池类型，对应 BusinessPoolTypeEnum
     */
    private Integer businessType;
    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    private Integer bizStatus;
    /**
     * 业务池名称
     */
    private String name;
    /**
     * 集团名称
     */
    private String groupName;
    /**
     * 项目id集合
     */
    private String projectIds;
    /**
     * 项目名称集合
     */
    private String projectNames;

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

    public String getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(String projectIds) {
        this.projectIds = projectIds;
    }

    public String getProjectNames() {
        return projectNames;
    }

    public void setProjectNames(String projectNames) {
        this.projectNames = projectNames;
    }
}
