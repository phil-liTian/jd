package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-27
 */
public class CategoryDto {
    /**
     * 客户端商品类目主键
     */
    @JsonProperty("ID")
    private long id;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 是否有下级节点
     */
    @JsonProperty("IsParent")
    private boolean hasParent;
    /**
     * 商品类目名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 上级商品类目编号 第一级 ParentID=0
     */
    @JsonProperty("ParentID")
    private Long parentId;
    /**
     * 推荐位 图片
     */
    @JsonProperty("Picture")
    private String picture;
    /**
     * 是否为精选分类（true：是精选分类，false：不是精选分类）
     */
    @JsonProperty("IsChosen")
    private boolean hasChosen;
    /**
     * 描述
     */
    @JsonProperty("Description")
    private String description;
    /**
     * 是否支持跳转其他链接（true：支持）
     */
    @JsonProperty("IsSupportJumpOtherUrl")
    private boolean hasSupportJumpOtherUrl;
    /**
     * 推荐位 打开内容ID
     */
    @JsonProperty("SysfunctionResID")
    private int sysFunctionResID;
    /**
     * 推荐位 打开内容Url
     */
    @JsonProperty("SysfunctionResUrl")
    private String sysFunctionResUrl;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public boolean isHasParent() {
        return hasParent;
    }

    public void setHasParent(boolean hasParent) {
        this.hasParent = hasParent;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public boolean isHasChosen() {
        return hasChosen;
    }

    public void setHasChosen(boolean hasChosen) {
        this.hasChosen = hasChosen;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public boolean isHasSupportJumpOtherUrl() {
        return hasSupportJumpOtherUrl;
    }

    public void setHasSupportJumpOtherUrl(boolean hasSupportJumpOtherUrl) {
        this.hasSupportJumpOtherUrl = hasSupportJumpOtherUrl;
    }

    public int getSysFunctionResID() {
        return sysFunctionResID;
    }

    public void setSysFunctionResID(int sysFunctionResID) {
        this.sysFunctionResID = sysFunctionResID;
    }

    public String getSysFunctionResUrl() {
        return sysFunctionResUrl;
    }

    public void setSysFunctionResUrl(String sysFunctionResUrl) {
        this.sysFunctionResUrl = sysFunctionResUrl;
    }
}
