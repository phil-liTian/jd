package com.jd.mallcoo.crm.message.mq;

/**
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BaseMqMsg {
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
