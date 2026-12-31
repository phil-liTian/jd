package com.jd.mallcoo.crm.openapi.contract;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2021-11-30
 */
public class UpdateCategoryRequest {
    /**
     * 业态主键
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 业态名称，需要中文编码
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 父级业态Id，不是父级业态code
     */
    @JsonProperty("ParentID")
    private String parentId;

    /**
     * 层级
     */
    @JsonProperty("Type")
    private Integer level;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
