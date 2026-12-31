package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class CategorySimple2VO {
    /**
     * 主键
     */
    @JsonProperty("ID")
    private Long id;

    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private Long projectId;

    /**
     * 父业态Code
     */
    @JsonProperty("ParentID")
    private Integer parentId;

    /**
     * 编号
     */
    @JsonProperty("Code")
    private Integer code;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 层级
     */
    @JsonProperty("Level")
    private Integer level;

    @JsonProperty("Status")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getParentId() {
        return parentId;
    }

    public void setParentId(Integer parentId) {
        this.parentId = parentId;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
