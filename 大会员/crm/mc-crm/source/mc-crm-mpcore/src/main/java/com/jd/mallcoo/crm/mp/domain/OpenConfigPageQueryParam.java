package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
public class OpenConfigPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;

    /**
     * 状态
     */
    private Integer bizStatus;
    /**
     * 开放平台类型 0:未设置|1:mallcoo
     */
    private Integer platformType;

    private List<Long> availableGroupIds;

    private List<Long> availableProjectId;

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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public List<Long> getAvailableGroupIds() {
        return availableGroupIds;
    }

    public void setAvailableGroupIds(List<Long> availableGroupIds) {
        this.availableGroupIds = availableGroupIds;
    }

    public List<Long> getAvailableProjectId() {
        return availableProjectId;
    }

    public void setAvailableProjectId(List<Long> availableProjectId) {
        this.availableProjectId = availableProjectId;
    }
}
