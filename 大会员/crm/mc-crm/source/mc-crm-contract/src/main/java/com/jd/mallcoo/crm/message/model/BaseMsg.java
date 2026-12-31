package com.jd.mallcoo.crm.message.model;

/**
 * @author yuanchengman
 * @date 2021-07-23
 */
public class BaseMsg {
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 项目id
     */
    private Long projectId;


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
}
