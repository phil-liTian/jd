package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 变更记录
 */
@Document(value = "EXTHJChangeRecord")
public class EXTHJChangeRecord extends BaseIDEntity {

    /**
     * 第三方记录ID
     * 唯一值
     */
    @Field(value = "RefRecordID")
    private String refRecordID;


    /**
     * OpenID
     */
    @Field(value = "OpenID")
    private String openID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 类型
     * 变更类型
     * 11：会员升级
     */
    @Field(value = "SourceType")
    private Integer sourceType;

    /**
     * 类型描述
     */
    @Field(value = "SourceTitle")
    private String sourceTitle;

    /**
     * 收集时间
     */
    @Field(value = "CollectTime")
    private String collectTime;


    /**
     * 项目ID
     */
    @Field(value = "ActivityID")
    private String activityID;

    /**
     * ShopID
     */
    @Field(value = "ShopID")
    private String shopID;

    /**
     * ShopName
     */
    @Field(value = "ShopName")
    private String shopName;


    /**
     * 备注
     */
    @Field(value = "Remark")
    private String remark;

    /**
     * 能量值
     */
    @Field(value = "EnergyValue")
    private Long energyValue;


    public String getShopID() {
        return shopID;
    }

    public void setShopID(String shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getRefRecordID() {
        return refRecordID;
    }

    public void setRefRecordID(String refRecordID) {
        this.refRecordID = refRecordID;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getSourceType() {
        return sourceType;
    }

    public void setSourceType(Integer sourceType) {
        this.sourceType = sourceType;
    }

    public String getSourceTitle() {
        return sourceTitle;
    }

    public void setSourceTitle(String sourceTitle) {
        this.sourceTitle = sourceTitle;
    }

    public String getCollectTime() {
        return collectTime;
    }

    public void setCollectTime(String collectTime) {
        this.collectTime = collectTime;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Long energyValue) {
        this.energyValue = energyValue;
    }
}
