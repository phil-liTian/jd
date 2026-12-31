package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class AllGroupMallModel {
    /**
     * 集团集合
     */
    @JsonProperty("GroupList")
    private List<GroupModel> groupList ;

    public List<GroupModel> getGroupList() {
        return groupList;
    }

    public void setGroupList(List<GroupModel> groupList) {
        this.groupList = groupList;
    }
}
