package com.jd.mallcoo.custom.mp.contract.request.bandao;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

/**
 * 保存券配置请求
 */
public class SaveCouponConfigRequest extends BaseMallIDRequest {
    
    @ApiModelProperty(value = "ID（更新时必填）")
    private long id;

    @ApiModelProperty(value = "券ID")
    private long ruleID;

    @ApiModelProperty(value = "券编号")
    private String ruleNo;

    @ApiModelProperty(value = "券名称", required = true)
    private String couponName;
    
    @ApiModelProperty(value = "券 有效期 备注")
    private String couponYXQ;

    @ApiModelProperty(value = "分类ID", required = true)
    private String categoryId;
    private String categoryName;
    
    @ApiModelProperty(value = "子分类ID", required = true)
    private String itemId;
    private String itemName;

    @ApiModelProperty(value = "区域ID", required = true)
    private String regionId;
    private String regionName;
    
    @ApiModelProperty(value = "图标URL")
    private String iconUrl;
    
    @ApiModelProperty(value = "描述")
    private String description;
    
    @ApiModelProperty(value = "状态 0-禁用 1-启用")
    private Integer status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getIconUrl() {
        return iconUrl;
    }

    public void setIconUrl(String iconUrl) {
        this.iconUrl = iconUrl;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public String getRegionName() {
        return regionName;
    }

    public void setRegionName(String regionName) {
        this.regionName = regionName;
    }
}