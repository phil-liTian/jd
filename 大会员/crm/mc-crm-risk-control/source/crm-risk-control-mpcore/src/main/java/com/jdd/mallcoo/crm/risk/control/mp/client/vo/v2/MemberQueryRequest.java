package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class MemberQueryRequest {
    /**
     * 集团Id
     */
    @JsonProperty("SubGroupID")
    private Long groupId;
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    @JsonProperty("UserID")
    private Long userId;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
