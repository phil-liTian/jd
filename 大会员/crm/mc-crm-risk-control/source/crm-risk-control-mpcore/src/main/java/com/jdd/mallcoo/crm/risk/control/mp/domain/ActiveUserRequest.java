package com.jdd.mallcoo.crm.risk.control.mp.domain;

/**
 * @author yuanchengman
 * @date 2021-02-04
 */
public class ActiveUserRequest {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 项目id
     */
    private Long projectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
