package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public class ProjectVO {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 项目名称
     */
    private String pjName;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
    }
}
