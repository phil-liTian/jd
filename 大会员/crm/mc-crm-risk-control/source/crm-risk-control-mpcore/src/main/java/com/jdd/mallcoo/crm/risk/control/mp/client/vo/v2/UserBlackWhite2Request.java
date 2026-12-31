package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class UserBlackWhite2Request {
    /**
     * 集团id
     */
    @JsonProperty("SubGroupID")
    private Long groupId;
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 用户id
     */
    @JsonProperty("UserID")
    private Long userId;
    /**
     * 名单类型，0：正常，1：黑名单，2：白名单
     */
    @JsonProperty("UserAccessType")
    private Integer userAccessType;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getUserAccessType() {
        return userAccessType;
    }

    public void setUserAccessType(Integer userAccessType) {
        this.userAccessType = userAccessType;
    }
}
