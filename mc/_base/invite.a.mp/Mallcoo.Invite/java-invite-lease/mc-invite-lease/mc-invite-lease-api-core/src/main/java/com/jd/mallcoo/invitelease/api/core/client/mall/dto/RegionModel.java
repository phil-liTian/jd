package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-14
 */
public  class RegionModel {
    /**
     * 是否是否已开发（Depth=2）
     */
    @JsonProperty("HasDeveloped")
    private boolean hasDeveloped;

    /**
     *    是否是热门城市（Depth=2）
     */
    @JsonProperty("IsHot")
    private boolean hasHot;

    /**
     * ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 父类ID
     */
    @JsonProperty("ParentID")
    private long parentId;

    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 级|省=1，市=2，区=3
      */  
    @JsonProperty("Depth")
    private int depth ;

    /**
     * 邮编
      */ 
    @JsonProperty("ZipCode")
    private String zipCode;

    public boolean isHasDeveloped() {
        return hasDeveloped;
    }

    public void setHasDeveloped(boolean hasDeveloped) {
        this.hasDeveloped = hasDeveloped;
    }

    public boolean isHasHot() {
        return hasHot;
    }

    public void setHasHot(boolean hasHot) {
        this.hasHot = hasHot;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getDepth() {
        return depth;
    }

    public void setDepth(int depth) {
        this.depth = depth;
    }

    public String getZipCode() {
        return zipCode;
    }

    public void setZipCode(String zipCode) {
        this.zipCode = zipCode;
    }
}
