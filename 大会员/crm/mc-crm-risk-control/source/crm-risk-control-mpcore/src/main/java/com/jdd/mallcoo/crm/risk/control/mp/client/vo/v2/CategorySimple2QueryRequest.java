package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class CategorySimple2QueryRequest {
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 父级code
     */
    @JsonProperty("ParentID")
    private Long parentId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }
}
