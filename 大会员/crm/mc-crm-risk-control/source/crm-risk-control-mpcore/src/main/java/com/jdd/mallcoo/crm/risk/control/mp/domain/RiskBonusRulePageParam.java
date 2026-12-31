package com.jdd.mallcoo.crm.risk.control.mp.domain;

import com.jdd.mallcoo.risk.control.common.PageParam;

/**
 * @author YUANCHENGMAN
 */
public class RiskBonusRulePageParam extends PageParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 项目ID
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
