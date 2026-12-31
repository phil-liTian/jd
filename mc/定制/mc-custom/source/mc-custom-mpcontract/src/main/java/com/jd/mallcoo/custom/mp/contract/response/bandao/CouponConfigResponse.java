package com.jd.mallcoo.custom.mp.contract.response.bandao;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import io.swagger.annotations.ApiModelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

/**
 * 券配置响应
 */
public class CouponConfigResponse extends BaseDto {
    
    @ApiModelProperty(value = "券配置ID")
    @ExcelIgnore
    private Long id;
    
    @ApiModelProperty(value = "券模版ID")
    @ExcelProperty(value = "券模版ID")
    private Long ruleID;
    
    @ApiModelProperty(value = "券编号")
    @ExcelProperty(value = "券编号")
    private String ruleNo;
    
    @ApiModelProperty(value = "券名称")
    @ExcelProperty(value = "券名称")
    private String couponName;
    
    @ApiModelProperty(value = "券有效期备注")
    @ExcelProperty(value = "券有效期备注")
    private String couponYXQ;
    
    @ApiModelProperty(value = "分类ID")
    @ExcelIgnore
    private String categoryId;
    
    @ApiModelProperty(value = "分类名称")
    @ExcelProperty(value = "分类名称")
    private String categoryName;
    
    @ApiModelProperty(value = "子分类ID")
    @ExcelIgnore
    private String itemId;
    
    @ApiModelProperty(value = "子分类名称")
    @ExcelProperty(value = "子分类名称")
    private String itemName;
    
    @ApiModelProperty(value = "区域ID")
    @ExcelIgnore
    private String regionId;
    
    @ApiModelProperty(value = "区域名称")
    @ExcelProperty(value = "区域名称")
    private String regionName;
    
    @ApiModelProperty(value = "图标URL")
    @ExcelIgnore
    private String iconUrl;
    
    @ApiModelProperty(value = "描述")
    @ExcelIgnore
    private String description;
    
    @ApiModelProperty(value = "状态 0-禁用 1-启用")
    @ExcelIgnore
    private Integer status;
    

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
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

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getRegionName() {
        return regionName;
    }

    public void setRegionName(String regionName) {
        this.regionName = regionName;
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
}