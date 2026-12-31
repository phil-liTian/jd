package com.jd.mallcoo.crm.mp.domain;

public class ConsBonusLimitRulePageQueryParam  extends PageParam {

    private Long projectId;

    private Integer status;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
