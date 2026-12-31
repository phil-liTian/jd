package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class GroupModel {
    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private long groupId ;

    /**
     * 集团Name
     */
    @JsonProperty("GroupName")
    private String groupName ;

    /**
     * 集团项目集合
     */
    @JsonProperty("GroupMallList")
    private List<GroupMallModel> groupMallList ;

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public List<GroupMallModel> getGroupMallList() {
        return groupMallList;
    }

    public void setGroupMallList(List<GroupMallModel> groupMallList) {
        this.groupMallList = groupMallList;
    }
}
