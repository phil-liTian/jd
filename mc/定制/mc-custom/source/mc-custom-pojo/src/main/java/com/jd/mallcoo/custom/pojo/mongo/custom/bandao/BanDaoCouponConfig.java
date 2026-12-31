package com.jd.mallcoo.custom.pojo.mongo.custom.bandao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 半岛酒店券配置表
 */
@Document(value = "BanDaoCouponConfig")
public class BanDaoCouponConfig extends BaseMallIdEntity {

    /**
     * 券模版ID
     */
    @Field(value = "RuleID")
    private Long ruleID;

    /**
     * 券编号
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    /**
     * 券名称
     */
    @Field(value = "CouponName")
    private String couponName;

    /**
     * 券有效期备注
     */
    @Field(value = "CouponYXQ")
    private String couponYXQ;

    /**
     * 分类ID
     */
    @Field(value = "CategoryId")
    private String categoryId;

    /**
     * 分类名称
     */
    @Field(value = "CategoryName")
    private String categoryName;

    /**
     * 子分类ID
     */
    @Field(value = "ItemId")
    private String itemId;

    /**
     * 子分类名称
     */
    @Field(value = "ItemName")
    private String itemName;

    /**
     * 区域ID
     */
    @Field(value = "RegionId")
    private String regionId;

    /**
     * 区域名称
     */
    @Field(value = "RegionName")
    private String regionName;

    /**
     * 图标URL
     */
    @Field(value = "IconUrl")
    private String iconUrl;

    /**
     * 描述
     */
    @Field(value = "Description")
    private String description;

    /**
     * 状态 0-禁用 1-启用
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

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

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}