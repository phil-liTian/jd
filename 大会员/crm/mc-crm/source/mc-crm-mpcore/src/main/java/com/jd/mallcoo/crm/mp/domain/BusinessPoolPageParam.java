package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public class BusinessPoolPageParam extends PageParam {

    private Long groupId;

    private Integer businessPoolType;

    private String keyword;

    private Long projectId;

    /**
     * 当前用户管理的集团id列表
     */
    private List<Long> availableGroupIds;


    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public List<Long> getAvailableGroupIds() {
        return availableGroupIds;
    }

    public void setAvailableGroupIds(List<Long> availableGroupIds) {
        this.availableGroupIds = availableGroupIds;
    }
}
