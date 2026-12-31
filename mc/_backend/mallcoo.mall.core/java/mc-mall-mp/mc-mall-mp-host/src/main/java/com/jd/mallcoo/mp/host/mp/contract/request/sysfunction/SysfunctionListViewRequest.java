package com.jd.mallcoo.mp.host.mp.contract.request.sysfunction;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 系统功能列表视图请求
 * 对应 .NET: SysfunctionListViewRequest
 */
@EqualsAndHashCode(callSuper = true)
@Schema(description = "系统功能列表视图请求")
public class SysfunctionListViewRequest extends com.jd.mallcoo.mp.host.mp.contract.base.BasePageModel {

    private static final long serialVersionUID = 1L;

    @Schema(description = "功能名称")
    private String name;

    @Schema(description = "功能代码")
    private String code;

    @Schema(description = "父级ID")
    private Long parentId;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "商家ID")
    private Long shopId;

    @Schema(description = "类型")
    private Integer type;

    @Schema(description = "搜索关键字")
    private String keyword;

    private String categoryId;

    private Integer dataType;

    private Integer channelID;

    private Long shopID;

    private Boolean showHide; // 团购显示隐藏数据 默认显示


    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public Integer getDataType() {
        return dataType;
    }

    public void setDataType(Integer dataType) {
        this.dataType = dataType;
    }

    public Integer getChannelID() {
        return channelID;
    }

    public void setChannelID(Integer channelID) {
        this.channelID = channelID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Boolean getShowHide() {
        return showHide;
    }

    public void setShowHide(Boolean showHide) {
        this.showHide = showHide;
    }
}
